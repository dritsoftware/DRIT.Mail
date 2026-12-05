namespace DRIT.Mail.Rfc.Net.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Sockets;
    using System.Text;
    using System.Threading;

    using DRIT.Mail.Rfc.Imap;
    using DRIT.Mail.Rfc.Sasl;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     IMAP commands with text that is not printable ASCII (accents, line ends): it is sent as a UTF-8 literal, and a
    ///     search that has such text names the character set.
    /// </summary>
    [TestClass]
    public class ImapNonAsciiTests
    {
        private static readonly Encoding Latin1 = Encoding.GetEncoding(28591);

        /// <summary>A server that answers literals like a real one and records every byte it receives.</summary>
        private sealed class LiteralServer : IDisposable
        {
            private readonly TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
            private readonly List<byte> received = new List<byte>();
            private readonly object gate = new object();

            public LiteralServer()
            {
                this.listener.Start();
                new Thread(this.Run) { IsBackground = true }.Start();
            }

            public int Port => ((IPEndPoint)this.listener.LocalEndpoint).Port;

            public string Received
            {
                get
                {
                    lock (this.gate)
                    {
                        return Latin1.GetString(this.received.ToArray());
                    }
                }
            }

            public void Dispose()
            {
                this.listener.Stop();
            }

            private void Run()
            {
                try
                {
                    using (TcpClient client = this.listener.AcceptTcpClient())
                    {
                        NetworkStream stream = client.GetStream();
                        this.Send(stream, "* OK ready\r\n");
                        while (true)
                        {
                            string line = this.ReadLine(stream);
                            if (line == null)
                            {
                                return;
                            }

                            // the command goes on after each literal: "{N}" at the end of a line asks for N bytes
                            var full = new StringBuilder(line);
                            while (full.Length > 0 && full[full.Length - 1] == '}')
                            {
                                string text = full.ToString();
                                int open = text.LastIndexOf('{');
                                if (open < 0 || !int.TryParse(text.Substring(open + 1, text.Length - open - 2), out int n))
                                {
                                    break;
                                }

                                this.Send(stream, "+ go\r\n");
                                this.ReadExactly(stream, n);
                                full.Append("<literal>").Append(this.ReadLine(stream));
                            }

                            string[] parts = full.ToString().Split(' ');
                            string tag = parts[0];
                            string cmd = parts.Length > 1 ? parts[1].ToUpperInvariant() : string.Empty;
                            if (cmd == "CAPABILITY")
                            {
                                this.Send(stream, "* CAPABILITY IMAP4rev1 AUTH=PLAIN\r\n" + tag + " OK done\r\n");
                            }
                            else if (cmd == "SELECT" || cmd == "EXAMINE")
                            {
                                this.Send(stream, "* 1 EXISTS\r\n* 0 RECENT\r\n" + tag + " OK [READ-WRITE] done\r\n");
                            }
                            else if (cmd == "UID" || cmd == "SEARCH")
                            {
                                this.Send(stream, "* SEARCH 1 2\r\n" + tag + " OK done\r\n");
                            }
                            else if (cmd == "AUTHENTICATE")
                            {
                                this.Send(stream, tag + " OK logged in\r\n");
                            }
                            else if (cmd == "LOGOUT")
                            {
                                this.Send(stream, "* BYE\r\n" + tag + " OK\r\n");
                                return;
                            }
                            else
                            {
                                this.Send(stream, tag + " OK\r\n");
                            }
                        }
                    }
                }
                catch (Exception)
                {
                }
            }

            private void Send(NetworkStream stream, string text)
            {
                byte[] bytes = Latin1.GetBytes(text);
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush();
            }

            private string ReadLine(NetworkStream stream)
            {
                var line = new List<byte>();
                while (true)
                {
                    int b = stream.ReadByte();
                    if (b < 0)
                    {
                        return line.Count == 0 ? null : Latin1.GetString(line.ToArray());
                    }

                    line.Add((byte)b);
                    if (b == '\n')
                    {
                        break;
                    }
                }

                this.Record(line);
                return Latin1.GetString(line.ToArray()).TrimEnd('\r', '\n');
            }

            private void ReadExactly(NetworkStream stream, int count)
            {
                var bytes = new byte[count];
                int read = 0;
                while (read < count)
                {
                    int n = stream.Read(bytes, read, count - read);
                    if (n <= 0)
                    {
                        break;
                    }

                    read += n;
                }

                this.Record(bytes);
            }

            private void Record(IEnumerable<byte> bytes)
            {
                lock (this.gate)
                {
                    this.received.AddRange(bytes);
                }
            }
        }

        private static ImapClient Connected(LiteralServer server)
        {
            var client = new ImapClient(new ImapClientOptions("127.0.0.1", server.Port) { SslMode = ImapSslMode.None, Timeout = TimeSpan.FromSeconds(10) });
            client.Connect();
            client.SelectFolder("INBOX");
            return client;
        }

        [TestMethod]
        public void Search_SubjectWithAccents_SendsAUtf8LiteralAndTheCharset()
        {
            using (var server = new LiteralServer())
            using (ImapClient client = Connected(server))
            {
                IReadOnlyList<long> found = client.Search(ImapSearchCriteria.Create().Subject("árvíz").Unseen());

                CollectionAssert.AreEqual(new long[] { 1, 2 }, found.ToArray());
                string received = server.Received;
                StringAssert.Contains(received, "SEARCH CHARSET UTF-8 SUBJECT {7}\r\n");
                StringAssert.Contains(received, Latin1.GetString(Encoding.UTF8.GetBytes("árvíz")) + " UNSEEN\r\n");
                Assert.IsFalse(received.Contains("?rv?z"), "no question marks");
            }
        }

        [TestMethod]
        public void Search_AsciiText_IsQuotedWithoutCharset()
        {
            using (var server = new LiteralServer())
            using (ImapClient client = Connected(server))
            {
                client.Search(ImapSearchCriteria.Create().Subject("hello {1} world"));

                StringAssert.Contains(server.Received, "SEARCH SUBJECT \"hello {1} world\"\r\n");
                Assert.IsFalse(server.Received.Contains("CHARSET"));
            }
        }

        [TestMethod]
        public void Search_TextWithLineBreak_IsALiteralAndInjectsNoCommand()
        {
            using (var server = new LiteralServer())
            using (ImapClient client = Connected(server))
            {
                client.Search(ImapSearchCriteria.Create().Subject("x\r\nA99 DELETE INBOX"));

                string received = server.Received;
                StringAssert.Contains(received, "SEARCH SUBJECT {");
                int literal = received.IndexOf("x\r\nA99 DELETE INBOX", StringComparison.Ordinal);
                Assert.IsTrue(literal > received.IndexOf("SEARCH SUBJECT {", StringComparison.Ordinal), "the text is the data of a literal");
            }
        }

        [TestMethod]
        public void Search_OrOfTwoTextsWithAccents_HasTheLiteralsInTheOrderOfTheMarkers()
        {
            ImapSearchCriteria criteria = ImapSearchCriteria.Or(
                ImapSearchCriteria.Create().Subject("á"),
                ImapSearchCriteria.Create().Subject("é").Seen());

            ImapCommand command = ImapCommandFormatter.Search(criteria);

            Assert.AreEqual("SEARCH CHARSET UTF-8 OR SUBJECT {2} (SUBJECT {2} SEEN)", command.Text);
            CollectionAssert.AreEqual(Encoding.UTF8.GetBytes("á"), command.Literals[0]);
            CollectionAssert.AreEqual(Encoding.UTF8.GetBytes("é"), command.Literals[1]);
        }

        [TestMethod]
        public void Login_AccentedUserAndPasswordWithBrace_AreNotTurnedIntoQuestionMarks()
        {
            ImapCommand command = ImapCommandFormatter.Login("usér", "p{1}wó");

            Assert.AreEqual("LOGIN {5} {7}", command.Text);
            CollectionAssert.AreEqual(Encoding.UTF8.GetBytes("usér"), command.Literals[0]);
            CollectionAssert.AreEqual(Encoding.UTF8.GetBytes("p{1}wó"), command.Literals[1]);
        }

        [TestMethod]
        public void Send_QuotedStringWithABraceNextToALiteral_IsNotTakenForAMarker()
        {
            using (var server = new LiteralServer())
            using (ImapClient client = Connected(server))
            {
                // one accented text (a literal) and one quoted text with a brace in it, in one command
                client.Search(ImapSearchCriteria.Create().Subject("á").Body("a {3} b"));

                StringAssert.Contains(server.Received, "BODY \"a {3} b\"\r\n");
            }
        }

        [TestMethod]
        public void AddFlags_KeywordWithLineBreakOrSpace_IsRefused()
        {
            using (var server = new LiteralServer())
            using (ImapClient client = Connected(server))
            {
                Assert.ThrowsException<ArgumentException>(() => client.AddFlags(ImapMessageSet.Single(1), "$Junk)\r\nA9 DELETE INBOX"));
                Assert.ThrowsException<ArgumentException>(() => client.AddFlags(ImapMessageSet.Single(1), "two words"));
                Assert.IsFalse(server.Received.Contains("DELETE"));
            }
        }
    }
}
