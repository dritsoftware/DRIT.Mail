namespace DRIT.Mail.Rfc.Smtp
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     A single SMTP reply (RFC 5321 §4.2). Immutable. Multi-line replies
    ///     (e.g. an EHLO response) are assembled into a single
    ///     <see cref="SmtpResponse"/> whose <see cref="Lines"/> collection holds
    ///     the individual text lines.
    /// </summary>
    public sealed class SmtpResponse
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpResponse"/> class.
        /// </summary>
        /// <param name="code">The three-digit reply code.</param>
        /// <param name="text">
        ///     The joined text of all reply lines, space-separated.
        /// </param>
        /// <param name="lines">
        ///     The individual reply text lines (without the code or separator).
        /// </param>
        /// <param name="enhancedStatusCode">
        ///     The enhanced status code (RFC 3463, e.g. <c>2.1.0</c>) if present,
        ///     or null.
        /// </param>
        public SmtpResponse(
            int code,
            string text,
            IReadOnlyList<string> lines,
            string? enhancedStatusCode)
        {
            this.Code = code;
            this.Text = text ?? string.Empty;
            this.Lines = lines ?? Array.Empty<string>();
            this.EnhancedStatusCode = enhancedStatusCode;
        }

        /// <summary>
        ///     Gets the three-digit reply code (e.g. 220, 250, 535).
        /// </summary>
        public int Code { get; }

        /// <summary>
        ///     Gets the joined text of all reply lines, space-separated.
        /// </summary>
        public string Text { get; }

        /// <summary>
        ///     Gets the individual reply text lines (without the code or
        ///     separator character). For a single-line reply, this has one
        ///     entry. For a multi-line EHLO response, each extension is one entry.
        /// </summary>
        public IReadOnlyList<string> Lines { get; }

        /// <summary>
        ///     Gets the enhanced status code (RFC 3463, e.g. <c>2.1.0</c>) if
        ///     the server included one, or null.
        /// </summary>
        public string? EnhancedStatusCode { get; }

        /// <summary>
        ///     Gets a value indicating whether the reply is positive (2xx).
        /// </summary>
        public bool IsPositive => this.Code >= 200 && this.Code < 300;

        /// <summary>
        ///     Gets a value indicating whether the reply is a transient
        ///     negative completion (4xx).
        /// </summary>
        public bool IsTransientNegative => this.Code >= 400 && this.Code < 500;

        /// <summary>
        ///     Gets a value indicating whether the reply is a permanent
        ///     negative completion (5xx).
        /// </summary>
        public bool IsPermanentNegative => this.Code >= 500 && this.Code < 600;

        /// <summary>
        ///     Gets a value indicating whether the reply is negative (4xx or 5xx).
        /// </summary>
        public bool IsNegative => this.IsTransientNegative || this.IsPermanentNegative;

        /// <summary>
        ///     Determines whether the reply code matches the specified value.
        /// </summary>
        /// <param name="code">The expected reply code.</param>
        /// <returns>True if <see cref="Code"/> equals <paramref name="code"/>.</returns>
        public bool IsCode(int code)
        {
            return this.Code == code;
        }

        /// <summary>
        ///     Returns the string representation of this reply.
        /// </summary>
        public override string ToString()
        {
            return this.Code + " " + this.Text;
        }
    }
}