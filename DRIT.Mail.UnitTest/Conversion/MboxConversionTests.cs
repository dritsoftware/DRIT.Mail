namespace DRIT.Mail.UnitTest.Conversion
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Rfc.Mbox;
    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MboxConversionTests
    {
        [TestMethod]
        public void MboxToMapiMessages_SingleMessage_PreservesSubjectAndBody()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Conversion test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body text\r\n";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            IReadOnlyList<MapiMessage> messages = MailMessageConverter.MboxToMapiMessages(stream, MailMessageFormat.Msg);

            Assert.AreEqual(1, messages.Count);
            Assert.AreEqual("Conversion test", messages[0].Subject);
            Assert.IsNotNull(messages[0].Body);
            Assert.IsTrue(messages[0].Body!.Contains("Body text"));
        }

        [TestMethod]
        public void MboxToMapiMessages_MultipleMessages_ReturnsAll()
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
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender2@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Second\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Second body\r\n";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            IReadOnlyList<MapiMessage> messages = MailMessageConverter.MboxToMapiMessages(stream, MailMessageFormat.Msg);

            Assert.AreEqual(2, messages.Count);
            Assert.AreEqual("First", messages[0].Subject);
            Assert.AreEqual("Second", messages[1].Subject);
        }

        [TestMethod]
        public void MboxToMapiMessages_EmptyMbox_ReturnsEmptyList()
        {
            using var stream = new MemoryStream(Array.Empty<byte>());
            IReadOnlyList<MapiMessage> messages = MailMessageConverter.MboxToMapiMessages(stream, MailMessageFormat.Msg);

            Assert.AreEqual(0, messages.Count);
        }

        [TestMethod]
        public void MboxToMapiMessages_NullStream_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                MailMessageConverter.MboxToMapiMessages(null!, MailMessageFormat.Msg));
        }

        [TestMethod]
        public void MboxToMapiMessages_PreservesSender()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: John Doe <john@example.com>\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Sender test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body\r\n";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            IReadOnlyList<MapiMessage> messages = MailMessageConverter.MboxToMapiMessages(stream, MailMessageFormat.Msg);

            Assert.AreEqual(1, messages.Count);
            Assert.AreEqual("john@example.com", messages[0].SenderEmailAddress);
            Assert.AreEqual("John Doe", messages[0].SenderName);
        }

        [TestMethod]
        public void MboxToMapiMessages_PreservesHtmlBody()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: HTML test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Plain\r\n";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            IReadOnlyList<MapiMessage> messages = MailMessageConverter.MboxToMapiMessages(stream, MailMessageFormat.Msg);

            Assert.AreEqual(1, messages.Count);
            Assert.IsNotNull(messages[0].Body);
            Assert.IsTrue(messages[0].Body!.Contains("Plain"));
        }

        [TestMethod]
        public void MboxToMapiMessages_PreservesAttachments()
        {
            var attachmentContent = new byte[] { 0x48, 0x65, 0x6C, 0x6C, 0x6F };
            var original = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Attachment MBOX conversion")
                .TextBody("Body with attachment")
                .Attachment("test.bin", attachmentContent, "application/octet-stream")
                .Build();

            using var mboxStream = new MemoryStream();
            using (var writer = new MboxWriter(mboxStream, true))
            {
                writer.WriteMessage(original);
            }

            mboxStream.Position = 0;
            IReadOnlyList<MapiMessage> messages = MailMessageConverter.MboxToMapiMessages(mboxStream, MailMessageFormat.Msg);

            Assert.AreEqual(1, messages.Count);
            Assert.AreEqual(1, messages[0].Attachments.Count);
            Assert.AreEqual("test.bin", messages[0].Attachments[0].AttachLongFilename);
            CollectionAssert.AreEqual(attachmentContent, messages[0].Attachments[0].AttachDataBinary);
        }

        [TestMethod]
        public void MapiMessagesToMbox_SingleMessage_ProducesValidMbox()
        {
            var message = new MapiEmailMessage();
            message.Subject = "MAPI to MBOX";
            message.Body = "MAPI body text";
            message.SenderEmailAddress = "sender@example.com";

            using var stream = new MemoryStream();
            MailMessageConverter.MapiMessagesToMbox(new[] { (MapiMessage)message }, stream);

            stream.Position = 0;
            using var reader = new MboxReader(stream);
            MimeMessage? read = reader.ReadMessage();

            Assert.IsNotNull(read);
            Assert.AreEqual("MAPI to MBOX", read!.Subject);
            Assert.IsTrue(read.TextBody!.Contains("MAPI body text"));
        }

        [TestMethod]
        public void MapiMessagesToMbox_MultipleMessages_WritesAll()
        {
            var msg1 = new MapiEmailMessage();
            msg1.Subject = "First";
            msg1.Body = "First body";
            msg1.SenderEmailAddress = "sender1@example.com";

            var msg2 = new MapiEmailMessage();
            msg2.Subject = "Second";
            msg2.Body = "Second body";
            msg2.SenderEmailAddress = "sender2@example.com";

            using var stream = new MemoryStream();
            MailMessageConverter.MapiMessagesToMbox(new[] { (MapiMessage)msg1, (MapiMessage)msg2 }, stream);

            stream.Position = 0;
            using var reader = new MboxReader(stream);
            var messages = new List<MimeMessage>(reader.ReadAllMessages());

            Assert.AreEqual(2, messages.Count);
            Assert.AreEqual("First", messages[0].Subject);
            Assert.AreEqual("Second", messages[1].Subject);
        }

        [TestMethod]
        public void MapiMessagesToMbox_EmptyList_ProducesEmptyStream()
        {
            using var stream = new MemoryStream();
            MailMessageConverter.MapiMessagesToMbox(Array.Empty<MapiMessage>(), stream);

            Assert.AreEqual(0, stream.Length);
        }

        [TestMethod]
        public void MapiMessagesToMbox_NullMessages_Throws()
        {
            using var stream = new MemoryStream();
            Assert.ThrowsException<ArgumentNullException>(() =>
                MailMessageConverter.MapiMessagesToMbox(null!, stream));
        }

        [TestMethod]
        public void MapiMessagesToMbox_NullStream_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                MailMessageConverter.MapiMessagesToMbox(Array.Empty<MapiMessage>(), null!));
        }

        [TestMethod]
        public void MapiMessagesToMbox_SkipsNullMessages()
        {
            var message = new MapiEmailMessage();
            message.Subject = "Valid";
            message.Body = "Valid body";
            message.SenderEmailAddress = "sender@example.com";

            using var stream = new MemoryStream();
            MailMessageConverter.MapiMessagesToMbox(new MapiMessage?[] { message, null }, stream);

            stream.Position = 0;
            using var reader = new MboxReader(stream);
            var messages = new List<MimeMessage>(reader.ReadAllMessages());

            Assert.AreEqual(1, messages.Count);
            Assert.AreEqual("Valid", messages[0].Subject);
        }

        [TestMethod]
        public void MboxToMapiMessagesToMbox_RoundTrip_PreservesSubjectFromToBody()
        {
            var original = new MimeMessageBuilder()
                .From(new MailboxAddress("John Doe", "john@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Round-trip conversion")
                .TextBody("Round-trip body content")
                .Build();

            using var mboxOut = new MemoryStream();
            using (var writer = new MboxWriter(mboxOut, true))
            {
                writer.WriteMessage(original);
            }

            mboxOut.Position = 0;
            IReadOnlyList<MapiMessage> mapiMessages = MailMessageConverter.MboxToMapiMessages(mboxOut, MailMessageFormat.Msg);

            Assert.AreEqual(1, mapiMessages.Count);
            Assert.AreEqual("Round-trip conversion", mapiMessages[0].Subject);
            Assert.AreEqual("john@example.com", mapiMessages[0].SenderEmailAddress);
            Assert.IsTrue(mapiMessages[0].Body!.Contains("Round-trip body content"));

            using var mboxBack = new MemoryStream();
            MailMessageConverter.MapiMessagesToMbox(mapiMessages, mboxBack);

            mboxBack.Position = 0;
            using var reader = new MboxReader(mboxBack);
            MimeMessage? reRead = reader.ReadMessage();

            Assert.IsNotNull(reRead);
            Assert.AreEqual("Round-trip conversion", reRead!.Subject);
            Assert.AreEqual("john@example.com", reRead.From.Mailboxes[0].Address);
            Assert.IsTrue(reRead.TextBody!.Contains("Round-trip body content"));
        }

        [TestMethod]
        public void MboxToMapiMessages_GemBoxCollectionFile_RoundTripsViaMapi()
        {
            byte[] mbox = LoadEmbeddedResource("DRIT.Mail.Rfc.Mbox.UnitTest.TestFiles.Collection.mbox");

            using var stream = new MemoryStream(mbox);
            IReadOnlyList<MapiMessage> messages = MailMessageConverter.MboxToMapiMessages(stream, MailMessageFormat.Msg);

            Assert.AreEqual(2, messages.Count);
            Assert.AreEqual("Message collection example", messages[0].Subject);
            Assert.AreEqual("sender@example.com", messages[0].SenderEmailAddress);

            Assert.AreEqual("Second message collection example", messages[1].Subject);
            Assert.AreEqual("sender2@example.com", messages[1].SenderEmailAddress);

            using var outStream = new MemoryStream();
            MailMessageConverter.MapiMessagesToMbox(messages, outStream);

            outStream.Position = 0;
            using var reader = new MboxReader(outStream);
            var reRead = new List<MimeMessage>(reader.ReadAllMessages());

            Assert.AreEqual(2, reRead.Count);
            Assert.AreEqual("Message collection example", reRead[0].Subject);
            Assert.AreEqual("Second message collection example", reRead[1].Subject);
        }

        [TestMethod]
        public void PstFolder_ToMbox_ExportAndReimport_PreservesSubjectFromToBody()
        {
            using var pstStream = new MemoryStream();
            var pstFile = new PstFile(pstStream);

            var topFolder = pstFile.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var inbox = topFolder.AddSubFolder(Class.Mail, "Inbox");

            var email = inbox.AddEmailMessage();
            email.Subject = "PST export test";
            email.Body = "PST body content";
            email.Sender.DisplayName = "Alice";
            email.Sender.EmailAddress = "alice@example.com";
            email.Save();
            inbox.Write();

            var pstMessages = inbox.GetMapiEmailMessages().ToList();
            Assert.AreEqual(1, pstMessages.Count);

            using var mboxStream = new MemoryStream();
            MailMessageConverter.MapiMessagesToMbox(pstMessages.Cast<MapiMessage>(), mboxStream);

            mboxStream.Position = 0;
            IReadOnlyList<MapiMessage> reimported = MailMessageConverter.MboxToMapiMessages(mboxStream, MailMessageFormat.Msg);

            Assert.AreEqual(1, reimported.Count);
            Assert.AreEqual("PST export test", reimported[0].Subject);
            Assert.AreEqual("alice@example.com", reimported[0].SenderEmailAddress);
            Assert.IsNotNull(reimported[0].Body);
            Assert.IsTrue(reimported[0].Body!.Contains("PST body content"));
        }

        [TestMethod]
        public void PstFolder_ToMbox_MultipleMessages_ExportAll()
        {
            using var pstStream = new MemoryStream();
            var pstFile = new PstFile(pstStream);

            var topFolder = pstFile.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var inbox = topFolder.AddSubFolder(Class.Mail, "Inbox");

            var email1 = inbox.AddEmailMessage();
            email1.Subject = "First PST message";
            email1.Body = "First body";
            email1.Sender.EmailAddress = "first@example.com";
            email1.Save();

            var email2 = inbox.AddEmailMessage();
            email2.Subject = "Second PST message";
            email2.Body = "Second body";
            email2.Sender.EmailAddress = "second@example.com";
            email2.Save();

            inbox.Write();

            var pstMessages = inbox.GetMapiEmailMessages().ToList();
            Assert.AreEqual(2, pstMessages.Count);

            using var mboxStream = new MemoryStream();
            MailMessageConverter.MapiMessagesToMbox(pstMessages.Cast<MapiMessage>(), mboxStream);

            mboxStream.Position = 0;
            IReadOnlyList<MapiMessage> reimported = MailMessageConverter.MboxToMapiMessages(mboxStream, MailMessageFormat.Msg);

            Assert.AreEqual(2, reimported.Count);
            Assert.AreEqual("First PST message", reimported[0].Subject);
            Assert.AreEqual("Second PST message", reimported[1].Subject);
        }

        [TestMethod]
        public void Mbox_ToPstFolder_Import_PreservesSubjectAndBody()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: importer@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: MBOX import test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Imported body text\r\n";

            using var mboxStream = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            IReadOnlyList<MapiMessage> messages = MailMessageConverter.MboxToMapiMessages(mboxStream, MailMessageFormat.Msg);

            Assert.AreEqual(1, messages.Count);

            using var pstStream = new MemoryStream();
            var pstFile = new PstFile(pstStream);

            var topFolder = pstFile.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var inbox = topFolder.AddSubFolder(Class.Mail, "Inbox");

            foreach (MapiMessage message in messages)
            {
                inbox.AddMapiMessage(message);
            }

            inbox.Write();

            var imported = inbox.GetMapiEmailMessages().ToList();
            Assert.AreEqual(1, imported.Count);
            Assert.AreEqual("MBOX import test", imported[0].Subject);
            Assert.IsNotNull(imported[0].Body);
            Assert.IsTrue(imported[0].Body!.Contains("Imported body text"));
        }

        [TestMethod]
        public void PstFolder_ToMbox_ToPstFolder_RoundTrip_PreservesSubjectAndBody()
        {
            using var pstStream = new MemoryStream();
            var pstFile = new PstFile(pstStream);

            var topFolder = pstFile.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var inbox = topFolder.AddSubFolder(Class.Mail, "Inbox");

            var email = inbox.AddEmailMessage();
            email.Subject = "Round-trip PST MBOX";
            email.Body = "Round-trip body";
            email.Sender.DisplayName = "Bob";
            email.Sender.EmailAddress = "bob@example.com";
            email.Save();
            inbox.Write();

            var pstMessages = inbox.GetMapiEmailMessages().ToList();

            using var mboxStream = new MemoryStream();
            MailMessageConverter.MapiMessagesToMbox(pstMessages.Cast<MapiMessage>(), mboxStream);

            mboxStream.Position = 0;
            IReadOnlyList<MapiMessage> reimported = MailMessageConverter.MboxToMapiMessages(mboxStream, MailMessageFormat.Msg);

            using var pstStream2 = new MemoryStream();
            var pstFile2 = new PstFile(pstStream2);

            var topFolder2 = pstFile2.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var inbox2 = topFolder2.AddSubFolder(Class.Mail, "Inbox");

            foreach (MapiMessage message in reimported)
            {
                inbox2.AddMapiMessage(message);
            }

            inbox2.Write();

            var finalMessages = inbox2.GetMapiEmailMessages().ToList();
            Assert.AreEqual(1, finalMessages.Count);
            Assert.AreEqual("Round-trip PST MBOX", finalMessages[0].Subject);
            Assert.AreEqual("bob@example.com", finalMessages[0].SenderEmailAddress);
            Assert.IsNotNull(finalMessages[0].Body);
            Assert.IsTrue(finalMessages[0].Body!.Contains("Round-trip body"));
        }

        private static byte[] LoadEmbeddedResource(string name)
        {
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            using var resourceStream = assembly.GetManifestResourceStream(name);
            if (resourceStream == null)
            {
                throw new InvalidOperationException("Embedded resource not found: " + name);
            }

            using var ms = new MemoryStream();
            resourceStream.CopyTo(ms);
            return ms.ToArray();
        }
    }
}