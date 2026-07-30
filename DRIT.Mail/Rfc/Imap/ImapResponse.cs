namespace DRIT.Mail.Rfc.Imap
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     The kind of IMAP response.
    /// </summary>
    internal enum ImapResponseKind
    {
        /// <summary>
        ///     An untagged response (<c>* ...</c>).
        /// </summary>
        Untagged,

        /// <summary>
        ///     A tagged response (<c>A1 OK ...</c>, <c>A1 NO ...</c>,
        ///     <c>A1 BAD ...</c>).
        /// </summary>
        Tagged,

        /// <summary>
        ///     A continuation request (<c>+ ...</c>).
        /// </summary>
        Continuation,
    }

    /// <summary>
    ///     The status of a tagged IMAP response.
    /// </summary>
    internal enum ImapResponseStatus
    {
        /// <summary>
        ///     No status (not a tagged response).
        /// </summary>
        None = 0,

        /// <summary>
        ///     <c>OK</c> — command completed successfully.
        /// </summary>
        Ok = 1,

        /// <summary>
        ///     <c>NO</c> — command failed.
        /// </summary>
        No = 2,

        /// <summary>
        ///     <c>BAD</c> — protocol error / unknown command.
        /// </summary>
        Bad = 3,
    }

    /// <summary>
    ///     A single IMAP response read from the wire. Captures the full text
    ///     (with literal <c>{N}</c> markers preserved), the extracted literal
    ///     byte arrays, and parsed type/status/tag information. Internal to the
    ///     protocol layer.
    /// </summary>
    internal sealed class ImapResponse
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapResponse"/> class.
        /// </summary>
        /// <param name="kind">The response kind.</param>
        /// <param name="tag">The tag, or null for untagged/continuation.</param>
        /// <param name="status">The status for tagged responses.</param>
        /// <param name="responseCode">The bracketed response code, or null.</param>
        /// <param name="text">The response text.</param>
        /// <param name="rawLine">The full response text with literal markers.</param>
        /// <param name="literals">The literal byte arrays extracted from the response.</param>
        public ImapResponse(
            ImapResponseKind kind,
            string? tag,
            ImapResponseStatus status,
            string? responseCode,
            string text,
            string rawLine,
            IReadOnlyList<byte[]> literals)
        {
            this.Kind = kind;
            this.Tag = tag;
            this.Status = status;
            this.ResponseCode = responseCode;
            this.Text = text ?? string.Empty;
            this.RawLine = rawLine ?? string.Empty;
            this.Literals = literals ?? Array.Empty<byte[]>();
        }

        /// <summary>
        ///     Gets the response kind.
        /// </summary>
        public ImapResponseKind Kind { get; }

        /// <summary>
        ///     Gets the tag for tagged responses, or null for untagged/continuation.
        /// </summary>
        public string? Tag { get; }

        /// <summary>
        ///     Gets the status for tagged responses.
        /// </summary>
        public ImapResponseStatus Status { get; }

        /// <summary>
        ///     Gets the bracketed response code (e.g. <c>UIDVALIDITY 123</c>
        ///     from <c>[UIDVALIDITY 123]</c>), or null.
        /// </summary>
        public string? ResponseCode { get; }

        /// <summary>
        ///     Gets the response text (after tag/status or after response code).
        /// </summary>
        public string Text { get; }

        /// <summary>
        ///     Gets the full response text with <c>{N}</c> literal markers
        ///     preserved and the corresponding bytes in <see cref="Literals"/>.
        /// </summary>
        public string RawLine { get; }

        /// <summary>
        ///     Gets the literal byte arrays extracted from the response, in the
        ///     order their <c>{N}</c> markers appear in <see cref="RawLine"/>.
        /// </summary>
        public IReadOnlyList<byte[]> Literals { get; }
    }
}