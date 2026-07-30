namespace DRIT.Mail.Rfc.Crypto.UnitTest.Asn1
{
    using System;

    using DRIT.Mail.Rfc.Crypto.Asn1;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AsnReaderTests
    {
        [TestMethod]
        public void Read_Integer_SmallPositive()
        {
            byte[] data = { 0x02, 0x01, 0x05 };
            var reader = new AsnReader(data);
            int value = reader.ReadInt32();
            Assert.AreEqual(5, value);
        }

        [TestMethod]
        public void Read_Integer_Zero()
        {
            byte[] data = { 0x02, 0x01, 0x00 };
            var reader = new AsnReader(data);
            int value = reader.ReadInt32();
            Assert.AreEqual(0, value);
        }

        [TestMethod]
        public void Read_Integer_Negative()
        {
            byte[] data = { 0x02, 0x01, 0xFB };
            var reader = new AsnReader(data);
            int value = reader.ReadInt32();
            Assert.AreEqual(-5, value);
        }

        [TestMethod]
        public void Read_Integer_LargePositive()
        {
            byte[] data = { 0x02, 0x02, 0x01, 0x00 };
            var reader = new AsnReader(data);
            int value = reader.ReadInt32();
            Assert.AreEqual(256, value);
        }

        [TestMethod]
        public void Read_Integer_Bytes()
        {
            byte[] data = { 0x02, 0x02, 0x01, 0x00 };
            var reader = new AsnReader(data);
            byte[] value = reader.ReadInteger();
            CollectionAssert.AreEqual(new byte[] { 0x01, 0x00 }, value);
        }

        [TestMethod]
        public void Read_Boolean_True()
        {
            byte[] data = { 0x01, 0x01, 0xFF };
            var reader = new AsnReader(data);
            Assert.IsTrue(reader.ReadBoolean());
        }

        [TestMethod]
        public void Read_Boolean_False()
        {
            byte[] data = { 0x01, 0x01, 0x00 };
            var reader = new AsnReader(data);
            Assert.IsFalse(reader.ReadBoolean());
        }

        [TestMethod]
        public void Read_Null()
        {
            byte[] data = { 0x05, 0x00 };
            var reader = new AsnReader(data);
            reader.ReadNull();
            Assert.IsFalse(reader.HasData);
        }

        [TestMethod]
        public void Read_OctetString()
        {
            byte[] data = { 0x04, 0x03, 0x41, 0x42, 0x43 };
            var reader = new AsnReader(data);
            byte[] value = reader.ReadOctetString();
            CollectionAssert.AreEqual(new byte[] { 0x41, 0x42, 0x43 }, value);
        }

        [TestMethod]
        public void Read_BitString()
        {
            byte[] data = { 0x03, 0x03, 0x00, 0x41, 0x42 };
            var reader = new AsnReader(data);
            byte[] value = reader.ReadBitString();
            CollectionAssert.AreEqual(new byte[] { 0x41, 0x42 }, value);
        }

        [TestMethod]
        public void Read_Oid()
        {
            byte[] data = { 0x06, 0x09, 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x0D, 0x01, 0x01, 0x0B };
            var reader = new AsnReader(data);
            string oid = reader.ReadOid();
            Assert.AreEqual("1.2.840.113549.1.1.11", oid);
        }

        [TestMethod]
        public void Read_Utf8String()
        {
            byte[] data = { 0x0C, 0x05, 0x48, 0x65, 0x6C, 0x6C, 0x6F };
            var reader = new AsnReader(data);
            Assert.AreEqual("Hello", reader.ReadUtf8String());
        }

        [TestMethod]
        public void Read_PrintableString()
        {
            byte[] data = { 0x13, 0x05, 0x48, 0x65, 0x6C, 0x6C, 0x6F };
            var reader = new AsnReader(data);
            Assert.AreEqual("Hello", reader.ReadPrintableString());
        }

        [TestMethod]
        public void Read_Ia5String()
        {
            byte[] data = { 0x16, 0x05, 0x48, 0x65, 0x6C, 0x6C, 0x6F };
            var reader = new AsnReader(data);
            Assert.AreEqual("Hello", reader.ReadIa5String());
        }

        [TestMethod]
        public void Read_UtcTime()
        {
            byte[] data = { 0x17, 0x0D, 0x32, 0x36, 0x30, 0x37, 0x31, 0x39, 0x31, 0x32, 0x30, 0x35, 0x30, 0x30, 0x5A };
            var reader = new AsnReader(data);
            DateTime value = reader.ReadUtcTime();
            Assert.AreEqual(2026, value.Year);
            Assert.AreEqual(7, value.Month);
            Assert.AreEqual(19, value.Day);
            Assert.AreEqual(12, value.Hour);
            Assert.AreEqual(5, value.Minute);
            Assert.AreEqual(0, value.Second);
            Assert.AreEqual(DateTimeKind.Utc, value.Kind);
        }

        [TestMethod]
        public void Read_GeneralizedTime()
        {
            byte[] data = { 0x18, 0x0F, 0x32, 0x30, 0x35, 0x30, 0x30, 0x37, 0x31, 0x39, 0x31, 0x32, 0x30, 0x35, 0x30, 0x30, 0x5A };
            var reader = new AsnReader(data);
            DateTime value = reader.ReadGeneralizedTime();
            Assert.AreEqual(2050, value.Year);
            Assert.AreEqual(7, value.Month);
            Assert.AreEqual(19, value.Day);
            Assert.AreEqual(12, value.Hour);
            Assert.AreEqual(5, value.Minute);
            Assert.AreEqual(0, value.Second);
            Assert.AreEqual(DateTimeKind.Utc, value.Kind);
        }

        [TestMethod]
        public void Read_Sequence()
        {
            byte[] data = { 0x30, 0x06, 0x02, 0x01, 0x01, 0x02, 0x01, 0x02 };
            var reader = new AsnReader(data);
            AsnReader seq = reader.ReadSequence();
            Assert.AreEqual(1, seq.ReadInt32());
            Assert.AreEqual(2, seq.ReadInt32());
            Assert.IsFalse(seq.HasData);
        }

        [TestMethod]
        public void Read_Set()
        {
            byte[] data = { 0x31, 0x06, 0x02, 0x01, 0x01, 0x02, 0x01, 0x02 };
            var reader = new AsnReader(data);
            AsnReader set = reader.ReadSet();
            Assert.AreEqual(1, set.ReadInt32());
            Assert.AreEqual(2, set.ReadInt32());
        }

        [TestMethod]
        public void Read_Explicit()
        {
            byte[] data = { 0xA0, 0x03, 0x02, 0x01, 0x05 };
            var reader = new AsnReader(data);
            AsnReader explicitReader = reader.ReadExplicit(0);
            Assert.AreEqual(5, explicitReader.ReadInt32());
        }

        [TestMethod]
        public void Read_RawTlv()
        {
            byte[] data = { 0x30, 0x03, 0x02, 0x01, 0x05 };
            var reader = new AsnReader(data);
            byte[] raw = reader.ReadRawTlv();
            CollectionAssert.AreEqual(data, raw);
        }

        [TestMethod]
        public void PeekTag()
        {
            byte[] data = { 0x02, 0x01, 0x05 };
            var reader = new AsnReader(data);
            Assert.AreEqual(0x02, reader.PeekTag());
            Assert.AreEqual(0, reader.Position);
        }

        [TestMethod]
        public void IsContextTag_True()
        {
            byte[] data = { 0xA0, 0x03, 0x02, 0x01, 0x05 };
            var reader = new AsnReader(data);
            Assert.IsTrue(reader.IsContextTag(0));
        }

        [TestMethod]
        public void IsContextTag_False()
        {
            byte[] data = { 0x30, 0x03, 0x02, 0x01, 0x05 };
            var reader = new AsnReader(data);
            Assert.IsFalse(reader.IsContextTag(0));
        }

        [TestMethod]
        public void Read_MultipleElements()
        {
            byte[] data =
            {
                0x02, 0x01, 0x01,
                0x02, 0x01, 0x02,
                0x02, 0x01, 0x03,
            };
            var reader = new AsnReader(data);
            Assert.AreEqual(1, reader.ReadInt32());
            Assert.AreEqual(2, reader.ReadInt32());
            Assert.AreEqual(3, reader.ReadInt32());
            Assert.IsFalse(reader.HasData);
        }

        [TestMethod]
        public void Read_NestedSequence()
        {
            byte[] data =
            {
                0x30, 0x08,
                0x30, 0x03, 0x02, 0x01, 0x01,
                0x02, 0x01, 0x02,
            };
            var reader = new AsnReader(data);
            AsnReader outer = reader.ReadSequence();
            AsnReader inner = outer.ReadSequence();
            Assert.AreEqual(1, inner.ReadInt32());
            Assert.AreEqual(2, outer.ReadInt32());
        }

        [TestMethod]
        [ExpectedException(typeof(AsnException))]
        public void Read_TruncatedContent_Throws()
        {
            byte[] data = { 0x02, 0x02, 0x05 };
            var reader = new AsnReader(data);
            reader.ReadInt32();
        }

        [TestMethod]
        [ExpectedException(typeof(AsnException))]
        public void Read_WrongTag_Throws()
        {
            byte[] data = { 0x04, 0x01, 0x05 };
            var reader = new AsnReader(data);
            reader.ReadInt32();
        }
    }
}