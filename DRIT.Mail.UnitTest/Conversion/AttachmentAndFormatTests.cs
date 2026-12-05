namespace DRIT.Mail.UnitTest.Conversion
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Algorithms;
    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Text files and attached messages as attachments, the formats that MailFile loads and saves, and the HTML page of
    ///     a message.
    /// </summary>
    [TestClass]
    public class AttachmentAndFormatTests
    {
        private string directory;

        [TestInitialize]
        public void CreateDirectory()
        {
            this.directory = Path.Combine(Path.GetTempPath(), "drit-mail-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this.directory);
        }

        [TestCleanup]
        public void DeleteDirectory()
        {
            try
            {
                Directory.Delete(this.directory, true);
            }
            catch (IOException)
            {
            }
        }

        private static MimeMessage Mime(string text)
        {
            return MimeMessage.Load(new MemoryStream(Encoding.UTF8.GetBytes(text)));
        }

        private static MapiMessage Mapi(string text)
        {
            return MailMessageConverter.EmlToMapiMessage(new MemoryStream(Encoding.UTF8.GetBytes(text)), MailMessageFormat.Msg);
        }

        private const string TextAttachments =
            "From: a@example.com\r\nTo: b@example.net\r\nSubject: files\r\nMIME-Version: 1.0\r\nContent-Type: multipart/mixed; boundary=\"b\"\r\n\r\n" +
            "--b\r\nContent-Type: text/plain; charset=utf-8\r\n\r\nthe body\r\n" +
            "--b\r\nContent-Type: text/plain; charset=utf-8; name=\"notes.txt\"\r\nContent-Disposition: attachment; filename=\"notes.txt\"\r\n\r\nnotes line\r\n" +
            "--b\r\nContent-Type: text/csv; name=\"data.csv\"\r\nContent-Disposition: attachment; filename=\"data.csv\"\r\n\r\na,b\r\n1,2\r\n" +
            "--b\r\nContent-Type: text/calendar; method=REQUEST\r\n\r\nBEGIN:VCALENDAR\r\nEND:VCALENDAR\r\n" +
            "--b--\r\n";

        private const string Forwarded =
            "From: a@example.com\r\nTo: b@example.net\r\nSubject: Fwd\r\nMIME-Version: 1.0\r\nContent-Type: multipart/mixed; boundary=\"b\"\r\n\r\n" +
            "--b\r\nContent-Type: text/plain; charset=utf-8\r\n\r\nsee the forwarded message\r\n" +
            "--b\r\nContent-Type: message/rfc822\r\nContent-Disposition: attachment\r\n\r\n" +
            "From: carol@example.com\r\nTo: dave@example.net\r\nSubject: Original subject\r\nMIME-Version: 1.0\r\nContent-Type: multipart/alternative; boundary=\"i\"\r\n\r\n" +
            "--i\r\nContent-Type: text/plain\r\n\r\ninner text\r\n--i\r\nContent-Type: text/html\r\n\r\n<p>inner html</p>\r\n--i--\r\n" +
            "\r\n--b--\r\n";

        // ------------------------------------------------------------------ text attachments

        [TestMethod]
        public void TextFilesWithAFileName_AreAttachmentsAndNotBodies()
        {
            var message = Mime(TextAttachments);

            Assert.AreEqual("the body", message.TextBody.Trim());
            var names = message.Attachments.Select(a => a.FileName).ToList();
            CollectionAssert.Contains(names, "notes.txt");
            CollectionAssert.Contains(names, "data.csv");
            Assert.AreEqual(3, message.Attachments.Count, "the calendar part that is not a body is an attachment too");
            var notes = message.Attachments.Single(a => a.FileName == "notes.txt");
            Assert.AreEqual("notes line", Encoding.UTF8.GetString(notes.GetContent()).Trim());
        }

        [TestMethod]
        public void TextFiles_SurviveTheConversionToMapiAndBackToEml()
        {
            var mapi = Mapi(TextAttachments);

            Assert.AreEqual(3, mapi.Attachments.Count);
            Assert.IsTrue(mapi.Attachments.Any(a => a.AttachLongFilename == "notes.txt" && a.AttachMimeTag == "text/plain"));

            using (var stream = new MemoryStream())
            {
                MailMessageConverter.MapiMessageToEml(mapi, stream);
                stream.Position = 0;
                var back = MimeMessage.Load(stream);
                Assert.AreEqual("the body", back.TextBody.Trim());
                Assert.IsTrue(back.Attachments.Any(a => a.FileName == "data.csv"));
                Assert.IsTrue(back.Attachments.Any(a => a.FileName == "notes.txt"));
            }
        }

        [TestMethod]
        public void AMessageThatIsOneTextPart_KeepsItsTextAsTheBody()
        {
            var message = Mime("From: a@example.com\r\nSubject: plain\r\nContent-Type: text/plain; name=\"x.txt\"\r\n\r\njust text\r\n");

            Assert.AreEqual("just text", message.TextBody.Trim());
            Assert.AreEqual(0, message.Attachments.Count);
        }

        [TestMethod]
        public void InlineTextPart_WithAFileName_StaysTheBody()
        {
            var message = Mime(
                "From: a@example.com\r\nSubject: s\r\nMIME-Version: 1.0\r\nContent-Type: multipart/mixed; boundary=\"b\"\r\n\r\n" +
                "--b\r\nContent-Type: text/plain; name=\"body.txt\"\r\nContent-Disposition: inline; filename=\"body.txt\"\r\n\r\nthe inline body\r\n--b--\r\n");

            Assert.AreEqual("the inline body", message.TextBody.Trim());
            Assert.AreEqual(0, message.Attachments.Count);
        }

        // ------------------------------------------------------------------ attached messages

        [TestMethod]
        public void AttachedMessage_IsAnAttachmentAndItsTextIsNotTheBody()
        {
            var message = Mime(Forwarded);

            Assert.AreEqual("see the forwarded message", message.TextBody.Trim());
            Assert.IsNull(message.HtmlBody, "the HTML of the attached message is not the HTML of this message");
            var attachment = message.Attachments.Single();
            Assert.AreEqual("message", attachment.ContentType.MediaType);
            Assert.AreEqual("rfc822", attachment.ContentType.MediaSubtype);
            var inner = Mime(Encoding.UTF8.GetString(attachment.GetContent()));
            Assert.AreEqual("Original subject", inner.Subject);
        }

        [TestMethod]
        public void AttachedMessage_IsAnEmbeddedMessageOfTheMapiMessageNamedAfterItsSubject()
        {
            var mapi = Mapi(Forwarded);

            Assert.AreEqual("see the forwarded message", mapi.Body.Trim());
            var attachment = mapi.Attachments.Single();
            Assert.AreEqual("Original subject.eml", attachment.AttachLongFilename);
            Assert.IsTrue(attachment.IsEmbeddedMessage);
            Assert.AreEqual("Original subject", attachment.EmbeddedMessage.Subject);
            Assert.AreEqual("inner text", attachment.EmbeddedMessage.Body.Trim());
            Assert.AreEqual("<p>inner html</p>", attachment.EmbeddedMessage.BodyHtml.Trim());
        }

        [TestMethod]
        public void AttachedMessage_SurvivesTheConversionToMsgAndBackToEml()
        {
            var mapi = Mapi(Forwarded);
            using (var msg = new MemoryStream())
            {
                var holder = DRIT.Mail.Msg.MsgMapiMessage.Create(msg);
                holder.From(mapi);
                holder.Save();
                msg.Position = 0;
                using (var loaded = DRIT.Mail.Msg.MsgMapiMessage.Load(msg))
                {
                    var attachment = loaded.Attachments.Single();
                    Assert.IsTrue(attachment.IsEmbeddedMessage);
                    Assert.AreEqual("Original subject", attachment.EmbeddedMessage.Subject);

                    using (var eml = new MemoryStream())
                    {
                        MailMessageConverter.MapiMessageToEml(loaded, eml);
                        eml.Position = 0;
                        var back = MimeMessage.Load(eml);
                        Assert.AreEqual("Original subject", Mime(Encoding.UTF8.GetString(back.Attachments.Single().GetContent())).Subject);
                    }
                }
            }
        }

        [TestMethod]
        public void ReceivedHeader_IsTheTimeOfDeliveryOfTheMapiMessage()
        {
            var mapi = Mapi("Received: from a.example.com by b.example.net; Fri, 21 Nov 2025 10:00:05 +0100\r\nReceived: from c by d; Fri, 21 Nov 2025 09:59:00 +0100\r\nFrom: a@example.com\r\nTo: b@example.net\r\nSubject: s\r\nDate: Fri, 21 Nov 2025 09:58:00 +0100\r\n\r\nbody\r\n");

            Assert.AreEqual(new DateTime(2025, 11, 21, 9, 0, 5), ((MapiEmailMessage)mapi).MessageDeliveryTime.Value);
        }

        [TestMethod]
        public void AttachedMessage_GoesBackToEmlAsAMessagePart()
        {
            var mapi = Mapi(Forwarded);

            using (var stream = new MemoryStream())
            {
                MailMessageConverter.MapiMessageToEml(mapi, stream);
                stream.Position = 0;
                var back = MimeMessage.Load(stream);
                Assert.AreEqual("see the forwarded message", back.TextBody.Trim());
                var attachment = back.Attachments.Single();
                Assert.AreEqual("rfc822", attachment.ContentType.MediaSubtype);
                Assert.AreEqual("Original subject", Mime(Encoding.UTF8.GetString(attachment.GetContent())).Subject);
            }
        }

        // ------------------------------------------------------------------ attached messages in MSG files

        private static byte[] MsgWithAttachedMessage()
        {
            using (var stream = new MemoryStream())
            {
                var message = DRIT.Mail.Msg.MsgMapiMessage.Create(stream);
                message.MessageClass = "IPM.Note";
                message.Subject = "outer";
                message.Body = "outer body";
                var embedded = new MapiEmailMessage();
                embedded.MessageClass = "IPM.Note";
                embedded.Subject = "inner subject";
                embedded.Body = "inner body";
                var attachment = new MapiAttachment();
                attachment.AttachMethod = 5;
                attachment.AttachLongFilename = "inner.msg";
                attachment.EmbeddedMessage = embedded;
                message.Attachments.Add(attachment);
                message.Save();
                return stream.ToArray();
            }
        }

        [TestMethod]
        public void LoadedMsgWithAnAttachedMessage_SavedAsMsg_KeepsTheAttachedMessage()
        {
            using (var loaded = MailFile.Load(new MemoryStream(MsgWithAttachedMessage()), MailMessageFormat.Msg))
            using (var output = new MemoryStream())
            {
                loaded.Save(output, MailMessageFormat.Msg);

                output.Position = 0;
                using (var again = MailFile.Load(output, MailMessageFormat.Msg))
                {
                    var attachment = again.MapiMessage.Attachments.Single();
                    Assert.IsTrue(attachment.IsEmbeddedMessage);
                    Assert.AreEqual("inner subject", attachment.EmbeddedMessage.Subject);
                    Assert.AreEqual("inner body", attachment.EmbeddedMessage.Body);
                }
            }
        }

        [TestMethod]
        public void AttachmentWithoutData_KeepsItsNameAsAnEmptyFileInTheEml()
        {
            var message = new MapiEmailMessage();
            message.Subject = "s";
            message.Body = "b";
            var missing = new MapiAttachment();
            missing.AttachMethod = 1;
            missing.AttachLongFilename = "missing.pdf";
            message.Attachments.Add(missing);
            var link = new MapiAttachment();
            link.AttachMethod = 2;
            link.AttachLongFilename = "link.txt";
            message.Attachments.Add(link);

            using (var stream = new MemoryStream())
            {
                MailMessageConverter.MapiMessageToEml(message, stream);
                stream.Position = 0;
                var back = MimeMessage.Load(stream);
                var attachment = back.Attachments.Single();
                Assert.AreEqual("missing.pdf", attachment.FileName);
                Assert.AreEqual(0, attachment.GetContent().Length);
            }
        }

        // ------------------------------------------------------------------ formats that MailFile loads and saves

        private const string OneEvent =
            "BEGIN:VCALENDAR\r\nVERSION:2.0\r\nPRODID:-//test//EN\r\nBEGIN:VEVENT\r\nUID:e1@example.com\r\nDTSTAMP:20251101T000000Z\r\n" +
            "DTSTART:20251122T093000Z\r\nDTEND:20251122T103000Z\r\nSUMMARY:Planning\r\nLOCATION:Room 4\r\nEND:VEVENT\r\nEND:VCALENDAR\r\n";

        private const string OneCard = "BEGIN:VCARD\r\nVERSION:3.0\r\nFN:Ada Lovelace\r\nN:Lovelace;Ada;;;\r\nEMAIL:ada@example.com\r\nEND:VCARD\r\n";

        [TestMethod]
        public void LoadIcs_OneEvent_IsAnAppointmentThatCanBeSavedAsIcsAgain()
        {
            string path = Path.Combine(this.directory, "plan.ics");
            File.WriteAllText(path, OneEvent);

            using (var message = MailFile.Load(path))
            {
                Assert.AreEqual(MailMessageFormat.ICal, message.SourceFormat);
                var appointment = (MapiAppointment)message.MapiMessage;
                Assert.AreEqual("Planning", appointment.Subject);
                Assert.AreEqual(new DateTime(2025, 11, 22, 9, 30, 0), appointment.AppointmentStartWhole.Value);

                string output = Path.Combine(this.directory, "out.ics");
                message.Save(output, MailMessageFormat.ICal);
                var written = DRIT.Mail.Rfc.ICal.Calendar.Load(output).Events.Single();
                Assert.AreEqual("Planning", written.Summary);
                Assert.AreEqual("Room 4", written.Location);
                Assert.AreEqual(new DateTime(2025, 11, 22, 10, 30, 0), written.End.Value);
            }
        }

        [TestMethod]
        public void LoadVcf_OneCard_IsAContactThatCanBeSavedAsVcfAgain()
        {
            string path = Path.Combine(this.directory, "ada.vcf");
            File.WriteAllText(path, OneCard);

            using (var message = MailFile.Load(path))
            {
                Assert.AreEqual(MailMessageFormat.VCard, message.SourceFormat);
                Assert.AreEqual("ada@example.com", ((MapiContact)message.MapiMessage).Email1EmailAddress);

                using (var stream = new MemoryStream())
                {
                    message.Save(stream, MailMessageFormat.VCard);
                    stream.Position = 0;
                    var card = DRIT.Mail.Rfc.VCard.VCard.Load(stream);
                    Assert.AreEqual("Ada Lovelace", card.FormattedName);
                    Assert.AreEqual("ada@example.com", card.Emails.Single().Address);
                }
            }
        }

        [TestMethod]
        public void LoadIcs_MoreThanOneEvent_SaysWhichApiToUse()
        {
            string path = Path.Combine(this.directory, "two.ics");
            File.WriteAllText(path, OneEvent.Replace("END:VCALENDAR\r\n", string.Empty) + OneEvent.Substring(OneEvent.IndexOf("BEGIN:VEVENT", StringComparison.Ordinal)));

            var exception = Assert.ThrowsException<NotSupportedException>(() => MailFile.Load(path));

            StringAssert.Contains(exception.Message, "2 events");
        }

        [TestMethod]
        public void LoadPstAndMbox_PointToTheMethodsThatOpenThem()
        {
            var pst = Assert.ThrowsException<NotSupportedException>(() => MailFile.Load(new MemoryStream(new byte[10]), MailMessageFormat.Pst));
            var mbox = Assert.ThrowsException<NotSupportedException>(() => MailFile.Load(new MemoryStream(new byte[10]), MailMessageFormat.Mbox));

            StringAssert.Contains(pst.Message, "OpenPst");
            StringAssert.Contains(mbox.Message, "OpenMbox");
        }

        [TestMethod]
        public void SaveAMailMessageAsVcf_IsRefusedAndWritesNothing()
        {
            string eml = Path.Combine(this.directory, "m.eml");
            File.WriteAllText(eml, "From: a@example.com\r\nTo: b@example.net\r\nSubject: s\r\n\r\nbody\r\n");
            string output = Path.Combine(this.directory, "m.vcf");

            using (var message = MailFile.Load(eml))
            {
                Assert.ThrowsException<NotSupportedException>(() => message.Save(output, MailMessageFormat.VCard));
            }

            Assert.IsFalse(File.Exists(output));
        }

        [TestMethod]
        public void DisposingALoadedMsg_ReleasesTheFile()
        {
            string path = Path.Combine(this.directory, "m.msg");
            string eml = Path.Combine(this.directory, "m.eml");
            File.WriteAllText(eml, "From: a@example.com\r\nTo: b@example.net\r\nSubject: s\r\n\r\nbody\r\n");
            using (var source = MailFile.Load(eml))
            {
                source.Save(path, MailMessageFormat.Msg);
            }

            var loaded = MailFile.Load(path);
            loaded.Dispose();

            File.Delete(path);
            Assert.IsFalse(File.Exists(path));
        }

        [TestMethod]
        public void WriteToAFile_ThatFailsToConvert_LeavesNoFile()
        {
            string output = Path.Combine(this.directory, "never.msg");

            Assert.ThrowsException<ArgumentNullException>(() => MailMessageConverter.PstMessageToMsg(null, output));

            Assert.IsFalse(File.Exists(output));
        }

        // ------------------------------------------------------------------ HTML page

        private static string Html(MapiMessage message)
        {
            using (var stream = new MemoryStream())
            {
                MailMessageConverter.MapiMessageToHtml(message, stream);
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        [TestMethod]
        public void HtmlPage_OfAWholeHtmlDocument_HasOneDocumentAndTheStylesOfTheMessage()
        {
            var message = new MapiEmailMessage();
            message.Subject = "page";
            message.BodyHtml = "<!DOCTYPE html><html><head><meta charset=\"windows-1252\"><style>p { color: red }</style></head><body><p>hello</p></body></html>";

            string page = Html(message);

            Assert.AreEqual(1, CountOf(page, "<html"), "one html element");
            Assert.AreEqual(1, CountOf(page, "<body"), "one body element");
            Assert.AreEqual(1, CountOf(page, "<meta charset"), "one charset declaration, the one of the page");
            StringAssert.Contains(page, "p { color: red }");
            StringAssert.Contains(page, "<p>hello</p>");
        }

        [TestMethod]
        public void HtmlPage_ImagesThatAreReferredToByContentId_AreInTheFile()
        {
            var mapi = Mapi(
                "From: a@example.com\r\nTo: b@example.net\r\nSubject: image\r\nMIME-Version: 1.0\r\nContent-Type: multipart/mixed; boundary=\"o\"\r\n\r\n" +
                "--o\r\nContent-Type: multipart/related; boundary=\"r\"\r\n\r\n" +
                "--r\r\nContent-Type: text/html; charset=utf-8\r\n\r\n<html><body><img src=\"cid:logo@example.com\"></body></html>\r\n" +
                "--r\r\nContent-Type: image/png; name=\"logo.png\"\r\nContent-ID: <logo@example.com>\r\nContent-Disposition: inline; filename=\"logo.png\"\r\nContent-Transfer-Encoding: base64\r\n\r\niVBORw0KGgo=\r\n--r--\r\n" +
                "--o\r\nContent-Type: application/pdf; name=\"report.pdf\"\r\nContent-Disposition: attachment; filename=\"report.pdf\"\r\nContent-Transfer-Encoding: base64\r\n\r\nJVBERi0xLjQK\r\n--o--\r\n");

            string page = Html(mapi);

            Assert.IsFalse(page.Contains("cid:"), "no reference that the saved file cannot resolve");
            StringAssert.Contains(page, "src=\"data:image/png;base64,iVBORw0KGgo=\"");
            StringAssert.Contains(page, "report.pdf");
            Assert.IsFalse(page.Contains("logo.png"), "the image inside the page is not listed as an attachment");
        }

        [TestMethod]
        public void HtmlPage_OfAMessageThatHasOnlyRtf_HasItsText()
        {
            var message = new MapiEmailMessage();
            message.Subject = "rtf only";
            string rtf = "{\\rtf1\\ansi\\ansicpg1252{\\fonttbl{\\f0 Arial;}}{\\colortbl;\\red0\\green0\\blue0;}\\f0\\fs20 Hello \\b world\\b0 \\'e9\\par second line}";
            message.RtfCompressed = CLZF.CompressRTF(Encoding.ASCII.GetBytes(rtf));

            string page = Html(message);

            StringAssert.Contains(page, "Hello world");
            StringAssert.Contains(page, "second line");
            Assert.IsFalse(page.Contains("Arial"), "the font table is not text");
            Assert.IsFalse(page.Contains("fonttbl"));
        }

        private static int CountOf(string text, string value)
        {
            int count = 0;
            int index = 0;
            while ((index = text.IndexOf(value, index, StringComparison.OrdinalIgnoreCase)) >= 0)
            {
                count++;
                index += value.Length;
            }

            return count;
        }
    }
}
