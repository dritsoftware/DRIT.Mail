namespace DRIT.Mail.Rfc.Dkim
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    ///     A raw header from a DKIM message, preserving the original byte representation
    ///     (including folding whitespace). The <see cref="Name"/> is extracted for matching
    ///     purposes, but the <see cref="RawBytes"/> is used for canonicalization.
    /// </summary>
    internal sealed class DkimRawHeader
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DkimRawHeader"/> class.
        /// </summary>
        /// <param name="name">The header field name (as-is, not lowercased).</param>
        /// <param name="rawBytes">The raw bytes of the entire header (name + ": " + value + CRLF).</param>
        public DkimRawHeader(string name, byte[] rawBytes)
        {
            this.Name = name;
            this.RawBytes = rawBytes;
        }

        /// <summary>
        ///     Gets the header field name (as-is, not lowercased). Used for matching
        ///     against the h= tag.
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Gets the raw bytes of the entire header line, including the name, colon,
        ///     value, any folding whitespace, and the terminating CRLF.
        /// </summary>
        public byte[] RawBytes { get; }
    }

    /// <summary>
    ///     A parsed DKIM message with raw headers and body bytes. Used by the DKIM
    ///     signer and verifier to operate on the exact byte representation of the message.
    /// </summary>
    internal sealed class DkimParsedMessage
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DkimParsedMessage"/> class.
        /// </summary>
        /// <param name="headers">The raw headers in their original order.</param>
        /// <param name="body">The raw body bytes (everything after the header-body separator).</param>
        public DkimParsedMessage(IReadOnlyList<DkimRawHeader> headers, byte[] body)
        {
            this.Headers = headers;
            this.Body = body;
        }

        /// <summary>
        ///     Gets the raw headers in their original order.
        /// </summary>
        public IReadOnlyList<DkimRawHeader> Headers { get; }

        /// <summary>
        ///     Gets the raw body bytes (everything after the header-body separator CRLFCRLF).
        /// </summary>
        public byte[] Body { get; }
    }

    /// <summary>
    ///     A lightweight raw-byte parser that splits an email message into headers and body
    ///     for DKIM processing. Does not decode transfer encodings or parse structured header
    ///     values. Operates on the raw byte representation as transmitted (RFC 6376 §3.4).
    /// </summary>
    internal static class DkimMessageParser
    {
        private static readonly byte[] CrLfCrlf = new byte[] { 0x0D, 0x0A, 0x0D, 0x0A };
        private static readonly byte[] CrLf = new byte[] { 0x0D, 0x0A };

        /// <summary>
        ///     Parses a raw email message into headers and body.
        /// </summary>
        /// <param name="messageBytes">The raw message bytes.</param>
        /// <returns>A <see cref="DkimParsedMessage"/> with headers and body.</returns>
        public static DkimParsedMessage Parse(byte[] messageBytes)
        {
            if (messageBytes == null)
            {
                throw new ArgumentNullException(nameof(messageBytes));
            }

            messageBytes = NormalizeLineEndings(messageBytes);
            int separatorIndex = FindHeaderBodySeparator(messageBytes);
            byte[] headerBlock;
            byte[] body;

            if (separatorIndex < 0)
            {
                headerBlock = messageBytes;
                body = Array.Empty<byte>();
            }
            else
            {
                int headerBlockLength = separatorIndex + CrLf.Length;
                headerBlock = new byte[headerBlockLength];
                Array.Copy(messageBytes, 0, headerBlock, 0, headerBlockLength);

                int bodyStart = separatorIndex + CrLfCrlf.Length;
                int bodyLength = messageBytes.Length - bodyStart;
                body = new byte[bodyLength];
                if (bodyLength > 0)
                {
                    Array.Copy(messageBytes, bodyStart, body, 0, bodyLength);
                }
            }

            IReadOnlyList<DkimRawHeader> headers = ParseHeaders(headerBlock);
            return new DkimParsedMessage(headers, body);
        }

        /// <summary>
        ///     Returns the message with every bare LF made CRLF (a message that was stored
        ///     with Unix line ends is the same message as the one that was transmitted).
        ///     The same array is returned when there is nothing to change.
        /// </summary>
        /// <param name="data">The raw message bytes.</param>
        internal static byte[] NormalizeLineEndings(byte[] data)
        {
            int bare = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] == 0x0A && (i == 0 || data[i - 1] != 0x0D))
                {
                    bare++;
                }
            }

            if (bare == 0)
            {
                return data;
            }

            var result = new byte[data.Length + bare];
            int position = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] == 0x0A && (i == 0 || data[i - 1] != 0x0D))
                {
                    result[position++] = 0x0D;
                }

                result[position++] = data[i];
            }

            return result;
        }

        private static int FindHeaderBodySeparator(byte[] data)
        {
            for (int i = 0; i <= data.Length - 4; i++)
            {
                if (data[i] == 0x0D && data[i + 1] == 0x0A && data[i + 2] == 0x0D && data[i + 3] == 0x0A)
                {
                    return i;
                }
            }

            return -1;
        }

        private static IReadOnlyList<DkimRawHeader> ParseHeaders(byte[] headerBlock)
        {
            var headers = new List<DkimRawHeader>();
            int pos = 0;

            while (pos < headerBlock.Length)
            {
                int headerStart = pos;
                int lineEnd = FindCrLf(headerBlock, pos);

                while (lineEnd >= 0 &&
                       lineEnd + 2 < headerBlock.Length &&
                       (headerBlock[lineEnd + 2] == 0x20 || headerBlock[lineEnd + 2] == 0x09))
                {
                    lineEnd = FindCrLf(headerBlock, lineEnd + 2);
                }

                int headerEnd;
                if (lineEnd < 0)
                {
                    headerEnd = headerBlock.Length;
                }
                else
                {
                    headerEnd = lineEnd + 2;
                }

                if (headerEnd <= headerStart)
                {
                    break;
                }

                byte[] headerBytes = new byte[headerEnd - headerStart];
                Array.Copy(headerBlock, headerStart, headerBytes, 0, headerBytes.Length);

                string name = ExtractHeaderName(headerBytes);

                headers.Add(new DkimRawHeader(name, headerBytes));
                pos = headerEnd;
            }

            return headers;
        }

        private static int FindCrLf(byte[] data, int start)
        {
            for (int i = start; i < data.Length - 1; i++)
            {
                if (data[i] == 0x0D && data[i + 1] == 0x0A)
                {
                    return i;
                }
            }

            return -1;
        }

        private static string ExtractHeaderName(byte[] headerBytes)
        {
            int colon = -1;
            for (int i = 0; i < headerBytes.Length; i++)
            {
                if (headerBytes[i] == ':')
                {
                    colon = i;
                    break;
                }
            }

            if (colon < 0)
            {
                return string.Empty;
            }

            int nameEnd = colon;
            while (nameEnd > 0 && (headerBytes[nameEnd - 1] == 0x20 || headerBytes[nameEnd - 1] == 0x09))
            {
                nameEnd--;
            }

            return Encoding.ASCII.GetString(headerBytes, 0, nameEnd);
        }
    }
}
