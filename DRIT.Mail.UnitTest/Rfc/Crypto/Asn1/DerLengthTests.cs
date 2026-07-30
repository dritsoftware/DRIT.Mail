namespace DRIT.Mail.Rfc.Crypto.UnitTest.Asn1
{
    using DRIT.Mail.Rfc.Crypto.Asn1;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class DerLengthTests
    {
        [TestMethod]
        public void Encode_ShortForm_Zero()
        {
            byte[] result = DerLength.Encode(0);
            CollectionAssert.AreEqual(new byte[] { 0x00 }, result);
        }

        [TestMethod]
        public void Encode_ShortForm_MaxShort()
        {
            byte[] result = DerLength.Encode(127);
            CollectionAssert.AreEqual(new byte[] { 0x7F }, result);
        }

        [TestMethod]
        public void Encode_LongForm_128()
        {
            byte[] result = DerLength.Encode(128);
            CollectionAssert.AreEqual(new byte[] { 0x81, 0x80 }, result);
        }

        [TestMethod]
        public void Encode_LongForm_255()
        {
            byte[] result = DerLength.Encode(255);
            CollectionAssert.AreEqual(new byte[] { 0x81, 0xFF }, result);
        }

        [TestMethod]
        public void Encode_LongForm_256()
        {
            byte[] result = DerLength.Encode(256);
            CollectionAssert.AreEqual(new byte[] { 0x82, 0x01, 0x00 }, result);
        }

        [TestMethod]
        public void Encode_LongForm_65535()
        {
            byte[] result = DerLength.Encode(65535);
            CollectionAssert.AreEqual(new byte[] { 0x82, 0xFF, 0xFF }, result);
        }

        [TestMethod]
        public void Decode_ShortForm()
        {
            byte[] data = { 0x42, 0xFF, 0xFF };
            (int length, int consumed) = DerLength.Decode(data, 0);
            Assert.AreEqual(0x42, length);
            Assert.AreEqual(1, consumed);
        }

        [TestMethod]
        public void Decode_LongForm_OneByte()
        {
            byte[] data = { 0x81, 0x80, 0xFF, 0xFF };
            (int length, int consumed) = DerLength.Decode(data, 0);
            Assert.AreEqual(128, length);
            Assert.AreEqual(2, consumed);
        }

        [TestMethod]
        public void Decode_LongForm_TwoBytes()
        {
            byte[] data = { 0x82, 0x01, 0x00, 0xFF };
            (int length, int consumed) = DerLength.Decode(data, 0);
            Assert.AreEqual(256, length);
            Assert.AreEqual(3, consumed);
        }

        [TestMethod]
        public void RoundTrip_AllForms()
        {
            int[] values = { 0, 1, 127, 128, 255, 256, 1000, 65535, 65536 };
            foreach (int value in values)
            {
                byte[] encoded = DerLength.Encode(value);
                (int decoded, int consumed) = DerLength.Decode(encoded, 0);
                Assert.AreEqual(value, decoded, $"Round-trip failed for {value}");
                Assert.AreEqual(encoded.Length, consumed, $"Consumed mismatch for {value}");
            }
        }
    }
}