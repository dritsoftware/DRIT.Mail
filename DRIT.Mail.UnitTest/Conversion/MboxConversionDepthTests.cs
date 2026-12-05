namespace DRIT.Mail.UnitTest.Conversion
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Comparison;
    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The MBOX converters beyond the basics: the quoting of lines that start with "From " (mboxrd), what another
    ///     implementation (Python's mailbox module) writes and reads, non-ASCII text, attachments and many messages.
    /// </summary>
    [TestClass]
    public class MboxConversionDepthTests
    {
        private static MapiMessage Message(string subject, string body, byte[] attachment = null)
        {
            var message = new MapiEmailMessage();
            message.MessageClass = "IPM.Note";
            message.Subject = subject;
            message.Body = body;
            message.SenderName = "Sender";
            message.SenderEmailAddress = "sender@example.com";
            message.SenderAddressType = "SMTP";
            var recipient = new MapiRecipient();
            recipient.EmailAddress = "to@example.com";
            recipient.DisplayName = "To";
            recipient.AddressType = "SMTP";
            recipient.RecipientType = 1;
            message.Recipients.Add(recipient);
            if (attachment != null)
            {
                var file = new MapiAttachment();
                file.AttachMethod = 1;
                file.AttachLongFilename = "data.bin";
                file.AttachDataBinary = attachment;
                message.Attachments.Add(file);
            }

            return message;
        }

        private static byte[] ToMbox(params MapiMessage[] messages)
        {
            using (var stream = new MemoryStream())
            {
                MailMessageConverter.MapiMessagesToMbox(messages, stream);
                return stream.ToArray();
            }
        }

        private static IReadOnlyList<MapiMessage> FromMbox(byte[] data)
        {
            return MailMessageConverter.MboxToMapiMessages(new MemoryStream(data), MailMessageFormat.Msg);
        }

        [TestMethod]
        public void LinesThatStartWithFrom_AreQuotedOnceMoreEachAndUnquotedOnReading()
        {
            // what Python's mailbox module reads from the output: ">From the start", ">>From already quoted", ">>>From twice"
            string body = "From the start of the body\r\n>From already quoted\r\n>>From twice\r\nend";

            byte[] mbox = ToMbox(Message("From lines", body));
            string text = Encoding.UTF8.GetString(mbox);

            StringAssert.Contains(text, "\n>From the start of the body");
            StringAssert.Contains(text, "\n>>From already quoted");
            StringAssert.Contains(text, "\n>>>From twice");
            Assert.AreEqual(1, text.Split('\n').Count(l => l.StartsWith("From ", StringComparison.Ordinal)), "one separator line");
            var back = FromMbox(mbox).Single();
            Assert.AreEqual(body, back.Body.Replace("\r\n", "\n").Replace("\n", "\r\n").TrimEnd('\r', '\n'));
        }

        [TestMethod]
        public void MboxThatPythonWrote_IsReadWithItsAttachmentAndBodies()
        {
            // made by mailbox.mbox of Python 3 (mboxo quoting): the first body is "From the start...", written as ">From ..."
            string mbox =
                "From sender@example.com Fri Nov 21 10:00:00 2025\n" +
                "From: Sender <sender@example.com>\nTo: to@example.com\nSubject: From lines\nDate: Fri, 21 Nov 2025 10:00:00 +0000\n" +
                "Content-Type: text/plain; charset=\"utf-8\"\nContent-Transfer-Encoding: 7bit\nMIME-Version: 1.0\n\n" +
                ">From the start of the body\n>>From already quoted\nend\n\n" +
                "From sender@example.com Fri Nov 21 10:00:00 2025\n" +
                "From: Sender <sender@example.com>\nTo: to@example.com\nSubject: Last\nDate: Fri, 21 Nov 2025 10:00:00 +0000\n" +
                "Content-Type: text/plain; charset=\"utf-8\"\nContent-Transfer-Encoding: 7bit\nMIME-Version: 1.0\n\n" +
                "last body\n\n";

            var messages = FromMbox(Encoding.ASCII.GetBytes(mbox));

            Assert.AreEqual(2, messages.Count);
            Assert.AreEqual("From lines", messages[0].Subject);
            Assert.AreEqual("From the start of the body\n>From already quoted\nend", messages[0].Body.Replace("\r\n", "\n").TrimEnd('\n'));
            Assert.AreEqual("Last", messages[1].Subject);
            Assert.AreEqual("last body", messages[1].Body.Trim());
        }

        [TestMethod]
        public void MessagesWithNonAsciiTextAttachmentsAndRecipients_RoundTripThroughMbox()
        {
            byte[] data = Enumerable.Range(0, 5000).Select(i => (byte)(i * 7)).ToArray();
            var first = Message("Non-ASCII Árvíztűrő", "Body áéíőű €");
            var second = Message("Attachment", "see attachment", data);

            var back = FromMbox(ToMbox(first, second));

            Assert.AreEqual(2, back.Count);
            var comparer = new MailMessageComparer();
            var differences = comparer.Compare(first, back[0]).Differences.Concat(comparer.Compare(second, back[1]).Differences).ToList();
            Assert.AreEqual(0, differences.Count, string.Join("; ", differences));
            CollectionAssert.AreEqual(data, back[1].Attachments.Single().AttachDataBinary);
        }

        [TestMethod]
        public void ManyMessages_KeepTheirOrderAndAreAllRead()
        {
            var messages = new List<MapiMessage>();
            for (int i = 0; i < 1500; i++)
            {
                messages.Add(Message("message " + i, "body " + i + (i % 7 == 0 ? "\r\nFrom here on" : string.Empty)));
            }

            var watch = System.Diagnostics.Stopwatch.StartNew();
            byte[] mbox = ToMbox(messages.ToArray());
            var back = FromMbox(mbox);
            watch.Stop();

            Assert.AreEqual(1500, back.Count);
            Assert.AreEqual("body 7\r\nFrom here on", back[7].Body.Replace("\r\n", "\n").Replace("\n", "\r\n").TrimEnd('\r', '\n'));
            for (int i = 0; i < back.Count; i += 111)
            {
                Assert.AreEqual("message " + i, back[i].Subject);
            }

            Assert.IsTrue(watch.Elapsed < TimeSpan.FromSeconds(60), "1500 messages took " + watch.Elapsed);
        }

        [TestMethod]
        public void DeliveryTime_IsTheTimeOfTheFromLine()
        {
            var message = (MapiEmailMessage)Message("delivered", "body");
            message.MessageDeliveryTime = new DateTime(2025, 11, 21, 9, 30, 15, DateTimeKind.Utc);

            byte[] mbox = ToMbox(message);

            string firstLine = Encoding.ASCII.GetString(mbox).Split('\n')[0];
            StringAssert.StartsWith(firstLine, "From sender@example.com ");
            StringAssert.Contains(firstLine, "09:30:15");
        }

        [TestMethod]
        public void EmptyAndNullElements_AreSkippedAndTheRestIsWritten()
        {
            byte[] mbox = ToMbox(null, Message("only", "one"), null);

            Assert.AreEqual(1, FromMbox(mbox).Count);
        }
    }
}
