namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpReplyReaderTests
    {
        [TestMethod]
        public void ReadReply_SingleLine_ReturnsCorrectResponse()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("250 OK");

            SmtpResponse response = SmtpReplyReader.ReadReply(transport);

            Assert.AreEqual(250, response.Code);
            Assert.AreEqual("OK", response.Text);
            Assert.AreEqual(1, response.Lines.Count);
            Assert.AreEqual("OK", response.Lines[0]);
            Assert.IsTrue(response.IsPositive);
        }

        [TestMethod]
        public void ReadReply_MultiLineReply_AssemblesLines()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("250-mock.example.com");
            transport.EnqueueResponseLine("250-PIPELINING");
            transport.EnqueueResponseLine("250 SIZE 10485760");

            SmtpResponse response = SmtpReplyReader.ReadReply(transport);

            Assert.AreEqual(250, response.Code);
            Assert.AreEqual(3, response.Lines.Count);
            Assert.AreEqual("mock.example.com", response.Lines[0]);
            Assert.AreEqual("PIPELINING", response.Lines[1]);
            Assert.AreEqual("SIZE 10485760", response.Lines[2]);
            Assert.AreEqual("mock.example.com PIPELINING SIZE 10485760", response.Text);
        }

        [TestMethod]
        public void ReadReply_EnhancedStatusCode_ParsedCorrectly()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("250 2.1.0 OK");

            SmtpResponse response = SmtpReplyReader.ReadReply(transport);

            Assert.AreEqual("2.1.0", response.EnhancedStatusCode);
        }

        [TestMethod]
        public void ReadReply_EnhancedStatusCode_Null_WhenNotPresent()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("250 OK");

            SmtpResponse response = SmtpReplyReader.ReadReply(transport);

            Assert.IsNull(response.EnhancedStatusCode);
        }

        [TestMethod]
        public void ReadReply_Throws_WhenConnectionClosed()
        {
            var transport = new InMemorySmtpTransport();
            // Don't enqueue any responses — ReadLine returns null → SmtpProtocolException.

            Assert.ThrowsException<SmtpProtocolException>(() =>
                SmtpReplyReader.ReadReply(transport));
        }

        [TestMethod]
        public void ReadReply_Throws_WhenLineTooShort()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("22");

            Assert.ThrowsException<SmtpProtocolException>(() =>
                SmtpReplyReader.ReadReply(transport));
        }

        [TestMethod]
        public void ReadReply_Throws_WhenCodeIsNotNumeric()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("ABC text");

            Assert.ThrowsException<SmtpProtocolException>(() =>
                SmtpReplyReader.ReadReply(transport));
        }

        [TestMethod]
        public void ReadReply_Throws_WhenSeparatorIsInvalid()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("250*OK");

            Assert.ThrowsException<SmtpProtocolException>(() =>
                SmtpReplyReader.ReadReply(transport));
        }

        [TestMethod]
        public void ReadReply_421Response_IsTransientNegative()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("421 Service not available, closing");

            SmtpResponse response = SmtpReplyReader.ReadReply(transport);

            Assert.AreEqual(421, response.Code);
            Assert.IsTrue(response.IsTransientNegative);
            Assert.IsTrue(response.IsNegative);
            Assert.IsFalse(response.IsPositive);
        }

        [TestMethod]
        public void ReadReply_MultiLineEnhancedStatusCode_ParsedFromFirstLine()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("250-2.1.0 sender OK");
            transport.EnqueueResponseLine("250 2.1.5 recipient OK");

            SmtpResponse response = SmtpReplyReader.ReadReply(transport);

            Assert.AreEqual("2.1.0", response.EnhancedStatusCode);
        }
    }
}