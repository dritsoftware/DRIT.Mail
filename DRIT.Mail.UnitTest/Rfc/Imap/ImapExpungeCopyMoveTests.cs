namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using DRIT.Mail.Rfc.Net.UnitTest.Transport;
    using DRIT.Mail.Rfc.Sasl;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ImapExpungeCopyMoveTests
    {
        private static void EnqueueGreetingAndCapability(InMemoryTextTransport transport, bool withMove = false)
        {
            transport.EnqueueResponseLine("* OK IMAP mock ready");
            string caps = withMove ? "* CAPABILITY IMAP4rev1 MOVE" : "* CAPABILITY IMAP4rev1";
            transport.EnqueueResponseLine(caps);
            transport.EnqueueResponseLine("A1 OK CAPABILITY completed");
        }

        private static ImapClient ConnectAndSelect(InMemoryTextTransport transport, bool withMove = false)
        {
            EnqueueGreetingAndCapability(transport, withMove);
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
        public void CopyMessages_SendsCopyCommand()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 OK COPY completed");

            client.CopyMessages(ImapMessageSet.Single(1), "Archive");

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("COPY 1 Archive"),
                "Expected COPY command, got: " + written);
        }

        [TestMethod]
        public void CopyMessages_Range_ProducesRangeCommand()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 OK COPY completed");

            client.CopyMessages(ImapMessageSet.Range(1, 3), "Archive");

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("COPY 1:3 Archive"),
                "Expected range COPY command, got: " + written);
        }

        [TestMethod]
        public void CopyMessages_UidSet_ProducesUidCopy()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 OK COPY completed");

            client.CopyMessages(ImapMessageSet.FromUids(new long[] { 10, 11 }), "Archive");

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("UID COPY 10:11 Archive"),
                "Expected UID COPY command, got: " + written);
        }

        [TestMethod]
        public void CopyMessages_Failure_ThrowsProtocolException()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 NO [TRYCREATE] mailbox does not exist");

            Assert.ThrowsException<ImapProtocolException>(() =>
                client.CopyMessages(ImapMessageSet.Single(1), "Nonexistent"));
        }

        [TestMethod]
        public void CopyMessages_NoMailboxSelected_Throws()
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
                client.CopyMessages(ImapMessageSet.Single(1), "Archive"));
        }

        [TestMethod]
        public void MoveMessages_SendsMoveCommand()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport, withMove: true);
            transport.EnqueueResponseLine("* 1 EXPUNGE");
            transport.EnqueueResponseLine("A4 OK MOVE completed");

            client.MoveMessages(ImapMessageSet.Single(1), "Trash");

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("MOVE 1 Trash"),
                "Expected MOVE command, got: " + written);
        }

        [TestMethod]
        public void MoveMessages_UidSet_ProducesUidMove()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport, withMove: true);
            transport.EnqueueResponseLine("A4 OK MOVE completed");

            client.MoveMessages(ImapMessageSet.FromUids(new long[] { 10, 11 }), "Trash");

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("UID MOVE 10:11 Trash"),
                "Expected UID MOVE command, got: " + written);
        }

        [TestMethod]
        public void MoveMessages_WithoutCapability_Throws()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport, withMove: false);

            Assert.ThrowsException<ImapProtocolException>(() =>
                client.MoveMessages(ImapMessageSet.Single(1), "Trash"));
        }

        [TestMethod]
        public void MoveMessages_Failure_ThrowsProtocolException()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport, withMove: true);
            transport.EnqueueResponseLine("A4 NO mailbox does not exist");

            Assert.ThrowsException<ImapProtocolException>(() =>
                client.MoveMessages(ImapMessageSet.Single(1), "Nonexistent"));
        }

        [TestMethod]
        public void Expunge_ReturnsExpungedSequenceNumbers()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* 2 EXPUNGE");
            transport.EnqueueResponseLine("* 1 EXPUNGE");
            transport.EnqueueResponseLine("A4 OK EXPUNGE completed");

            var expunged = client.Expunge();

            Assert.AreEqual(2, expunged.Count);
            Assert.AreEqual(2, expunged[0]);
            Assert.AreEqual(1, expunged[1]);
        }

        [TestMethod]
        public void Expunge_NoDeletedMessages_ReturnsEmptyList()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 OK EXPUNGE completed");

            var expunged = client.Expunge();

            Assert.AreEqual(0, expunged.Count);
        }

        [TestMethod]
        public void Expunge_SendsExpungeCommand()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 OK EXPUNGE completed");

            client.Expunge();

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("EXPUNGE"),
                "Expected EXPUNGE command, got: " + written);
        }

        [TestMethod]
        public void Expunge_NoMailboxSelected_Throws()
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

            Assert.ThrowsException<ImapMailboxNotSelectedException>(() => client.Expunge());
        }

        [TestMethod]
        public void Expunge_Failure_ThrowsProtocolException()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 NO mailbox is read-only");

            Assert.ThrowsException<ImapProtocolException>(() => client.Expunge());
        }
    }
}