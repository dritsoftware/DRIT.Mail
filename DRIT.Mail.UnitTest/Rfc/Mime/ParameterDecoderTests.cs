namespace DRIT.Mail.Rfc.Mime.UnitTest
{
    using System.Collections.Generic;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Mime.Encodings;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ParameterDecoderTests
    {
        [TestMethod]
        public void DecodeExtendedValue()
        {
            var parameters = new List<MimeHeaderParameter>
            {
                new MimeHeaderParameter("filename*", "utf-8''Hello%20World"),
            };

            var decoded = ParameterDecoder.Decode(parameters);
            Assert.IsTrue(decoded.ContainsKey("filename"));
            Assert.AreEqual("Hello World", decoded["filename"]);
        }

        [TestMethod]
        public void DecodeContinuation()
        {
            var parameters = new List<MimeHeaderParameter>
            {
                new MimeHeaderParameter("filename*0", "Part1"),
                new MimeHeaderParameter("filename*1", "Part2"),
            };

            var decoded = ParameterDecoder.Decode(parameters);
            Assert.IsTrue(decoded.ContainsKey("filename"));
            Assert.AreEqual("Part1Part2", decoded["filename"]);
        }

        [TestMethod]
        public void DecodeNonExtendedParameter()
        {
            var parameters = new List<MimeHeaderParameter>
            {
                new MimeHeaderParameter("charset", "utf-8"),
            };

            var decoded = ParameterDecoder.Decode(parameters);
            Assert.AreEqual("utf-8", decoded["charset"]);
        }

        [TestMethod]
        public void DecodeExtendedWithLanguage()
        {
            var parameters = new List<MimeHeaderParameter>
            {
                new MimeHeaderParameter("filename*", "utf-8'en'Hello"),
            };

            var decoded = ParameterDecoder.Decode(parameters);
            Assert.AreEqual("Hello", decoded["filename"]);
        }
    }
}