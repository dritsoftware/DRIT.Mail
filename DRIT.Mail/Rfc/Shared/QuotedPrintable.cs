namespace DRIT.Mail.Rfc.Shared
{
    using System;
    using System.IO;
    using System.Text;

    /// <summary>
    ///     Provides Quoted-Printable encoding and decoding per RFC 2045 §6.7.
    /// </summary>
    public static class QuotedPrintable
    {
        private static readonly string HexDigits = "0123456789ABCDEF";

        /// <summary>
        ///     Encodes binary data to a Quoted-Printable string with lines wrapped at 76 characters.
        /// </summary>
        /// <param name="data">The data to process.</param>
        public static string Encode(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            var sb = new StringBuilder(data.Length * 2);
            int lineLength = 0;

            for (int i = 0; i < data.Length; i++)
            {
                byte b = data[i];

                if (b == '\r' && i + 1 < data.Length && data[i + 1] == '\n')
                {
                    sb.Append("\r\n");
                    lineLength = 0;
                    i++;
                    continue;
                }

                string encoded;
                if (b == '=')
                {
                    encoded = "=3D";
                }
                else if (b == 9 || b == 32)
                {
                    bool atEndOfLine = i + 1 >= data.Length ||
                        (i + 1 < data.Length && (data[i + 1] == '\r' || data[i + 1] == '\n'));
                    encoded = atEndOfLine ? ("=" + EncodeByte(b)) : ((char)b).ToString();
                }
                else if (b >= 33 && b <= 126)
                {
                    encoded = ((char)b).ToString();
                }
                else
                {
                    encoded = "=" + EncodeByte(b);
                }

                if (lineLength + encoded.Length > 75)
                {
                    sb.Append("=\r\n");
                    lineLength = 0;
                }

                sb.Append(encoded);
                lineLength += encoded.Length;
            }

            return sb.ToString();
        }

        /// <summary>
        ///     Decodes Quoted-Printable bytes to the original binary data.
        /// </summary>
        /// <param name="data">The data to process.</param>
        public static byte[] Decode(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            using var ms = new MemoryStream();
            int i = 0;
            while (i < data.Length)
            {
                byte b = data[i];

                if (b == '=')
                {
                    if (i + 1 < data.Length && data[i + 1] == '\n')
                    {
                        i += 2;
                        continue;
                    }

                    if (i + 2 < data.Length && data[i + 1] == '\r' && data[i + 2] == '\n')
                    {
                        i += 3;
                        continue;
                    }

                    if (i + 2 < data.Length && IsHexDigit(data[i + 1]) && IsHexDigit(data[i + 2]))
                    {
                        ms.WriteByte((byte)(HexValue(data[i + 1]) << 4 | HexValue(data[i + 2])));
                        i += 3;
                        continue;
                    }

                    ms.WriteByte(b);
                    i++;
                }
                else
                {
                    ms.WriteByte(b);
                    i++;
                }
            }

            return ms.ToArray();
        }

        /// <summary>
        ///     Decodes a Quoted-Printable string (ASCII) to the original binary data.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static byte[] Decode(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            byte[] bytes = Encoding.ASCII.GetBytes(text);
            return Decode(bytes);
        }

        private static string EncodeByte(byte b)
        {
            return new string(new[]
            {
                HexDigits[(b >> 4) & 0xF],
                HexDigits[b & 0xF],
            });
        }

        private static bool IsHexDigit(byte b)
        {
            return (b >= '0' && b <= '9') || (b >= 'A' && b <= 'F') || (b >= 'a' && b <= 'f');
        }

        private static int HexValue(byte b)
        {
            if (b >= '0' && b <= '9')
            {
                return b - '0';
            }

            if (b >= 'A' && b <= 'F')
            {
                return b - 'A' + 10;
            }

            return b - 'a' + 10;
        }
    }
}
