namespace DRIT.Mail.UnitTest.Conversion
{
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A control character that is part of the text of a header (the ESC of ISO-2022-JP) is kept, in an encoded
    ///     word; a line break is not part of a header value and is written as a space.
    /// </summary>
    [TestClass]
    public class HeaderControlCharacterTests
    {
        private static MimeMessage RoundTrip(MimeMessage message)
        {
            using (var stream = new MemoryStream())
            {
                message.Write(stream);
                string text = Encoding.ASCII.GetString(stream.ToArray());
                Assert.IsFalse(text.Contains("\u001B"), "no raw control character in the written message");
                stream.Position = 0;
                return MimeMessage.Load(stream);
            }
        }

        [TestMethod]
        public void SubjectWithTheEscapeOfIso2022Jp_IsKeptThroughWriteAndRead()
        {
            string subject = "\u001B$B%F%9%H\u001B(B test";
            var message = new MimeMessageBuilder().From(new MailboxAddress("a", "a@example.com")).Subject(subject).TextBody("x").Build();

            Assert.AreEqual(subject, RoundTrip(message).Subject);
        }

        [TestMethod]
        public void DisplayNameWithAControlCharacter_IsKeptThroughWriteAndRead()
        {
            var message = new MimeMessageBuilder().From(new MailboxAddress("Name\u001B(B", "a@example.com")).Subject("s").TextBody("x").Build();

            Assert.AreEqual("Name\u001B(B", System.Linq.Enumerable.First(RoundTrip(message).From.Mailboxes).Name);
        }

        [TestMethod]
        public void SubjectWithALineBreak_IsOneLine()
        {
            var message = new MimeMessageBuilder().From(new MailboxAddress("a", "a@example.com")).Subject("one\r\nBcc: x@example.org").TextBody("x").Build();

            var back = RoundTrip(message);

            Assert.AreEqual("one Bcc: x@example.org", back.Subject);
            Assert.AreEqual(0, back.Bcc.Count);
        }
    }
}
