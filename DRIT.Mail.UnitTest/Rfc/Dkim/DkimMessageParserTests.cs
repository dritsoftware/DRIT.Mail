namespace DRIT.Mail.Rfc.Dkim.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Dkim;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class DkimMessageParserTests
    {
        [TestMethod]
        public void Parse_SplitsHeadersFromBody()
        {
            byte[] message = Encoding.ASCII.GetBytes("From: a@b.com\r\nTo: c@d.com\r\nSubject: Test\r\n\r\nHello body\r\n");

            DkimParsedMessage parsed = DkimMessageParser.Parse(message);

            Assert.AreEqual(3, parsed.Headers.Count);
            Assert.AreEqual("From", parsed.Headers[0].Name);
            Assert.AreEqual("To", parsed.Headers[1].Name);
            Assert.AreEqual("Subject", parsed.Headers[2].Name);
            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("Hello body\r\n"), parsed.Body);
        }

        [TestMethod]
        public void Parse_PreservesHeaderRawBytes()
        {
            byte[] message = Encoding.ASCII.GetBytes("From: a@b.com\r\n\r\nbody");

            DkimParsedMessage parsed = DkimMessageParser.Parse(message);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("From: a@b.com\r\n"), parsed.Headers[0].RawBytes);
        }

        [TestMethod]
        public void Parse_UnfoldsFoldedHeader_KeepsRawBytes()
        {
            byte[] message = Encoding.ASCII.GetBytes("Subject: Hello\r\n World\r\n\r\nbody");

            DkimParsedMessage parsed = DkimMessageParser.Parse(message);

            Assert.AreEqual(1, parsed.Headers.Count);
            Assert.AreEqual("Subject", parsed.Headers[0].Name);
            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("Subject: Hello\r\n World\r\n"), parsed.Headers[0].RawBytes);
        }

        [TestMethod]
        public void Parse_EmptyBody_ReturnsEmptyArray()
        {
            byte[] message = Encoding.ASCII.GetBytes("From: a@b.com\r\n\r\n");

            DkimParsedMessage parsed = DkimMessageParser.Parse(message);

            CollectionAssert.AreEqual(Array.Empty<byte>(), parsed.Body);
        }

        [TestMethod]
        public void Parse_NoBodySeparator_EntireMessageIsHeaders()
        {
            byte[] message = Encoding.ASCII.GetBytes("From: a@b.com\r\nTo: b@c.com\r\n");

            DkimParsedMessage parsed = DkimMessageParser.Parse(message);

            Assert.AreEqual(2, parsed.Headers.Count);
            CollectionAssert.AreEqual(Array.Empty<byte>(), parsed.Body);
        }

        [TestMethod]
        public void Parse_EmptyMessage_ReturnsEmptyHeadersAndBody()
        {
            DkimParsedMessage parsed = DkimMessageParser.Parse(Array.Empty<byte>());

            Assert.AreEqual(0, parsed.Headers.Count);
            CollectionAssert.AreEqual(Array.Empty<byte>(), parsed.Body);
        }

        [TestMethod]
        public void Parse_ExtractsHeaderNameWithoutWhitespace()
        {
            byte[] message = Encoding.ASCII.GetBytes("From : a@b.com\r\n\r\nbody");

            DkimParsedMessage parsed = DkimMessageParser.Parse(message);

            Assert.AreEqual("From", parsed.Headers[0].Name);
        }

        [TestMethod]
        public void Parse_MultipleHeaders_AllExtractedInOrder()
        {
            byte[] message = Encoding.ASCII.GetBytes(
                "From: a@b.com\r\n" +
                "To: c@d.com\r\n" +
                "Subject: Test\r\n" +
                "Date: Fri, 19 Jul 2026 12:00:00 +0000\r\n" +
                "\r\n" +
                "Body line 1\r\n" +
                "Body line 2\r\n");

            DkimParsedMessage parsed = DkimMessageParser.Parse(message);

            Assert.AreEqual(4, parsed.Headers.Count);
            Assert.AreEqual("From", parsed.Headers[0].Name);
            Assert.AreEqual("To", parsed.Headers[1].Name);
            Assert.AreEqual("Subject", parsed.Headers[2].Name);
            Assert.AreEqual("Date", parsed.Headers[3].Name);
        }
    }
}