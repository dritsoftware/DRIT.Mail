namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using System;
    using System.IO;
    using System.Text;
    using SystemText = System.Text.Encoding;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Net.UnitTest.Transport;
    using DRIT.Mail.Rfc.Sasl;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ImapClientTests
    {
        private static void EnqueueGreetingAndCapability(InMemoryTextTransport transport)
        {
            transport.EnqueueResponseLine("* OK IMAP mock ready");
            transport.EnqueueResponseLine("* CAPABILITY IMAP4rev1");
            transport.EnqueueResponseLine("A1 OK CAPABILITY completed");
        }

        [TestMethod]
        public void Connect_ReadsGreetingAndCapability()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();

            Assert.IsTrue(client.IsConnected);
            Assert.IsFalse(client.IsEncrypted);
            Assert.IsTrue(client.Capabilities.SupportsImap4Rev1);
        }

        [TestMethod]
        public void Connect_BadGreeting_ThrowsProtocolException()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("* BYE server down");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new ImapClient(options, transport);

            Assert.ThrowsException<ImapProtocolException>(() => client.Connect());
        }

        [TestMethod]
        public void Authenticate_Login_Succeeds()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);
        }

        [TestMethod]
        public void Authenticate_LoginFailure_ThrowsAuthenticationException()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 NO invalid credentials");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "bad"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();

            Assert.ThrowsException<ImapAuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void SelectFolder_ParsesMailboxMetadata()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("* 5 EXISTS");
            transport.EnqueueResponseLine("* 0 RECENT");
            transport.EnqueueResponseLine("* OK [UIDVALIDITY 12345] ok");
            transport.EnqueueResponseLine("* OK [UIDNEXT 6] ok");
            transport.EnqueueResponseLine("* FLAGS (\\Answered \\Flagged \\Deleted \\Seen \\Draft)");
            transport.EnqueueResponseLine("* OK [PERMANENTFLAGS (\\Answered \\Flagged \\Deleted \\Seen \\Draft \\*)] ok");
            transport.EnqueueResponseLine("* OK [UNSEEN 3] ok");
            transport.EnqueueResponseLine("A3 OK [READ-WRITE] SELECT completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();
            client.Authenticate();

            ImapMailbox mailbox = client.SelectFolder("INBOX");

            Assert.AreEqual("INBOX", mailbox.Name);
            Assert.AreEqual(5, mailbox.Exists);
            Assert.AreEqual(0, mailbox.Recent);
            Assert.AreEqual(12345, mailbox.UidValidity);
            Assert.AreEqual(6, mailbox.UidNext);
            Assert.AreEqual(3, mailbox.FirstUnseen);
            Assert.IsFalse(mailbox.IsReadOnly);
            Assert.IsNotNull(client.SelectedMailbox);
        }

        [TestMethod]
        public void ExamineFolder_IsReadOnly()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("* 3 EXISTS");
            transport.EnqueueResponseLine("* OK [UIDVALIDITY 100] ok");
            transport.EnqueueResponseLine("A3 OK [READ-ONLY] EXAMINE completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();
            client.Authenticate();

            ImapMailbox mailbox = client.ExamineFolder("INBOX");

            Assert.IsTrue(mailbox.IsReadOnly);
            Assert.AreEqual(3, mailbox.Exists);
        }

        [TestMethod]
        public void CloseFolder_ClearsSelectedMailbox()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("* 1 EXISTS");
            transport.EnqueueResponseLine("A3 OK SELECT completed");
            transport.EnqueueResponseLine("A4 OK CLOSE completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");
            client.CloseFolder();

            Assert.IsNull(client.SelectedMailbox);
        }

        [TestMethod]
        public void Noop_Succeeds()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("A3 OK NOOP completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();
            client.Authenticate();
            client.Noop();
        }

        [TestMethod]
        public void FetchMessageInfos_ParsesFlagsAndUid()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("* 1 EXISTS");
            transport.EnqueueResponseLine("A3 OK SELECT completed");
            transport.EnqueueResponseLine("* 1 FETCH (UID 100 FLAGS (\\Seen) RFC822.SIZE 4096)");
            transport.EnqueueResponseLine("A4 OK FETCH completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            var infos = client.FetchMessageInfos(
                ImapMessageSet.Single(1),
                ImapFetchOptions.Uid | ImapFetchOptions.Flags | ImapFetchOptions.Size);

            Assert.AreEqual(1, infos.Count);
            Assert.AreEqual(1, infos[0].SequenceNumber);
            Assert.AreEqual(100, infos[0].Uid);
            Assert.AreEqual(ImapMessageFlags.Seen, infos[0].Flags);
            Assert.AreEqual(4096, infos[0].Size);
        }

        [TestMethod]
        public void FetchMessageRaw_ReturnsBodyBytes()
        {
            string rawMessage =
                "From: alice@example.com\r\n" +
                "To: bob@example.com\r\n" +
                "Subject: Test\r\n" +
                "\r\n" +
                "Hello\r\n";

            byte[] messageBytes = SystemText.UTF8.GetBytes(rawMessage);

            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("* 1 EXISTS");
            transport.EnqueueResponseLine("A3 OK SELECT completed");
            transport.EnqueueResponseLine("* 1 FETCH (BODY[] {" + messageBytes.Length + "}");
            transport.EnqueueResponseBytes(messageBytes);
            transport.EnqueueResponseLine(")");
            transport.EnqueueResponseLine("A4 OK FETCH completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            byte[] raw = client.FetchMessageRaw(
                ImapMessageSet.Single(1), ImapFetchOptions.Body);

            CollectionAssert.AreEqual(messageBytes, raw);
        }

        [TestMethod]
        public void FetchMessage_ParsesViaMimeReader()
        {
            string rawMessage =
                "From: alice@example.com\r\n" +
                "To: bob@example.com\r\n" +
                "Subject: Fetch Test\r\n" +
                "MIME-Version: 1.0\r\n" +
                "Content-Type: text/plain; charset=utf-8\r\n" +
                "\r\n" +
                "Hello from IMAP!\r\n";

            byte[] messageBytes = SystemText.UTF8.GetBytes(rawMessage);

            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("* 1 EXISTS");
            transport.EnqueueResponseLine("A3 OK SELECT completed");
            transport.EnqueueResponseLine("* 1 FETCH (BODY[] {" + messageBytes.Length + "}");
            transport.EnqueueResponseBytes(messageBytes);
            transport.EnqueueResponseLine(")");
            transport.EnqueueResponseLine("A4 OK FETCH completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            MimeMessage message = client.FetchMessage(
                ImapMessageSet.Single(1), ImapFetchOptions.Body);

            Assert.AreEqual("Fetch Test", message.Subject);
            Assert.AreEqual("alice@example.com", message.From.Mailboxes[0].Address);
            Assert.AreEqual("bob@example.com", message.To.Mailboxes[0].Address);
        }

        [TestMethod]
        public void Fetch_WithoutSelectedMailbox_Throws()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.ThrowsException<ImapMailboxNotSelectedException>(() =>
                client.FetchMessageInfos(ImapMessageSet.All(), ImapFetchOptions.Uid));
        }

        [TestMethod]
        public void NoResponse_ThrowsProtocolException()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("* 1 EXISTS");
            transport.EnqueueResponseLine("A3 OK SELECT completed");
            transport.EnqueueResponseLine("A4 NO mailbox not found");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            Assert.ThrowsException<ImapProtocolException>(() =>
                client.FetchMessageInfos(ImapMessageSet.Single(1), ImapFetchOptions.Uid));
        }

        [TestMethod]
        public void Disconnect_SendsLogout()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGOUT completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();
            client.Disconnect();

            Assert.IsFalse(client.IsConnected);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("LOGOUT"));
        }

        [TestMethod]
        public void Connect_StartTls_UpgradesAndReissuesCapability()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("* OK IMAP mock ready");
            transport.EnqueueResponseLine("* CAPABILITY IMAP4rev1 STARTTLS");
            transport.EnqueueResponseLine("A1 OK CAPABILITY completed");
            transport.EnqueueResponseLine("A2 OK STARTTLS completed");
            transport.EnqueueResponseLine("* CAPABILITY IMAP4rev1 AUTH=PLAIN");
            transport.EnqueueResponseLine("A3 OK CAPABILITY completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                SslMode = ImapSslMode.StartTls,
            };
            using var client = new ImapClient(options, transport);

            client.Connect();

            Assert.IsTrue(client.IsEncrypted);
            Assert.IsTrue(transport.UpgradeToSslCalled);
            bool hasPlain = false;
            foreach (string mech in client.Capabilities.SaslMechanisms)
            {
                if (string.Equals(mech, "PLAIN", System.StringComparison.OrdinalIgnoreCase))
                {
                    hasPlain = true;
                    break;
                }
            }
            Assert.IsTrue(hasPlain, "PLAIN should be advertised after STARTTLS");
        }
    }
}