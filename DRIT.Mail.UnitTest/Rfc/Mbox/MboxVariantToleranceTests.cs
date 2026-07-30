namespace DRIT.Mail.Rfc.Mbox.UnitTest
{
    using System;
    using System.IO;
    using System.Reflection;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MboxVariantToleranceTests
    {
        [TestMethod]
        public void ReadMboxo_BodyWithQuotedFromLine_UnquotesCorrectly()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: mboxo test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          ">From someone in the body\r\n" +
                          "Normal line\r\n" +
                          ">Not a From line\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.IsTrue(message!.TextBody!.Contains("From someone in the body"), "mboxo >From should unquote to From");
            Assert.IsTrue(message.TextBody.Contains(">Not a From line"), "Non-From >line should be preserved");
        }

        [TestMethod]
        public void ReadMboxo_GenuineQuotedFromLine_LosesOneGreaterThan()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: mboxo lossy\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          ">>From double-quoted\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.IsTrue(message!.TextBody!.Contains(">From double-quoted"), "mboxo >>From unquotes to >From (lossy but correct)");
        }

        [TestMethod]
        public void ReadMboxrd_BodyWithQuotedFromLine_UnquotesLosslessly()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: mboxrd test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          ">From quoted once\r\n" +
                          ">>From double-quoted\r\n" +
                          "Normal line\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.IsTrue(message!.TextBody!.Contains("From quoted once"), "mboxrd >From unquotes to From");
            Assert.IsTrue(message.TextBody.Contains(">From double-quoted"), "mboxrd >>From unquotes to >From");
        }

        [TestMethod]
        public void ReadMboxcl_ContentLengthDelimitsBody()
        {
            string body = "Body line one\r\nBody line two\r\n";
            int contentLength = body.Length;

            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: mboxcl test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "Content-Length: " + contentLength + "\r\n" +
                          "\r\n" +
                          body +
                          "From sender2@example.com Thu Feb 22 17:40:00 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender2@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: second\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Second body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? msg1 = reader.ReadMessage();
            MimeMessage? msg2 = reader.ReadMessage();

            Assert.IsNotNull(msg1);
            Assert.AreEqual("mboxcl test", msg1!.Subject);
            Assert.IsTrue(msg1.TextBody!.Contains("Body line one"), "First body should be delimited by Content-Length");
            Assert.IsTrue(msg1.TextBody.Contains("Body line two"));

            Assert.IsNotNull(msg2);
            Assert.AreEqual("second", msg2!.Subject);
            Assert.IsTrue(msg2.TextBody!.Contains("Second body"), "Second message should be read after Content-Length boundary");
        }

        [TestMethod]
        public void ReadMboxcl_BodyContainingFromLine_NotTreatedAsDelimiter()
        {
            string body = "From in the body\r\nNormal line\r\n";
            int contentLength = body.Length;

            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: mboxcl From in body\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "Content-Length: " + contentLength + "\r\n" +
                          "\r\n" +
                          body +
                          "From sender2@example.com Thu Feb 22 17:40:00 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender2@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: second\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Second body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? msg1 = reader.ReadMessage();
            MimeMessage? msg2 = reader.ReadMessage();

            Assert.IsNotNull(msg1);
            Assert.IsTrue(msg1!.TextBody!.Contains("From in the body"), "From line in Content-Length body should not be a delimiter");
            Assert.IsTrue(msg1.TextBody.Contains("Normal line"));

            Assert.IsNotNull(msg2);
            Assert.AreEqual("second", msg2!.Subject);
        }

        [TestMethod]
        public void ReadMboxcl2_QuotedBodyUnquotedCorrectly()
        {
            string body = ">From quoted body line\r\nNormal line\r\n";
            int contentLength = body.Length;

            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: mboxcl2 test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "Content-Length: " + contentLength + "\r\n" +
                          "\r\n" +
                          body +
                          "From sender2@example.com Thu Feb 22 17:40:00 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender2@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: second\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Second body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? msg1 = reader.ReadMessage();
            MimeMessage? msg2 = reader.ReadMessage();

            Assert.IsNotNull(msg1);
            Assert.AreEqual("mboxcl2 test", msg1!.Subject);

            Assert.IsNotNull(msg2);
            Assert.AreEqual("second", msg2!.Subject);
            Assert.IsTrue(msg2.TextBody!.Contains("Second body"));
        }

        [TestMethod]
        public void ReadGemBoxCollectionMbox_LoadsTwoMessages()
        {
            byte[] mbox = LoadEmbeddedResource("DRIT.Mail.Rfc.Mbox.UnitTest.TestFiles.Collection.mbox");

            using var ms = new MemoryStream(mbox);
            using var reader = new MboxReader(ms);

            MimeMessage? msg1 = reader.ReadMessage();
            MimeMessage? msg2 = reader.ReadMessage();
            MimeMessage? msg3 = reader.ReadMessage();

            Assert.IsNotNull(msg1, "First message should load");
            Assert.AreEqual("Message collection example", msg1!.Subject);
            Assert.AreEqual("sender@example.com", msg1.From.Mailboxes[0].Address);
            Assert.AreEqual("receiver@example.com", msg1.To.Mailboxes[0].Address);
            Assert.IsTrue(msg1.TextBody!.Contains("GemBox.Email.NET component"), "First body should contain GemBox text");

            Assert.IsNotNull(msg2, "Second message should load");
            Assert.AreEqual("Second message collection example", msg2!.Subject);
            Assert.AreEqual("sender2@example.com", msg2.From.Mailboxes[0].Address);
            Assert.AreEqual("first.receiver@example.com", msg2.To.Mailboxes[0].Address);
            Assert.IsTrue(msg2.TextBody!.Contains("second message"), "Second text body should contain expected text");
            Assert.IsNotNull(msg2.HtmlBody, "Second message should have HTML body");
            Assert.IsTrue(msg2.HtmlBody.Contains("GemBox.Email .NET component"), "Second HTML body should contain GemBox text");

            Assert.IsNull(msg3, "Should be exactly 2 messages");
        }

        [TestMethod]
        public void ReadGemBoxCollectionMbox_FromLinesParsed()
        {
            byte[] mbox = LoadEmbeddedResource("DRIT.Mail.Rfc.Mbox.UnitTest.TestFiles.Collection.mbox");

            using var ms = new MemoryStream(mbox);
            using var reader = new MboxReader(ms);

            reader.ReadMessage();
            MboxFromLine? fromLine1 = reader.CurrentFromLine;
            Assert.IsNotNull(fromLine1);
            Assert.AreEqual("sender@example.com", fromLine1!.EnvelopeSender);
            Assert.IsNotNull(fromLine1.Timestamp);
            Assert.AreEqual(2018, fromLine1.Timestamp.Value.Year);

            reader.ReadMessage();
            MboxFromLine? fromLine2 = reader.CurrentFromLine;
            Assert.IsNotNull(fromLine2);
            Assert.AreEqual("sender2@example.com", fromLine2!.EnvelopeSender);
        }

        [TestMethod]
        public void ReadMboxoSampleFile_LoadsCorrectly()
        {
            byte[] mbox = LoadEmbeddedResource("DRIT.Mail.Rfc.Mbox.UnitTest.TestFiles.mboxo-sample.mbox");

            using var ms = new MemoryStream(mbox);
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.AreEqual("mboxo sample", message!.Subject);
            Assert.IsTrue(message.TextBody!.Contains("From someone in the body"), "mboxo >From should unquote");
            Assert.IsTrue(message.TextBody.Contains(">Not a From line"), "Non-From >line preserved");
        }

        [TestMethod]
        public void ReadMboxrdSampleFile_LoadsCorrectly()
        {
            byte[] mbox = LoadEmbeddedResource("DRIT.Mail.Rfc.Mbox.UnitTest.TestFiles.mboxrd-sample.mbox");

            using var ms = new MemoryStream(mbox);
            using var reader = new MboxReader(ms);

            MimeMessage? message = reader.ReadMessage();

            Assert.IsNotNull(message);
            Assert.AreEqual("mboxrd sample", message!.Subject);
            Assert.IsTrue(message.TextBody!.Contains("From someone in the body"), "mboxrd >From unquotes to From");
            Assert.IsTrue(message.TextBody.Contains(">From double-quoted"), "mboxrd >>From unquotes to >From");
            Assert.IsTrue(message.TextBody.Contains(">Not a From line"), "Non-From >line preserved");
        }

        [TestMethod]
        public void ReadMboxcl2SampleFile_LoadsTwoMessages()
        {
            byte[] mbox = LoadEmbeddedResource("DRIT.Mail.Rfc.Mbox.UnitTest.TestFiles.mboxcl2-sample.mbox");

            using var ms = new MemoryStream(mbox);
            using var reader = new MboxReader(ms);

            MimeMessage? msg1 = reader.ReadMessage();
            MimeMessage? msg2 = reader.ReadMessage();

            Assert.IsNotNull(msg1);
            Assert.AreEqual("mboxcl2 sample", msg1!.Subject);

            Assert.IsNotNull(msg2);
            Assert.AreEqual("second message", msg2!.Subject);
            Assert.IsTrue(msg2.TextBody!.Contains("Second message body"));
        }

        [TestMethod]
        public void ReadMboxcl_ContentLengthZero_EmptyBody()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: empty body\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "Content-Length: 0\r\n" +
                          "\r\n" +
                          "From sender2@example.com Thu Feb 22 17:40:00 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender2@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: second\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Second body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? msg1 = reader.ReadMessage();
            MimeMessage? msg2 = reader.ReadMessage();

            Assert.IsNotNull(msg1);
            Assert.AreEqual("empty body", msg1!.Subject);

            Assert.IsNotNull(msg2);
            Assert.AreEqual("second", msg2!.Subject);
            Assert.IsTrue(msg2.TextBody!.Contains("Second body"));
        }

        [TestMethod]
        public void ReadMboxcl_ContentLengthCaseInsensitive_Parsed()
        {
            string body = "Body\r\n";
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: case test\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "content-length: " + body.Length + "\r\n" +
                          "\r\n" +
                          body +
                          "From sender2@example.com Thu Feb 22 17:40:00 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender2@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: second\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Second body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            using var reader = new MboxReader(ms);

            MimeMessage? msg1 = reader.ReadMessage();
            MimeMessage? msg2 = reader.ReadMessage();

            Assert.IsNotNull(msg1);
            Assert.AreEqual("case test", msg1!.Subject);

            Assert.IsNotNull(msg2);
            Assert.AreEqual("second", msg2!.Subject);
        }

        private static byte[] LoadEmbeddedResource(string name)
        {
            var assembly = Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream(name);
            if (stream == null)
            {
                throw new InvalidOperationException("Embedded resource not found: " + name);
            }

            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return ms.ToArray();
        }
    }
}