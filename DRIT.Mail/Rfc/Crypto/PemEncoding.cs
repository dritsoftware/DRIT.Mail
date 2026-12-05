namespace DRIT.Mail.Rfc.Crypto
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;
    using System.Text.RegularExpressions;

    using DRIT.Mail.Rfc.Crypto.Asn1;

    /// <summary>
    ///     Reads and writes PEM-encoded blocks (RFC 7468). Reading is tolerant of leading
    ///     text and whitespace; writing always produces spec-compliant output with base64
    ///     wrapped at 64 characters per line.
    /// </summary>
    public static class PemEncoding
    {
        private const string BeginPrefix = "-----BEGIN ";
        private const string EndPrefix = "-----END ";
        private const string Suffix = "-----";
        private const int LineWidth = 64;

        private static readonly Regex LabelRegex = new Regex(
            @"^[A-Z0-9 ]+$",
            RegexOptions.Compiled);

        /// <summary>
        ///     Reads the first PEM block from the given text. Returns null if no block is
        ///     found.
        /// </summary>
        /// <param name="pemText">The pem text used by the operation.</param>
        public static PemBlock? ReadFirst(string pemText)
        {
            if (pemText == null)
            {
                throw new ArgumentNullException(nameof(pemText));
            }

            IReadOnlyList<PemBlock> blocks = ReadAll(pemText);
            return blocks.Count > 0 ? blocks[0] : null;
        }

        /// <summary>
        ///     Reads all PEM blocks from the given text.
        /// </summary>
        /// <param name="pemText">The pem text used by the operation.</param>
        public static IReadOnlyList<PemBlock> ReadAll(string pemText)
        {
            if (pemText == null)
            {
                throw new ArgumentNullException(nameof(pemText));
            }

            var result = new List<PemBlock>();
            int index = 0;
            while (index < pemText.Length)
            {
                int beginStart = pemText.IndexOf(BeginPrefix, index, StringComparison.Ordinal);
                if (beginStart < 0)
                {
                    break;
                }

                int labelStart = beginStart + BeginPrefix.Length;
                int labelEnd = pemText.IndexOf(Suffix, labelStart, StringComparison.Ordinal);
                if (labelEnd < 0)
                {
                    break;
                }

                string label = pemText.Substring(labelStart, labelEnd - labelStart).Trim();

                int contentStart = labelEnd + Suffix.Length;
                string endMarker = EndPrefix + label + Suffix;
                int endStart = pemText.IndexOf(endMarker, contentStart, StringComparison.Ordinal);
                if (endStart < 0)
                {
                    break;
                }

                string base64 = pemText.Substring(contentStart, endStart - contentStart);
                byte[] der = DecodeBase64(base64);
                result.Add(new PemBlock(label, der));

                index = endStart + endMarker.Length;
            }

            return result;
        }

        /// <summary>
        ///     Writes a PEM block with the given label and DER data. The base64 content is
        ///     wrapped at 64 characters per line.
        /// </summary>
        /// <param name="label">Specifies the label value.</param>
        /// <param name="derData">The der data used by the operation.</param>
        public static string Write(string label, byte[] derData)
        {
            if (label == null)
            {
                throw new ArgumentNullException(nameof(label));
            }

            if (derData == null)
            {
                throw new ArgumentNullException(nameof(derData));
            }

            if (!LabelRegex.IsMatch(label))
            {
                throw new ArgumentException("PEM label must contain only uppercase letters, digits, and spaces.", nameof(label));
            }

            string base64 = Convert.ToBase64String(derData);

            var sb = new StringBuilder();
            sb.Append(BeginPrefix).Append(label).AppendLine(Suffix);
            for (int i = 0; i < base64.Length; i += LineWidth)
            {
                int take = Math.Min(LineWidth, base64.Length - i);
                sb.AppendLine(base64.Substring(i, take));
            }

            sb.Append(EndPrefix).Append(label).AppendLine(Suffix);
            return sb.ToString();
        }

        private static byte[] DecodeBase64(string text)
        {
            var sb = new StringBuilder(text.Length);
            foreach (char c in text)
            {
                if (!char.IsWhiteSpace(c))
                {
                    sb.Append(c);
                }
            }

            string cleaned = sb.ToString();
            if (cleaned.Length == 0)
            {
                return Array.Empty<byte>();
            }

            int remainder = cleaned.Length % 4;
            if (remainder != 0)
            {
                cleaned = cleaned.PadRight(cleaned.Length + (4 - remainder), '=');
            }

            try
            {
                return Convert.FromBase64String(cleaned);
            }
            catch (FormatException)
            {
                throw new CryptoException("PEM block contains invalid base64 data.");
            }
        }
    }
}
