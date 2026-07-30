namespace DRIT.Mail.UnitTest
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Comparison;
    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg;
    using DRIT.Mail.Rfc.Mbox;
    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Search;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MailFileTests
    {
        [TestMethod]
        public void Load_MsgFile_ReturnsMsgFormat()
        {
            using var msgStream = new MemoryStream();
            var msgMessage = MsgMapiMessage.Create(msgStream);
            msgMessage.Subject = "Load Test";
            msgMessage.Save();

            var tempFile = Path.Combine(Path.GetTempPath(), "drit_mail_test_" + System.Guid.NewGuid().ToString("N") + ".msg");
            try
            {
                using var fileStream = File.Create(tempFile);
                msgStream.Position = 0;
                msgStream.CopyTo(fileStream);
                fileStream.Close();

                var loaded = MailFile.Load(tempFile);
                Assert.AreEqual(MailMessageFormat.Msg, loaded.SourceFormat);
                Assert.IsNotNull(loaded.MapiMessage);
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }

        [TestMethod]
        public void DetectFormatFromExtension_KnownExtensions()
        {
            Assert.AreEqual(MailMessageFormat.Msg, MailFile.DetectFormatFromExtension("test.msg"));
            Assert.AreEqual(MailMessageFormat.Eml, MailFile.DetectFormatFromExtension("test.eml"));
            Assert.AreEqual(MailMessageFormat.ICal, MailFile.DetectFormatFromExtension("test.ics"));
            Assert.AreEqual(MailMessageFormat.VCard, MailFile.DetectFormatFromExtension("test.vcf"));
            Assert.AreEqual(MailMessageFormat.Pst, MailFile.DetectFormatFromExtension("test.pst"));
            Assert.AreEqual(MailMessageFormat.Mbox, MailFile.DetectFormatFromExtension("test.mbox"));
            Assert.AreEqual(MailMessageFormat.Html, MailFile.DetectFormatFromExtension("test.html"));
            Assert.AreEqual(MailMessageFormat.Html, MailFile.DetectFormatFromExtension("test.htm"));
        }

        [TestMethod]
        public void Save_MsgToEml_ProducesValidEml()
        {
            using var msgStream = new MemoryStream();
            var msgMessage = MsgMapiMessage.Create(msgStream);
            msgMessage.Subject = "Save As EML";
            msgMessage.Body = "EML body content";
            msgMessage.Save();
            msgStream.Position = 0;

            var loaded = MailFile.Load(msgStream, MailMessageFormat.Msg);

            using var emlStream = new MemoryStream();
            loaded.Save(emlStream, MailMessageFormat.Eml);

            emlStream.Position = 0;
            var mime = Rfc.Mime.MimeMessage.Load(emlStream);
            Assert.AreEqual("Save As EML", mime.Subject);
        }

        [TestMethod]
        public void OpenMbox_Stream_ReturnsCollection()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Facade test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Body\r\n";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            var collection = MailFile.OpenMbox(stream);

            Assert.AreEqual(1, collection.Count);
            Assert.AreEqual("Facade test", collection[0].Subject);
        }

        [TestMethod]
        public void OpenMbox_File_ReturnsCollection()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), "drit_mbox_facade_" + Guid.NewGuid().ToString("N") + ".mbox");
            try
            {
                string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                              "Content-Type: text/plain; charset=utf-8\r\n" +
                              "From: sender@example.com\r\n" +
                              "To: receiver@example.com\r\n" +
                              "Subject: File facade test\r\n" +
                              "MIME-Version: 1.0\r\n" +
                              "\r\n" +
                              "Body\r\n";
                File.WriteAllText(tempFile, mbox);

                var collection = MailFile.OpenMbox(tempFile);

                Assert.AreEqual(1, collection.Count);
                Assert.AreEqual("File facade test", collection[0].Subject);
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }

        [TestMethod]
        public void OpenMbox_NullStream_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => MailFile.OpenMbox((Stream)null!));
        }

        [TestMethod]
        public void OpenMbox_NullFileName_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => MailFile.OpenMbox((string)null!));
        }
    }

    [TestClass]
    public class MailMessageComparerTests
    {
        [TestMethod]
        public void Compare_IdenticalMessages_AreEqual()
        {
            var a = new MapiEmailMessage();
            a.Subject = "Test";
            a.Body = "Body";

            var b = new MapiEmailMessage();
            b.Subject = "Test";
            b.Body = "Body";

            var comparer = new MailMessageComparer();
            var result = comparer.Compare(a, b);

            Assert.IsTrue(result.AreEqual);
        }

        [TestMethod]
        public void Compare_DifferentSubjects_NotEqual()
        {
            var a = new MapiEmailMessage();
            a.Subject = "Test A";

            var b = new MapiEmailMessage();
            b.Subject = "Test B";

            var comparer = new MailMessageComparer();
            var result = comparer.Compare(a, b);

            Assert.IsFalse(result.AreEqual);
            Assert.IsTrue(result.Differences.Any(d => d.Contains("Subject")));
        }

        [TestMethod]
        public void Compare_DifferentAttachmentCounts_NotEqual()
        {
            var a = new MapiEmailMessage();
            a.Attachments.Add(new MapiAttachment());

            var b = new MapiEmailMessage();

            var comparer = new MailMessageComparer();
            var result = comparer.Compare(a, b);

            Assert.IsFalse(result.AreEqual);
            Assert.IsTrue(result.Differences.Any(d => d.Contains("Attachment count")));
        }

        [TestMethod]
        public void Compare_Contacts_AreEqual()
        {
            var a = new MapiContact();
            a.DisplayName = "John Doe";
            a.GivenName = "John";

            var b = new MapiContact();
            b.DisplayName = "John Doe";
            b.GivenName = "John";

            var comparer = new MailMessageComparer();
            var result = comparer.Compare(a, b);

            Assert.IsTrue(result.AreEqual);
        }
    }

    [TestClass]
    public class MailSearcherTests
    {
        [TestMethod]
        public void Search_MsgFile_MatchesBySubject()
        {
            using var msgStream = new MemoryStream();
            var msgMessage = MsgMapiMessage.Create(msgStream);
            msgMessage.Subject = "Searchable Subject";
            msgMessage.Save();

            var tempFile = Path.Combine(Path.GetTempPath(), "drit_mail_search_" + System.Guid.NewGuid().ToString("N") + ".msg");
            try
            {
                using var fileStream = File.Create(tempFile);
                msgStream.Position = 0;
                msgStream.CopyTo(fileStream);
                fileStream.Close();

                var criteria = new MailSearchCriteria { SubjectContains = "Searchable" };
                var results = MailSearcher.Search(tempFile, criteria).ToList();

                Assert.AreEqual(1, results.Count);
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }

        [TestMethod]
        public void Search_MsgFile_NoMatch_ReturnsEmpty()
        {
            using var msgStream = new MemoryStream();
            var msgMessage = MsgMapiMessage.Create(msgStream);
            msgMessage.Subject = "Some Subject";
            msgMessage.Save();

            var tempFile = Path.Combine(Path.GetTempPath(), "drit_mail_search_" + System.Guid.NewGuid().ToString("N") + ".msg");
            try
            {
                using var fileStream = File.Create(tempFile);
                msgStream.Position = 0;
                msgStream.CopyTo(fileStream);
                fileStream.Close();

                var criteria = new MailSearchCriteria { SubjectContains = "NonExistent" };
                var results = MailSearcher.Search(tempFile, criteria).ToList();

                Assert.AreEqual(0, results.Count);
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }

        [TestMethod]
        public void Search_HasAttachments_FiltersCorrectly()
        {
            using var msgStream = new MemoryStream();
            var msgMessage = MsgMapiMessage.Create(msgStream);
            msgMessage.Subject = "With Attachment";
            msgMessage.Attachments.Add(new MapiAttachment { AttachLongFilename = "test.txt", AttachDataBinary = new byte[] { 1, 2, 3 } });
            msgMessage.Save();

            var tempFile = Path.Combine(Path.GetTempPath(), "drit_mail_attach_" + System.Guid.NewGuid().ToString("N") + ".msg");
            try
            {
                using var fileStream = File.Create(tempFile);
                msgStream.Position = 0;
                msgStream.CopyTo(fileStream);
                fileStream.Close();

                var withAttachments = MailSearcher.Search(tempFile, new MailSearchCriteria { HasAttachments = true }).ToList();
                Assert.AreEqual(1, withAttachments.Count);

                var withoutAttachments = MailSearcher.Search(tempFile, new MailSearchCriteria { HasAttachments = false }).ToList();
                Assert.AreEqual(0, withoutAttachments.Count);
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }
    }
}