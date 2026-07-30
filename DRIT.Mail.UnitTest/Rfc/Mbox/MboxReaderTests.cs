namespace DRIT.Mail.Rfc.Mbox.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MboxReaderTests
    {
        [TestMethod]
        public void ReadMessage_SingleMessage_ReturnsOneMessage()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Hello, World!\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.AreEqual("Test", message!.Subject);
            Assert.AreEqual("Hello, World!", message.TextBody?.Trim());
        }

        [TestMethod]
        public void ReadMessage_TwoMessages_ReturnsTwoMessages()
        {
            string mbox = "From sender1@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender1@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: First\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "First message\r\n" +
                          "\r\n" +
                          "From sender2@example.com Thu Feb 22 17:40:00 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender2@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Second\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Second message\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? msg1 = reader.ReadMessage();
            MimeMessage? msg2 = reader.ReadMessage();
            MimeMessage? msg3 = reader.ReadMessage();

            Assert.IsNotNull(msg1);
            Assert.AreEqual("First", msg1!.Subject);
            Assert.AreEqual("First message", msg1.TextBody?.Trim());

            Assert.IsNotNull(msg2);
            Assert.AreEqual("Second", msg2!.Subject);
            Assert.AreEqual("Second message", msg2.TextBody?.Trim());

            Assert.IsNull(msg3);
        }

        [TestMethod]
        public void ReadMessage_EmptyMbox_ReturnsNull()
        {
            using var ms = new MemoryStream(Array.Empty<byte>());
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNull(message);
        }

        [TestMethod]
        public void ReadMessage_OnlyBlankLines_ReturnsNull()
        {
            string mbox = "\r\n\r\n\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNull(message);
        }

        [TestMethod]
        public void ReadMessage_BodyWithFromSpaceLine_FromSpaceSurvivesUnquoted()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: From test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          ">From someone in the body\r\n" +
                          "Normal line\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.IsTrue(message!.TextBody!.Contains("From someone in the body"), "Unquoted From line should survive in body");
            Assert.IsTrue(message.TextBody.Contains("Normal line"), "Normal line should survive in body");
        }

        [TestMethod]
        public void ReadMessage_BodyWithDoubleQuotedFromLine_UnquotesToOneGreaterThan()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Quoted test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          ">>From double-quoted\r\n" +
                          "Normal line\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.IsTrue(message!.TextBody!.Contains(">From double-quoted"), "Double-quoted should unquote to single-quoted");
        }

        [TestMethod]
        public void ReadMessage_MissingTrailingBlankLine_StillReadsMessage()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: No trailing blank\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body text";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.AreEqual("No trailing blank", message!.Subject);
            Assert.IsTrue(message.TextBody!.Contains("Body text"));
        }

        [TestMethod]
        public void ReadMessage_CurrentFromLine_TracksFromLine()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            Assert.AreEqual(-1, reader.CurrentIndex);
            Assert.IsNull(reader.CurrentFromLine);

            reader.ReadMessage();

            Assert.AreEqual(0, reader.CurrentIndex);
            Assert.IsNotNull(reader.CurrentFromLine);
            Assert.AreEqual("sender@example.com", reader.CurrentFromLine!.EnvelopeSender);
        }

        [TestMethod]
        public void ReadMessage_CurrentIndex_IncrementsPerMessage()
        {
            string mbox = "From sender1@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender1@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: First\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "First\r\n" +
                          "\r\n" +
                          "From sender2@example.com Thu Feb 22 17:40:00 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender2@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Second\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Second\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            reader.ReadMessage();
            Assert.AreEqual(0, reader.CurrentIndex);

            reader.ReadMessage();
            Assert.AreEqual(1, reader.CurrentIndex);
        }

        [TestMethod]
        public void ReadMessage_CtimeTimestamp_ParsedInFromLine()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 +0000 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            reader.ReadMessage();

            Assert.IsNotNull(reader.CurrentFromLine);
            Assert.IsNotNull(reader.CurrentFromLine!.Timestamp);
            Assert.AreEqual(2018, reader.CurrentFromLine.Timestamp.Value.Year);
        }

        [TestMethod]
        public void ReadMessage_Iso8601Timestamp_ParsedInFromLine()
        {
            string mbox = "From sender@example.com 2008-04-16T14:35:04Z\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            reader.ReadMessage();

            Assert.IsNotNull(reader.CurrentFromLine);
            Assert.IsNotNull(reader.CurrentFromLine!.Timestamp);
            Assert.AreEqual(2008, reader.CurrentFromLine.Timestamp.Value.Year);
        }

        [TestMethod]
        public void ReadMessage_MissingTimestamp_FromLineHasNullTimestamp()
        {
            string mbox = "From sender@example.com\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            reader.ReadMessage();

            Assert.IsNotNull(reader.CurrentFromLine);
            Assert.IsNull(reader.CurrentFromLine!.Timestamp);
        }

        [TestMethod]
        public void ReadMessage_MultipartMessage_ParsesCorrectly()
        {
            string boundary = "testboundary";
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Multipart\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "Content-Type: multipart/alternative; boundary=\"" + boundary + "\"\r\n" +
                          "\r\n" +
                          "--" + boundary + "\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "\r\n" +
                          "Plain text\r\n" +
                          "--" + boundary + "\r\n" +
                          "Content-Type: text/html; charset=utf-8\r\n" +
                          "\r\n" +
                          "<p>HTML</p>\r\n" +
                          "--" + boundary + "--\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.AreEqual("Multipart", message!.Subject);
            Assert.AreEqual("Plain text", message.TextBody?.Trim());
            Assert.AreEqual("<p>HTML</p>", message.HtmlBody?.Trim());
        }

        [TestMethod]
        public void ReadAllMessages_TwoMessages_ReturnsBoth()
        {
            string mbox = "From sender1@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender1@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: First\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "First\r\n" +
                          "\r\n" +
                          "From sender2@example.com Thu Feb 22 17:40:00 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender2@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Second\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Second\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            var messages = new System.Collections.Generic.List<MimeMessage>(reader.ReadAllMessages());

            Assert.AreEqual(2, messages.Count);
            Assert.AreEqual("First", messages[0].Subject);
            Assert.AreEqual("Second", messages[1].Subject);
        }

        [TestMethod]
        public void ReadFromLine_ReturnsFromLineWithoutAdvancingBody()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MboxFromLine? fromLine = reader.ReadFromLine();

            Assert.IsNotNull(fromLine);
            Assert.AreEqual("sender@example.com", fromLine!.EnvelopeSender);

            MimeMessage? message = reader.ReadMessage();
            Assert.IsNotNull(message);
            Assert.AreEqual("Test", message!.Subject);
        }

        [TestMethod]
        public void ReadMessage_NullStream_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new MboxReader(null!));
        }
    }
}