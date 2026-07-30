namespace DRIT.Mail.Rfc.Imap.UnitTest.Encoding
{
    using DRIT.Mail.Rfc.Imap.Encoding;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ModifiedUtf7Tests
    {
        [TestMethod]
        public void Encode_AsciiString_Unchanged()
        {
            Assert.AreEqual("INBOX", ModifiedUtf7.Encode("INBOX"));
            Assert.AreEqual("Sent.Items", ModifiedUtf7.Encode("Sent.Items"));
        }

        [TestMethod]
        public void Encode_Ampersand_EncodedAsAmpDash()
        {
            Assert.AreEqual("&-", ModifiedUtf7.Encode("&"));
            Assert.AreEqual("A&-B", ModifiedUtf7.Encode("A&B"));
        }

        [TestMethod]
        public void Decode_AmpDash_DecodesToAmpersand()
        {
            Assert.AreEqual("&", ModifiedUtf7.Decode("&-"));
            Assert.AreEqual("A&B", ModifiedUtf7.Decode("A&-B"));
        }

        [TestMethod]
        public void Encode_JapaneseChars_ProducesCorrectBase64()
        {
            Assert.AreEqual("&ZeVnLIqe-", ModifiedUtf7.Encode("日本語"));
        }

        [TestMethod]
        public void Decode_JapaneseBase64_DecodesCorrectly()
        {
            Assert.AreEqual("日本語", ModifiedUtf7.Decode("&ZeVnLIqe-"));
        }

        [TestMethod]
        public void Encode_EAccent_ProducesCorrectBase64()
        {
            Assert.AreEqual("&AOk-", ModifiedUtf7.Encode("é"));
        }

        [TestMethod]
        public void Decode_EAccentBase64_DecodesCorrectly()
        {
            Assert.AreEqual("é", ModifiedUtf7.Decode("&AOk-"));
        }

        [TestMethod]
        public void RoundTrip_MixedAsciiAndUnicode()
        {
            string input = "Test/日本語/Folder";
            string encoded = ModifiedUtf7.Encode(input);
            string decoded = ModifiedUtf7.Decode(encoded);
            Assert.AreEqual(input, decoded);
        }

        [TestMethod]
        public void RoundTrip_AmpersandAndUnicode()
        {
            string input = "A&Bé";
            string encoded = ModifiedUtf7.Encode(input);
            string decoded = ModifiedUtf7.Decode(encoded);
            Assert.AreEqual(input, decoded);
        }

        [TestMethod]
        public void Encode_EmptyString_ReturnsEmpty()
        {
            Assert.AreEqual(string.Empty, ModifiedUtf7.Encode(string.Empty));
        }

        [TestMethod]
        public void Decode_EmptyString_ReturnsEmpty()
        {
            Assert.AreEqual(string.Empty, ModifiedUtf7.Decode(string.Empty));
        }

        [TestMethod]
        public void Decode_PureAscii_Unchanged()
        {
            Assert.AreEqual("INBOX", ModifiedUtf7.Decode("INBOX"));
        }

        [TestMethod]
        public void RoundTrip_MultipleUnicodeSegments()
        {
            string input = "é日本語ö";
            string encoded = ModifiedUtf7.Encode(input);
            string decoded = ModifiedUtf7.Decode(encoded);
            Assert.AreEqual(input, decoded);
        }
    }
}