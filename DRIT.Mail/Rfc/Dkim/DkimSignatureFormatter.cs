namespace DRIT.Mail.Rfc.Dkim
{
    using System;
    using System.Text;

    /// <summary>
    ///     Formats and folds a DKIM-Signature header per RFC 6376 §3.7. The header is
    ///     folded so that lines are at most 78 characters (excluding the CRLF), with the
    ///     b= tag value typically on its own line(s). Folding is achieved by inserting
    ///     CRLF + SP at appropriate break points (after semicolons, or within the b= and
    ///     bh= base64 values).
    /// </summary>
    internal static class DkimSignatureFormatter
    {
        private const int MaxLineLength = 78;
        private const int MaxWrapChunk = 70;

        /// <summary>
        ///     Formats the unfolded DKIM-Signature header value (without the "DKIM-Signature:"
        ///     prefix) into folded form, with each line no longer than 78 characters
        ///     (excluding CRLF). Returns the header line including the "DKIM-Signature:" prefix
        ///     and a terminating CRLF.
        /// </summary>
        /// <param name="unfoldedValue">
        ///     The unfolded header value (the output of
        ///     <see cref="DkimSignatureHeader.ToString()"/>).
        /// </param>
        /// <returns>The folded header, including the "DKIM-Signature:" prefix and CRLF.</returns>
        public static string Format(string unfoldedValue)
        {
            if (unfoldedValue == null)
            {
                throw new ArgumentNullException(nameof(unfoldedValue));
            }

            string prefix = "DKIM-Signature:";
            string fullLine = prefix + unfoldedValue;
            var result = new StringBuilder(fullLine.Length + 32);

            int pos = 0;
            int currentLineStart = 0;

            while (pos < fullLine.Length)
            {
                int nextSemicolon = fullLine.IndexOf(';', pos);
                int segmentEnd = nextSemicolon >= 0 ? nextSemicolon + 1 : fullLine.Length;
                int segmentLength = segmentEnd - currentLineStart;

                if (currentLineStart + segmentLength > MaxLineLength && currentLineStart > prefix.Length)
                {
                    result.Append("\r\n ");
                    currentLineStart = result.Length - 1;
                }

                if (segmentEnd <= fullLine.Length)
                {
                    int toCopy = segmentEnd - pos;
                    result.Append(fullLine, pos, toCopy);
                    pos = segmentEnd;
                }

                if (nextSemicolon < 0)
                {
                    break;
                }
            }

            result.Append("\r\n");
            return result.ToString();
        }

        /// <summary>
        ///     Folds a long base64 value (the b= signature value) into lines no longer
        ///     than 70 characters, prefixed with a single space on continuation lines.
        /// </summary>
        /// <param name="base64Value">The base64-encoded signature value.</param>
        /// <returns>The folded value, with CRLF + SP between chunks (no trailing CRLF).</returns>
        public static string FoldBase64(string base64Value)
        {
            if (base64Value == null)
            {
                throw new ArgumentNullException(nameof(base64Value));
            }

            if (base64Value.Length == 0)
            {
                return string.Empty;
            }

            var sb = new StringBuilder(base64Value.Length + base64Value.Length / 70 * 3 + 3);
            sb.Append("b=");

            int i = 0;
            while (i < base64Value.Length)
            {
                int take = Math.Min(MaxWrapChunk, base64Value.Length - i);
                if (i > 0)
                {
                    sb.Append("\r\n ");
                }

                sb.Append(base64Value, i, take);
                i += take;
            }

            return sb.ToString();
        }
    }
}
