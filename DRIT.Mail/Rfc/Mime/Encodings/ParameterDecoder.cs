namespace DRIT.Mail.Rfc.Mime.Encodings
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    ///     Decodes RFC 2231 parameter continuations and charset-encoded parameter values from
    ///     MIME header parameters (e.g. <c>filename*=utf-8''...</c> or
    ///     <c>filename*0=...; filename*1=...</c>).
    /// </summary>
    public static class ParameterDecoder
    {
        /// <summary>
        ///     Decodes RFC 2231 parameters from a collection of raw header parameters.
        ///     Returns a dictionary of decoded parameter names (without continuation suffixes)
        ///     to their decoded string values.
        /// </summary>
        /// <param name="parameters">Specifies the parameters value.</param>
        public static Dictionary<string, string> Decode(IEnumerable<MimeHeaderParameter> parameters)
        {
            if (parameters == null)
            {
                return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }

            var singleValues = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var continuedSections = new Dictionary<string, SortedList<int, (bool encoded, string value)>>(StringComparer.OrdinalIgnoreCase);
            var continuedCharsets = new Dictionary<string, (string charset, string? language)>(StringComparer.OrdinalIgnoreCase);

            foreach (var p in parameters)
            {
                string name = p.Name;
                string value = p.Value;

                int asterisk = name.IndexOf('*');
                if (asterisk < 0)
                {
                    singleValues[name] = value;
                    continue;
                }

                string baseName = name.Substring(0, asterisk);
                string suffix = name.Substring(asterisk + 1);

                if (suffix.Length == 0)
                {
                    // name*=charset'lang'value  (extended single-value parameter)
                    var (charset, language, decoded) = ParseExtendedValue(value);
                    singleValues[baseName] = decoded;
                    continuedCharsets[baseName] = (charset, language);
                }
                else if (int.TryParse(suffix, out int section))
                {
                    // name*N=value (continuation)
                    if (!continuedSections.TryGetValue(baseName, out var list))
                    {
                        list = new SortedList<int, (bool encoded, string value)>();
                        continuedSections[baseName] = list;
                    }

                    list[section] = (false, value);
                }
                else if (suffix.EndsWith("*", StringComparison.Ordinal) && int.TryParse(suffix.Substring(0, suffix.Length - 1), out int sectionNum))
                {
                    // name*N*=charset'lang'value (first continuation segment with charset)
                    // Only the first segment has the charset and language (RFC 2231 §4.1); the others are
                    // percent-encoded octets that go together with it, so they are decoded at the end.
                    string encodedValue = value;
                    int firstQuote = value.IndexOf('\'');
                    int secondQuote = firstQuote < 0 ? -1 : value.IndexOf('\'', firstQuote + 1);
                    if (secondQuote >= 0)
                    {
                        string charset = value.Substring(0, firstQuote);
                        string? language = secondQuote > firstQuote + 1 ? value.Substring(firstQuote + 1, secondQuote - firstQuote - 1) : null;
                        continuedCharsets[baseName] = (charset, language);
                        encodedValue = value.Substring(secondQuote + 1);
                    }

                    if (!continuedSections.TryGetValue(baseName, out var list))
                    {
                        list = new SortedList<int, (bool encoded, string value)>();
                        continuedSections[baseName] = list;
                    }

                    list[sectionNum] = (true, encodedValue);
                }
                else
                {
                    singleValues[name] = value;
                }
            }

            foreach (var kvp in continuedSections)
            {
                bool anyEncoded = false;
                foreach (var section in kvp.Value)
                {
                    anyEncoded |= section.Value.encoded;
                }

                if (!anyEncoded)
                {
                    var plain = new StringBuilder();
                    foreach (var section in kvp.Value)
                    {
                        plain.Append(section.Value.value);
                    }

                    singleValues[kvp.Key] = plain.ToString();
                    continue;
                }

                // The octets of all segments are joined first, then decoded with the charset of the
                // first segment: a character may be split between two segments.
                var octets = new List<byte>();
                foreach (var section in kvp.Value)
                {
                    if (section.Value.encoded)
                    {
                        octets.AddRange(PercentDecodeToBytes(section.Value.value));
                    }
                    else
                    {
                        octets.AddRange(Encoding.UTF8.GetBytes(section.Value.value));
                    }
                }

                string charsetName = continuedCharsets.TryGetValue(kvp.Key, out var known) ? known.charset : string.Empty;
                singleValues[kvp.Key] = DecodeOctets(octets.ToArray(), charsetName);
            }

            return singleValues;
        }

        private static (string charset, string? language, string value) ParseExtendedValue(string value)
        {
            int firstQuote = value.IndexOf('\'');
            if (firstQuote < 0)
            {
                return (string.Empty, null, value);
            }

            string charset = value.Substring(0, firstQuote);
            int secondQuote = value.IndexOf('\'', firstQuote + 1);
            string? language = secondQuote > firstQuote + 1
                ? value.Substring(firstQuote + 1, secondQuote - firstQuote - 1)
                : null;

            string encoded = secondQuote >= 0 && secondQuote + 1 < value.Length
                ? value.Substring(secondQuote + 1)
                : value.Substring(firstQuote + 1);

            string decoded = PercentDecode(encoded, charset);
            return (charset, language, decoded);
        }

        private static string PercentDecode(string text, string charset)
        {
            return DecodeOctets(PercentDecodeToBytes(text).ToArray(), charset);
        }

        private static List<byte> PercentDecodeToBytes(string text)
        {
            var bytes = new List<byte>(text.Length);
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '%' && i + 2 < text.Length)
                {
                    bytes.Add((byte)(HexValue(text[i + 1]) << 4 | HexValue(text[i + 2])));
                    i += 2;
                }
                else
                {
                    bytes.Add((byte)text[i]);
                }
            }

            return bytes;
        }

        private static string DecodeOctets(byte[] octets, string charset)
        {
            Encoding enc;
            try
            {
                enc = string.IsNullOrEmpty(charset) ? Encoding.UTF8 : TextEncodings.Get(charset);
            }
            catch
            {
                enc = Encoding.UTF8;
            }

            return enc.GetString(octets);
        }

        private static int HexValue(char c)
        {
            if (c >= '0' && c <= '9')
            {
                return c - '0';
            }

            if (c >= 'A' && c <= 'F')
            {
                return c - 'A' + 10;
            }

            if (c >= 'a' && c <= 'f')
            {
                return c - 'a' + 10;
            }

            return 0;
        }
    }
}
