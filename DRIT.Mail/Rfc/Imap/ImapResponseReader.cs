namespace DRIT.Mail.Rfc.Imap
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using SystemText = System.Text.Encoding;

    using DRIT.Mail.Rfc.Net.Transport;

    /// <summary>
    ///     Reads IMAP responses from a transport (RFC 9051). Handles literal
    ///     <c>{N}</c> data blocks by reading exactly N bytes, reconstructing
    ///     the full response text with literal markers preserved and the
    ///     literal bytes stored separately. Parses the response kind (untagged,
    ///     tagged, continuation), status (OK/NO/BAD), and bracketed response
    ///     codes.
    /// </summary>
    internal static class ImapResponseReader
    {
        /// <summary>
        ///     Reads one complete IMAP response from the transport.
        /// </summary>
        /// <param name="transport">The transport to read from.</param>
        /// <returns>The parsed response.</returns>
        /// <exception cref="ImapProtocolException">
        ///     Thrown if the connection is closed or the response is malformed.
        /// </exception>
        public static ImapResponse ReadResponse(ITextProtocolTransport transport, long maxLiteralSize = long.MaxValue)
        {
            if (transport == null)
            {
                throw new ArgumentNullException(nameof(transport));
            }

            byte[]? lineBytes = transport.ReadLine();
            if (lineBytes == null)
            {
                throw new ImapProtocolException(
                    "Connection closed by server before a complete response was received.");
            }

            string line = SystemText.ASCII.GetString(lineBytes);
            var literals = new List<byte[]>();
            var fullText = new StringBuilder(line);

            while (TryMatchLiteralAtEnd(fullText, out long literalLength))
            {
                if (literalLength > maxLiteralSize || literalLength > int.MaxValue)
                {
                    throw new ImapProtocolException(
                        "The server announced a literal of " + literalLength + " bytes, more than the limit of " + maxLiteralSize + ".");
                }

                byte[] literalData = transport.ReadBytes((int)literalLength);
                literals.Add(literalData);

                byte[]? continuationBytes = transport.ReadLine();
                if (continuationBytes == null)
                {
                    throw new ImapProtocolException(
                        "Connection closed by server during a literal response.");
                }

                string continuation = SystemText.ASCII.GetString(continuationBytes);
                fullText.Append(continuation);
            }

            return ParseResponse(fullText.ToString(), literals);
        }

        /// <summary>
        ///     Reads a continuation response (<c>+ ...</c>) from the transport.
        ///     Used during SASL AUTHENTICATE exchanges.
        /// </summary>
        /// <param name="transport">Specifies the transport value.</param>
        public static string ReadContinuation(ITextProtocolTransport transport)
        {
            ImapResponse response = ReadResponse(transport);
            if (response.Kind != ImapResponseKind.Continuation)
            {
                if (response.Kind == ImapResponseKind.Tagged && response.Status == ImapResponseStatus.No)
                {
                    throw new ImapAuthenticationException(
                        "Authentication failed: " + response.Text);
                }

                if (response.Kind == ImapResponseKind.Tagged && response.Status == ImapResponseStatus.Bad)
                {
                    throw new ImapAuthenticationException(
                        "Authentication protocol error: " + response.Text);
                }

                throw new ImapProtocolException(
                    "Expected a continuation response, got: " + response.RawLine);
            }

            return response.Text;
        }

        private static ImapResponse ParseResponse(string text, IReadOnlyList<byte[]> literals)
        {
            if (text.Length == 0)
            {
                throw new ImapProtocolException("Empty response from server.");
            }

            if (text[0] == '*')
            {
                string untaggedText = text.Length > 2 ? text.Substring(2) : string.Empty;
                string? untaggedResponseCode = ExtractResponseCode(untaggedText);
                return new ImapResponse(
                    ImapResponseKind.Untagged, null, ImapResponseStatus.None,
                    untaggedResponseCode, untaggedText, text, literals);
            }

            if (text[0] == '+')
            {
                string contText = text.Length > 2 ? text.Substring(2) : string.Empty;
                return new ImapResponse(
                    ImapResponseKind.Continuation, null, ImapResponseStatus.None,
                    null, contText, text, literals);
            }

            int space1 = text.IndexOf(' ');
            if (space1 < 0)
            {
                throw new ImapProtocolException("Malformed tagged response (no status): " + text);
            }

            string tag = text.Substring(0, space1);
            string rest = text.Substring(space1 + 1);

            int space2 = rest.IndexOf(' ');
            string statusStr;
            string afterStatus;

            if (space2 < 0)
            {
                statusStr = rest;
                afterStatus = string.Empty;
            }
            else
            {
                statusStr = rest.Substring(0, space2);
                afterStatus = rest.Substring(space2 + 1);
            }

            ImapResponseStatus status = ParseStatus(statusStr);

            string? responseCode = null;
            string responseText = afterStatus;

            if (afterStatus.Length > 0 && afterStatus[0] == '[')
            {
                int closeBracket = afterStatus.IndexOf(']');
                if (closeBracket >= 0)
                {
                    responseCode = afterStatus.Substring(1, closeBracket - 1);
                    responseText = afterStatus.Substring(closeBracket + 1).TrimStart();
                }
            }

            return new ImapResponse(
                ImapResponseKind.Tagged, tag, status, responseCode,
                responseText, text, literals);
        }

        private static ImapResponseStatus ParseStatus(string status)
        {
            if (string.Equals(status, "OK", StringComparison.OrdinalIgnoreCase))
            {
                return ImapResponseStatus.Ok;
            }

            if (string.Equals(status, "NO", StringComparison.OrdinalIgnoreCase))
            {
                return ImapResponseStatus.No;
            }

            if (string.Equals(status, "BAD", StringComparison.OrdinalIgnoreCase))
            {
                return ImapResponseStatus.Bad;
            }

            throw new ImapProtocolException("Unknown response status: " + status);
        }

        private static string? ExtractResponseCode(string text)
        {
            if (text.Length < 4)
            {
                return null;
            }

            int spaceIdx = text.IndexOf(' ');
            if (spaceIdx < 0)
            {
                return null;
            }

            string statusStr = text.Substring(0, spaceIdx);
            if (!string.Equals(statusStr, "OK", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(statusStr, "NO", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(statusStr, "BAD", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            int afterStatus = spaceIdx + 1;
            if (afterStatus >= text.Length || text[afterStatus] != '[')
            {
                return null;
            }

            int close = text.IndexOf(']', afterStatus);
            if (close < 0)
            {
                return null;
            }

            return text.Substring(afterStatus + 1, close - afterStatus - 1);
        }

        private static bool TryMatchLiteralAtEnd(StringBuilder text, out long literalLength)
        {
            literalLength = 0;

            if (text.Length < 3 || text[text.Length - 1] != '}')
            {
                return false;
            }

            int brace = text.ToString().LastIndexOf('{', text.Length - 2);
            if (brace < 0)
            {
                return false;
            }

            string inner = text.ToString(brace + 1, text.Length - brace - 2);

            if (inner.Length == 0)
            {
                return false;
            }

            string digits = inner;
            if (inner[inner.Length - 1] == '+')
            {
                digits = inner.Substring(0, inner.Length - 1);
            }

            if (digits.Length == 0)
            {
                return false;
            }

            foreach (char c in digits)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }

            // more digits than a long has: a size that is no size (not an OverflowException)
            if (digits.Length > 18 || !long.TryParse(digits, out literalLength))
            {
                throw new ImapProtocolException("The literal size " + digits + " is too large.");
            }

            return true;
        }
    }
}
