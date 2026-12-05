namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using DRIT.Mail.Rfc.Net.UnitTest.Transport;
    using DRIT.Mail.Rfc.Sasl;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ImapStoreTests
    {
        private static void EnqueueGreetingAndCapability(InMemoryTextTransport transport)
        {
            transport.EnqueueResponseLine("* OK IMAP mock ready");
            transport.EnqueueResponseLine("* CAPABILITY IMAP4rev1");
            transport.EnqueueResponseLine("A1 OK CAPABILITY completed");
        }

        private static ImapClient ConnectAndSelect(InMemoryTextTransport transport)
        {
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("* 3 EXISTS");
            transport.EnqueueResponseLine("* OK [UIDVALIDITY 100]");
            transport.EnqueueResponseLine("A3 OK SELECT completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");
            return client;
        }

        [TestMethod]
        public void AddFlags_SendsPlusFlagsCommand()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* 1 FETCH (FLAGS (\\Seen \\Flagged))");
            transport.EnqueueResponseLine("A4 OK STORE completed");

            client.AddFlags(ImapMessageSet.Single(1), ImapMessageFlags.Seen | ImapMessageFlags.Flagged);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("STORE 1 +FLAGS (\\Seen \\Flagged)"),
                "Expected +FLAGS command, got: " + written);
        }

        [TestMethod]
        public void RemoveFlags_SendsMinusFlagsCommand()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* 1 FETCH (FLAGS ())");
            transport.EnqueueResponseLine("A4 OK STORE completed");

            client.RemoveFlags(ImapMessageSet.Single(1), ImapMessageFlags.Seen);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("STORE 1 -FLAGS (\\Seen)"),
                "Expected -FLAGS command, got: " + written);
        }

        [TestMethod]
        public void SetFlags_SetsReplaceOperation()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* 1 FETCH (FLAGS (\\Seen))");
            transport.EnqueueResponseLine("A4 OK STORE completed");

            client.SetFlags(ImapMessageSet.Single(1), ImapMessageFlags.Seen, ImapFlagOperation.Set);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("STORE 1 FLAGS (\\Seen)"),
                "Expected FLAGS (replace) command, got: " + written);
        }

        [TestMethod]
        public void SetFlags_Range_ProducesRangeCommand()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 OK STORE completed");

            client.SetFlags(ImapMessageSet.Range(1, 5), ImapMessageFlags.Deleted, ImapFlagOperation.Add);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("STORE 1:5 +FLAGS (\\Deleted)"),
                "Expected range STORE command, got: " + written);
        }

        [TestMethod]
        public void AddFlags_UidSet_ProducesUidStore()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 OK STORE completed");

            client.AddFlags(
                ImapMessageSet.FromUids(new long[] { 10, 11 }),
                ImapMessageFlags.Seen);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("UID STORE 10:11 +FLAGS (\\Seen)"),
                "Expected UID STORE command, got: " + written);
        }

        [TestMethod]
        public void AddFlags_Keywords_SendsKeywords()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 OK STORE completed");

            client.AddFlags(ImapMessageSet.Single(1), "$Junk", "$Label1");

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("STORE 1 +FLAGS ($Junk $Label1)"),
                "Expected keyword STORE command, got: " + written);
        }

        [TestMethod]
        public void RemoveFlags_Keywords_SendsMinusFlagsKeywords()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 OK STORE completed");

            client.RemoveFlags(ImapMessageSet.Single(1), "$Junk");

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("STORE 1 -FLAGS ($Junk)"),
                "Expected -FLAGS keyword command, got: " + written);
        }

        [TestMethod]
        public void Store_Silent_SuppressesEcho()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 OK STORE completed");

            var cmd = ImapCommandFormatter.Store(
                ImapMessageSet.Single(1),
                ImapFlagOperation.Add,
                ImapMessageFlags.Seen,
                silent: true);

            Assert.IsTrue(cmd.Text.Contains("+FLAGS.SILENT"),
                "Expected +FLAGS.SILENT in command: " + cmd.Text);
        }

        [TestMethod]
        public void Store_NotSilent_DoesNotHaveSilentSuffix()
        {
            var cmd = ImapCommandFormatter.Store(
                ImapMessageSet.Single(1),
                ImapFlagOperation.Add,
                ImapMessageFlags.Seen,
                silent: false);

            Assert.IsFalse(cmd.Text.Contains(".SILENT"));
            Assert.IsTrue(cmd.Text.Contains("+FLAGS"));
        }

        [TestMethod]
        public void Store_CombinesSystemFlagsAndKeywords()
        {
            var cmd = ImapCommandFormatter.Store(
                ImapMessageSet.Single(1),
                ImapFlagOperation.Add,
                ImapMessageFlags.Seen,
                new[] { "$Junk" },
                silent: false);

            Assert.IsTrue(cmd.Text.Contains("\\Seen"), "Expected \\Seen: " + cmd.Text);
            Assert.IsTrue(cmd.Text.Contains("$Junk"), "Expected $Junk: " + cmd.Text);
        }

        [TestMethod]
        public void Store_NoMailboxSelected_Throws()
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
                client.AddFlags(ImapMessageSet.Single(1), ImapMessageFlags.Seen));
        }

        [TestMethod]
        public void Store_NoResponse_ThrowsProtocolException()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 NO permission denied");

            Assert.ThrowsException<ImapProtocolException>(() =>
                client.AddFlags(ImapMessageSet.Single(1), ImapMessageFlags.Seen));
        }
    }
}