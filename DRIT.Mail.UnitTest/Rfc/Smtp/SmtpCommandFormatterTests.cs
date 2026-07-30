namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Text;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpCommandFormatterTests
    {
        [TestMethod]
        public void Ehlo_ReturnsCorrectFormat()
        {
            byte[] result = SmtpCommandFormatter.Ehlo("client.example.com");
            Assert.AreEqual("EHLO client.example.com\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void Helo_ReturnsCorrectFormat()
        {
            byte[] result = SmtpCommandFormatter.Helo("client.example.com");
            Assert.AreEqual("HELO client.example.com\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void MailFrom_ReturnsCorrectFormat_WithoutParameters()
        {
            byte[] result = SmtpCommandFormatter.MailFrom("sender@example.com");
            Assert.AreEqual("MAIL FROM:<sender@example.com>\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void MailFrom_ReturnsCorrectFormat_WithParameters()
        {
            byte[] result = SmtpCommandFormatter.MailFrom("sender@example.com", "BODY=8BITMIME");
            Assert.AreEqual("MAIL FROM:<sender@example.com> BODY=8BITMIME\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void MailFrom_ReturnsEmptyAngleBrackets_ForNullSender()
        {
            byte[] result = SmtpCommandFormatter.MailFrom(string.Empty);
            Assert.AreEqual("MAIL FROM:<>\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void RcptTo_ReturnsCorrectFormat()
        {
            byte[] result = SmtpCommandFormatter.RcptTo("recipient@example.com");
            Assert.AreEqual("RCPT TO:<recipient@example.com>\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void Data_ReturnsCorrectFormat()
        {
            byte[] result = SmtpCommandFormatter.Data();
            Assert.AreEqual("DATA\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void Quit_ReturnsCorrectFormat()
        {
            byte[] result = SmtpCommandFormatter.Quit();
            Assert.AreEqual("QUIT\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void Rset_ReturnsCorrectFormat()
        {
            byte[] result = SmtpCommandFormatter.Rset();
            Assert.AreEqual("RSET\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void Noop_ReturnsCorrectFormat()
        {
            byte[] result = SmtpCommandFormatter.Noop();
            Assert.AreEqual("NOOP\r\n", Encoding.ASCII.GetString(result));
        }
    }
}