namespace DRIT.Mail.Rfc.Smtp
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;

    using DRIT.Mail.Rfc.Smtp.Transport;

    /// <summary>
    ///     Reads SMTP replies from a transport and assembles multi-line
    ///     replies into a single <see cref="SmtpResponse"/> (RFC 5321 §4.2.1).
    /// </summary>
    internal static class SmtpReplyReader
    {
        /// <summary>The most lines of one reply (EHLO replies have a few dozen).</summary>
        internal const int MaxReplyLines = 1000;

        /// <summary>
        ///     Reads a complete SMTP reply (which may span multiple lines) from
        ///     the transport.
        /// </summary>
        /// <param name="transport">The transport to read from.</param>
        /// <returns>The assembled reply.</returns>
        /// <exception cref="SmtpProtocolException">
        ///     Thrown if the connection is closed before a complete reply is
        ///     received, or if a reply line is malformed.
        /// </exception>
        public static SmtpResponse ReadReply(ISmtpTransport transport)
        {
            if (transport == null)
            {
                throw new ArgumentNullException(nameof(transport));
            }

            var lines = new List<string>();
            int code = 0;
            string? enhancedCode = null;

            while (true)
            {
                byte[]? lineBytes = transport.ReadLine();
                if (lineBytes == null)
                {
                    throw new SmtpProtocolException(
                        "Connection closed by server before a complete reply was received.");
                }

                string line = Encoding.ASCII.GetString(lineBytes);

                if (line.Length < 4)
                {
                    throw new SmtpProtocolException($"Malformed SMTP reply: '{line}'.");
                }

                if (!int.TryParse(line.Substring(0, 3), NumberStyles.Integer, CultureInfo.InvariantCulture, out int lineCode))
                {
                    throw new SmtpProtocolException($"Malformed SMTP reply code in line: '{line}'.");
                }

                char separator = line[3];
                string text = line.Substring(4);

                if (code == 0)
                {
                    code = lineCode;
                }

                if (enhancedCode == null)
                {
                    enhancedCode = TryExtractEnhancedStatusCode(text);
                }

                lines.Add(text);
                if (lines.Count > MaxReplyLines)
                {
                    throw new SmtpProtocolException("The reply has more than " + MaxReplyLines + " lines.");
                }

                if (separator == ' ')
                {
                    break;
                }

                if (separator == '-')
                {
                    continue;
                }

                throw new SmtpProtocolException($"Malformed SMTP reply separator in line: '{line}'.");
            }

            string joinedText = string.Join(" ", lines);
            return new SmtpResponse(code, joinedText, lines, enhancedCode);
        }

        private static string? TryExtractEnhancedStatusCode(string text)
        {
            // Enhanced status code: X.Y.Z followed by a space or end of string.
            // e.g. "2.1.0 OK" → "2.1.0"
            if (text.Length >= 5 &&
                char.IsDigit(text[0]) &&
                text[1] == '.' &&
                char.IsDigit(text[2]) &&
                text[3] == '.' &&
                char.IsDigit(text[4]) &&
                (text.Length == 5 || text[5] == ' '))
            {
                return text.Substring(0, 5);
            }

            return null;
        }
    }
}