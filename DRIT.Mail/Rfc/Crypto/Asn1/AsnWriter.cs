namespace DRIT.Mail.Rfc.Crypto.Asn1
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;

    /// <summary>
    ///     Writes DER-encoded ASN.1 data (X.690). Constructed types use callback scoping so
    ///     that the length is computed automatically after the content is written.
    /// </summary>
    public sealed class AsnWriter
    {
        private readonly List<byte> buffer = new List<byte>();

        /// <summary>
        ///     Gets the encoded bytes as a new array.
        /// </summary>
        public byte[] ToArray()
        {
            return this.buffer.ToArray();
        }

        /// <summary>
        ///     Writes a BOOLEAN.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public void WriteBoolean(bool value)
        {
            this.WriteTlv((byte)AsnUniversalTag.Boolean, value ? new byte[] { 0xFF } : new byte[] { 0x00 });
        }

        /// <summary>
        ///     Writes a 32-bit signed INTEGER.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public void WriteInt32(int value)
        {
            byte[] encoded = EncodeInt32(value);
            this.WriteTlv((byte)AsnUniversalTag.Integer, encoded);
        }

        /// <summary>
        ///     Writes an INTEGER from big-endian bytes. A leading 0x00 byte is added when
        ///     needed to keep the value positive (per DER).
        /// </summary>
        /// <param name="bigEndianValue">The big endian value used by the operation.</param>
        public void WriteInteger(byte[] bigEndianValue)
        {
            if (bigEndianValue == null)
            {
                throw new ArgumentNullException(nameof(bigEndianValue));
            }

            if (bigEndianValue.Length == 0)
            {
                this.WriteTlv((byte)AsnUniversalTag.Integer, new byte[] { 0x00 });
                return;
            }

            byte[] normalized = NormalizeInteger(bigEndianValue);
            this.WriteTlv((byte)AsnUniversalTag.Integer, normalized);
        }

        /// <summary>
        ///     Writes a NULL.
        /// </summary>
        public void WriteNull()
        {
            this.WriteTlv((byte)AsnUniversalTag.Null, Array.Empty<byte>());
        }

        /// <summary>
        ///     Writes an OCTET STRING.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public void WriteOctetString(byte[] value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            this.WriteTlv((byte)AsnUniversalTag.OctetString, value);
        }

        /// <summary>
        ///     Writes a BIT STRING with the given content bytes and unused-bits count.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="unusedBits">The unused bits used by the operation.</param>
        public void WriteBitString(byte[] value, int unusedBits = 0)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (unusedBits < 0 || unusedBits > 7)
            {
                throw new ArgumentOutOfRangeException(nameof(unusedBits));
            }

            if (unusedBits != 0 && value.Length == 0)
            {
                throw new ArgumentException("Cannot have unused bits with empty BIT STRING.", nameof(unusedBits));
            }

            byte[] content = new byte[value.Length + 1];
            content[0] = (byte)unusedBits;
            if (value.Length > 0)
            {
                Array.Copy(value, 0, content, 1, value.Length);
            }

            this.WriteTlv((byte)AsnUniversalTag.BitString, content);
        }

        /// <summary>
        ///     Writes an OBJECT IDENTIFIER from a dotted-decimal string.
        /// </summary>
        /// <param name="oid">The oid identifier.</param>
        public void WriteOid(string oid)
        {
            byte[] content = OidEncoder.Encode(oid);
            this.WriteTlv((byte)AsnUniversalTag.ObjectIdentifier, content);
        }

        /// <summary>
        ///     Writes a UTF8String.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public void WriteUtf8String(string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            this.WriteTlv((byte)AsnUniversalTag.Utf8String, Encoding.UTF8.GetBytes(value));
        }

        /// <summary>
        ///     Writes a PrintableString.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public void WritePrintableString(string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            this.WriteTlv((byte)AsnUniversalTag.PrintableString, Encoding.ASCII.GetBytes(value));
        }

        /// <summary>
        ///     Writes an IA5String.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public void WriteIa5String(string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            this.WriteTlv((byte)AsnUniversalTag.Ia5String, Encoding.ASCII.GetBytes(value));
        }

        /// <summary>
        ///     Writes a UTCTime. The value must be UTC and within the year range 1950–2049.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public void WriteUtcTime(DateTime value)
        {
            if (value.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException("UTCTime requires a UTC DateTime.", nameof(value));
            }

            int year = value.Year;
            if (year < 1950 || year > 2049)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "UTCTime supports years 1950–2049.");
            }

            string s = (year % 100).ToString("00", CultureInfo.InvariantCulture) +
                value.ToString("MMddHHmmss", CultureInfo.InvariantCulture) + "Z";
            this.WriteTlv((byte)AsnUniversalTag.UtcTime, Encoding.ASCII.GetBytes(s));
        }

        /// <summary>
        ///     Writes a GeneralizedTime. The value must be UTC and at year 2050 or later.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public void WriteGeneralizedTime(DateTime value)
        {
            if (value.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException("GeneralizedTime requires a UTC DateTime.", nameof(value));
            }

            if (value.Year < 2050)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "GeneralizedTime is for years 2050+.");
            }

            string s = value.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + "Z";
            this.WriteTlv((byte)AsnUniversalTag.GeneralizedTime, Encoding.ASCII.GetBytes(s));
        }

        /// <summary>
        ///     Writes a SEQUENCE, invoking <paramref name="content"/> to populate the body.
        /// </summary>
        /// <param name="content">Specifies the content value.</param>
        public void WriteSequence(Action<AsnWriter> content)
        {
            this.WriteConstructed((byte)AsnUniversalTag.Sequence, content);
        }

        /// <summary>
        ///     Writes a SET, invoking <paramref name="content"/> to populate the body. DER
        ///     requires SET elements to be sorted by tag; the caller is responsible for
        ///     ordering.
        /// </summary>
        /// <param name="content">Specifies the content value.</param>
        public void WriteSet(Action<AsnWriter> content)
        {
            this.WriteConstructed((byte)AsnUniversalTag.Set, content);
        }

        /// <summary>
        ///     Writes an EXPLICIT context-tagged element <c>[tag]</c> wrapping the content
        ///     produced by the callback.
        /// </summary>
        /// <param name="tag">Specifies the tag value.</param>
        /// <param name="content">Specifies the content value.</param>
        public void WriteExplicit(byte tag, Action<AsnWriter> content)
        {
            byte tagByte = (byte)(0xA0 | (tag & 0x1F));
            this.WriteConstructed(tagByte, content);
        }

        /// <summary>
        ///     Writes an IMPLICIT context-tagged element using pre-encoded content bytes
        ///     (already including the inner length+value, but not the implicit tag).
        /// </summary>
        /// <param name="tag">Specifies the tag value.</param>
        /// <param name="content">Specifies the content value.</param>
        public void WriteImplicit(byte tag, byte[] content)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            byte tagByte = (byte)(0x80 | (tag & 0x1F));
            this.WriteTlv(tagByte, content);
        }

        /// <summary>
        ///     Writes a constructed IMPLICIT context-tagged element using pre-encoded content
        ///     bytes. The constructed bit is set on the tag (0xA0 | tag).
        /// </summary>
        /// <param name="tag">Specifies the tag value.</param>
        /// <param name="content">Specifies the content value.</param>
        public void WriteImplicitConstructed(byte tag, byte[] content)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            byte tagByte = (byte)(0xA0 | (tag & 0x1F));
            this.WriteTlv(tagByte, content);
        }

        /// <summary>
        ///     Writes a pre-encoded TLV (tag + length + content) verbatim.
        /// </summary>
        /// <param name="tlv">Specifies the tlv value.</param>
        public void WriteEncoded(byte[] tlv)
        {
            if (tlv == null)
            {
                throw new ArgumentNullException(nameof(tlv));
            }

            this.buffer.AddRange(tlv);
        }

        private static byte[] EncodeInt32(int value)
        {
            if (value == 0)
            {
                return new byte[] { 0x00 };
            }

            int count;
            if (value > 0)
            {
                count = 1;
                int tmp = value;
                while (tmp > 0x7F)
                {
                    tmp >>= 8;
                    count++;
                }
            }
            else
            {
                count = 1;
                long tmp = value;
                while (tmp < -0x80)
                {
                    tmp >>= 8;
                    count++;
                }
            }

            byte[] result = new byte[count];
            long v = value;
            for (int i = count - 1; i >= 0; i--)
            {
                result[i] = (byte)(v & 0xFF);
                v >>= 8;
            }

            return result;
        }

        private static byte[] NormalizeInteger(byte[] value)
        {
            int start = 0;
            while (start < value.Length - 1 && value[start] == 0)
            {
                start++;
            }

            int len = value.Length - start;
            bool needsLeadingZero = (value[start] & 0x80) != 0;
            byte[] result = new byte[len + (needsLeadingZero ? 1 : 0)];
            Array.Copy(value, start, result, needsLeadingZero ? 1 : 0, len);
            return result;
        }

        private void WriteConstructed(byte tag, Action<AsnWriter> content)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            var inner = new AsnWriter();
            content(inner);
            byte[] innerBytes = inner.ToArray();
            this.WriteTlv(tag, innerBytes);
        }

        private void WriteTlv(byte tag, byte[] content)
        {
            this.buffer.Add(tag);
            byte[] lengthBytes = DerLength.Encode(content.Length);
            this.buffer.AddRange(lengthBytes);
            this.buffer.AddRange(content);
        }
    }
}
