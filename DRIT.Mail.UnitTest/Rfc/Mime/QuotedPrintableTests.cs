namespace DRIT.Mail.Rfc.Mime.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Shared;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class QuotedPrintableTests
    {
        [TestMethod]
        public void EncodeDecodeAsciiRoundTrip()
        {
            byte[] data = Encoding.ASCII.GetBytes("Hello, World!");
            string encoded = QuotedPrintable.Encode(data);
            byte[] decoded = QuotedPrintable.Decode(encoded);
            CollectionAssert.AreEqual(data, decoded);
        }

        [TestMethod]
        public void EncodeNonAscii()
        {
            byte[] data = { 0xC3, 0xA9 }; // é in UTF-8
            string encoded = QuotedPrintable.Encode(data);
            Assert.IsTrue(encoded.Contains("=C3=A9"), "Expected =C3=A9 in encoded output: " + encoded);
            byte[] decoded = QuotedPrintable.Decode(encoded);
            CollectionAssert.AreEqual(data, decoded);
        }

        [TestMethod]
        public void DecodeSoftLineBreak()
        {
            string encoded = "Hello=\r\nWorld";
            byte[] decoded = QuotedPrintable.Decode(encoded);
            string result = Encoding.ASCII.GetString(decoded);
            Assert.AreEqual("HelloWorld", result);
        }

        [TestMethod]
        public void DecodeHexEscape()
        {
            string encoded = "=41=42=43";
            byte[] decoded = QuotedPrintable.Decode(encoded);
            string result = Encoding.ASCII.GetString(decoded);
            Assert.AreEqual("ABC", result);
        }

        [TestMethod]
        public void EncodeEqualsSign()
        {
            byte[] data = Encoding.ASCII.GetBytes("x=y");
            string encoded = QuotedPrintable.Encode(data);
            Assert.IsTrue(encoded.Contains("=3D"), "Expected =3D in encoded output");
        }
    }
}