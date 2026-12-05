namespace DRIT.Mail.Rfc.Crypto.Asn1
{
    using System;

    /// <summary>
    ///     Encodes and decodes DER lengths (X.690 §8.1.3). DER requires the minimal number
    ///     of length bytes: short form for 0–127, long form with the minimal count of
    ///     subsequent length bytes for 128+.
    /// </summary>
    internal static class DerLength
    {
        /// <summary>
        ///     Encodes a length value to its DER byte representation.
        /// </summary>
        /// <param name="length">The length value.</param>
        public static byte[] Encode(int length)
        {
            if (length < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(length), "Length cannot be negative.");
            }

            if (length <= 0x7F)
            {
                return new byte[] { (byte)length };
            }

            byte[] tmp = new byte[5];
            int pos = tmp.Length;
            int remaining = length;
            while (remaining > 0)
            {
                tmp[--pos] = (byte)(remaining & 0xFF);
                remaining >>= 8;
            }

            int count = tmp.Length - pos;
            byte[] result = new byte[count + 1];
            result[0] = (byte)(0x80 | count);
            Array.Copy(tmp, pos, result, 1, count);
            return result;
        }

        /// <summary>
        ///     Decodes a DER length starting at the given offset. Returns the decoded length
        ///     and the number of bytes consumed.
        /// </summary>
/// <param name="offset">The offset within the data.</param>
/// <param name="data">The data to process.</param>
        public static (int length, int bytesConsumed) Decode(byte[] data, int offset)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            if (offset < 0 || offset >= data.Length)
            {
                throw new AsnException("Length byte is past end of data.");
            }

            byte first = data[offset];
            if ((first & 0x80) == 0)
            {
                return (first, 1);
            }

            int count = first & 0x7F;
            if (count == 0)
            {
                throw new AsnException("Indefinite-length encoding is not permitted in DER.");
            }

            if (count > 4)
            {
                throw new AsnException("Length exceeds 32-bit range.");
            }

            if (offset + 1 + count > data.Length)
            {
                throw new AsnException("Truncated length bytes.");
            }

            int length = 0;
            for (int i = 0; i < count; i++)
            {
                length = (length << 8) | data[offset + 1 + i];
            }

            if (length < 0)
            {
                throw new AsnException("Length is negative after decode.");
            }

            if (count == 1 && length <= 0x7F)
            {
                throw new AsnException("DER requires minimal length encoding.");
            }

            return (length, count + 1);
        }
    }
}
