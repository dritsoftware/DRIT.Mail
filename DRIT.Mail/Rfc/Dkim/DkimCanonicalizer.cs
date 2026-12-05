namespace DRIT.Mail.Rfc.Dkim
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    ///     DKIM canonicalization algorithms (RFC 6376 §3.4). Canonicalization normalizes
    ///     the message before hashing. Two algorithms are defined for both headers and body:
    ///     "simple" (no changes) and "relaxed" (whitespace normalization).
    /// </summary>
    internal static class DkimCanonicalizer
    {
        private const byte SP = 0x20;
        private const byte TAB = 0x09;
        private const byte CR = 0x0D;
        private const byte LF = 0x0A;

        /// <summary>
        ///     Canonicalizes a raw header (including the terminating CRLF) per the specified
        ///     canonicalization mode.
        /// </summary>
        /// <param name="rawHeaderBytes">The raw header bytes (name + colon + value + CRLF).</param>
        /// <param name="mode">The canonicalization mode.</param>
        /// <returns>The canonicalized header bytes, terminated with CRLF.</returns>
        public static byte[] CanonicalizeHeader(byte[] rawHeaderBytes, DkimCanonicalizationMode mode)
        {
            if (rawHeaderBytes == null)
            {
                throw new ArgumentNullException(nameof(rawHeaderBytes));
            }

            if (mode == DkimCanonicalizationMode.Simple)
            {
                return EnsureCrlfTerminated(rawHeaderBytes);
            }

            return CanonicalizeHeaderRelaxed(rawHeaderBytes);
        }

        /// <summary>
        ///     Canonicalizes the body per the specified canonicalization mode, then applies
        ///     the body length limit (l= tag) if specified.
        /// </summary>
        /// <param name="body">The raw body bytes.</param>
        /// <param name="mode">The body canonicalization mode.</param>
        /// <param name="bodyLength">
        ///     The body length limit (l= tag), or null for no limit. If specified, only the
        ///     first <paramref name="bodyLength"/> bytes of the canonicalized body are returned.
        /// </param>
        /// <returns>The canonicalized body bytes.</returns>
        public static byte[] CanonicalizeBody(byte[] body, DkimCanonicalizationMode mode, long? bodyLength)
        {
            if (body == null)
            {
                throw new ArgumentNullException(nameof(body));
            }

            byte[] canonicalized = mode == DkimCanonicalizationMode.Simple
                ? CanonicalizeBodySimple(body)
                : CanonicalizeBodyRelaxed(body);

            if (bodyLength.HasValue && bodyLength.Value < canonicalized.Length)
            {
                byte[] limited = new byte[bodyLength.Value];
                Array.Copy(canonicalized, 0, limited, 0, limited.Length);
                return limited;
            }

            return canonicalized;
        }

        private static byte[] EnsureCrlfTerminated(byte[] header)
        {
            if (header.Length >= 2 && header[header.Length - 2] == CR && header[header.Length - 1] == LF)
            {
                return header;
            }

            byte[] result = new byte[header.Length + 2];
            Array.Copy(header, 0, result, 0, header.Length);
            result[header.Length] = CR;
            result[header.Length + 1] = LF;
            return result;
        }

        private static byte[] CanonicalizeHeaderRelaxed(byte[] rawHeader)
        {
            int colonIndex = -1;
            for (int i = 0; i < rawHeader.Length; i++)
            {
                if (rawHeader[i] == ':')
                {
                    colonIndex = i;
                    break;
                }
            }

            if (colonIndex < 0)
            {
                return EnsureCrlfTerminated(rawHeader);
            }

            int nameEnd = colonIndex;
            while (nameEnd > 0 && IsWsp(rawHeader[nameEnd - 1]))
            {
                nameEnd--;
            }

            byte[] nameLowered = new byte[nameEnd];
            for (int i = 0; i < nameEnd; i++)
            {
                nameLowered[i] = ToLowerAscii(rawHeader[i]);
            }

            byte[] valueCanonical = CanonicalizeHeaderValue(rawHeader, colonIndex + 1);

            int totalLength = nameLowered.Length + 1 + valueCanonical.Length + 2;
            byte[] result = new byte[totalLength];
            Array.Copy(nameLowered, 0, result, 0, nameLowered.Length);
            result[nameLowered.Length] = (byte)':';
            Array.Copy(valueCanonical, 0, result, nameLowered.Length + 1, valueCanonical.Length);
            result[totalLength - 2] = CR;
            result[totalLength - 1] = LF;
            return result;
        }

        private static byte[] CanonicalizeHeaderValue(byte[] rawHeader, int valueStart)
        {
            var result = new List<byte>(rawHeader.Length - valueStart);
            bool inWhitespace = false;
            bool leadingWhitespace = true;

            for (int i = valueStart; i < rawHeader.Length; i++)
            {
                byte b = rawHeader[i];

                if (b == CR && i + 1 < rawHeader.Length && rawHeader[i + 1] == LF)
                {
                    i++;
                    if (i + 1 < rawHeader.Length && IsWsp(rawHeader[i + 1]))
                    {
                        if (!leadingWhitespace)
                        {
                            inWhitespace = true;
                        }
                    }

                    continue;
                }

                if (b == LF)
                {
                    if (i + 1 < rawHeader.Length && IsWsp(rawHeader[i + 1]))
                    {
                        if (!leadingWhitespace)
                        {
                            inWhitespace = true;
                        }
                    }

                    continue;
                }

                if (IsWsp(b))
                {
                    if (!leadingWhitespace)
                    {
                        inWhitespace = true;
                    }

                    continue;
                }

                if (inWhitespace)
                {
                    result.Add(SP);
                    inWhitespace = false;
                }

                leadingWhitespace = false;
                result.Add(b);
            }

            return result.ToArray();
        }

        private static byte[] CanonicalizeBodySimple(byte[] body)
        {
            int end = body.Length;
            while (end >= 2 && body[end - 2] == CR && body[end - 1] == LF)
            {
                end -= 2;
            }

            if (end == 0)
            {
                // RFC 6376 §3.4.3: an empty body is a single CRLF with "simple".
                return new[] { CR, LF };
            }

            byte[] result = new byte[end + 2];
            Array.Copy(body, 0, result, 0, end);
            result[end] = CR;
            result[end + 1] = LF;
            return result;
        }

        private static byte[] CanonicalizeBodyRelaxed(byte[] body)
        {
            var lines = SplitLines(body);
            var processed = new List<byte[]>(lines.Count);

            foreach (byte[] line in lines)
            {
                processed.Add(CanonicalizeBodyLine(line));
            }

            while (processed.Count > 0 && processed[processed.Count - 1].Length == 0)
            {
                processed.RemoveAt(processed.Count - 1);
            }

            if (processed.Count == 0)
            {
                return Array.Empty<byte>();
            }

            int totalLength = 0;
            foreach (byte[] line in processed)
            {
                totalLength += line.Length + 2;
            }

            byte[] result = new byte[totalLength];
            int offset = 0;
            foreach (byte[] line in processed)
            {
                Array.Copy(line, 0, result, offset, line.Length);
                offset += line.Length;
                result[offset] = CR;
                result[offset + 1] = LF;
                offset += 2;
            }

            return result;
        }

        private static byte[] CanonicalizeBodyLine(byte[] line)
        {
            var result = new List<byte>(line.Length);
            bool inWhitespace = false;

            foreach (byte b in line)
            {
                if (IsWsp(b))
                {
                    inWhitespace = true;
                    continue;
                }

                if (inWhitespace)
                {
                    result.Add(SP);
                    inWhitespace = false;
                }

                result.Add(b);
            }

            return result.ToArray();
        }

        private static List<byte[]> SplitLines(byte[] body)
        {
            var lines = new List<byte[]>();
            int lineStart = 0;

            for (int i = 0; i < body.Length - 1; i++)
            {
                if (body[i] == CR && body[i + 1] == LF)
                {
                    byte[] line = new byte[i - lineStart];
                    Array.Copy(body, lineStart, line, 0, line.Length);
                    lines.Add(line);
                    lineStart = i + 2;
                    i++;
                }
            }

            if (lineStart < body.Length)
            {
                byte[] lastLine = new byte[body.Length - lineStart];
                Array.Copy(body, lineStart, lastLine, 0, lastLine.Length);
                lines.Add(lastLine);
            }

            return lines;
        }

        private static bool IsWsp(byte b)
        {
            return b == SP || b == TAB;
        }

        private static byte ToLowerAscii(byte b)
        {
            if (b >= 0x41 && b <= 0x5A)
            {
                return (byte)(b + 0x20);
            }

            return b;
        }
    }
}
