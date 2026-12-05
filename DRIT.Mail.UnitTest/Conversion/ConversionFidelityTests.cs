namespace DRIT.Mail.UnitTest.Conversion
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg;
    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Search;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     What conversion keeps: loading and saving through <see cref="MailFile"/>, the recipients and headers in both
    ///     directions, attachments, and the line breaks of values that go into headers.
    /// </summary>
    [TestClass]
    public class ConversionFidelityTests
    {
        private const string Eml =
            "From: Alice <alice@example.com>\r\nTo: Bob <bob@example.net>, Team: x@example.com, y@example.com;\r\nCc: Dave <dave@example.net>\r\nBcc: Eve <eve@example.net>\r\n" +
            "Reply-To: Alice Reply <reply@example.com>\r\nSubject: Probe message\r\nDate: Fri, 21 Nov 2025 10:00:00 +0100\r\nMessage-ID: <probe-1@example.com>\r\n" +
            "In-Reply-To: <parent@example.com>\r\nReferences: <root@example.com> <parent@example.com>\r\nImportance: high\r\nSensitivity: Private\r\nMIME-Version: 1.0\r\n" +
            "Content-Type: multipart/mixed; boundary=\"outer\"\r\n\r\n" +
            "--outer\r\nContent-Type: multipart/related; boundary=\"rel\"\r\n\r\n" +
            "--rel\r\nContent-Type: text/html; charset=utf-8\r\n\r\n<html><body><p>html body</p><img src=\"cid:logo@example.com\"></body></html>\r\n" +
            "--rel\r\nContent-Type: image/png; name=\"logo.png\"\r\nContent-ID: <logo@example.com>\r\nContent-Disposition: inline; filename=\"logo.png\"\r\nContent-Transfer-Encoding: base64\r\n\r\niVBORw0KGgo=\r\n--rel--\r\n" +
            "--outer\r\nContent-Type: application/pdf; name=\"report.pdf\"\r\nContent-Disposition: attachment; filename=\"report.pdf\"\r\nContent-Transfer-Encoding: base64\r\n\r\nJVBERi0xLjQK\r\n" +
            "--outer\r\nContent-Type: application/octet-stream; name=\"empty.bin\"\r\nContent-Disposition: attachment; filename=\"empty.bin\"\r\nContent-Transfer-Encoding: base64\r\n\r\n\r\n" +
            "--outer--\r\n";

        private static MimeMessage Mime(string text)
        {
            return MimeMessage.Load(new MemoryStream(Encoding.UTF8.GetBytes(text)));
        }

        private static MimeMessage ToMime(MapiMessage message)
        {
            using (var ms = new MemoryStream())
            {
                MailMessageConverter.MapiMessageToEml(message, ms);
                ms.Position = 0;
                return MimeMessage.Load(ms);
            }
        }

        private static string ToEmlText(MapiMessage message)
        {
            using (var ms = new MemoryStream())
            {
                MailMessageConverter.MapiMessageToEml(message, ms);
                return Encoding.UTF8.GetString(ms.ToArray());
            }
        }

        private static byte[] MsgBytes(Action<MsgMapiEmailMessage> fill)
        {
            using (var ms = new MemoryStream())
            {
                var message = MsgMapiEmailMessage.Create(ms);
                fill(message);
                message.Save();
                return ms.ToArray();
            }
        }

        private static byte[] BigMsg()
        {
            return MsgBytes(m =>
            {
                m.Subject = "Big";
                m.Body = new string('b', 20000);
                var attachment = new MapiAttachment();
                attachment.AttachLongFilename = "data.bin";
                attachment.AttachDataBinary = Enumerable.Range(0, 100000).Select(i => (byte)(i % 251)).ToArray();
                m.Attachments.Add(attachment);
            });
        }

        // ------------------------------------------------------------------ loading and saving

        [TestMethod]
        public void LoadMsgFromPath_BodyAndAttachmentCanBeReadAfterTheLoad()
        {
            string path = Path.ChangeExtension(Path.GetTempFileName(), ".msg");
            try
            {
                File.WriteAllBytes(path, BigMsg());

                IMailMessage loaded = MailFile.Load(path);

                Assert.AreEqual(20000, loaded.MapiMessage.Body.Length);
                Assert.AreEqual(100000, loaded.MapiMessage.Attachments[0].AttachDataBinary.Length);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void LoadMsgFromStream_CallerMayDisposeTheStream()
        {
            IMailMessage loaded;
            using (var stream = new MemoryStream(BigMsg()))
            {
                loaded = MailFile.Load(stream, MailMessageFormat.Msg);
            }

            Assert.AreEqual(20000, loaded.MapiMessage.Body.Length);
            Assert.AreEqual(100000, loaded.MapiMessage.Attachments[0].AttachDataBinary.Length);
        }

        [TestMethod]
        public void SaveLoadedMsg_ToAStream_WritesTheTargetAndLeavesTheSourceFileAlone()
        {
            string path = Path.ChangeExtension(Path.GetTempFileName(), ".msg");
            try
            {
                byte[] original = BigMsg();
                File.WriteAllBytes(path, original);
                IMailMessage loaded = MailFile.Load(path);

                using (var target = new MemoryStream())
                {
                    loaded.Save(target, MailMessageFormat.Msg);

                    Assert.IsTrue(target.Length > 0, "the target stream got the message");
                    target.Position = 0;
                    var copy = MsgMapiMessage.Load(target);
                    Assert.AreEqual("Big", copy.Subject);
                    Assert.AreEqual(20000, copy.Body.Length);
                    Assert.AreEqual(100000, copy.Attachments[0].AttachDataBinary.Length);
                }

                CollectionAssert.AreEqual(original, File.ReadAllBytes(path), "the file that was loaded is not changed");
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void SaveLoadedMsg_ToAFile_WritesTheFile()
        {
            string source = Path.ChangeExtension(Path.GetTempFileName(), ".msg");
            string target = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".msg");
            try
            {
                File.WriteAllBytes(source, BigMsg());

                MailFile.Load(source).Save(target, MailMessageFormat.Msg);

                Assert.AreEqual(100000, MsgMapiMessage.Load(target).Attachments[0].AttachDataBinary.Length);
            }
            finally
            {
                File.Delete(source);
                File.Delete(target);
            }
        }

        [TestMethod]
        public void Save_ToAFormatThatCannotBeWritten_LeavesNoFile()
        {
            string source = Path.ChangeExtension(Path.GetTempFileName(), ".msg");
            string target = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".pst");
            try
            {
                File.WriteAllBytes(source, BigMsg());
                IMailMessage loaded = MailFile.Load(source);

                Assert.ThrowsException<NotSupportedException>(() => MailFile.Save(loaded, target, MailMessageFormat.Pst));
                Assert.ThrowsException<NotSupportedException>(() => loaded.Save(target, MailMessageFormat.Pst));
                Assert.IsFalse(File.Exists(target), "no empty file is left");
            }
            finally
            {
                File.Delete(source);
                File.Delete(target);
            }
        }

        [TestMethod]
        public void Search_ResultThatIsKeptAfterTheEnumeration_StillReadsItsBody()
        {
            string path = Path.ChangeExtension(Path.GetTempFileName(), ".msg");
            try
            {
                File.WriteAllBytes(path, BigMsg());

                var results = MailSearcher.Search(path, new MailSearchCriteria { SubjectContains = "Big" }).ToList();

                Assert.AreEqual(1, results.Count);
                Assert.AreEqual(20000, results[0].MapiMessage.Body.Length);
                Assert.AreEqual(100000, results[0].MapiMessage.Attachments[0].AttachDataBinary.Length);
            }
            finally
            {
                File.Delete(path);
            }
        }

        // ------------------------------------------------------------------ line breaks in header values

        [TestMethod]
        public void MapiToEml_SubjectAndNamesWithLineBreaks_MakeNoNewHeaders()
        {
            var m = new MapiEmailMessage();
            m.Subject = "hello\r\nBcc: injected@example.org";
            m.SenderName = "Mallory\r\nX-Evil: 1";
            m.SenderEmailAddress = "mallory@example.com";

            MimeMessage back = ToMime(m);

            Assert.AreEqual(0, back.Bcc.Mailboxes.Count);
            Assert.IsFalse(back.Headers.Contains("X-Evil"));
            Assert.IsTrue(back.Subject!.StartsWith("hello"), back.Subject);
            Assert.AreEqual("mallory@example.com", back.From.Mailboxes.Single().Address);
        }

        [TestMethod]
        public void MapiToEml_ExtraHeaderValueWithLineBreak_IsOneHeader()
        {
            var m = new MapiEmailMessage();
            m.Subject = "s";
            m.SenderEmailAddress = "a@example.com";
            m.TransportMessageHeaders = "X-Custom: value\r\n\tcontinued\r\n";

            string text = ToEmlText(m);

            Assert.AreEqual(1, Mime(text).Headers.GetAll("X-Custom").Count, "one header, not two");
            StringAssert.Contains(Mime(text).Headers.GetValue("X-Custom"), "continued");
            Assert.IsFalse(text.Contains("\r\n\tcontinued"), "the fold of the old header is not copied");
        }

        [TestMethod]
        public void Builder_HeaderNameWithLineBreak_IsRefused()
        {
            MimeMessage message = new MimeMessageBuilder().From(new MailboxAddress("a@example.com")).To(new MailboxAddress("b@example.com"))
                .Subject("s").TextBody("x").Header("X-A\r\nBcc", "evil@example.org").Build();

            using (var ms = new MemoryStream())
            {
                Assert.ThrowsException<ArgumentException>(() => message.Write(ms));
            }
        }

        [TestMethod]
        public void Builder_ValueWithLineBreakAndControlCharacters_IsOneLine()
        {
            MimeMessage message = new MimeMessageBuilder().From(new MailboxAddress("Name\r\n Bcc: x@example.org", "a@example.com")).To(new MailboxAddress("b@example.com"))
                .Subject("one\ntwo\rthree\0four").TextBody("x").Build();

            using (var ms = new MemoryStream())
            {
                message.Write(ms);
                ms.Position = 0;
                MimeMessage back = MimeMessage.Load(ms);

                // the line breaks are spaces; the NUL is part of the text and is carried in an encoded word
                Assert.AreEqual("one two three\0four", back.Subject);
                Assert.AreEqual(0, back.Bcc.Mailboxes.Count);
                Assert.AreEqual("a@example.com", back.From.Mailboxes.Single().Address);
            }
        }

        // ------------------------------------------------------------------ EML to MAPI

        [TestMethod]
        public void EmlToMapi_KeepsTheRecipientsOfAllKinds()
        {
            MapiMessage m = MailMessageConverter.EmlToMapiMessage(new MemoryStream(Encoding.UTF8.GetBytes(Eml)), MailMessageFormat.Msg);

            var recipients = m.Recipients.Select(r => r.RecipientType + " " + r.DisplayName + " <" + r.EmailAddress + ">").ToArray();
            CollectionAssert.AreEqual(
                new[]
                {
                    "1 Bob <bob@example.net>", "1 x@example.com <x@example.com>", "1 y@example.com <y@example.com>",
                    "2 Dave <dave@example.net>", "3 Eve <eve@example.net>",
                },
                recipients);
            Assert.IsTrue(m.Recipients.All(r => r.AddressType == "SMTP"));
        }

        [TestMethod]
        public void EmlToMapi_KeepsThreadingImportanceAndSensitivity()
        {
            MapiMessage m = MailMessageConverter.EmlToMapiMessage(new MemoryStream(Encoding.UTF8.GetBytes(Eml)), MailMessageFormat.Msg);

            var email = (MapiEmailMessage)m;
            Assert.AreEqual("<parent@example.com>", email.InReplyToId);
            Assert.AreEqual("<root@example.com> <parent@example.com>", email.InternetReferences);
            Assert.AreEqual(2, email.Importance);
            Assert.AreEqual(2, email.Sensitivity);
            Assert.AreEqual("Alice Reply", email.ReplyRecipientNames);
        }

        [TestMethod]
        public void EmlToMapi_ImportanceFromXPriorityAndPriorityHeaders()
        {
            Func<string, int?> importance = header => MailMessageConverter.EmlToMapiMessage(
                new MemoryStream(Encoding.UTF8.GetBytes("From: a@example.com\r\n" + header + "\r\nSubject: s\r\n\r\nx\r\n")), MailMessageFormat.Msg).Importance;

            Assert.AreEqual(2, importance("X-Priority: 1 (Highest)"));
            Assert.AreEqual(0, importance("X-Priority: 5"));
            Assert.AreEqual(0, importance("Importance: low"));
            Assert.AreEqual(2, importance("Priority: urgent"));
            Assert.IsTrue(importance("X-Mailer: none") == null || importance("X-Mailer: none") == 1);
        }

        [TestMethod]
        public void EmlToMapi_AttachmentsKeepTypeInlineFlagAndContentIdAndEmptyFilesStay()
        {
            MapiMessage m = MailMessageConverter.EmlToMapiMessage(new MemoryStream(Encoding.UTF8.GetBytes(Eml)), MailMessageFormat.Msg);

            Assert.AreEqual(3, m.Attachments.Count);
            MapiAttachment logo = m.Attachments.Single(a => a.AttachLongFilename == "logo.png");
            Assert.AreEqual(1, logo.AttachMethod);
            Assert.AreEqual("image/png", logo.AttachMimeTag);
            Assert.AreEqual(4, logo.AttachFlags);
            Assert.AreEqual("logo@example.com", logo.GetString(DRIT.Mail.Mapi.Property.Constants.PidTagAttachContentId));
            MapiAttachment pdf = m.Attachments.Single(a => a.AttachLongFilename == "report.pdf");
            Assert.AreEqual("application/pdf", pdf.AttachMimeTag);
            Assert.IsNull(pdf.AttachFlags == 4 ? "inline" : null);
            MapiAttachment empty = m.Attachments.Single(a => a.AttachLongFilename == "empty.bin");
            Assert.IsNotNull(empty.AttachDataBinary);
            Assert.AreEqual(0, empty.AttachDataBinary.Length);
        }

        [TestMethod]
        public void EmlToMsgFile_ThenLoaded_HasTheRecipientsAndTheAttachments()
        {
            IMailMessage eml = MailFile.Load(new MemoryStream(Encoding.UTF8.GetBytes(Eml)), MailMessageFormat.Eml);
            using (var ms = new MemoryStream())
            {
                eml.Save(ms, MailMessageFormat.Msg);
                ms.Position = 0;

                IMailMessage msg = MailFile.Load(ms, MailMessageFormat.Msg);

                Assert.AreEqual(5, msg.MapiMessage.Recipients.Count);
                Assert.AreEqual(3, msg.MapiMessage.Attachments.Count);
                Assert.AreEqual("Alice", msg.MapiMessage.SenderName);
            }
        }

        // ------------------------------------------------------------------ MAPI to MIME

        [TestMethod]
        public void MapiToEml_WritesThreadingReplyToImportanceAndSensitivity()
        {
            var m = new MapiEmailMessage();
            m.Subject = "s";
            m.SenderEmailAddress = "a@example.com";
            m.InternetMessageId = "<id-1@example.com>";
            m.InReplyToId = "<parent@example.com>";
            m.InternetReferences = "<root@example.com> <parent@example.com>";
            m.Importance = 0;
            m.Sensitivity = 3;
            m.SetBinary(DRIT.Mail.Mapi.Property.Constants.PidTagReplyRecipientEntries,
                FlatEntryList.Build(new[] { new KeyValuePair<string, string>("Reply Person", "reply@example.com") }));

            string text = ToEmlText(m);
            MimeMessage back = Mime(text);

            StringAssert.Contains(text, "Message-ID: <id-1@example.com>\r\n");
            Assert.IsFalse(text.Contains("<<"), "no second pair of brackets");
            Assert.AreEqual("parent@example.com", back.InReplyTo);
            Assert.AreEqual("<root@example.com> <parent@example.com>", back.References);
            Assert.AreEqual("reply@example.com", back.ReplyTo.Mailboxes.Single().Address);
            Assert.AreEqual("Reply Person", back.ReplyTo.Mailboxes.Single().Name);
            Assert.AreEqual("low", back.Headers.GetValue("Importance"));
            Assert.AreEqual("Company-Confidential", back.Headers.GetValue("Sensitivity"));
        }

        [TestMethod]
        public void MapiToEml_ReplyToAndThreadingOfAReceivedMessage_ComeFromTheTransportHeaders()
        {
            var m = new MapiEmailMessage();
            m.Subject = "s";
            m.SenderEmailAddress = "a@example.com";
            m.TransportMessageHeaders = "Reply-To: Reply <reply@example.com>\r\nIn-Reply-To: <p@example.com>\r\nReferences: <p@example.com>\r\n";

            MimeMessage back = ToMime(m);

            Assert.AreEqual("reply@example.com", back.ReplyTo.Mailboxes.Single().Address);
            Assert.AreEqual("p@example.com", back.InReplyTo);
            Assert.AreEqual("<p@example.com>", back.References);
        }

        [TestMethod]
        public void MapiToEml_InlineImageIsInsideMultipartRelatedWithItsContentId()
        {
            var m = new MapiEmailMessage();
            m.Subject = "s";
            m.SenderEmailAddress = "a@example.com";
            m.Body = "text";
            m.BodyHtml = "<html><body><img src=\"cid:logo@example.com\"></body></html>";
            var logo = new MapiAttachment();
            logo.AttachLongFilename = "logo.png";
            logo.AttachDataBinary = new byte[] { 137, 80, 78, 71 };
            logo.AttachMimeTag = "image/png";
            logo.SetString(DRIT.Mail.Mapi.Property.Constants.PidTagAttachContentId, "<logo@example.com>");
            logo.AttachFlags = 4;
            m.Attachments.Add(logo);
            var document = new MapiAttachment();
            document.AttachLongFilename = "notes.txt";
            document.AttachDataBinary = Encoding.ASCII.GetBytes("notes");
            m.Attachments.Add(document);

            MimeMessage back = ToMime(m);

            var mixed = (Multipart)back.Body;
            Assert.AreEqual("mixed", mixed.ContentType.MediaSubtype);
            var related = (Multipart)mixed.Parts[0];
            Assert.AreEqual("related", related.ContentType.MediaSubtype);
            Assert.AreEqual("alternative", ((Multipart)related.Parts[0]).ContentType.MediaSubtype);
            var image = (MimePart)related.Parts[1];
            Assert.AreEqual("image/png", image.ContentType.MediaType + "/" + image.ContentType.MediaSubtype);
            Assert.AreEqual("logo@example.com", image.ContentId.Trim('<', '>'));
            Assert.AreEqual("inline", image.ContentDisposition!.Disposition);
            MimeEntity notes = mixed.Parts[1];
            Assert.AreEqual("attachment", notes.ContentDisposition!.Disposition);
            Assert.AreEqual("text/plain", notes.ContentType.MediaType + "/" + notes.ContentType.MediaSubtype, "the type comes from the extension");
        }

        [TestMethod]
        public void MapiToEml_EmbeddedMessageIsAMessageRfc822Part()
        {
            var inner = new MapiEmailMessage();
            inner.Subject = "The forwarded one";
            inner.SenderEmailAddress = "zed@example.com";
            inner.Body = "forwarded text";
            var outer = new MapiEmailMessage();
            outer.Subject = "outer";
            outer.SenderEmailAddress = "a@example.com";
            outer.Body = "see attached";
            var attachment = new MapiAttachment();
            attachment.AttachMethod = 5;
            attachment.AttachLongFilename = "forwarded.eml";
            attachment.EmbeddedMessage = inner;
            outer.Attachments.Add(attachment);

            MimeMessage back = ToMime(outer);

            var mixed = (Multipart)back.Body;
            var part = (MessagePart)mixed.Parts.Single(p => p is MessagePart);
            Assert.AreEqual("The forwarded one", part.Message.Subject);
            Assert.AreEqual("forwarded text", part.Message.TextBody!.Trim());
            Assert.AreEqual("forwarded.eml", part.ContentDisposition!.FileName);
        }

        [TestMethod]
        public void MapiToEml_SignaturesAndChecksOfTheOldMessage_AreNotCopiedButTheTraceIs()
        {
            var m = new MapiEmailMessage();
            m.Subject = "s";
            m.SenderEmailAddress = "a@example.com";
            m.TransportMessageHeaders =
                "Received: from a by b; Fri, 21 Nov 2025 10:00:01 +0000\r\nDKIM-Signature: v=1; a=rsa-sha256; d=example.com; b=abc\r\nAuthentication-Results: mx; dkim=pass\r\n" +
                "ARC-Seal: i=1; a=rsa-sha256\r\nReturn-Path: <bounce@example.com>\r\nX-Custom: kept\r\n";

            MimeMessage back = ToMime(m);

            Assert.IsTrue(back.Headers.Contains("Received"));
            Assert.IsTrue(back.Headers.Contains("X-Custom"));
            Assert.IsFalse(back.Headers.Contains("DKIM-Signature"));
            Assert.IsFalse(back.Headers.Contains("Authentication-Results"));
            Assert.IsFalse(back.Headers.Contains("ARC-Seal"));
            Assert.IsFalse(back.Headers.Contains("Return-Path"));
        }

        [TestMethod]
        public void MsgWithAnEmptyAttachment_ToEml_KeepsTheAttachment()
        {
            byte[] bytes = MsgBytes(m =>
            {
                m.Subject = "empty";
                var empty = new MapiAttachment();
                empty.AttachLongFilename = "empty.bin";
                empty.AttachMethod = 1;
                empty.AttachDataBinary = new byte[0];
                m.Attachments.Add(empty);
            });

            IMailMessage msg = MailFile.Load(new MemoryStream(bytes), MailMessageFormat.Msg);
            MimeMessage back = ToMime(msg.MapiMessage);

            Assert.IsTrue(msg.MapiMessage.Attachments.Count == 1);
            Assert.AreEqual(1, back.Attachments.Count);
            Assert.AreEqual("empty.bin", back.Attachments[0].FileName);
            Assert.AreEqual(0, back.Attachments[0].GetContent().Length);
        }

        [TestMethod]
        public void FlatEntryList_BuildAndParse_RoundTrip()
        {
            var entries = new[]
            {
                new KeyValuePair<string, string>("Árvíz Tűrő", "arviz@example.com"),
                new KeyValuePair<string, string>("x", "x@example.org"),
            };

            List<KeyValuePair<string, string>> parsed = FlatEntryList.Parse(FlatEntryList.Build(entries));

            CollectionAssert.AreEqual(entries, parsed);
        }

        [TestMethod]
        public void MimeBuilder_InlineImage_IsInsideRelatedAndAttachmentsAreOutsideIt()
        {
            MimeMessage message = new MimeMessageBuilder().From(new MailboxAddress("a@example.com")).To(new MailboxAddress("b@example.com")).Subject("s")
                .TextBody("t").HtmlBody("<img src=\"cid:i@x\">").InlineAttachment("i@x", new byte[] { 1 }, "image/png", "i.png")
                .Attachment("f.bin", new byte[] { 2 }).Build();

            using (var ms = new MemoryStream())
            {
                message.Write(ms);
                ms.Position = 0;
                var back = MimeMessage.Load(ms);

                var mixed = (Multipart)back.Body;
                Assert.AreEqual(2, mixed.Parts.Count);
                var related = (Multipart)mixed.Parts[0];
                Assert.AreEqual("related", related.ContentType.MediaSubtype);
                Assert.AreEqual(2, related.Parts.Count);
                Assert.AreEqual("i.png", ((MimePart)related.Parts[1]).FileName);
            }
        }
    }
}
