namespace DRIT.Mail.Rfc.Mime.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Mime.Encodings;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class EncodedWordTests
    {
        [TestMethod]
        public void DecodeBase64Utf8()
        {
            // =?utf-8?B?SGVsbG8=?= decodes to "Hello"
            string result = EncodedWordDecoder.Decode("=?utf-8?B?SGVsbG8=?=");
            Assert.AreEqual("Hello", result);
        }

        [TestMethod]
        public void DecodeQEncoding()
        {
            // =?utf-8?Q?Hello_World?= decodes to "Hello World"
            string result = EncodedWordDecoder.Decode("=?utf-8?Q?Hello_World?=");
            Assert.AreEqual("Hello World", result);
        }

        [TestMethod]
        public void DecodeNonAscii()
        {
            // "héllo" in UTF-8 base64
            byte[] bytes = Encoding.UTF8.GetBytes("héllo");
            string b64 = Convert.ToBase64String(bytes);
            string encoded = "=?utf-8?B?" + b64 + "?=";
            string result = EncodedWordDecoder.Decode(encoded);
            Assert.AreEqual("héllo", result);
        }

        [TestMethod]
        public void DecodeAdjacentEncodedWords()
        {
            // Two adjacent encoded words separated by whitespace should concatenate
            string part1 = "=?utf-8?B?SGVsbG8=?=";
            string part2 = "=?utf-8?B?V29ybGQ=?=";
            string result = EncodedWordDecoder.Decode(part1 + " " + part2);
            Assert.AreEqual("HelloWorld", result);
        }

        [TestMethod]
        public void DecodePlainTextPassthrough()
        {
            string result = EncodedWordDecoder.Decode("Plain text");
            Assert.AreEqual("Plain text", result);
        }

        [TestMethod]
        public void EncodeNonAsciiText()
        {
            string encoded = EncodedWordEncoder.Encode("héllo");
            Assert.IsTrue(encoded.StartsWith("=?utf-8?B?"), "Expected Base64 encoded word: " + encoded);
            string decoded = EncodedWordDecoder.Decode(encoded);
            Assert.AreEqual("héllo", decoded);
        }

        [TestMethod]
        public void EncodeAsciiPassthrough()
        {
            string result = EncodedWordEncoder.Encode("Hello");
            Assert.AreEqual("Hello", result);
        }
    }
}