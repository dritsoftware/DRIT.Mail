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
    public class ImapSearchTests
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
            transport.EnqueueResponseLine("* 5 EXISTS");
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
        public void Search_ReturnsSequenceNumbers()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* SEARCH 1 3 5");
            transport.EnqueueResponseLine("A4 OK SEARCH completed");

            var results = client.Search(
                ImapSearchCriteria.Create().From("alice").Unseen());

            Assert.AreEqual(3, results.Count);
            Assert.AreEqual(1L, results[0]);
            Assert.AreEqual(3L, results[1]);
            Assert.AreEqual(5L, results[2]);
        }

        [TestMethod]
        public void Search_EmptyResult_ReturnsEmptyList()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* SEARCH");
            transport.EnqueueResponseLine("A4 OK SEARCH completed");

            var results = client.Search(ImapSearchCriteria.Create().All());

            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        public void Search_SendsSearchCommand()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* SEARCH 1");
            transport.EnqueueResponseLine("A4 OK SEARCH completed");

            client.Search(ImapSearchCriteria.Create().From("alice").Unseen());

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("SEARCH FROM \"alice\" UNSEEN"),
                "Expected SEARCH command, got: " + written);
        }

        [TestMethod]
        public void SearchUids_ReturnsUids()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* SEARCH 101 103 105");
            transport.EnqueueResponseLine("A4 OK SEARCH completed");

            var results = client.SearchUids(
                ImapSearchCriteria.Create().From("alice").Unseen());

            Assert.AreEqual(3, results.Count);
            Assert.AreEqual(101L, results[0]);
            Assert.AreEqual(103L, results[1]);
            Assert.AreEqual(105L, results[2]);
        }

        [TestMethod]
        public void SearchUids_SendsUidSearchCommand()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* SEARCH 101");
            transport.EnqueueResponseLine("A4 OK SEARCH completed");

            client.SearchUids(ImapSearchCriteria.Create().Unseen());

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("UID SEARCH UNSEEN"),
                "Expected UID SEARCH command, got: " + written);
        }

        [TestMethod]
        public void Search_NoMailboxSelected_Throws()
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
                client.Search(ImapSearchCriteria.Create().All()));
        }

        [TestMethod]
        public void Search_NoResponse_ThrowsProtocolException()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("A4 NO search failed");

            Assert.ThrowsException<ImapProtocolException>(() =>
                client.Search(ImapSearchCriteria.Create().All()));
        }

        [TestMethod]
        public void Search_NullCriteria_Throws()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);

            Assert.ThrowsException<ArgumentNullException>(() =>
                client.Search(null!));
        }

        [TestMethod]
        public void SearchUids_NullCriteria_Throws()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);

            Assert.ThrowsException<ArgumentNullException>(() =>
                client.SearchUids(null!));
        }

        [TestMethod]
        public void SearchAndFetch_SearchesThenFetches()
        {
            string rawMessage =
                "From: alice@example.com\r\n" +
                "To: bob@example.com\r\n" +
                "Subject: Found\r\n" +
                "\r\n" +
                "Body\r\n";

            byte[] messageBytes = SystemText.UTF8.GetBytes(rawMessage);

            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* SEARCH 2 4");
            transport.EnqueueResponseLine("A4 OK SEARCH completed");
            transport.EnqueueResponseLine("* 2 FETCH (BODY[] {" + messageBytes.Length + "}");
            transport.EnqueueResponseBytes(messageBytes);
            transport.EnqueueResponseLine(")");
            transport.EnqueueResponseLine("* 4 FETCH (BODY[] {" + messageBytes.Length + "}");
            transport.EnqueueResponseBytes(messageBytes);
            transport.EnqueueResponseLine(")");
            transport.EnqueueResponseLine("A5 OK FETCH completed");

            var messages = client.SearchAndFetch(
                ImapSearchCriteria.Create().From("alice"),
                ImapFetchOptions.Body);

            Assert.AreEqual(2, messages.Count);
            Assert.AreEqual("Found", messages[0].Subject);
            Assert.AreEqual("Found", messages[1].Subject);
        }

        [TestMethod]
        public void SearchAndFetch_EmptySearchResult_ReturnsEmptyList()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* SEARCH");
            transport.EnqueueResponseLine("A4 OK SEARCH completed");

            var messages = client.SearchAndFetch(
                ImapSearchCriteria.Create().From("nobody"),
                ImapFetchOptions.Body);

            Assert.AreEqual(0, messages.Count);
        }

        [TestMethod]
        public void Search_DateCriteria_ProducesCorrectDateFormat()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* SEARCH 1");
            transport.EnqueueResponseLine("A4 OK SEARCH completed");

            client.Search(ImapSearchCriteria.Create().Since(
                new DateTimeOffset(2026, 7, 20, 0, 0, 0, TimeSpan.Zero)));

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("SINCE 20-Jul-2026"),
                "Expected date-formatted SEARCH command, got: " + written);
        }

        [TestMethod]
        public void Search_OrCriteria_ProducesOrCommand()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* SEARCH 1 2");
            transport.EnqueueResponseLine("A4 OK SEARCH completed");

            var criteria = ImapSearchCriteria.Or(
                ImapSearchCriteria.Create().From("alice"),
                ImapSearchCriteria.Create().From("bob"));

            client.Search(criteria);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("SEARCH OR FROM \"alice\" FROM \"bob\""),
                "Expected OR SEARCH command, got: " + written);
        }

        [TestMethod]
        public void FetchBodyPart_ReturnsPartialBytes()
        {
            byte[] partialData = SystemText.UTF8.GetBytes("partial body data");

            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* 1 FETCH (BODY[1]<0.17> {" + partialData.Length + "}");
            transport.EnqueueResponseBytes(partialData);
            transport.EnqueueResponseLine(")");
            transport.EnqueueResponseLine("A4 OK FETCH completed");

            byte[] result = client.FetchBodyPart(ImapMessageSet.Single(1), "1", 0, 17);

            CollectionAssert.AreEqual(partialData, result);
        }

        [TestMethod]
        public void FetchBodyPart_SendsPartialFetchCommand()
        {
            byte[] partialData = SystemText.UTF8.GetBytes("data");

            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* 1 FETCH (BODY[1]<100.4> {" + partialData.Length + "}");
            transport.EnqueueResponseBytes(partialData);
            transport.EnqueueResponseLine(")");
            transport.EnqueueResponseLine("A4 OK FETCH completed");

            client.FetchBodyPart(ImapMessageSet.Single(1), "1", 100, 4);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("FETCH 1 BODY.PEEK[1]<100.4>"),
                "Expected partial FETCH command, got: " + written);
        }

        [TestMethod]
        public void FetchBodyPart_HeaderSection_FetchesHeaders()
        {
            byte[] headerData = SystemText.UTF8.GetBytes(
                "From: alice\r\nTo: bob\r\n\r\n");

            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* 1 FETCH (BODY[HEADER]<0.30> {" + headerData.Length + "}");
            transport.EnqueueResponseBytes(headerData);
            transport.EnqueueResponseLine(")");
            transport.EnqueueResponseLine("A4 OK FETCH completed");

            byte[] result = client.FetchBodyPart(ImapMessageSet.Single(1), "HEADER", 0, 30);

            CollectionAssert.AreEqual(headerData, result);
        }

        [TestMethod]
        public void FetchBodyPart_UidSet_ProducesUidFetch()
        {
            byte[] partialData = SystemText.UTF8.GetBytes("data");

            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);
            transport.EnqueueResponseLine("* 1 FETCH (BODY[1]<0.4> {" + partialData.Length + "}");
            transport.EnqueueResponseBytes(partialData);
            transport.EnqueueResponseLine(")");
            transport.EnqueueResponseLine("A4 OK FETCH completed");

            client.FetchBodyPart(ImapMessageSet.FromUids(new long[] { 101 }), "1", 0, 4);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("UID FETCH 101 BODY.PEEK[1]<0.4>"),
                "Expected UID FETCH partial command, got: " + written);
        }

        [TestMethod]
        public void FetchBodyPart_NoMailboxSelected_Throws()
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
                client.FetchBodyPart(ImapMessageSet.Single(1), "1", 0, 100));
        }

        [TestMethod]
        public void FetchBodyPart_NullArguments_Throw()
        {
            var transport = new InMemoryTextTransport();
            using var client = ConnectAndSelect(transport);

            Assert.ThrowsException<ArgumentNullException>(() =>
                client.FetchBodyPart(null!, "1", 0, 100));
            Assert.ThrowsException<ArgumentNullException>(() =>
                client.FetchBodyPart(ImapMessageSet.Single(1), null!, 0, 100));
        }
    }
}