namespace DRIT.Mail.Rfc.Mime.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Mime.Encodings;
    using DRIT.Mail.Rfc.Mime.Parsing;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Base64Tests
    {
        [TestMethod]
        public void EncodeDecodeRoundTrip()
        {
            byte[] data = Encoding.UTF8.GetBytes("Hello, World!");
            string encoded = Shared.Base64.Encode(data);
            byte[] decoded = Shared.Base64.Decode(encoded);
            CollectionAssert.AreEqual(data, decoded);
        }

        [TestMethod]
        public void DecodeWithWhitespace()
        {
            byte[] data = Encoding.UTF8.GetBytes("Hello, World!");
            string encoded = Shared.Base64.Encode(data);
            string withWhitespace = encoded.Substring(0, 4) + "\r\n" + encoded.Substring(4);
            byte[] decoded = Shared.Base64.Decode(withWhitespace);
            CollectionAssert.AreEqual(data, decoded);
        }

        [TestMethod]
        public void DecodeEmptyString()
        {
            byte[] decoded = Shared.Base64.Decode(string.Empty);
            Assert.AreEqual(0, decoded.Length);
        }

        [TestMethod]
        public void EncodeBinaryData()
        {
            byte[] data = { 0x00, 0x01, 0x02, 0xFF, 0xFE, 0xFD };
            string encoded = Shared.Base64.Encode(data);
            byte[] decoded = Shared.Base64.Decode(encoded);
            CollectionAssert.AreEqual(data, decoded);
        }
    }
}