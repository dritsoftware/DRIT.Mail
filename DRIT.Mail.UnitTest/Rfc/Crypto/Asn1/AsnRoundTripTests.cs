namespace DRIT.Mail.Rfc.Crypto.UnitTest.Asn1
{
    using System;

    using DRIT.Mail.Rfc.Crypto.Asn1;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AsnRoundTripTests
    {
        [TestMethod]
        public void RoundTrip_Integer()
        {
            int[] values = { 0, 1, -1, 127, -128, 128, 255, 256, -256, 32767, -32768, int.MaxValue, int.MinValue };
            foreach (int value in values)
            {
                var writer = new AsnWriter();
                writer.WriteInt32(value);
                var reader = new AsnReader(writer.ToArray());
                Assert.AreEqual(value, reader.ReadInt32(), $"Round-trip failed for {value}");
            }
        }

        [TestMethod]
        public void RoundTrip_Boolean()
        {
            foreach (bool value in new[] { true, false })
            {
                var writer = new AsnWriter();
                writer.WriteBoolean(value);
                var reader = new AsnReader(writer.ToArray());
                Assert.AreEqual(value, reader.ReadBoolean());
            }
        }

        [TestMethod]
        public void RoundTrip_OctetString()
        {
            byte[][] values =
            {
                Array.Empty<byte>(),
                new byte[] { 0x00 },
                new byte[] { 0xFF, 0xFE, 0xFD },
                new byte[256],
            };

            foreach (byte[] value in values)
            {
                var writer = new AsnWriter();
                writer.WriteOctetString(value);
                var reader = new AsnReader(writer.ToArray());
                CollectionAssert.AreEqual(value, reader.ReadOctetString());
            }
        }

        [TestMethod]
        public void RoundTrip_BitString()
        {
            byte[][] values =
            {
                Array.Empty<byte>(),
                new byte[] { 0xFF },
                new byte[] { 0x01, 0x02, 0x03 },
            };

            foreach (byte[] value in values)
            {
                var writer = new AsnWriter();
                writer.WriteBitString(value);
                var reader = new AsnReader(writer.ToArray());
                CollectionAssert.AreEqual(value, reader.ReadBitString());
            }
        }

        [TestMethod]
        public void RoundTrip_Oid()
        {
            string[] oids =
            {
                "1.2.840.113549.1.1.1",
                "1.2.840.113549.1.1.11",
                "2.5.4.3",
                "2.16.840.1.101.3.4.2.1",
                "1.2.840.113549.1.7.2",
                "0.0",
            };

            foreach (string oid in oids)
            {
                var writer = new AsnWriter();
                writer.WriteOid(oid);
                var reader = new AsnReader(writer.ToArray());
                Assert.AreEqual(oid, reader.ReadOid());
            }
        }

        [TestMethod]
        public void RoundTrip_Utf8String()
        {
            string[] values = { string.Empty, "Hello", "Héllo Wörld", "日本語テスト" };
            foreach (string value in values)
            {
                var writer = new AsnWriter();
                writer.WriteUtf8String(value);
                var reader = new AsnReader(writer.ToArray());
                Assert.AreEqual(value, reader.ReadUtf8String());
            }
        }

        [TestMethod]
        public void RoundTrip_UtcTime()
        {
            var values = new[]
            {
                new DateTime(2026, 7, 19, 12, 5, 0, DateTimeKind.Utc),
                new DateTime(1999, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                new DateTime(2049, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            };

            foreach (var value in values)
            {
                var writer = new AsnWriter();
                writer.WriteUtcTime(value);
                var reader = new AsnReader(writer.ToArray());
                Assert.AreEqual(value, reader.ReadUtcTime());
            }
        }

        [TestMethod]
        public void RoundTrip_GeneralizedTime()
        {
            var values = new[]
            {
                new DateTime(2050, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2100, 12, 31, 23, 59, 59, DateTimeKind.Utc),
            };

            foreach (var value in values)
            {
                var writer = new AsnWriter();
                writer.WriteGeneralizedTime(value);
                var reader = new AsnReader(writer.ToArray());
                Assert.AreEqual(value, reader.ReadGeneralizedTime());
            }
        }

        [TestMethod]
        public void RoundTrip_Sequence()
        {
            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteInt32(42);
                w.WriteOid("1.2.3");
                w.WriteUtf8String("test");
            });

            var reader = new AsnReader(writer.ToArray());
            AsnReader seq = reader.ReadSequence();
            Assert.AreEqual(42, seq.ReadInt32());
            Assert.AreEqual("1.2.3", seq.ReadOid());
            Assert.AreEqual("test", seq.ReadUtf8String());
            Assert.IsFalse(seq.HasData);
        }

        [TestMethod]
        public void RoundTrip_Explicit()
        {
            var writer = new AsnWriter();
            writer.WriteExplicit(0, w => w.WriteInt32(42));

            var reader = new AsnReader(writer.ToArray());
            AsnReader explicitReader = reader.ReadExplicit(0);
            Assert.AreEqual(42, explicitReader.ReadInt32());
        }

        [TestMethod]
        public void RoundTrip_ComplexStructure()
        {
            var writer = new AsnWriter();
            writer.WriteSequence(outer =>
            {
                outer.WriteInt32(1);
                outer.WriteSequence(inner =>
                {
                    inner.WriteOid("1.2.840.113549.1.1.11");
                    inner.WriteNull();
                });
                outer.WriteOctetString(new byte[] { 0xDE, 0xAD, 0xBE, 0xEF });
            });

            byte[] encoded = writer.ToArray();
            var reader = new AsnReader(encoded);
            AsnReader outerSeq = reader.ReadSequence();
            Assert.AreEqual(1, outerSeq.ReadInt32());

            AsnReader innerSeq = outerSeq.ReadSequence();
            Assert.AreEqual("1.2.840.113549.1.1.11", innerSeq.ReadOid());
            innerSeq.ReadNull();

            CollectionAssert.AreEqual(new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, outerSeq.ReadOctetString());
            Assert.IsFalse(outerSeq.HasData);
        }
    }
}