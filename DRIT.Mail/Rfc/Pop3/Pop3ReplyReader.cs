namespace DRIT.Mail.Rfc.Pop3
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    using DRIT.Mail.Rfc.Net.Transport;

    /// <summary>
    ///     Reads POP3 replies from a transport (RFC 1939). POP3 responses are
    ///     simpler than SMTP: a status indicator (+OK or -ERR) followed by
    ///     text. For multi-line responses, the body follows until a
    ///     terminator line containing a single dot.
    /// </summary>
    internal static class Pop3ReplyReader
    {
        /// <summary>
        ///     Reads a single-line POP3 response (+OK or -ERR) from the
        ///     transport.
        /// </summary>
        /// <param name="transport">The transport to read from.</param>
        /// <returns>The parsed response.</returns>
        /// <exception cref="Pop3ProtocolException">
        ///     Thrown if the connection is closed or the response is malformed.
        /// </exception>
        public static Pop3Response ReadReply(ITextProtocolTransport transport)
        {
            if (transport == null)
            {
                throw new ArgumentNullException(nameof(transport));
            }

            byte[]? lineBytes = transport.ReadLine();
            if (lineBytes == null)
            {
                throw new Pop3ProtocolException(
                    "Connection closed by server before a complete reply was received.");
            }

            string line = Encoding.ASCII.GetString(lineBytes);
            return ParseStatusLine(line);
        }

        /// <summary>
        ///     Reads a multi-line POP3 response from the transport. After the
        ///     initial +OK/-ERR status line, reads body lines until a
        ///     terminator line containing a single dot. Applies dot-de-stuffing
        ///     (RFC 1939 §3): lines starting with ".." become ".".
        /// </summary>
        /// <param name="transport">The transport to read from.</param>
        /// <returns>The parsed response with de-dot-stuffed body lines.</returns>
        /// <exception cref="Pop3ProtocolException">
        ///     Thrown if the connection is closed before the terminator.
        /// </exception>
        public static Pop3Response ReadMultiLineReply(ITextProtocolTransport transport, long maxBytes = long.MaxValue)
        {
            if (transport == null)
            {
                throw new ArgumentNullException(nameof(transport));
            }

            Pop3Response status = ReadReply(transport);
            if (!status.Success)
            {
                return status;
            }

            var bodyLines = new List<string>();
            long total = 0;

            while (true)
            {
                byte[]? lineBytes = transport.ReadLine();
                if (lineBytes == null)
                {
                    throw new Pop3ProtocolException(
                        "Connection closed by server before multi-line response terminator.");
                }

                total += lineBytes.Length + 2;
                if (total > maxBytes)
                {
                    throw new Pop3ProtocolException("The reply is larger than " + maxBytes + " bytes.");
                }

                string line = Encoding.ASCII.GetString(lineBytes);

                if (line == ".")
                {
                    break;
                }

                // Dot-de-stuffing: if line starts with "..", remove the leading dot.
                if (line.Length > 0 && line[0] == '.')
                {
                    line = line.Substring(1);
                }

                bodyLines.Add(line);
            }

            return new Pop3Response(true, status.Text, bodyLines);
        }

        /// <summary>
        ///     Reads a SASL continuation response from the transport (RFC 5034).
        ///     A SASL continuation line begins with "+ " followed by
        ///     base64-encoded challenge data, or is just "+" with no data.
        ///     A "-ERR" line is surfaced as a
        ///     <see cref="Pop3AuthenticationException"/>.
        /// </summary>
        /// <param name="transport">The transport to read from.</param>
        /// <returns>The base64-encoded challenge text (without the "+ " prefix).</returns>
        /// <exception cref="Pop3AuthenticationException">
        ///     Thrown if the server returns -ERR during the SASL exchange.
        /// </exception>
        /// <exception cref="Pop3ProtocolException">
        ///     Thrown if the connection is closed or the response is malformed.
        /// </exception>
        public static string ReadSaslChallenge(ITextProtocolTransport transport)
        {
            if (transport == null)
            {
                throw new ArgumentNullException(nameof(transport));
            }

            byte[]? lineBytes = transport.ReadLine();
            if (lineBytes == null)
            {
                throw new Pop3ProtocolException(
                    "Connection closed by server during SASL exchange.");
            }

            string line = Encoding.ASCII.GetString(lineBytes);

            if (line == "+")
            {
                return string.Empty;
            }

            if (line.StartsWith("+ ", StringComparison.Ordinal))
            {
                return line.Substring(2);
            }

            if (line.StartsWith("-ERR", StringComparison.OrdinalIgnoreCase))
            {
                string text = line.Length > 4 ? line.Substring(4).Trim() : string.Empty;
                throw new Pop3AuthenticationException(
                    "SASL authentication failed: " + text);
            }

            throw new Pop3ProtocolException(
                $"Malformed SASL continuation response: '{line}'.");
        }

        /// <summary>
        ///     Reads a multi-line POP3 response as raw bytes (for RETR/TOP).
        ///     Applies dot-de-stuffing and reconstructs the message bytes with
        ///     CRLF line endings.
        /// </summary>
        /// <param name="transport">The transport to read from.</param>
        /// <returns>The de-dot-stuffed message bytes.</returns>
        /// <exception cref="Pop3ProtocolException">
        ///     Thrown if the connection is closed before the terminator.
        /// </exception>
        public static byte[] ReadDataReply(ITextProtocolTransport transport, long maxBytes = long.MaxValue)
        {
            if (transport == null)
            {
                throw new ArgumentNullException(nameof(transport));
            }

            Pop3Response status = ReadReply(transport);
            if (!status.Success)
            {
                throw new Pop3ProtocolException(
                    "Server returned -ERR for data request: " + status.Text);
            }

            using var ms = new System.IO.MemoryStream();

            while (true)
            {
                byte[]? lineBytes = transport.ReadLine();
                if (lineBytes == null)
                {
                    throw new Pop3ProtocolException(
                        "Connection closed by server before data terminator.");
                }

                if (lineBytes.Length == 1 && lineBytes[0] == (byte)'.')
                {
                    break;
                }

                // Dot-de-stuffing; the bytes of the line are kept as they are (a message may have 8-bit text).
                int skip = lineBytes.Length > 0 && lineBytes[0] == (byte)'.' ? 1 : 0;
                ms.Write(lineBytes, skip, lineBytes.Length - skip);
                ms.WriteByte(13);
                ms.WriteByte(10);
                if (ms.Length > maxBytes)
                {
                    throw new Pop3ProtocolException("The message is larger than " + maxBytes + " bytes.");
                }
            }

            return ms.ToArray();
        }

        internal static Pop3Response ParseStatusLine(string line)
        {
            if (line.StartsWith("+OK", StringComparison.OrdinalIgnoreCase))
            {
                string text = line.Length > 3 ? line.Substring(3).Trim() : string.Empty;
                return new Pop3Response(true, text, Array.Empty<string>());
            }

            if (line.StartsWith("-ERR", StringComparison.OrdinalIgnoreCase))
            {
                string text = line.Length > 4 ? line.Substring(4).Trim() : string.Empty;
                return new Pop3Response(false, text, Array.Empty<string>());
            }

            throw new Pop3ProtocolException($"Malformed POP3 response: '{line}'.");
        }
    }
}