namespace DRIT.Mail.Rfc.Mbox.UnitTest
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Mbox files as other programs write them (Content-Length with LF line ends, the empty line between
    ///     messages) and what the library writes.
    /// </summary>
    [TestClass]
    public class MboxFidelityTests
    {
        private const string Headers = "From: a@example.com\nTo: b@example.net\nSubject: s\nContent-Type: text/plain; charset=us-ascii\n";

        private static MboxMessageCollection Load(string text)
        {
            return MboxMessageCollection.Load(new MemoryStream(Encoding.ASCII.GetBytes(text)));
        }

        private static string ManyLines()
        {
            return string.Concat(Enumerable.Range(0, 200).Select(i => "line " + i + "\n"));
        }

        [TestMethod]
        public void Read_ContentLengthFileWithLfLineEnds_ReadsTheWholeBody()
        {
            string body = ManyLines();
            string file = "From x@example.com Fri Nov 21 10:00:00 2025\n" + Headers + "Content-Length: " + body.Length + "\n\n" + body + "\n"
                + "From y@example.com Fri Nov 21 10:01:00 2025\n" + Headers + "Content-Length: 3\n\nok\n\n";

            MboxMessageCollection messages = Load(file);

            Assert.AreEqual(2, messages.Count);
            Assert.AreEqual(body.Replace("\n", "\r\n"), messages[0].TextBody);
            Assert.AreEqual("ok\r\n", messages[1].TextBody);
        }

        [TestMethod]
        public void Read_ContentLengthFileWithCrlfLineEnds_ReadsTheWholeBody()
        {
            string body = ManyLines().Replace("\n", "\r\n");
            string file = ("From x@example.com Fri Nov 21 10:00:00 2025\n" + Headers + "Content-Length: " + body.Length + "\n\n").Replace("\n", "\r\n") + body + "\r\n"
                + "From y@example.com Fri Nov 21 10:01:00 2025\r\n" + Headers.Replace("\n", "\r\n") + "\r\nsecond\r\n\r\n";

            MboxMessageCollection messages = Load(file);

            Assert.AreEqual(2, messages.Count);
            Assert.AreEqual(body, messages[0].TextBody);
        }

        [TestMethod]
        public void Read_ContentLengthThatIsTooLong_StopsAtTheNextMessage()
        {
            string file = "From x@example.com Fri Nov 21 10:00:00 2025\n" + Headers + "Content-Length: 500\n\nfirst\n\n"
                + "From y@example.com Fri Nov 21 10:01:00 2025\n" + Headers + "\nsecond\n\n";

            MboxMessageCollection messages = Load(file);

            Assert.AreEqual(2, messages.Count);
            Assert.AreEqual("first\r\n", messages[0].TextBody);
            Assert.AreEqual("second\r\n", messages[1].TextBody);
        }

        [TestMethod]
        public void Read_ContentLengthThatIsTooShort_KeepsTheRestOfTheMessage()
        {
            string file = "From x@example.com Fri Nov 21 10:00:00 2025\n" + Headers + "Content-Length: 3\n\nfirst line\nsecond line\n\n"
                + "From y@example.com Fri Nov 21 10:01:00 2025\n" + Headers + "\nnext\n\n";

            MboxMessageCollection messages = Load(file);

            Assert.AreEqual(2, messages.Count);
            StringAssert.Contains(messages[0].TextBody, "second line");
        }

        [TestMethod]
        public void Read_MessageFollowedByTheSeparatorLine_HasNoExtraEmptyLine()
        {
            string file = "From x@example.com Fri Nov 21 10:00:00 2025\n" + Headers + "\none\ntwo\n\n"
                + "From y@example.com Fri Nov 21 10:01:00 2025\n" + Headers + "\nthree\n\n";

            MboxMessageCollection messages = Load(file);

            Assert.AreEqual("one\r\ntwo\r\n", messages[0].TextBody);
            Assert.AreEqual("three\r\n", messages[1].TextBody);
        }

        [TestMethod]
        public void SaveAndLoad_Repeatedly_GivesTheSameBytes()
        {
            MboxMessageCollection messages = Load("From x@example.com Fri Nov 21 10:00:00 2025\n" + Headers + "\nbody one\n\n"
                + "From y@example.com Fri Nov 21 10:01:00 2025\n" + Headers + "\nbody two\n\n");

            byte[] first = Save(messages);
            byte[] second = Save(MboxMessageCollection.Load(new MemoryStream(first)));
            byte[] third = Save(MboxMessageCollection.Load(new MemoryStream(second)));

            CollectionAssert.AreEqual(first, second);
            CollectionAssert.AreEqual(second, third);
        }

        [TestMethod]
        public void Write_FromLine_HasTheTimeInAsctimeForm()
        {
            MimeMessage message = new MimeMessageBuilder()
                .From(new MailboxAddress("a@example.com")).To(new MailboxAddress("b@example.com")).Subject("s")
                .Date(new DateTimeOffset(2025, 11, 21, 10, 0, 5, TimeSpan.Zero)).TextBody("x").Build();
            var messages = new MboxMessageCollection();
            messages.Add(message);

            string text = Encoding.ASCII.GetString(Save(messages));

            Assert.IsTrue(text.StartsWith("From a@example.com Fri Nov 21 10:00:05 2025\r\n"), text.Substring(0, 60));
        }

        private static byte[] Save(MboxMessageCollection messages)
        {
            using (var memory = new MemoryStream())
            {
                messages.Save(memory);
                return memory.ToArray();
            }
        }
    }
}
