namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using System.Text;
    using SystemText = System.Text.Encoding;

    using DRIT.Mail.Rfc.Net.UnitTest.Transport;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ImapResponseReaderTests
    {
        [TestMethod]
        public void ReadResponse_UntaggedOk_ParsedCorrectly()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("* OK IMAP server ready");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual(ImapResponseKind.Untagged, response.Kind);
            Assert.AreEqual("OK IMAP server ready", response.Text);
        }

        [TestMethod]
        public void ReadResponse_TaggedOk_ParsedCorrectly()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("A1 OK CAPABILITY completed");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual(ImapResponseKind.Tagged, response.Kind);
            Assert.AreEqual("A1", response.Tag);
            Assert.AreEqual(ImapResponseStatus.Ok, response.Status);
            Assert.AreEqual("CAPABILITY completed", response.Text);
        }

        [TestMethod]
        public void ReadResponse_TaggedNo_ParsedCorrectly()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("A1 NO mailbox not found");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual(ImapResponseKind.Tagged, response.Kind);
            Assert.AreEqual(ImapResponseStatus.No, response.Status);
            Assert.AreEqual("mailbox not found", response.Text);
        }

        [TestMethod]
        public void ReadResponse_TaggedBad_ParsedCorrectly()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("A1 BAD unknown command");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual(ImapResponseStatus.Bad, response.Status);
            Assert.AreEqual("unknown command", response.Text);
        }

        [TestMethod]
        public void ReadResponse_Continuation_ParsedCorrectly()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("+ Ready");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual(ImapResponseKind.Continuation, response.Kind);
            Assert.AreEqual("Ready", response.Text);
        }

        [TestMethod]
        public void ReadResponse_ResponseCode_Extracted()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("A1 OK [UIDVALIDITY 123] completed");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual("UIDVALIDITY 123", response.ResponseCode);
            Assert.AreEqual("completed", response.Text);
        }

        [TestMethod]
        public void ReadResponse_ReadWriteResponseCode()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("A1 OK [READ-WRITE] SELECT completed");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual("READ-WRITE", response.ResponseCode);
            Assert.AreEqual("SELECT completed", response.Text);
        }

        [TestMethod]
        public void ReadResponse_LiteralData_ExtractedCorrectly()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("* 1 FETCH (BODY[] {5}");
            transport.EnqueueResponseBytes(SystemText.ASCII.GetBytes("Hello"));
            transport.EnqueueResponseLine(")");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual(ImapResponseKind.Untagged, response.Kind);
            Assert.AreEqual(1, response.Literals.Count);
            Assert.AreEqual(5, response.Literals[0].Length);
            CollectionAssert.AreEqual(
                SystemText.ASCII.GetBytes("Hello"),
                (System.Collections.ICollection)response.Literals[0]);
            Assert.IsTrue(response.RawLine.Contains("{5}"));
            Assert.IsTrue(response.RawLine.EndsWith(")"));
        }

        [TestMethod]
        public void ReadResponse_MultipleLiterals_ExtractedCorrectly()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("* 1 FETCH (BODY[] {5}");
            transport.EnqueueResponseBytes(SystemText.ASCII.GetBytes("Hello"));
            transport.EnqueueResponseLine(" BODY[HEADER] {3}");
            transport.EnqueueResponseBytes(SystemText.ASCII.GetBytes("abc"));
            transport.EnqueueResponseLine(")");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual(2, response.Literals.Count);
            Assert.AreEqual(5, response.Literals[0].Length);
            Assert.AreEqual(3, response.Literals[1].Length);
        }

        [TestMethod]
        public void ReadResponse_EmptyLiteral_Handled()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("* 1 FETCH (BODY[] {0}");
            transport.EnqueueResponseLine(")");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual(1, response.Literals.Count);
            Assert.AreEqual(0, response.Literals[0].Length);
        }

        [TestMethod]
        public void ReadResponse_LiteralWithCRLF_ExtractedCorrectly()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("* 1 FETCH (BODY[] {12}");
            transport.EnqueueResponseBytes(SystemText.ASCII.GetBytes("line1\r\nline2"));
            transport.EnqueueResponseLine(")");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual(1, response.Literals.Count);
            Assert.AreEqual(12, response.Literals[0].Length);
            Assert.AreEqual("line1\r\nline2", SystemText.ASCII.GetString(response.Literals[0]));
        }

        [TestMethod]
        public void ReadResponse_NullLine_ThrowsProtocolException()
        {
            var transport = new InMemoryTextTransport();

            Assert.ThrowsException<ImapProtocolException>(
                () => ImapResponseReader.ReadResponse(transport));
        }

        [TestMethod]
        public void ReadResponse_CapabilityUntagged()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("* CAPABILITY IMAP4rev1 STARTTLS AUTH=PLAIN");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual(ImapResponseKind.Untagged, response.Kind);
            Assert.AreEqual("CAPABILITY IMAP4rev1 STARTTLS AUTH=PLAIN", response.Text);
        }

        [TestMethod]
        public void ReadResponse_ExistsUntagged()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("* 5 EXISTS");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual(ImapResponseKind.Untagged, response.Kind);
            Assert.AreEqual("5 EXISTS", response.Text);
        }

        [TestMethod]
        public void ReadResponse_PermanentFlagsResponseCode()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("* OK [PERMANENTFLAGS (\\Answered \\Flagged \\Deleted \\Seen \\Draft \\*)] Flags permitted");

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            Assert.AreEqual("PERMANENTFLAGS (\\Answered \\Flagged \\Deleted \\Seen \\Draft \\*)", response.ResponseCode);
        }
    }
}