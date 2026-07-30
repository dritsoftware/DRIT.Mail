namespace DRIT.Mail.Rfc.Crypto.UnitTest.Asn1
{
    using System;

    using DRIT.Mail.Rfc.Crypto.Asn1;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AsnWriterTests
    {
        [TestMethod]
        public void Write_Integer_SmallPositive()
        {
            var writer = new AsnWriter();
            writer.WriteInt32(5);
            CollectionAssert.AreEqual(new byte[] { 0x02, 0x01, 0x05 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_Integer_Zero()
        {
            var writer = new AsnWriter();
            writer.WriteInt32(0);
            CollectionAssert.AreEqual(new byte[] { 0x02, 0x01, 0x00 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_Integer_Negative()
        {
            var writer = new AsnWriter();
            writer.WriteInt32(-5);
            CollectionAssert.AreEqual(new byte[] { 0x02, 0x01, 0xFB }, writer.ToArray());
        }

        [TestMethod]
        public void Write_Integer_256()
        {
            var writer = new AsnWriter();
            writer.WriteInt32(256);
            CollectionAssert.AreEqual(new byte[] { 0x02, 0x02, 0x01, 0x00 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_Integer_Bytes_Positive()
        {
            var writer = new AsnWriter();
            writer.WriteInteger(new byte[] { 0x01, 0x00 });
            CollectionAssert.AreEqual(new byte[] { 0x02, 0x02, 0x01, 0x00 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_Integer_Bytes_NeedsLeadingZero()
        {
            var writer = new AsnWriter();
            writer.WriteInteger(new byte[] { 0x80 });
            CollectionAssert.AreEqual(new byte[] { 0x02, 0x02, 0x00, 0x80 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_Boolean_True()
        {
            var writer = new AsnWriter();
            writer.WriteBoolean(true);
            CollectionAssert.AreEqual(new byte[] { 0x01, 0x01, 0xFF }, writer.ToArray());
        }

        [TestMethod]
        public void Write_Boolean_False()
        {
            var writer = new AsnWriter();
            writer.WriteBoolean(false);
            CollectionAssert.AreEqual(new byte[] { 0x01, 0x01, 0x00 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_Null()
        {
            var writer = new AsnWriter();
            writer.WriteNull();
            CollectionAssert.AreEqual(new byte[] { 0x05, 0x00 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_OctetString()
        {
            var writer = new AsnWriter();
            writer.WriteOctetString(new byte[] { 0x41, 0x42, 0x43 });
            CollectionAssert.AreEqual(new byte[] { 0x04, 0x03, 0x41, 0x42, 0x43 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_BitString()
        {
            var writer = new AsnWriter();
            writer.WriteBitString(new byte[] { 0x41, 0x42 });
            CollectionAssert.AreEqual(new byte[] { 0x03, 0x03, 0x00, 0x41, 0x42 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_Oid()
        {
            var writer = new AsnWriter();
            writer.WriteOid("1.2.840.113549.1.1.11");
            CollectionAssert.AreEqual(
                new byte[] { 0x06, 0x09, 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x0D, 0x01, 0x01, 0x0B },
                writer.ToArray());
        }

        [TestMethod]
        public void Write_Utf8String()
        {
            var writer = new AsnWriter();
            writer.WriteUtf8String("Hello");
            CollectionAssert.AreEqual(new byte[] { 0x0C, 0x05, 0x48, 0x65, 0x6C, 0x6C, 0x6F }, writer.ToArray());
        }

        [TestMethod]
        public void Write_PrintableString()
        {
            var writer = new AsnWriter();
            writer.WritePrintableString("Hello");
            CollectionAssert.AreEqual(new byte[] { 0x13, 0x05, 0x48, 0x65, 0x6C, 0x6C, 0x6F }, writer.ToArray());
        }

        [TestMethod]
        public void Write_Ia5String()
        {
            var writer = new AsnWriter();
            writer.WriteIa5String("Hello");
            CollectionAssert.AreEqual(new byte[] { 0x16, 0x05, 0x48, 0x65, 0x6C, 0x6C, 0x6F }, writer.ToArray());
        }

        [TestMethod]
        public void Write_UtcTime()
        {
            var writer = new AsnWriter();
            var date = new DateTime(2026, 7, 19, 12, 5, 0, DateTimeKind.Utc);
            writer.WriteUtcTime(date);
            CollectionAssert.AreEqual(
                new byte[] { 0x17, 0x0D, 0x32, 0x36, 0x30, 0x37, 0x31, 0x39, 0x31, 0x32, 0x30, 0x35, 0x30, 0x30, 0x5A },
                writer.ToArray());
        }

        [TestMethod]
        public void Write_GeneralizedTime()
        {
            var writer = new AsnWriter();
            var date = new DateTime(2050, 7, 19, 12, 5, 0, DateTimeKind.Utc);
            writer.WriteGeneralizedTime(date);
            CollectionAssert.AreEqual(
                new byte[] { 0x18, 0x0F, 0x32, 0x30, 0x35, 0x30, 0x30, 0x37, 0x31, 0x39, 0x31, 0x32, 0x30, 0x35, 0x30, 0x30, 0x5A },
                writer.ToArray());
        }

        [TestMethod]
        public void Write_Sequence()
        {
            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteInt32(1);
                w.WriteInt32(2);
            });
            CollectionAssert.AreEqual(new byte[] { 0x30, 0x06, 0x02, 0x01, 0x01, 0x02, 0x01, 0x02 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_Set()
        {
            var writer = new AsnWriter();
            writer.WriteSet(w =>
            {
                w.WriteInt32(1);
                w.WriteInt32(2);
            });
            CollectionAssert.AreEqual(new byte[] { 0x31, 0x06, 0x02, 0x01, 0x01, 0x02, 0x01, 0x02 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_Explicit()
        {
            var writer = new AsnWriter();
            writer.WriteExplicit(0, w => w.WriteInt32(5));
            CollectionAssert.AreEqual(new byte[] { 0xA0, 0x03, 0x02, 0x01, 0x05 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_Implicit()
        {
            var writer = new AsnWriter();
            writer.WriteImplicit(0, new byte[] { 0x41, 0x42 });
            CollectionAssert.AreEqual(new byte[] { 0x80, 0x02, 0x41, 0x42 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_ImplicitConstructed()
        {
            var writer = new AsnWriter();
            writer.WriteImplicitConstructed(0, new byte[] { 0x41, 0x42 });
            CollectionAssert.AreEqual(new byte[] { 0xA0, 0x02, 0x41, 0x42 }, writer.ToArray());
        }

        [TestMethod]
        public void Write_NestedSequence()
        {
            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteSequence(inner => inner.WriteInt32(1));
                w.WriteInt32(2);
            });
            CollectionAssert.AreEqual(
                new byte[] { 0x30, 0x08, 0x30, 0x03, 0x02, 0x01, 0x01, 0x02, 0x01, 0x02 },
                writer.ToArray());
        }
    }
}