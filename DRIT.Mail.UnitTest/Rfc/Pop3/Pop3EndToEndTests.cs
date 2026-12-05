namespace DRIT.Mail.Rfc.Pop3.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Sasl;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Pop3EndToEndTests
    {
        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_ConnectAuthRetrieveMessage_RoundTripsViaMimeReader()
        {
            string rawMessage =
                "From: alice@example.com\r\n" +
                "To: bob@example.com\r\n" +
                "Subject: End-to-End Test\r\n" +
                "Date: Mon, 20 Jul 2026 10:00:00 +0000\r\n" +
                "Message-ID: <test@example.com>\r\n" +
                "MIME-Version: 1.0\r\n" +
                "Content-Type: text/plain; charset=utf-8\r\n" +
                "\r\n" +
                "Hello from the mock POP3 server!\r\n";

            byte[] messageBytes = Encoding.UTF8.GetBytes(rawMessage);

            using var server = new MockPop3Server(session =>
            {
                session.SendLine("+OK POP3 mock server ready");

                string capa = session.ReadLine();
                Assert.AreEqual("CAPA", capa);
                session.SendLine("+OK Capability list follows");
                session.SendLine("UIDL");
                session.SendLine("TOP");
                session.SendLine(".");

                string user = session.ReadLine();
                Assert.AreEqual("USER alice", user);
                session.SendLine("+OK");

                string pass = session.ReadLine();
                Assert.AreEqual("PASS secret", pass);
                session.SendLine("+OK");

                string stat = session.ReadLine();
                Assert.AreEqual("STAT", stat);
                session.SendLine("+OK 1 " + messageBytes.Length);

                string retr = session.ReadLine();
                Assert.AreEqual("RETR 1", retr);
                session.SendLine("+OK message follows");
                session.SendData(messageBytes);

                string quit = session.ReadLine();
                Assert.AreEqual("QUIT", quit);
                session.SendLine("+OK bye");
            });

            server.Start();

            var options = new Pop3ClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("alice", "secret"),
                AllowInsecureAuthentication = true,
                UseApop = false,
            };

            using var client = new Pop3Client(options);
            client.Connect();
            client.Authenticate();

            Pop3MailboxStatus status = client.GetMailboxStatus();
            Assert.AreEqual(1, status.MessageCount);

            MimeMessage message = client.GetMessage(1);

            Assert.AreEqual("End-to-End Test", message.Subject);
            Assert.AreEqual("alice@example.com", message.From.Mailboxes[0].Address);
            Assert.AreEqual("bob@example.com", message.To.Mailboxes[0].Address);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_ApopAuth_RetrievesMessage()
        {
            string rawMessage =
                "From: alice@example.com\r\n" +
                "To: bob@example.com\r\n" +
                "Subject: APOP Test\r\n" +
                "\r\n" +
                "APOP authenticated message.\r\n";

            byte[] messageBytes = Encoding.UTF8.GetBytes(rawMessage);

            using var server = new MockPop3Server(session =>
            {
                session.SendLine("+OK <1896.697170952@mock> POP3 mock ready");

                string capa = session.ReadLine();
                Assert.AreEqual("CAPA", capa);
                session.SendLine("+OK Capability list follows");
                session.SendLine("UIDL");
                session.SendLine(".");

                string apop = session.ReadLine();
                Assert.IsTrue(apop.StartsWith("APOP alice "), "Expected APOP command, got: " + apop);
                session.SendLine("+OK");

                string retr = session.ReadLine();
                Assert.AreEqual("RETR 1", retr);
                session.SendLine("+OK message follows");
                session.SendData(messageBytes);

                session.ReadLine(); // QUIT
                session.SendLine("+OK bye");
            });

            server.Start();

            var options = new Pop3ClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("alice", "secret"),
                AllowInsecureAuthentication = true,
                UseApop = true,
            };

            using var client = new Pop3Client(options);
            client.Connect();
            client.Authenticate();

            MimeMessage message = client.GetMessage(1);
            Assert.AreEqual("APOP Test", message.Subject);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_DotStuffedMessage_RoundTripsCorrectly()
        {
            string rawMessage =
                "From: alice@example.com\r\n" +
                "To: bob@example.com\r\n" +
                "Subject: Dot Stuffing Test\r\n" +
                "\r\n" +
                "..this line starts with a dot\r\n" +
                "normal line\r\n" +
                "...two dots\r\n";

            byte[] messageBytes = Encoding.UTF8.GetBytes(rawMessage);

            using var server = new MockPop3Server(session =>
            {
                session.SendLine("+OK POP3 mock ready");

                session.ReadLine(); // CAPA
                session.SendLine("+OK Capability list follows");
                session.SendLine("UIDL");
                session.SendLine(".");

                session.ReadLine(); // USER
                session.SendLine("+OK");
                session.ReadLine(); // PASS
                session.SendLine("+OK");

                session.ReadLine(); // RETR 1
                session.SendLine("+OK message follows");
                session.SendData(messageBytes);

                session.ReadLine(); // QUIT
                session.SendLine("+OK bye");
            });

            server.Start();

            var options = new Pop3ClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                UseApop = false,
            };

            using var client = new Pop3Client(options);
            client.Connect();
            client.Authenticate();

            byte[] raw = client.GetMessageRaw(1);
            string rawText = Encoding.UTF8.GetString(raw);

            Assert.IsTrue(rawText.Contains(".this line starts with a dot"),
                "Dot-de-stuffing should convert '..' to '.'");
            Assert.IsTrue(rawText.Contains("normal line"));
            Assert.IsTrue(rawText.Contains("..two dots"),
                "Triple-dot '...' should de-stuff to '..'");

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_DeleRsetQuit_CommitsCorrectly()
        {
            using var server = new MockPop3Server(session =>
            {
                session.SendLine("+OK POP3 mock ready");

                session.ReadLine(); // CAPA
                session.SendLine("+OK Capability list follows");
                session.SendLine("UIDL");
                session.SendLine(".");

                session.ReadLine(); // USER
                session.SendLine("+OK");
                session.ReadLine(); // PASS
                session.SendLine("+OK");

                string dele = session.ReadLine();
                Assert.AreEqual("DELE 1", dele);
                session.SendLine("+OK deleted");

                string rset = session.ReadLine();
                Assert.AreEqual("RSET", rset);
                session.SendLine("+OK undeleted");

                string dele2 = session.ReadLine();
                Assert.AreEqual("DELE 1", dele2);
                session.SendLine("+OK deleted");

                string quit = session.ReadLine();
                Assert.AreEqual("QUIT", quit);
                session.SendLine("+OK bye");
            });

            server.Start();

            var options = new Pop3ClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                UseApop = false,
            };

            using var client = new Pop3Client(options);
            client.Connect();
            client.Authenticate();

            client.DeleteMessage(1);
            client.Reset();
            client.DeleteMessage(1);
            client.Disconnect();

            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_ErrResponse_ThrowsPop3ProtocolException()
        {
            using var server = new MockPop3Server(session =>
            {
                session.SendLine("+OK POP3 mock ready");

                session.ReadLine(); // CAPA
                session.SendLine("+OK Capability list follows");
                session.SendLine("UIDL");
                session.SendLine(".");

                session.ReadLine(); // USER
                session.SendLine("+OK");
                session.ReadLine(); // PASS
                session.SendLine("+OK");

                session.ReadLine(); // STAT
                session.SendLine("-ERR mailbox locked");
            });

            server.Start();

            var options = new Pop3ClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                UseApop = false,
            };

            using var client = new Pop3Client(options);
            client.Connect();
            client.Authenticate();

            Assert.ThrowsException<Pop3ProtocolException>(() => client.GetMailboxStatus());

            client.Disconnect();
            server.WaitForCompletion();
        }
    }
}