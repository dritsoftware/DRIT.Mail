namespace DRIT.Mail.Rfc.Pop3.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Net.UnitTest.Transport;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Pop3ReplyReaderTests
    {
        [TestMethod]
        public void ReadReply_ParsesOkResponse()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("+OK POP3 ready");

            Pop3Response response = Pop3ReplyReader.ReadReply(transport);

            Assert.IsTrue(response.Success);
            Assert.AreEqual("POP3 ready", response.Text);
        }

        [TestMethod]
        public void ReadReply_ParsesErrResponse()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("-ERR invalid");

            Pop3Response response = Pop3ReplyReader.ReadReply(transport);

            Assert.IsFalse(response.Success);
            Assert.AreEqual("invalid", response.Text);
        }

        [TestMethod]
        public void ReadReply_ParsesOkWithNoText()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("+OK");

            Pop3Response response = Pop3ReplyReader.ReadReply(transport);

            Assert.IsTrue(response.Success);
            Assert.AreEqual(string.Empty, response.Text);
        }

        [TestMethod]
        public void ReadReply_ThrowsOnNullLine()
        {
            var transport = new InMemoryTextTransport();

            Assert.ThrowsException<Pop3ProtocolException>(() =>
                Pop3ReplyReader.ReadReply(transport));
        }

        [TestMethod]
        public void ReadReply_ThrowsOnMalformedLine()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("GARBAGE");

            Assert.ThrowsException<Pop3ProtocolException>(() =>
                Pop3ReplyReader.ReadReply(transport));
        }

        [TestMethod]
        public void ReadMultiLineReply_ReadsBodyUntilDot()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("+OK list follows");
            transport.EnqueueResponseLine("1 100");
            transport.EnqueueResponseLine("2 200");
            transport.EnqueueResponseLine(".");

            Pop3Response response = Pop3ReplyReader.ReadMultiLineReply(transport);

            Assert.IsTrue(response.Success);
            Assert.AreEqual(2, response.BodyLines.Count);
            Assert.AreEqual("1 100", response.BodyLines[0]);
            Assert.AreEqual("2 200", response.BodyLines[1]);
        }

        [TestMethod]
        public void ReadMultiLineReply_DeDotStuffsBody()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("+OK message follows");
            transport.EnqueueResponseLine("..dot line");
            transport.EnqueueResponseLine("normal line");
            transport.EnqueueResponseLine(".");

            Pop3Response response = Pop3ReplyReader.ReadMultiLineReply(transport);

            Assert.AreEqual(2, response.BodyLines.Count);
            Assert.AreEqual(".dot line", response.BodyLines[0]);
            Assert.AreEqual("normal line", response.BodyLines[1]);
        }

        [TestMethod]
        public void ReadDataReply_ReturnsDeDotStuffedBytes()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("+OK message follows");
            transport.EnqueueResponseLine("header: value");
            transport.EnqueueResponseLine("");
            transport.EnqueueResponseLine("..leading dot");
            transport.EnqueueResponseLine(".");

            byte[] data = Pop3ReplyReader.ReadDataReply(transport);

            string text = Encoding.UTF8.GetString(data);
            Assert.AreEqual("header: value\r\n\r\n.leading dot\r\n", text);
        }

        [TestMethod]
        public void ReadDataReply_ThrowsOnErrStatus()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("-ERR no such message");

            Assert.ThrowsException<Pop3ProtocolException>(() =>
                Pop3ReplyReader.ReadDataReply(transport));
        }

        [TestMethod]
        public void ReadDataReply_ThrowsOnPrematureClose()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("+OK message follows");
            transport.EnqueueResponseLine("some data");

            Assert.ThrowsException<Pop3ProtocolException>(() =>
                Pop3ReplyReader.ReadDataReply(transport));
        }
    }
}