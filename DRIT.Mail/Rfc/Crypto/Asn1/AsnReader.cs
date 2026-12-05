namespace DRIT.Mail.Rfc.Crypto.Asn1
{
    using System;
    using System.Globalization;
    using System.Text;

    /// <summary>
    ///     Reads DER-encoded ASN.1 data (X.690). Cursor-based, forward-only. Constructed
    ///     types return a new <see cref="AsnReader"/> scoped to the element's content.
    /// </summary>
    public sealed class AsnReader
    {
        private readonly byte[] data;
        private readonly int start;
        private readonly int length;
        private int position;

        /// <summary>
        ///     Initializes a new instance of the <see cref="AsnReader"/> class over the given
        ///     byte array.
        /// </summary>
        /// <param name="data">The data to process.</param>
        public AsnReader(byte[] data)
            : this(data, 0, data?.Length ?? 0)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AsnReader"/> class over a slice of
        ///     the given byte array.
        /// </summary>
        /// <param name="data">The data to process.</param>
        /// <param name="offset">The offset within the data.</param>
        /// <param name="length">The length value.</param>
        public AsnReader(byte[] data, int offset, int length)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            if (offset < 0 || offset > data.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(offset));
            }

            if (length < 0 || offset + length > data.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(length));
            }

            this.data = data;
            this.start = offset;
            this.length = length;
            this.position = offset;
        }

        /// <summary>
        ///     Gets the current cursor position relative to the start of this reader's slice.
        /// </summary>
        public int Position => this.position - this.start;

        /// <summary>
        ///     Gets the number of bytes remaining in this reader.
        /// </summary>
        public int Remaining => (this.start + this.length) - this.position;

        /// <summary>
        ///     Gets a value indicating whether this reader has any data left to read.
        /// </summary>
        public bool HasData => this.Remaining > 0;

        /// <summary>
        ///     Peeks at the next tag byte without advancing the cursor. Throws if no data.
        /// </summary>
        public byte PeekTag()
        {
            this.EnsureData(1);
            return this.data[this.position];
        }

        /// <summary>
        ///     Reads a full Tag-Length-Value triple, returning the tag byte and the content
        ///     bytes (a copy). Advances the cursor past the element.
        /// </summary>
        public (byte tag, byte[] content) ReadTlv()
        {
            this.EnsureData(1);
            byte tag = this.data[this.position];
            int headerStart = this.position;
            this.position++;

            (int contentLength, int lengthBytes) = DerLength.Decode(this.data, this.position);
            this.position += lengthBytes;

            if (this.Remaining < contentLength)
            {
                this.position = headerStart;
                throw new AsnException("Element content is truncated.");
            }

            byte[] content = new byte[contentLength];
            if (contentLength > 0)
            {
                Array.Copy(this.data, this.position, content, 0, contentLength);
            }

            this.position += contentLength;
            return (tag, content);
        }

        /// <summary>
        ///     Reads a full Tag-Length-Value triple and returns the complete raw bytes
        ///     (tag + length + content). Advances the cursor past the element.
        /// </summary>
        public byte[] ReadRawTlv()
        {
            this.EnsureData(1);
            int start = this.position;
            this.position++;
            (int contentLength, int lengthBytes) = DerLength.Decode(this.data, this.position);
            this.position += lengthBytes;

            if (this.Remaining < contentLength)
            {
                this.position = start;
                throw new AsnException("Element content is truncated.");
            }

            int total = 1 + lengthBytes + contentLength;
            byte[] result = new byte[total];
            Array.Copy(this.data, start, result, 0, total);
            this.position += contentLength;
            return result;
        }

        /// <summary>
        ///     Skips the next element without parsing it.
        /// </summary>
        public void Skip()
        {
            this.ReadTlv();
        }

        /// <summary>
        ///     Reads an INTEGER as a 32-bit signed value. Throws if the value is out of range.
        /// </summary>
        public int ReadInt32()
        {
            byte[] content = this.ReadPrimitiveContent((byte)AsnUniversalTag.Integer);
            return DecodeInt32(content);
        }

        /// <summary>
        ///     Reads an INTEGER as big-endian bytes (arbitrary size). The result preserves the
        ///     sign by including a leading 0x00 byte when the high bit of the most significant
        ///     byte would otherwise be set for a positive value.
        /// </summary>
        public byte[] ReadInteger()
        {
            return this.ReadPrimitiveContent((byte)AsnUniversalTag.Integer);
        }

        /// <summary>
        ///     Reads a BOOLEAN.
        /// </summary>
        public bool ReadBoolean()
        {
            byte[] content = this.ReadPrimitiveContent((byte)AsnUniversalTag.Boolean);
            if (content.Length != 1)
            {
                throw new AsnException("BOOLEAN must be exactly one byte.");
            }

            return content[0] != 0;
        }

        /// <summary>
        ///     Reads a NULL and returns nothing. Throws if the element is not NULL.
        /// </summary>
        public void ReadNull()
        {
            byte[] content = this.ReadPrimitiveContent((byte)AsnUniversalTag.Null);
            if (content.Length != 0)
            {
                throw new AsnException("NULL must have zero-length content.");
            }
        }

        /// <summary>
        ///     Reads an OCTET STRING.
        /// </summary>
        public byte[] ReadOctetString()
        {
            return this.ReadPrimitiveContent((byte)AsnUniversalTag.OctetString);
        }

        /// <summary>
        ///     Reads a BIT STRING, stripping the unused-bits prefix byte. Returns the bit
        ///     content bytes.
        /// </summary>
        public byte[] ReadBitString()
        {
            byte[] content = this.ReadPrimitiveContent((byte)AsnUniversalTag.BitString);
            if (content.Length == 0)
            {
                throw new AsnException("BIT STRING content is empty (missing unused-bits byte).");
            }

            int unusedBits = content[0];
            if (unusedBits != 0 && unusedBits > 7)
            {
                throw new AsnException("BIT STRING unused-bits count is out of range: " + unusedBits);
            }

            byte[] bits = new byte[content.Length - 1];
            if (bits.Length > 0)
            {
                Array.Copy(content, 1, bits, 0, bits.Length);
            }

            return bits;
        }

        /// <summary>
        ///     Reads an OBJECT IDENTIFIER as a dotted-decimal string.
        /// </summary>
        public string ReadOid()
        {
            byte[] content = this.ReadPrimitiveContent((byte)AsnUniversalTag.ObjectIdentifier);
            return OidEncoder.Decode(content);
        }

        /// <summary>
        ///     Reads a UTF8String.
        /// </summary>
        public string ReadUtf8String()
        {
            byte[] content = this.ReadPrimitiveContent((byte)AsnUniversalTag.Utf8String);
            return Encoding.UTF8.GetString(content);
        }

        /// <summary>
        ///     Reads a PrintableString.
        /// </summary>
        public string ReadPrintableString()
        {
            byte[] content = this.ReadPrimitiveContent((byte)AsnUniversalTag.PrintableString);
            return Encoding.ASCII.GetString(content);
        }

        /// <summary>
        ///     Reads an IA5String (ASCII).
        /// </summary>
        public string ReadIa5String()
        {
            byte[] content = this.ReadPrimitiveContent((byte)AsnUniversalTag.Ia5String);
            return Encoding.ASCII.GetString(content);
        }

        /// <summary>
        ///     Reads a UTCTime and returns a UTC <see cref="DateTime"/>.
        /// </summary>
        public DateTime ReadUtcTime()
        {
            byte[] content = this.ReadPrimitiveContent((byte)AsnUniversalTag.UtcTime);
            string s = Encoding.ASCII.GetString(content);
            return ParseUtcTime(s);
        }

        /// <summary>
        ///     Reads a GeneralizedTime and returns a UTC <see cref="DateTime"/>.
        /// </summary>
        public DateTime ReadGeneralizedTime()
        {
            byte[] content = this.ReadPrimitiveContent((byte)AsnUniversalTag.GeneralizedTime);
            string s = Encoding.ASCII.GetString(content);
            return ParseGeneralizedTime(s);
        }

        /// <summary>
        ///     Reads a SEQUENCE and returns a new reader over its content.
        /// </summary>
        public AsnReader ReadSequence()
        {
            byte[] content = this.ReadConstructedContent((byte)AsnUniversalTag.Sequence);
            return new AsnReader(content);
        }

        /// <summary>
        ///     Reads a SET and returns a new reader over its content.
        /// </summary>
        public AsnReader ReadSet()
        {
            byte[] content = this.ReadConstructedContent((byte)AsnUniversalTag.Set);
            return new AsnReader(content);
        }

        /// <summary>
        ///     Reads an EXPLICIT context-tagged element <c>[tag]</c> and returns a new reader
        ///     over its content. The <paramref name="tag"/> is the context tag number (0–30).
        /// </summary>
        /// <param name="tag">Specifies the tag value.</param>
        public AsnReader ReadExplicit(byte tag)
        {
            byte expected = (byte)(0xA0 | (tag & 0x1F));
            byte[] content = this.ReadConstructedContent(expected);
            return new AsnReader(content);
        }

        /// <summary>
        ///     Reads an IMPLICIT context-tagged element and returns its raw TLV bytes
        ///     (tag + length + content).
        /// </summary>
        /// <param name="tag">Specifies the tag value.</param>
        public byte[] ReadImplicit(byte tag)
        {
            byte expected = (byte)(0x80 | (tag & 0x1F));
            this.EnsureData(1);
            byte actual = this.data[this.position];
            if (actual != expected)
            {
                throw new AsnException($"Expected implicit context tag [{tag}] (0x{expected:X2}), got 0x{actual:X2}.");
            }

            int tlvStart = this.position;
            this.position++;
            (int contentLength, int lengthBytes) = DerLength.Decode(this.data, this.position);
            this.position += lengthBytes;
            if (this.Remaining < contentLength)
            {
                this.position = tlvStart;
                throw new AsnException("Implicit-tagged element content is truncated.");
            }

            int total = 1 + lengthBytes + contentLength;
            byte[] result = new byte[total];
            Array.Copy(this.data, tlvStart, result, 0, total);
            this.position += contentLength;
            return result;
        }

        /// <summary>
        ///     Determines whether the next tag is the given context tag number (0–30),
        ///     regardless of constructed/primitive form.
        /// </summary>
        /// <param name="expectedTag">The expected tag used by the operation.</param>
        public bool IsContextTag(byte expectedTag)
        {
            if (!this.HasData)
            {
                return false;
            }

            byte actual = this.data[this.position];
            return (actual & 0x1F) == (expectedTag & 0x1F) && (actual & 0xC0) == 0x80;
        }

        private static int DecodeInt32(byte[] content)
        {
            if (content.Length == 0)
            {
                throw new AsnException("INTEGER content is empty.");
            }

            if (content.Length > 5)
            {
                throw new AsnException("INTEGER is too large for Int32.");
            }

            long value;
            if ((content[0] & 0x80) != 0)
            {
                value = -1;
            }
            else
            {
                value = 0;
            }

            for (int i = 0; i < content.Length; i++)
            {
                value = (value << 8) | (long)content[i];
            }

            if (content.Length == 5)
            {
                if (value < int.MinValue || value > int.MaxValue)
                {
                    throw new AsnException("INTEGER is out of Int32 range.");
                }
            }

            return (int)value;
        }

        private static DateTime ParseUtcTime(string s)
        {
            if (s.Length < 11 || s[s.Length - 1] != 'Z')
            {
                throw new AsnException("UTCTime must end with Z: " + s);
            }

            string core = s.Substring(0, s.Length - 1);
            if (core.Length != 10 && core.Length != 12)
            {
                throw new AsnException("UTCTime has invalid length: " + s);
            }

            int year = int.Parse(core.Substring(0, 2), CultureInfo.InvariantCulture);
            year = year < 50 ? 2000 + year : 1900 + year;
            int month = int.Parse(core.Substring(2, 2), CultureInfo.InvariantCulture);
            int day = int.Parse(core.Substring(4, 2), CultureInfo.InvariantCulture);
            int hour = int.Parse(core.Substring(6, 2), CultureInfo.InvariantCulture);
            int minute = int.Parse(core.Substring(8, 2), CultureInfo.InvariantCulture);
            int second = 0;
            if (core.Length == 12)
            {
                second = int.Parse(core.Substring(10, 2), CultureInfo.InvariantCulture);
            }

            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }

        private static DateTime ParseGeneralizedTime(string s)
        {
            if (s.Length == 0 || s[s.Length - 1] != 'Z')
            {
                throw new AsnException("GeneralizedTime must end with Z: " + s);
            }

            string core = s.Substring(0, s.Length - 1);
            if (core.Length < 10)
            {
                throw new AsnException("GeneralizedTime is too short: " + s);
            }

            int year = int.Parse(core.Substring(0, 4), CultureInfo.InvariantCulture);
            int month = int.Parse(core.Substring(4, 2), CultureInfo.InvariantCulture);
            int day = int.Parse(core.Substring(6, 2), CultureInfo.InvariantCulture);
            int hour = int.Parse(core.Substring(8, 2), CultureInfo.InvariantCulture);
            int minute = 0;
            int second = 0;
            int pos = 10;
            if (core.Length >= 12)
            {
                minute = int.Parse(core.Substring(10, 2), CultureInfo.InvariantCulture);
                pos = 12;
            }

            if (core.Length >= 14)
            {
                second = int.Parse(core.Substring(12, 2), CultureInfo.InvariantCulture);
                pos = 14;
            }

            if (pos != core.Length)
            {
                throw new AsnException("GeneralizedTime has trailing fractional seconds (unsupported): " + s);
            }

            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }

        private byte[] ReadPrimitiveContent(byte expectedTag)
        {
            this.EnsureData(1);
            byte actual = this.data[this.position];
            if (actual != expectedTag)
            {
                throw new AsnException($"Expected tag 0x{expectedTag:X2}, got 0x{actual:X2}.");
            }

            (byte tag, byte[] content) = this.ReadTlv();
            return content;
        }

        private byte[] ReadConstructedContent(byte expectedTag)
        {
            this.EnsureData(1);
            byte actual = this.data[this.position];
            if (actual != expectedTag)
            {
                throw new AsnException($"Expected constructed tag 0x{expectedTag:X2}, got 0x{actual:X2}.");
            }

            (byte tag, byte[] content) = this.ReadTlv();
            return content;
        }

        private void EnsureData(int count)
        {
            if (this.Remaining < count)
            {
                throw new AsnException("Unexpected end of data.");
            }
        }
    }
}
