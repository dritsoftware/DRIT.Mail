namespace DRIT.Mail.Rfc.Net.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Sockets;
    using System.Text;
    using System.Threading;

    using DRIT.Mail.Rfc.Imap;
    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Pop3;
    using DRIT.Mail.Rfc.Sasl;
    using DRIT.Mail.Rfc.Smtp;
    using DRIT.Mail.Rfc.Smtp.Auth;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The SMTP, POP3 and IMAP clients against servers on the loopback interface that send what a bad server or
    ///     a bad message would: what the server receives is what is checked.
    /// </summary>
    [TestClass]
    public class NetworkClientHardeningTests
    {
        private static readonly Encoding Latin1 = Encoding.GetEncoding(28591);

        private sealed class Loopback : IDisposable
        {
            private readonly TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
            private readonly List<byte> received = new List<byte>();
            private readonly object gate = new object();

            public Loopback(Action<Conn> script)
            {
                this.listener.Start();
                new Thread(() =>
                {
                    try
                    {
                        using (TcpClient client = this.listener.AcceptTcpClient())
                        {
                            script(new Conn(client.GetStream(), this));
                        }
                    }
                    catch (Exception)
                    {
                    }
                }) { IsBackground = true }.Start();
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

            public void Record(byte[] bytes)
            {
                lock (this.gate)
                {
                    this.received.AddRange(bytes);
                }
            }

            public void Dispose()
            {
                this.listener.Stop();
            }
        }

        private sealed class Conn
        {
            private readonly NetworkStream stream;
            private readonly Loopback owner;

            public Conn(NetworkStream stream, Loopback owner)
            {
                this.stream = stream;
                this.owner = owner;
            }

            public void Send(string text)
            {
                this.SendBytes(Latin1.GetBytes(text));
            }

            public void SendBytes(byte[] bytes)
            {
                this.stream.Write(bytes, 0, bytes.Length);
                this.stream.Flush();
            }

            public string? ReadLine()
            {
                var line = new List<byte>();
                while (true)
                {
                    int b = this.stream.ReadByte();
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

                this.owner.Record(line.ToArray());
                return Latin1.GetString(line.ToArray()).TrimEnd('\r', '\n');
            }

            public void ReadData()
            {
                var data = new List<byte>();
                while (true)
                {
                    int b = this.stream.ReadByte();
                    if (b < 0)
                    {
                        break;
                    }

                    data.Add((byte)b);
                    int n = data.Count;
                    if (n >= 5 && data[n - 5] == '\r' && data[n - 4] == '\n' && data[n - 3] == '.' && data[n - 2] == '\r' && data[n - 1] == '\n')
                    {
                        break;
                    }
                }

                this.owner.Record(data.ToArray());
            }
        }

        private static void SmtpServer(Conn c, string extensions = "")
        {
            c.Send("220 test\r\n");
            while (true)
            {
                string? line = c.ReadLine();
                if (line == null)
                {
                    return;
                }

                string u = line.ToUpperInvariant();
                if (u.StartsWith("EHLO"))
                {
                    c.Send("250-test\r\n" + extensions + "250 8BITMIME\r\n");
                }
                else if (u.StartsWith("DATA"))
                {
                    c.Send("354 go\r\n");
                    c.ReadData();
                    c.Send("250 queued\r\n");
                }
                else if (u.StartsWith("AUTH"))
                {
                    c.Send("235 ok\r\n");
                }
                else if (u.StartsWith("QUIT"))
                {
                    c.Send("221 bye\r\n");
                    return;
                }
                else
                {
                    c.Send("250 ok\r\n");
                }
            }
        }

        private static SmtpClientOptions SmtpOptions(Loopback server)
        {
            return new SmtpClientOptions("127.0.0.1", server.Port) { SslMode = SmtpSslMode.None, ClientDomain = "client.example.com", Timeout = TimeSpan.FromSeconds(10) };
        }

        // ---------------------------------------------------------------- SMTP

        [TestMethod]
        public void Send_MessageWithBcc_SendsTheBccRecipientButNotTheHeader()
        {
            using (var server = new Loopback(c => SmtpServer(c)))
            using (var client = new SmtpClient(SmtpOptions(server)))
            {
                MimeMessage message = new MimeMessageBuilder().From(new MailboxAddress("alice@example.com")).To(new MailboxAddress("bob@example.net"))
                    .Bcc(new MailboxAddress("Secret", "secret@example.org")).Subject("s").TextBody("hello").Build();

                Assert.IsTrue(client.Send(message).Success);
                client.Disconnect();

                string received = server.Received;
                StringAssert.Contains(received, "RCPT TO:<secret@example.org>");
                Assert.IsFalse(received.Contains("Bcc:"), "the Bcc header must not be in the data");
                Assert.IsFalse(received.Contains("secret@example.org>\r\n250") && received.Substring(received.IndexOf("DATA")).Contains("secret@example.org"), "the Bcc address is not in the data");
            }
        }

        [TestMethod]
        public void Send_RawMessageWithFoldedBccHeader_RemovesTheHeaderFromTheData()
        {
            using (var server = new Loopback(c => SmtpServer(c)))
            using (var client = new SmtpClient(SmtpOptions(server)))
            {
                string raw = "From: alice@example.com\r\nTo: bob@example.net\r\nBcc: a@example.org,\r\n b@example.org\r\nSubject: s\r\n\r\nbody\r\n";

                Assert.IsTrue(client.Send(Encoding.ASCII.GetBytes(raw)).Success);
                client.Disconnect();

                string data = server.Received.Substring(server.Received.IndexOf("DATA", StringComparison.Ordinal));
                Assert.IsFalse(data.Contains("Bcc"), data);
                Assert.IsFalse(data.Contains("b@example.org"), "the folded line of the header goes too");
                StringAssert.Contains(data, "Subject: s");
                StringAssert.Contains(server.Received, "RCPT TO:<a@example.org>");
            }
        }

        [TestMethod]
        public void Send_RecipientWithLineBreak_IsRefusedAndNoCommandIsInjected()
        {
            using (var server = new Loopback(c => SmtpServer(c)))
            using (var client = new SmtpClient(SmtpOptions(server)))
            {
                client.Connect();
                MimeMessage message = new MimeMessageBuilder().From(new MailboxAddress("alice@example.com"))
                    .To(new MailboxAddress("bob@example.net>\r\nMAIL FROM:<attacker@example.org>\r\nRCPT TO:<victim@example.org")).Subject("s").TextBody("x").Build();

                Assert.ThrowsException<ArgumentException>(() => client.Send(message));
                client.Disconnect();

                Assert.IsFalse(server.Received.Contains("attacker@example.org"), server.Received);
                Assert.IsFalse(server.Received.Contains("MAIL FROM"), "nothing was written for the message");
            }
        }

        [TestMethod]
        public void Send_BatchWithABadAddress_FailsThatMessageAndSendsTheNext()
        {
            using (var server = new Loopback(c => SmtpServer(c)))
            using (var client = new SmtpClient(SmtpOptions(server)))
            {
                MimeMessage bad = new MimeMessageBuilder().From(new MailboxAddress("a@example.com")).To(new MailboxAddress("x@example.net\r\nRSET")).Subject("s").TextBody("x").Build();
                MimeMessage good = new MimeMessageBuilder().From(new MailboxAddress("a@example.com")).To(new MailboxAddress("y@example.net")).Subject("s").TextBody("x").Build();

                SmtpBatchResult result = client.Send(new[] { bad, good });

                Assert.AreEqual(1, result.Succeeded);
                Assert.AreEqual(1, result.Failed);
            }
        }

        [TestMethod]
        public void Send_BareCarriageReturnsAndLineFeeds_AreSentAsCrlf()
        {
            using (var server = new Loopback(c => SmtpServer(c)))
            using (var client = new SmtpClient(SmtpOptions(server)))
            {
                string raw = "From: a@example.com\r\nTo: b@example.net\r\nSubject: s\r\n\r\none\r.\rMAIL FROM:<x@example.org>\ntwo\n.\nthree\r\n";

                Assert.IsTrue(client.Send(Encoding.ASCII.GetBytes(raw)).Success);
                client.Disconnect();

                string data = server.Received.Substring(server.Received.IndexOf("DATA", StringComparison.Ordinal));
                Assert.AreEqual(0, System.Text.RegularExpressions.Regex.Matches(data, "(?<!\r)\n").Count, "no bare LF");
                Assert.AreEqual(0, System.Text.RegularExpressions.Regex.Matches(data, "\r(?!\n)").Count, "no bare CR");
                StringAssert.Contains(data, "one\r\n..\r\nMAIL FROM:<x@example.org>\r\ntwo\r\n..\r\nthree\r\n.\r\n");
            }
        }

        [TestMethod]
        public void Authenticate_PlainWithNonAsciiCredentials_SendsTheUtf8Bytes()
        {
            using (var server = new Loopback(c => SmtpServer(c, "250-AUTH PLAIN\r\n")))
            {
                SmtpClientOptions options = SmtpOptions(server);
                options.AllowInsecureAuthentication = true;
                options.Credentials = new SmtpCredentials("usér", "jélszó-ő");
                using (var client = new SmtpClient(options))
                {
                    client.Connect();

                    Assert.IsTrue(client.IsAuthenticated);
                    StringAssert.Contains(server.Received, "AUTH PLAIN " + Convert.ToBase64String(Encoding.UTF8.GetBytes("\0usér\0jélszó-ő")));
                }
            }
        }

        [TestMethod]
        public void Connect_WithPasswordOverAPlainConnection_ByDefault_DoesNotSendThePassword()
        {
            using (var server = new Loopback(c => SmtpServer(c, "250-AUTH PLAIN LOGIN\r\n")))
            {
                SmtpClientOptions options = SmtpOptions(server);
                options.Credentials = new SmtpCredentials("user", "secret-password");

                using (var client = new SmtpClient(options))
                {
                    Assert.ThrowsException<SmtpAuthenticationException>(() => client.Connect());
                }

                Assert.IsFalse(server.Received.Contains("AUTH"), "no AUTH command is sent");
            }
        }

        [TestMethod]
        public void Authenticate_XOAuth2OverAPlainConnection_ByDefault_DoesNotSendTheToken()
        {
            using (var server = new Loopback(c => SmtpServer(c, "250-AUTH XOAUTH2\r\n")))
            {
                SmtpClientOptions options = SmtpOptions(server);
                options.OAuth2Token = new SmtpOAuth2Token("user@example.com", "ya29.token");

                using (var client = new SmtpClient(options))
                {
                    Assert.ThrowsException<SmtpAuthenticationException>(() => client.Connect());
                }

                Assert.IsFalse(server.Received.Contains("AUTH"));
            }
        }

        [TestMethod]
        public void Send_RecipientWithNonAsciiCharacters_ToAServerWithoutSmtpUtf8_IsRefused()
        {
            using (var server = new Loopback(c => SmtpServer(c)))
            using (var client = new SmtpClient(SmtpOptions(server)))
            {
                MimeMessage message = new MimeMessageBuilder().From(new MailboxAddress("a@example.com")).To(new MailboxAddress("tëst@example.net")).Subject("s").TextBody("x").Build();

                Assert.ThrowsException<SmtpProtocolException>(() => client.Send(message));
                Assert.IsFalse(server.Received.Contains("RCPT"));
            }
        }

        [TestMethod]
        public void Connect_ReplyWithThousandsOfLines_IsRefused()
        {
            using (var server = new Loopback(c =>
            {
                for (int i = 0; i < 5000; i++)
                {
                    c.Send("220-line " + i + "\r\n");
                }
            }))
            using (var client = new SmtpClient(SmtpOptions(server)))
            {
                Assert.ThrowsException<SmtpProtocolException>(() => client.Connect());
            }
        }

        [TestMethod]
        public void Connect_LineWithoutEnd_IsRefusedAtTheLimit()
        {
            using (var server = new Loopback(c =>
            {
                byte[] chunk = Encoding.ASCII.GetBytes(new string('x', 4096));
                c.Send("220 ");
                for (int i = 0; i < 100; i++)
                {
                    c.SendBytes(chunk);
                }
            }))
            {
                SmtpClientOptions options = SmtpOptions(server);
                options.MaxLineLength = 10000;
                using (var client = new SmtpClient(options))
                {
                    Assert.ThrowsException<SmtpException>(() => client.Connect());
                }
            }
        }

        [TestMethod]
        public void Connect_ServerThatSendsAByteNowAndThen_TimesOut()
        {
            using (var server = new Loopback(c =>
            {
                c.Send("220 ");
                for (int i = 0; i < 100; i++)
                {
                    Thread.Sleep(300);
                    c.Send("x");
                }
            }))
            {
                SmtpClientOptions options = SmtpOptions(server);
                options.Timeout = TimeSpan.FromSeconds(1);
                var watch = System.Diagnostics.Stopwatch.StartNew();
                using (var client = new SmtpClient(options))
                {
                    Assert.ThrowsException<SmtpTimeoutException>(() => client.Connect());
                }

                Assert.IsTrue(watch.Elapsed < TimeSpan.FromSeconds(10), "took " + watch.Elapsed);
            }
        }

        // ---------------------------------------------------------------- POP3

        private static void Pop3Server(Conn c, Action<Conn, string>? onCommand = null)
        {
            c.Send("+OK ready\r\n");
            while (true)
            {
                string? line = c.ReadLine();
                if (line == null)
                {
                    return;
                }

                if (line.StartsWith("CAPA"))
                {
                    c.Send("+OK\r\nUSER\r\n.\r\n");
                }
                else if (line.StartsWith("QUIT"))
                {
                    c.Send("+OK bye\r\n");
                    return;
                }
                else if (onCommand != null)
                {
                    onCommand(c, line);
                }
                else
                {
                    c.Send("+OK\r\n");
                }
            }
        }

        [TestMethod]
        public void GetMessageRaw_MessageWith8BitText_KeepsTheBytesAndRemovesTheDotStuffing()
        {
            byte[] body = Latin1.GetBytes("Subject: x\r\n\r\n").Concat(new byte[] { 0xC3, 0xA1, 0xC3, 0xA9, (byte)'\r', (byte)'\n' }).Concat(Latin1.GetBytes("..dot line\r\n")).ToArray();
            using (var server = new Loopback(c => Pop3Server(c, (conn, line) =>
            {
                if (line.StartsWith("RETR"))
                {
                    conn.Send("+OK\r\n");
                    conn.SendBytes(body);
                    conn.Send(".\r\n");
                }
                else
                {
                    conn.Send("+OK\r\n");
                }
            })))
            using (var client = new Pop3Client(new Pop3ClientOptions("127.0.0.1", server.Port) { SslMode = Pop3SslMode.None, Timeout = TimeSpan.FromSeconds(10) }))
            {
                client.Connect();

                byte[] raw = client.GetMessageRaw(1);

                CollectionAssert.AreEqual(
                    Latin1.GetBytes("Subject: x\r\n\r\n").Concat(new byte[] { 0xC3, 0xA1, 0xC3, 0xA9, 13, 10 }).Concat(Latin1.GetBytes(".dot line\r\n")).ToArray(),
                    raw);
            }
        }

        [TestMethod]
        public void Authenticate_UserAndPasswordOverAPlainConnection_ByDefault_DoesNotSendThePassword()
        {
            using (var server = new Loopback(c => Pop3Server(c)))
            {
                var options = new Pop3ClientOptions("127.0.0.1", server.Port)
                {
                    SslMode = Pop3SslMode.None,
                    Credentials = new SaslCredentials("user", "secret-password"),
                    UseApop = false,
                    Timeout = TimeSpan.FromSeconds(10),
                };

                using (var client = new Pop3Client(options))
                {
                    Assert.ThrowsException<Pop3AuthenticationException>(() => client.Connect());
                }

                Assert.IsFalse(server.Received.Contains("PASS"), server.Received);
            }
        }

        [TestMethod]
        public void Connect_UserNameWithLineBreak_IsRefusedAndNoCommandIsInjected()
        {
            using (var server = new Loopback(c => Pop3Server(c)))
            {
                var options = new Pop3ClientOptions("127.0.0.1", server.Port)
                {
                    SslMode = Pop3SslMode.None,
                    Credentials = new SaslCredentials("user\r\nDELE 1", "pw"),
                    AllowInsecureAuthentication = true,
                    UseApop = false,
                    Timeout = TimeSpan.FromSeconds(10),
                };

                using (var client = new Pop3Client(options))
                {
                    Assert.ThrowsException<ArgumentException>(() => client.Connect());
                }

                Assert.IsFalse(server.Received.Contains("DELE"), server.Received);
            }
        }

        [TestMethod]
        public void Connect_Pop3LineWithoutEnd_IsRefusedAtTheLimit()
        {
            using (var server = new Loopback(c =>
            {
                byte[] chunk = Encoding.ASCII.GetBytes(new string('x', 4096));
                c.Send("+OK ");
                for (int i = 0; i < 100; i++)
                {
                    c.SendBytes(chunk);
                }
            }))
            using (var client = new Pop3Client(new Pop3ClientOptions("127.0.0.1", server.Port) { SslMode = Pop3SslMode.None, MaxLineLength = 10000, Timeout = TimeSpan.FromSeconds(10) }))
            {
                Assert.ThrowsException<Pop3Exception>(() => client.Connect());
            }
        }

        [TestMethod]
        public void GetMessageRaw_MessageLargerThanTheLimit_IsRefused()
        {
            using (var server = new Loopback(c => Pop3Server(c, (conn, line) =>
            {
                if (line.StartsWith("RETR"))
                {
                    conn.Send("+OK\r\n");
                    for (int i = 0; i < 2000; i++)
                    {
                        conn.Send(new string('a', 100) + "\r\n");
                    }

                    conn.Send(".\r\n");
                }
                else
                {
                    conn.Send("+OK\r\n");
                }
            })))
            using (var client = new Pop3Client(new Pop3ClientOptions("127.0.0.1", server.Port) { SslMode = Pop3SslMode.None, MaxMessageSize = 50000, Timeout = TimeSpan.FromSeconds(10) }))
            {
                client.Connect();

                Assert.ThrowsException<Pop3ProtocolException>(() => client.GetMessageRaw(1));
            }
        }

        // ---------------------------------------------------------------- IMAP

        private static void ImapServer(Conn c, Action<Conn, string, string>? onFetch = null)
        {
            c.Send("* OK ready\r\n");
            while (true)
            {
                string? line = c.ReadLine();
                if (line == null)
                {
                    return;
                }

                string[] parts = line.Split(' ');
                string tag = parts[0];
                string cmd = parts.Length > 1 ? parts[1].ToUpperInvariant() : string.Empty;
                if (cmd == "CAPABILITY")
                {
                    c.Send("* CAPABILITY IMAP4rev1 AUTH=PLAIN\r\n" + tag + " OK done\r\n");
                }
                else if (cmd == "SELECT" || cmd == "EXAMINE")
                {
                    c.Send("* 1 EXISTS\r\n* 0 RECENT\r\n" + tag + " OK [READ-WRITE] done\r\n");
                }
                else if ((cmd == "FETCH" || cmd == "UID") && onFetch != null)
                {
                    onFetch(c, tag, line);
                }
                else if (cmd == "LOGOUT")
                {
                    c.Send("* BYE\r\n" + tag + " OK\r\n");
                    return;
                }
                else
                {
                    c.Send(tag + " OK\r\n");
                }
            }
        }

        [TestMethod]
        public void Connect_LoginOverAPlainConnection_ByDefault_DoesNotSendThePassword()
        {
            using (var server = new Loopback(c => ImapServer(c)))
            {
                var options = new ImapClientOptions("127.0.0.1", server.Port)
                {
                    SslMode = ImapSslMode.None,
                    Credentials = new SaslCredentials("user", "secret-password"),
                    Timeout = TimeSpan.FromSeconds(10),
                };

                using (var client = new ImapClient(options))
                {
                    Assert.ThrowsException<ImapAuthenticationException>(() => client.Connect());
                }

                Assert.IsFalse(server.Received.Contains("secret-password"), server.Received);
            }
        }

        [DataTestMethod]
        [DataRow("{2000000}")]
        [DataRow("{99999999999999999999}")]
        public void FetchMessageRaw_LiteralLargerThanTheLimit_IsRefusedWithoutAllocatingIt(string marker)
        {
            using (var server = new Loopback(c => ImapServer(c, (conn, tag, line) => conn.Send("* 1 FETCH (UID 1 BODY[] " + marker + "\r\nfake"))))
            {
                var options = new ImapClientOptions("127.0.0.1", server.Port)
                {
                    SslMode = ImapSslMode.None,
                    MaxLiteralSize = 10000,
                    Timeout = TimeSpan.FromSeconds(10),
                };

                using (var client = new ImapClient(options))
                {
                    client.Connect();
                    client.SelectFolder("INBOX");

                    Assert.ThrowsException<ImapProtocolException>(() => client.FetchMessageRaw(ImapMessageSet.Single(1), ImapFetchOptions.All));
                }
            }
        }

        [TestMethod]
        public void FetchMessageRaw_LiteralWithinTheLimit_IsRead()
        {
            using (var server = new Loopback(c => ImapServer(c, (conn, tag, line) =>
                conn.Send("* 1 FETCH (UID 1 BODY[] {5}\r\nhello)\r\n" + tag + " OK done\r\n"))))
            {
                var options = new ImapClientOptions("127.0.0.1", server.Port) { SslMode = ImapSslMode.None, Timeout = TimeSpan.FromSeconds(10) };

                using (var client = new ImapClient(options))
                {
                    client.Connect();
                    client.SelectFolder("INBOX");

                    byte[] raw = client.FetchMessageRaw(ImapMessageSet.Single(1), ImapFetchOptions.All);

                    CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("hello"), raw);
                }
            }
        }
    }
}
