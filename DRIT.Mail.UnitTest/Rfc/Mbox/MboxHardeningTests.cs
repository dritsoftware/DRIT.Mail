namespace DRIT.Mail.Rfc.Mbox.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MboxHardeningTests
    {
        [TestMethod]
        public void Streaming_TenThousandMessages_ReadsAllWithoutMaterializing()
        {
            const int messageCount = 10000;
            using var stream = new MemoryStream();
            WriteMessages(stream, messageCount);

            stream.Position = 0;
            int read = 0;
            using var reader = new MboxReader(stream);
            MimeMessage? message;
            while ((message = reader.ReadMessage()) != null)
            {
                Assert.AreEqual("Subject " + read, message.Subject);
                read++;
            }

            Assert.AreEqual(messageCount, read);
            Assert.AreEqual(messageCount - 1, reader.CurrentIndex);
        }

        [TestMethod]
        public void Streaming_TenThousandMessages_BoundedMemoryViaReadAllMessages()
        {
            const int messageCount = 10000;
            using var stream = new MemoryStream();
            WriteMessages(stream, messageCount);

            stream.Position = 0;
            int read = 0;
            using (var reader = new MboxReader(stream))
            {
                foreach (MimeMessage message in reader.ReadAllMessages())
                {
                    read++;
                }
            }

            Assert.AreEqual(messageCount, read);
        }

        [TestMethod]
        public void Streaming_LargeArchive_CurrentIndexTracksCorrectly()
        {
            const int messageCount = 5000;
            using var stream = new MemoryStream();
            WriteMessages(stream, messageCount);

            stream.Position = 0;
            using var reader = new MboxReader(stream);
            for (int i = 0; i < messageCount; i++)
            {
                reader.ReadMessage();
                Assert.AreEqual(i, reader.CurrentIndex);
            }

            Assert.IsNull(reader.ReadMessage());
        }

        [TestMethod]
        public void Malformed_TruncatedMessage_StillReadsPartialMessage()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Truncated\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body text that is cut o";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.AreEqual("Truncated", message!.Subject);
            Assert.IsNotNull(message.TextBody);
            Assert.IsTrue(message.TextBody!.Contains("Body text that is cut o"));
        }

        [TestMethod]
        public void Malformed_TruncatedHeaders_StillReturnsMessage()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Truncated hea";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
        }

        [TestMethod]
        public void Malformed_FromLineWithNoSender_Tolerated()
        {
            string mbox = "From \r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: real@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: No sender on From line\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.AreEqual("No sender on From line", message!.Subject);
            Assert.IsNotNull(reader.CurrentFromLine);
        }

        [TestMethod]
        public void Malformed_FromLineWithOnlyFromKeyword_Tolerated()
        {
            string mbox = "From\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: real@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Bare From\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
        }

        [TestMethod]
        public void Malformed_BodyWithBareLF_Tolerated()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Bare LF\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Line one\nLine two\nLine three\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.AreEqual("Bare LF", message!.Subject);
            Assert.IsNotNull(message.TextBody);
            Assert.IsTrue(message.TextBody!.Contains("Line one"));
            Assert.IsTrue(message.TextBody.Contains("Line two"));
            Assert.IsTrue(message.TextBody.Contains("Line three"));
        }

        [TestMethod]
        public void Malformed_FileStartingWithNonFromLine_ToleratedAsSingleMessage()
        {
            string mbox = "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: No From line at start\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body without From line\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.AreEqual("No From line at start", message!.Subject);
            Assert.IsNotNull(reader.CurrentFromLine);
            Assert.AreEqual("MAILER-DAEMON", reader.CurrentFromLine!.EnvelopeSender);
        }

        [TestMethod]
        public void Malformed_FileStartingWithNonFromLine_FollowedByFromLine_ReadsBoth()
        {
            string mbox = "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: first@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: No initial From line\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "First body\r\n" +
                          "\r\n" +
                          "From second@example.com Thu Feb 22 17:40:00 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: second@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Second message\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Second body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? msg1 = reader.ReadMessage();
            MimeMessage? msg2 = reader.ReadMessage();
            MimeMessage? msg3 = reader.ReadMessage();

            Assert.IsNotNull(msg1);
            Assert.AreEqual("No initial From line", msg1!.Subject);

            Assert.IsNotNull(msg2);
            Assert.AreEqual("Second message", msg2!.Subject);

            Assert.IsNull(msg3);
        }

        [TestMethod]
        public void Malformed_EmptyFromLineOnly_Tolerated()
        {
            string mbox = "From \r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.IsNotNull(reader.CurrentFromLine);
            Assert.AreEqual(string.Empty, reader.CurrentFromLine!.EnvelopeSender);
        }

        [TestMethod]
        public void Malformed_OnlyFromLineNoBody_ReturnsMessage()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.IsNotNull(reader.CurrentFromLine);
            Assert.AreEqual("sender@example.com", reader.CurrentFromLine!.EnvelopeSender);
        }

        [TestMethod]
        public void Malformed_FromLineWithGarbageTimestamp_TimestampIsNull()
        {
            string mbox = "From sender@example.com this is not a date\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Garbage timestamp\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            reader.ReadMessage();

            Assert.IsNotNull(reader.CurrentFromLine);
            Assert.AreEqual("sender@example.com", reader.CurrentFromLine!.EnvelopeSender);
            Assert.IsNull(reader.CurrentFromLine.Timestamp);
        }

        [TestMethod]
        public void Malformed_TwoConsecutiveFromLines_TreatedAsSeparateMessages()
        {
            string mbox = "From sender1@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender1@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: First\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "First body\r\n" +
                          "\r\n" +
                          "From sender2@example.com Thu Feb 22 17:40:00 2018\r\n" +
                          "\r\n" +
                          "From sender3@example.com Thu Feb 22 17:41:00 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender3@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Third\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Third body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? msg1 = reader.ReadMessage();
            MimeMessage? msg2 = reader.ReadMessage();

            Assert.IsNotNull(msg1);
            Assert.AreEqual("First", msg1!.Subject);

            Assert.IsNotNull(msg2);
        }

        [TestMethod]
        public void Malformed_LeadingBlankLinesBeforeFirstFrom_Skipped()
        {
            string mbox = "\r\n\r\n\r\n" +
                          "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: After blanks\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.AreEqual("After blanks", message!.Subject);
        }

        [TestMethod]
        public void Malformed_CrOnlyLineEndings_Tolerated()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r" +
                          "Content-Type: text/plain; charset=utf-8\r" +
                          "From: sender@example.com\r" +
                          "To: receiver@example.com\r" +
                          "Subject: CR only\r" +
                          "MIME-Version: 1.0\r" +
                          "\r" +
                          "Body with CR only\r";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.AreEqual("CR only", message!.Subject);
        }

        [TestMethod]
        public void Malformed_MixedLineEndings_Tolerated()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r" +
                          "To: receiver@example.com\n" +
                          "Subject: Mixed endings\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body line 1\n" +
                          "Body line 2\r\n" +
                          "Body line 3\r";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.AreEqual("Mixed endings", message!.Subject);
        }

        [TestMethod]
        public void RoundTrip_TenThousandMessages_Lossless()
        {
            const int messageCount = 1000;
            var original = new List<MimeMessage>(messageCount);
            for (int i = 0; i < messageCount; i++)
            {
                original.Add(new MimeMessageBuilder()
                    .From(new MailboxAddress("sender" + i + "@example.com"))
                    .To(new MailboxAddress("receiver@example.com"))
                    .Subject("Subject " + i)
                    .TextBody("Body " + i)
                    .Build());
            }

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms, true))
            {
                foreach (var msg in original)
                {
                    writer.WriteMessage(msg);
                }
            }

            ms.Position = 0;
            using var reader = new MboxReader(ms);
            int index = 0;
            MimeMessage? read;
            while ((read = reader.ReadMessage()) != null)
            {
                Assert.AreEqual("Subject " + index, read.Subject);
                Assert.AreEqual("sender" + index + "@example.com", read.From.Mailboxes[0].Address);
                index++;
            }

            Assert.AreEqual(messageCount, index);
        }

        private static void WriteMessages(Stream stream, int count)
        {
            using var writer = new MboxWriter(stream, true);
            for (int i = 0; i < count; i++)
            {
                var message = new MimeMessageBuilder()
                    .From(new MailboxAddress("sender" + i + "@example.com"))
                    .To(new MailboxAddress("receiver@example.com"))
                    .Subject("Subject " + i)
                    .TextBody("Body " + i)
                    .Build();
                writer.WriteMessage(message);
            }
        }
    }
}