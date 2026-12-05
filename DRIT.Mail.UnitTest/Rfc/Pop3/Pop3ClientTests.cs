namespace DRIT.Mail.Rfc.Pop3.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Net.UnitTest.Transport;
    using DRIT.Mail.Rfc.Sasl;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Pop3ClientTests
    {
        private static void EnqueueGreetingAndCapa(InMemoryTextTransport transport)
        {
            transport.EnqueueResponseLine("+OK POP3 server ready");
            transport.EnqueueResponseLine("+OK Capability list follows");
            transport.EnqueueResponseLine("UIDL");
            transport.EnqueueResponseLine("TOP");
            transport.EnqueueResponseLine(".");
        }

        [TestMethod]
        public void Connect_ReadsGreeting()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();

            Assert.IsTrue(client.IsConnected);
            Assert.IsFalse(client.IsEncrypted);
        }

        [TestMethod]
        public void Connect_Throws_OnErrGreeting()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("-ERR go away");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            Assert.ThrowsException<Pop3ProtocolException>(() => client.Connect());
        }

        [TestMethod]
        public void Authenticate_UserPass_Succeeds()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("+OK");
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);
        }

        [TestMethod]
        public void Authenticate_UserPass_ThrowsOnBadUser()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("-ERR unknown user");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("bad", "pass"),
                AllowInsecureAuthentication = true,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();

            Assert.ThrowsException<Pop3AuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_UserPass_ThrowsOnBadPassword()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("+OK");
            transport.EnqueueResponseLine("-ERR invalid password");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "bad"),
                AllowInsecureAuthentication = true,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();

            Assert.ThrowsException<Pop3AuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_Apop_Succeeds()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("+OK <1234.5678@server> POP3 ready");
            transport.EnqueueResponseLine("+OK CAPA list follows");
            transport.EnqueueResponseLine("UIDL");
            transport.EnqueueResponseLine(".");
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                UseApop = true,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("APOP user "), "Expected APOP command.");
            Assert.IsFalse(written.Contains("USER "), "Should not use USER when APOP is available.");
        }

        [TestMethod]
        public void Authenticate_UserPass_WhenRequireEncryptionAndNotEncrypted_Throws()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                RequireEncryption = true,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            Assert.ThrowsException<Pop3ProtocolException>(() => client.Connect());
        }

        [TestMethod]
        public void GetMailboxStatus_ReturnsStatResult()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("+OK 3 12345");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            Pop3MailboxStatus status = client.GetMailboxStatus();

            Assert.AreEqual(3, status.MessageCount);
            Assert.AreEqual(12345, status.TotalSizeBytes);
        }

        [TestMethod]
        public void ListMessages_ReturnsMessageInfo()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("+OK List follows");
            transport.EnqueueResponseLine("1 1200");
            transport.EnqueueResponseLine("2 3400");
            transport.EnqueueResponseLine("3 5600");
            transport.EnqueueResponseLine(".");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            var messages = client.ListMessages();

            Assert.AreEqual(3, messages.Count);
            Assert.AreEqual(1, messages[0].MessageNumber);
            Assert.AreEqual(1200, messages[0].SizeBytes);
            Assert.AreEqual(2, messages[1].MessageNumber);
            Assert.AreEqual(3400, messages[1].SizeBytes);
            Assert.AreEqual(3, messages[2].MessageNumber);
            Assert.AreEqual(5600, messages[2].SizeBytes);
        }

        [TestMethod]
        public void ListMessagesWithUids_ReturnsUidMapping()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("+OK UIDL list follows");
            transport.EnqueueResponseLine("1 abc123");
            transport.EnqueueResponseLine("2 def456");
            transport.EnqueueResponseLine(".");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            var messages = client.ListMessagesWithUids();

            Assert.AreEqual(2, messages.Count);
            Assert.AreEqual(1, messages[0].MessageNumber);
            Assert.AreEqual("abc123", messages[0].Uid);
            Assert.AreEqual(2, messages[1].MessageNumber);
            Assert.AreEqual("def456", messages[1].Uid);
        }

        [TestMethod]
        public void GetMessage_ReturnsParsedMimeMessage()
        {
            string rawMessage = "From: sender@test.com\r\nTo: rcpt@test.com\r\nSubject: Test\r\n\r\nHello World\r\n";

            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("+OK message follows");
            EnqueueDataLines(transport, rawMessage);

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            MimeMessage message = client.GetMessage(1);

            Assert.AreEqual("Test", message.Subject);
        }

        [TestMethod]
        public void GetMessageRaw_ReturnsDeDotStuffedBytes()
        {
            string rawMessage = "From: sender@test.com\r\nTo: rcpt@test.com\r\nSubject: DotTest\r\n\r\n..leading dot line\r\nnormal line\r\n";

            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("+OK message follows");
            EnqueueDataLines(transport, rawMessage);

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            byte[] result = client.GetMessageRaw(1);

            string resultText = Encoding.UTF8.GetString(result);
            Assert.IsTrue(resultText.Contains("..leading dot line"), "Two-dot line should round-trip as two dots after de-stuffing.");
            Assert.IsTrue(resultText.Contains("normal line"));
            Assert.IsFalse(resultText.Contains("...leading"), "Should not have triple-dot after de-stuffing.");
        }

        [TestMethod]
        public void DeleteMessage_Succeeds()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("+OK message 1 deleted");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.DeleteMessage(1);
        }

        [TestMethod]
        public void Reset_Succeeds()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("+OK all deletions undone");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Reset();
        }

        [TestMethod]
        public void Noop_Succeeds()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Noop();
        }

        [TestMethod]
        public void Disconnect_SendsQuit()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("+OK bye");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Disconnect();

            Assert.IsFalse(client.IsConnected);
            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("QUIT"), "Should have sent QUIT.");
        }

        [TestMethod]
        public void AutoConnect_AuthenticatesAutomatically()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("+OK");
            transport.EnqueueResponseLine("+OK");
            transport.EnqueueResponseLine("+OK 1 100");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = true,
                AutoAuthenticate = true,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            Pop3MailboxStatus status = client.GetMailboxStatus();
            Assert.IsTrue(client.IsConnected);
            Assert.IsTrue(client.IsAuthenticated);
        }

        [TestMethod]
        public void GetMessageHeaders_Top_ReturnsHeadersOnly()
        {
            string rawHeaders = "From: sender@test.com\r\nTo: rcpt@test.com\r\nSubject: HeaderTest\r\n";

            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport);
            transport.EnqueueResponseLine("+OK top of message follows");
            EnqueueDataLines(transport, rawHeaders);

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            MimeMessage message = client.GetMessageHeaders(1);

            Assert.AreEqual("HeaderTest", message.Subject);
        }

        private static void EnqueueDataLines(InMemoryTextTransport transport, string data)
        {
            using var reader = new StringReader(data);
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                string stuffed = line;
                if (stuffed.Length > 0 && stuffed[0] == '.')
                {
                    stuffed = "." + stuffed;
                }

                transport.EnqueueResponseLine(stuffed);
            }

            transport.EnqueueResponseLine(".");
        }
    }
}