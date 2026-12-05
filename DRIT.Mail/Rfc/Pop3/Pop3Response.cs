namespace DRIT.Mail.Rfc.Pop3
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     A POP3 server response. POP3 responses are simpler than SMTP/IMAP:
    ///     a status indicator (<c>+OK</c> or <c>-ERR</c>) followed by text.
    ///     For multi-line responses (RETR, TOP, CAPA, LIST, UIDL), the body
    ///     follows on subsequent lines until a terminator line containing a
    ///     single <c>.</c>. Immutable.
    /// </summary>
    public sealed class Pop3Response
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3Response"/> class.
        /// </summary>
        /// <param name="success">Whether the response is +OK.</param>
        /// <param name="text">The text after the status indicator.</param>
        /// <param name="bodyLines">
        ///     For multi-line responses, the de-dot-stuffed body lines.
        /// </param>
        public Pop3Response(bool success, string text, IReadOnlyList<string> bodyLines)
        {
            this.Success = success;
            this.Text = text ?? string.Empty;
            this.BodyLines = bodyLines ?? Array.Empty<string>();
        }

        /// <summary>
        ///     Gets a value indicating whether the response is +OK.
        /// </summary>
        public bool Success { get; }

        /// <summary>
        ///     Gets the text after the status indicator (+OK or -ERR).
        /// </summary>
        public string Text { get; }

        /// <summary>
        ///     Gets the de-dot-stuffed body lines for multi-line responses.
        /// </summary>
        public IReadOnlyList<string> BodyLines { get; }
    }
}
