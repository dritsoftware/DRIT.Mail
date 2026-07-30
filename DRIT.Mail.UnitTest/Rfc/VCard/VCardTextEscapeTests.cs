namespace DRIT.Mail.Rfc.VCard.UnitTest
{
    using DRIT.Mail.Rfc.VCard.Parsing;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class VCardTextEscapeTests
    {
        [TestMethod]
        public void EscapeComma()
        {
            Assert.AreEqual("a\\,b", VCardTextEncoder.Escape("a,b"));
        }

        [TestMethod]
        public void EscapeSemicolon()
        {
            Assert.AreEqual("a\\;b", VCardTextEncoder.Escape("a;b"));
        }

        [TestMethod]
        public void EscapeBackslash()
        {
            Assert.AreEqual("a\\\\b", VCardTextEncoder.Escape("a\\b"));
        }

        [TestMethod]
        public void EscapeNewline()
        {
            Assert.AreEqual("a\\nb", VCardTextEncoder.Escape("a\nb"));
        }

        [TestMethod]
        public void EscapeCarriageReturnIsDropped()
        {
            Assert.AreEqual("a\\nb", VCardTextEncoder.Escape("a\r\nb"));
        }

        [TestMethod]
        public void UnescapeComma()
        {
            Assert.AreEqual("a,b", VCardTextDecoder.Unescape("a\\,b"));
        }

        [TestMethod]
        public void UnescapeSemicolon()
        {
            Assert.AreEqual("a;b", VCardTextDecoder.Unescape("a\\;b"));
        }

        [TestMethod]
        public void UnescapeBackslash()
        {
            Assert.AreEqual("a\\b", VCardTextDecoder.Unescape("a\\\\b"));
        }

        [TestMethod]
        public void UnescapeLowercaseN()
        {
            Assert.AreEqual("a\nb", VCardTextDecoder.Unescape("a\\nb"));
        }

        [TestMethod]
        public void UnescapeUppercaseN()
        {
            Assert.AreEqual("a\nb", VCardTextDecoder.Unescape("a\\Nb"));
        }

        [TestMethod]
        public void RoundTripPreservesText()
        {
            string text = "Hello, World; with \\ backslash and\nnewline";
            string escaped = VCardTextEncoder.Escape(text);
            string unescaped = VCardTextDecoder.Unescape(escaped);
            Assert.AreEqual(text, unescaped);
        }

        [TestMethod]
        public void EscapeNullReturnsEmpty()
        {
            Assert.AreEqual(string.Empty, VCardTextEncoder.Escape(null!));
        }

        [TestMethod]
        public void UnescapeNullReturnsEmpty()
        {
            Assert.AreEqual(string.Empty, VCardTextDecoder.Unescape(null!));
        }
    }
}