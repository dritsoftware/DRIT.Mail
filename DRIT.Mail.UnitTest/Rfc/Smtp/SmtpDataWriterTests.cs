namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Text;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpDataWriterTests
    {
        [TestMethod]
        public void Write_SimpleMessage_NoDotStuffing()
        {
            var transport = new InMemorySmtpTransport();
            byte[] message = Encoding.ASCII.GetBytes("Hello, world!\r\n");

            SmtpDataWriter.Write(transport, message);

            byte[] written = transport.GetWrittenBytes();
            string result = Encoding.ASCII.GetString(written);
            Assert.AreEqual("Hello, world!\r\n.\r\n", result);
        }

        [TestMethod]
        public void Write_LineStartingWithDot_DotStuffingApplied()
        {
            var transport = new InMemorySmtpTransport();
            byte[] message = Encoding.ASCII.GetBytes(".dot-line\r\n");

            SmtpDataWriter.Write(transport, message);

            byte[] written = transport.GetWrittenBytes();
            string result = Encoding.ASCII.GetString(written);
            Assert.AreEqual("..dot-line\r\n.\r\n", result);
        }

        [TestMethod]
        public void Write_LineStartingWithDoubleDot_OnlyFirstDotDoubled()
        {
            var transport = new InMemorySmtpTransport();
            byte[] message = Encoding.ASCII.GetBytes("..dots\r\n");

            SmtpDataWriter.Write(transport, message);

            byte[] written = transport.GetWrittenBytes();
            string result = Encoding.ASCII.GetString(written);
            Assert.AreEqual("...dots\r\n.\r\n", result);
        }

        [TestMethod]
        public void Write_MessageNotEndingWithCrlf_CrlfAdded()
        {
            var transport = new InMemorySmtpTransport();
            byte[] message = Encoding.ASCII.GetBytes("Hello");

            SmtpDataWriter.Write(transport, message);

            byte[] written = transport.GetWrittenBytes();
            string result = Encoding.ASCII.GetString(written);
            Assert.AreEqual("Hello\r\n.\r\n", result);
        }

        [TestMethod]
        public void Write_EmptyMessage_CrlfAndTerminatorWritten()
        {
            var transport = new InMemorySmtpTransport();
            byte[] message = Array.Empty<byte>();

            SmtpDataWriter.Write(transport, message);

            byte[] written = transport.GetWrittenBytes();
            string result = Encoding.ASCII.GetString(written);
            Assert.AreEqual("\r\n.\r\n", result);
        }

        [TestMethod]
        public void Write_MultiLineMessage_DotStuffingPerLine()
        {
            var transport = new InMemorySmtpTransport();
            byte[] message = Encoding.ASCII.GetBytes("Line 1\r\n.dot-line\r\nLine 3\r\n");

            SmtpDataWriter.Write(transport, message);

            byte[] written = transport.GetWrittenBytes();
            string result = Encoding.ASCII.GetString(written);
            Assert.AreEqual("Line 1\r\n..dot-line\r\nLine 3\r\n.\r\n", result);
        }

        [TestMethod]
        public void Write_NullTransport_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                SmtpDataWriter.Write(null!, Encoding.ASCII.GetBytes("test")));
        }

        [TestMethod]
        public void Write_NullMessage_Throws()
        {
            var transport = new InMemorySmtpTransport();
            Assert.ThrowsException<ArgumentNullException>(() =>
                SmtpDataWriter.Write(transport, null!));
        }
    }
}