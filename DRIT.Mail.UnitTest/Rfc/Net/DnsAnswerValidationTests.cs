namespace DRIT.Mail.Rfc.Net.UnitTest
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Sockets;
    using System.Text;
    using System.Threading;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The DNS client takes as the answer only a packet from the nameserver that has the id and the question of
    ///     the query; other packets are ignored and the wait goes on.
    /// </summary>
    [TestClass]
    public class DnsAnswerValidationTests
    {
        private static byte[] Response(int id, string questionName, string txt)
        {
            using (var ms = new MemoryStream())
            {
                Action<int> u16 = v => { ms.WriteByte((byte)(v >> 8)); ms.WriteByte((byte)v); };
                Action<string> name = n =>
                {
                    foreach (string label in n.Split('.'))
                    {
                        ms.WriteByte((byte)label.Length);
                        byte[] bytes = Encoding.ASCII.GetBytes(label);
                        ms.Write(bytes, 0, bytes.Length);
                    }

                    ms.WriteByte(0);
                };

                u16(id);
                u16(0x8180);
                u16(1);
                u16(1);
                u16(0);
                u16(0);
                name(questionName);
                u16(16);
                u16(1);
                name(questionName);
                u16(16);
                u16(1);
                u16(0);
                u16(300);
                byte[] text = Encoding.ASCII.GetBytes(txt);
                u16(text.Length + 1);
                ms.WriteByte((byte)text.Length);
                ms.Write(text, 0, text.Length);
                return ms.ToArray();
            }
        }

        private static string QuestionName(byte[] query)
        {
            var labels = new System.Collections.Generic.List<string>();
            int position = 12;
            while (query[position] != 0)
            {
                labels.Add(Encoding.ASCII.GetString(query, position + 1, query[position]));
                position += query[position] + 1;
            }

            return string.Join(".", labels);
        }

        /// <summary>A nameserver that sends the packets of <paramref name="script"/> for one query.</summary>
        private static int StartServer(Action<UdpClient, IPEndPoint, byte[]> script, out UdpClient server)
        {
            server = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
            UdpClient listener = server;
            new Thread(() =>
            {
                try
                {
                    var remote = new IPEndPoint(IPAddress.Any, 0);
                    byte[] query = listener.Receive(ref remote);
                    script(listener, remote, query);
                }
                catch (Exception)
                {
                }
            }) { IsBackground = true }.Start();
            return ((IPEndPoint)server.Client.LocalEndPoint).Port;
        }

        private static IPEndPoint Loopback(IPEndPoint remote)
        {
            return remote;
        }

        [TestMethod]
        public void ResolveTxtRecords_PacketsThatAreNotTheAnswer_AreIgnored()
        {
            int port = StartServer((udp, client, query) =>
            {
                int id = (query[0] << 8) | query[1];
                string name = QuestionName(query);

                // wrong id, from the nameserver
                udp.Send(Response(id ^ 0x5555, name, "wrong-id"), Response(id ^ 0x5555, name, "wrong-id").Length, client);

                // right id, but the question of another name
                byte[] otherQuestion = Response(id, "evil.example.net", "other-question");
                udp.Send(otherQuestion, otherQuestion.Length, client);

                // right id and question, from another port: not the nameserver
                using (var forger = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)))
                {
                    byte[] forged = Response(id, name, "forged-from-other-port");
                    forger.Send(forged, forged.Length, client);
                }

                Thread.Sleep(200);
                byte[] real = Response(id, name, "v=DKIM1; p=real");
                udp.Send(real, real.Length, client);
            }, out UdpClient server);

            using (server)
            {
                var dns = new DnsClient(TimeSpan.FromSeconds(5), port);

                var records = dns.ResolveTxtRecords("sel._domainkey.example.com", new[] { "127.0.0.1" });

                CollectionAssert.AreEqual(new[] { "v=DKIM1; p=real" }, records.ToArray());
            }
        }

        [TestMethod]
        public void ResolveTxtRecords_OnlyForgedPackets_TimesOutInsteadOfTakingThem()
        {
            int port = StartServer((udp, client, query) =>
            {
                int id = (query[0] << 8) | query[1];
                byte[] wrong = Response(id ^ 0x1234, QuestionName(query), "wrong-id");
                udp.Send(wrong, wrong.Length, client);
                byte[] other = Response(id, "evil.example.net", "other-question");
                udp.Send(other, other.Length, client);
            }, out UdpClient server);

            using (server)
            {
                var dns = new DnsClient(TimeSpan.FromMilliseconds(800), port);

                Assert.ThrowsException<DnsException>(() => dns.ResolveTxtRecords("sel._domainkey.example.com", new[] { "127.0.0.1" }));
            }
        }

        [TestMethod]
        public void ResolveTxtRecords_QueryIds_AreNotTheSameEveryTime()
        {
            var ids = new System.Collections.Generic.HashSet<int>();
            for (int i = 0; i < 8; i++)
            {
                int captured = -1;
                int port = StartServer((udp, client, query) =>
                {
                    captured = (query[0] << 8) | query[1];
                    byte[] answer = Response(captured, QuestionName(query), "x");
                    udp.Send(answer, answer.Length, client);
                }, out UdpClient server);

                using (server)
                {
                    new DnsClient(TimeSpan.FromSeconds(5), port).ResolveTxtRecords("a.example.com", new[] { "127.0.0.1" });
                }

                ids.Add(captured);
            }

            Assert.IsTrue(ids.Count >= 6, "the ids are random: " + string.Join(",", ids));
        }
    }
}
