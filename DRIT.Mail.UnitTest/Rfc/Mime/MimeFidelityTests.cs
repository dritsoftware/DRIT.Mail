namespace DRIT.Mail.Rfc.Mime.UnitTest
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Mime.Encodings;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     What is read from a message and written again: the bytes of 8-bit and binary content, the headers
    ///     (their text, their order), address groups, file names, line ends and the limits of the reader.
    /// </summary>
    [TestClass]
    public class MimeFidelityTests
    {
        private const string Head = "From: Alice <alice@example.com>\r\nTo: Bob <bob@example.net>\r\nSubject: s\r\nDate: Fri, 21 Nov 2025 10:00:00 +0000\r\nMessage-ID: <m@example.com>\r\nMIME-Version: 1.0\r\n";

        [TestMethod]
        public void Write_EightBitUtf8Body_KeepsTheBytes()
        {
            byte[] original = Latin1(Head + "Content-Type: text/plain; charset=utf-8\r\nContent-Transfer-Encoding: 8bit\r\n\r\n") .Concat(Encoding.UTF8.GetBytes("Árvíztűrő tükörfúrógép\r\n")).ToArray();

            byte[] written = RoundTrip(original);

            CollectionAssert.AreEqual(Encoding.UTF8.GetBytes("Árvíztűrő tükörfúrógép\r\n"), Body(written));
        }

        [TestMethod]
        public void Write_BinaryAttachment_KeepsTheBytesAndAddsNothing()
        {
            byte[] content = Enumerable.Range(0, 256).Select(i => (byte)i).ToArray();
            byte[] message = Latin1(Head + "Content-Type: multipart/mixed; boundary=bnd\r\n\r\n--bnd\r\nContent-Type: text/plain\r\n\r\nbody\r\n--bnd\r\nContent-Type: application/octet-stream\r\nContent-Transfer-Encoding: binary\r\n\r\n")
                .Concat(content).Concat(Latin1("\r\n--bnd--\r\n")).ToArray();

            MimeMessage reloaded = MimeMessage.Load(new MemoryStream(RoundTrip(message)));

            CollectionAssert.AreEqual(content, reloaded.Attachments.Single().GetContent());
        }

        [TestMethod]
        public void Write_ForwardedMessageWith8BitBody_KeepsTheBytes()
        {
            string inner = Head + "Content-Type: text/plain; charset=utf-8\r\nContent-Transfer-Encoding: 8bit\r\n\r\nÁrvíztűrő\r\n";
            byte[] message = Latin1(Head + "Content-Type: multipart/mixed; boundary=bnd\r\n\r\n--bnd\r\nContent-Type: text/plain\r\n\r\nsee below\r\n--bnd\r\nContent-Type: message/rfc822\r\n\r\n")
                .Concat(Encoding.UTF8.GetBytes(inner)).Concat(Latin1("\r\n--bnd--\r\n")).ToArray();

            MimeMessage reloaded = MimeMessage.Load(new MemoryStream(RoundTrip(message)));

            var forwarded = (MessagePart)((Multipart)reloaded.Body).Parts[1];
            Assert.AreEqual("Árvíztűrő", forwarded.Message.TextBody!.TrimEnd());
        }

        [TestMethod]
        public void ReadAndWrite_Twice_GivesTheSameBytes()
        {
            byte[] message = Latin1(Head + "Content-Type: multipart/alternative; boundary=bnd\r\n\r\n--bnd\r\nContent-Type: text/plain; charset=us-ascii\r\n\r\nHello\r\n--bnd\r\nContent-Type: text/html; charset=us-ascii\r\n\r\n<p>Hello</p>\r\n--bnd--\r\n");

            byte[] once = RoundTrip(message);
            byte[] twice = RoundTrip(once);

            CollectionAssert.AreEqual(once, twice, "the text parts must not grow by a line end each time");
        }

        [TestMethod]
        public void Read_ReceivedHeader_KeepsTheDateAfterTheSemicolon()
        {
            string text = "Received: from a.example.com by b.example.net; Fri, 21 Nov 2025 10:00:01 +0000\r\nAuthentication-Results: mx.example.net; dkim=pass header.d=example.com\r\n" + Head + "Content-Type: text/plain\r\n\r\nx\r\n";

            MimeMessage message = MimeMessage.Load(new MemoryStream(Latin1(text)));

            Assert.AreEqual("from a.example.com by b.example.net; Fri, 21 Nov 2025 10:00:01 +0000", message.Headers.GetValue("Received"));
            Assert.AreEqual("mx.example.net; dkim=pass header.d=example.com", message.Headers.GetValue("Authentication-Results"));
        }

        [TestMethod]
        public void Write_ReadMessage_KeepsTheOrderOfTheHeadersAndWritesMimeVersion()
        {
            string text = "Received: from a by b; Fri, 21 Nov 2025 10:00:01 +0000\r\nX-First: 1\r\n" + Head + "X-Last: 2\r\nContent-Type: text/plain\r\n\r\nx\r\n";

            string written = Encoding.ASCII.GetString(RoundTrip(Latin1(text)));
            string headers = written.Substring(0, written.IndexOf("\r\n\r\n", StringComparison.Ordinal));
            string[] names = headers.Split(new[] { "\r\n" }, StringSplitOptions.None).Select(l => l.Substring(0, l.IndexOf(':'))).ToArray();

            Assert.AreEqual("Received", names[0]);
            Assert.AreEqual("X-First", names[1]);
            Assert.IsTrue(Array.IndexOf(names, "X-First") < Array.IndexOf(names, "From"));
            Assert.IsTrue(Array.IndexOf(names, "From") < Array.IndexOf(names, "X-Last"));
            Assert.AreEqual(1, names.Count(n => n == "MIME-Version"));
            StringAssert.Contains(written, "Received: from a by b; Fri, 21 Nov 2025 10:00:01 +0000");
        }

        [TestMethod]
        public void Read_AddressGroupFollowedByAMailbox_GivesBoth()
        {
            string text = "From: a@example.com\r\nTo: Team: x@example.com, y@example.com;, z@example.com\r\nContent-Type: text/plain\r\n\r\nx\r\n";

            MimeMessage message = MimeMessage.Load(new MemoryStream(Latin1(text)));

            Assert.AreEqual(2, message.To.Count);
            var group = (GroupAddress)message.To.First();
            Assert.AreEqual("Team", group.Name);
            CollectionAssert.AreEqual(new[] { "x@example.com", "y@example.com" }, group.Members.Select(m => m.Address).ToArray());
            CollectionAssert.AreEqual(new[] { "x@example.com", "y@example.com", "z@example.com" }, message.To.Mailboxes.Select(m => m.Address).ToArray());
        }

        [TestMethod]
        public void Write_AddressGroup_EndsWithTheSemicolon()
        {
            string text = "From: a@example.com\r\nTo: Team: x@example.com, y@example.com;\r\nContent-Type: text/plain\r\n\r\nx\r\n";

            string written = Encoding.ASCII.GetString(RoundTrip(Latin1(text)));

            StringAssert.Contains(written, "To: Team: x@example.com, y@example.com;\r\n");
        }

        [DataTestMethod]
        [DataRow("Árvíztűrő.txt")]
        [DataRow("日本語のファイル名.pdf")]
        [DataRow("a very long file name with accents áéíóöőúüű and more and more text to need continuations 1234567890.docx")]
        [DataRow("say \"hello\" \\ backslash.txt")]
        [DataRow("with;semicolon, comma=equals.txt")]
        public void Write_FileName_SurvivesAReadOfTheWrittenMessage(string fileName)
        {
            MimeMessage message = new MimeMessageBuilder()
                .From(new MailboxAddress("a@example.com")).To(new MailboxAddress("b@example.com")).Subject("s")
                .TextBody("x").Attachment(fileName, new byte[] { 1, 2, 3 }).Build();

            byte[] written = Write(message);
            MimeMessage reloaded = MimeMessage.Load(new MemoryStream(written));

            Assert.AreEqual(fileName, reloaded.Attachments.Single().FileName);
            Assert.IsFalse(written.Any(b => b > 127), "the header is ASCII");
        }

        [TestMethod]
        public void Write_NonAsciiFileName_UsesRfc2231()
        {
            MimeMessage message = new MimeMessageBuilder()
                .From(new MailboxAddress("a@example.com")).To(new MailboxAddress("b@example.com")).Subject("s")
                .TextBody("x").Attachment("Árvíz.txt", new byte[] { 1 }).Build();

            string written = Encoding.ASCII.GetString(Write(message));

            StringAssert.Contains(written, "filename*=utf-8''%C3%81rv%C3%ADz.txt");
        }

        [TestMethod]
        public void Write_TextWithBareLineFeeds_WritesCrlf()
        {
            MimeMessage message = new MimeMessageBuilder()
                .From(new MailboxAddress("a@example.com")).To(new MailboxAddress("b@example.com")).Subject("s")
                .TextBody("one\ntwo\rthree\r\nfour").Build();

            string written = Encoding.ASCII.GetString(Write(message));

            Assert.AreEqual(0, Regex.Matches(written, "(?<!\r)\n").Count, "no bare LF");
            Assert.AreEqual(0, Regex.Matches(written, "\r(?!\n)").Count, "no bare CR");
            StringAssert.Contains(written, "one\r\ntwo\r\nthree\r\nfour");
        }

        [TestMethod]
        public void Write_LongSubjectWithAccents_UsesEncodedWordsOfAtMost75CharactersAndFoldsOnlyAtSpaces()
        {
            string subject = string.Concat(Enumerable.Repeat("Árvíztűrő tükörfúrógép ", 8)).Trim();
            MimeMessage message = new MimeMessageBuilder()
                .From(new MailboxAddress("a@example.com")).To(new MailboxAddress("b@example.com")).Subject(subject).TextBody("x").Build();

            string written = Encoding.ASCII.GetString(Write(message));
            string header = Regex.Match(written, @"Subject:[^\r\n]*(\r\n[ \t][^\r\n]*)*").Value;

            foreach (Match word in Regex.Matches(header, @"=\?[^?]+\?[BQ]\?[^?]*\?="))
            {
                Assert.IsTrue(word.Length <= 75, "encoded word of " + word.Length + " characters");
            }

            foreach (string line in header.Split(new[] { "\r\n" }, StringSplitOptions.None))
            {
                Assert.IsTrue(line.Length <= 78, "line of " + line.Length + " characters");
            }

            Assert.AreEqual(subject, MimeMessage.Load(new MemoryStream(Write(message))).Subject);
        }

        [TestMethod]
        public void Write_LongHeaderValue_FoldsWithoutChangingTheText()
        {
            string value = string.Join(" ", Enumerable.Range(0, 60).Select(i => "word" + i));
            MimeMessage message = new MimeMessageBuilder()
                .From(new MailboxAddress("a@example.com")).To(new MailboxAddress("b@example.com")).Subject("s")
                .TextBody("x").Header("X-Long", value).Build();

            MimeMessage reloaded = MimeMessage.Load(new MemoryStream(Write(message)));

            Assert.AreEqual(value, reloaded.Headers.GetValue("X-Long"));
        }

        [TestMethod]
        public void Write_LongTokenInAHeader_IsNotCut()
        {
            string token = new string('a', 200);
            MimeMessage message = new MimeMessageBuilder()
                .From(new MailboxAddress("a@example.com")).To(new MailboxAddress("b@example.com")).Subject("s")
                .TextBody("x").Header("X-Long", "start " + token + " end").Build();

            MimeMessage reloaded = MimeMessage.Load(new MemoryStream(Write(message)));

            Assert.AreEqual("start " + token + " end", reloaded.Headers.GetValue("X-Long"));
        }

        [TestMethod]
        public void Read_RawUtf8Subject_IsDecoded()
        {
            byte[] message = Encoding.UTF8.GetBytes("From: a@example.com\r\nSubject: Árvíztűrő\r\nContent-Type: text/plain\r\n\r\nx\r\n");

            Assert.AreEqual("Árvíztűrő", MimeMessage.Load(new MemoryStream(message)).Subject);
        }

        [TestMethod]
        public void Read_RawSubjectInAWindowsCodePage_IsDecoded()
        {
            byte[] message = Encoding.GetEncoding(1252).GetBytes("From: a@example.com\r\nSubject: Café “quoted”\r\nContent-Type: text/plain\r\n\r\nx\r\n");

            Assert.AreEqual("Café “quoted”", MimeMessage.Load(new MemoryStream(message)).Subject);
        }

        [TestMethod]
        public void Decode_FileNameContinuationCutInsideACharacter_GivesTheCharacter()
        {
            // "Á" is %C3%81, the two octets are in two segments
            var parameters = new[]
            {
                new MimeHeaderParameter("filename*0*", "utf-8''%C3"),
                new MimeHeaderParameter("filename*1*", "%81bc.txt"),
            };

            Assert.AreEqual("Ábc.txt", ParameterDecoder.Decode(parameters)["filename"]);
        }

        [TestMethod]
        public void Read_ManyLevelsOfMultipart_KeepsTheDeepContentAsBytesAndIsFast()
        {
            const int depth = 3000;
            var sb = new StringBuilder(Head);
            for (int i = 0; i < depth; i++)
            {
                sb.Append("Content-Type: multipart/mixed; boundary=\"b").Append(i).Append("\"\r\n\r\n--b").Append(i).Append("\r\n");
            }

            sb.Append("Content-Type: text/plain\r\n\r\ndeep\r\n");
            for (int i = depth - 1; i >= 0; i--)
            {
                sb.Append("--b").Append(i).Append("--\r\n");
            }

            var watch = System.Diagnostics.Stopwatch.StartNew();
            MimeMessage message = MimeMessage.Load(new MemoryStream(Latin1(sb.ToString())));
            byte[] written = Write(message);

            Assert.IsTrue(watch.ElapsedMilliseconds < 5000, "took " + watch.ElapsedMilliseconds + " ms");
            Assert.IsTrue(Encoding.ASCII.GetString(written).Contains("deep"), "the deep text is not lost");
        }

        [TestMethod]
        public void Read_ManyLevelsOfForwardedMessages_StopsAtTheLimitAndKeepsTheRest()
        {
            const int depth = 2000;
            var sb = new StringBuilder();
            for (int i = 0; i < depth; i++)
            {
                sb.Append(Head).Append("Content-Type: message/rfc822\r\n\r\n");
            }

            sb.Append(Head).Append("Content-Type: text/plain\r\n\r\ndeep\r\n");

            var watch = System.Diagnostics.Stopwatch.StartNew();
            MimeMessage message = MimeMessage.Load(new MemoryStream(Latin1(sb.ToString())));

            Assert.IsTrue(watch.ElapsedMilliseconds < 5000, "took " + watch.ElapsedMilliseconds + " ms");
            Assert.IsTrue(Encoding.ASCII.GetString(Write(message)).Contains("deep"));
        }

        [TestMethod]
        public void Read_MultipartWithoutBoundaryParameter_UsesTheBoundaryOfTheBody()
        {
            string text = Head + "Content-Type: multipart/mixed\r\n\r\n--xyz\r\nContent-Type: text/plain\r\n\r\nfirst\r\n--xyz\r\nContent-Type: text/plain\r\n\r\nsecond\r\n--xyz--\r\n";

            MimeMessage message = MimeMessage.Load(new MemoryStream(Latin1(text)));

            var multipart = (Multipart)message.Body;
            Assert.AreEqual(2, multipart.Parts.Count);
            Assert.AreEqual("first", message.TextBody!.TrimEnd());
        }

        [TestMethod]
        public void Read_MultipartWithoutAnyDelimiter_KeepsTheBody()
        {
            string text = Head + "Content-Type: multipart/mixed; boundary=\"nothere\"\r\n\r\nThe text of the message.\r\n";

            MimeMessage message = MimeMessage.Load(new MemoryStream(Latin1(text)));

            Assert.IsInstanceOfType(message.Body, typeof(MimePart));
            StringAssert.Contains(Encoding.ASCII.GetString(((MimePart)message.Body).GetContent()), "The text of the message.");
            StringAssert.Contains(Encoding.ASCII.GetString(Write(message)), "The text of the message.");
        }

        private static byte[] Latin1(string text)
        {
            return Encoding.GetEncoding(28591).GetBytes(text);
        }

        private static byte[] Write(MimeMessage message)
        {
            using (var memory = new MemoryStream())
            {
                message.Write(memory);
                return memory.ToArray();
            }
        }

        private static byte[] RoundTrip(byte[] message)
        {
            return Write(MimeMessage.Load(new MemoryStream(message)));
        }

        private static byte[] Body(byte[] message)
        {
            string text = Encoding.GetEncoding(28591).GetString(message);
            int split = text.IndexOf("\r\n\r\n", StringComparison.Ordinal) + 4;
            return message.Skip(split).ToArray();
        }
    }
}
