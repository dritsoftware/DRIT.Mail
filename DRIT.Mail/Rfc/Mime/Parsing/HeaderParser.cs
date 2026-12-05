namespace DRIT.Mail.Rfc.Mime.Parsing
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime.Encodings;
    using DRIT.Mail.Rfc.Shared;

    /// <summary>
    ///     Parses MIME headers from a stream. Handles RFC 5322 §2.2.3 header folding (unfolding)
    ///     and splits headers into name/value pairs with optional parameters.
    /// </summary>
    public static class HeaderParser
    {
        /// <summary>
        ///     Reads all headers from a <see cref="LineReader"/> positioned at the start of the
        ///     header section. Stops at the first blank line (the header/body separator).
        ///     The reader is left positioned just past the blank line.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public static MimeHeaderCollection Parse(LineReader reader)
        {
            return Parse(reader, null);
        }

        /// <summary>
        ///     Reads the headers; <paramref name="fixLine"/> converts each unfolded line before it is split.
        /// </summary>
        internal static MimeHeaderCollection Parse(LineReader reader, Func<string, string>? fixLine)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(nameof(reader));
            }

            var headers = new MimeHeaderCollection();
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (line.Length == 0)
                {
                    break;
                }

                if (fixLine != null)
                {
                    line = fixLine(line);
                }

                int colon = line.IndexOf(':');
                if (colon < 0)
                {
                    continue;
                }

                string name = line.Substring(0, colon).Trim();
                string rawValue = colon + 1 < line.Length ? line.Substring(colon + 1).Trim() : string.Empty;

                var header = ParseHeader(name, rawValue);
                headers.Add(header);
            }

            return headers;
        }

        /// <summary>
        ///     Parses a single header line (already unfolded) into a <see cref="MimeHeader"/>.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="rawValue">The raw value used by the operation.</param>
        public static MimeHeader ParseHeader(string name, string rawValue)
        {
            string decodedValue = EncodedWordDecoder.Decode(rawValue);
            var parameters = new MimeHeaderParameterCollection();

            // Only these two headers have the form "value; name=value" (RFC 2045 §5, RFC 2183). In every other
            // header a semicolon is part of the value: Received, Authentication-Results, DKIM-Signature,
            // address groups, ...
            if (!HasParameters(name))
            {
                return new MimeHeader(name, decodedValue.Trim(), parameters);
            }

            string mainValue = ContentType.ParseParameters(decodedValue, parameters);

            return new MimeHeader(name, mainValue.Trim(), parameters);
        }

        private static bool HasParameters(string name)
        {
            return string.Equals(name, "Content-Type", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "Content-Disposition", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        ///     Reads all header bytes from a stream until the blank line separator. Returns the
        ///     headers as a single unfolded string block. Used when raw access to the header
        ///     section is needed.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public static string ReadHeaderBlock(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using var reader = new LineReader(stream, Encoding.ASCII, LineFoldingMode.Mime, true);
            var sb = new StringBuilder();
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (line.Length == 0)
                {
                    break;
                }

                sb.AppendLine(line);
            }

            return sb.ToString();
        }
    }
}
