namespace DRIT.Mail.Rfc.Smtp
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     The result of a single <see cref="SmtpClient.Send"/> operation.
    ///     Immutable.
    /// </summary>
    public sealed class SmtpDeliveryResult
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpDeliveryResult"/> class.
        /// </summary>
        /// <param name="success">Whether the message was accepted for delivery.</param>
        /// <param name="response">The final DATA response, or null if DATA was not reached.</param>
        /// <param name="recipients">Per-recipient results from RCPT TO.</param>
        /// <param name="error">A transport or protocol exception, if one occurred.</param>
        public SmtpDeliveryResult(
            bool success,
            SmtpResponse? response,
            IReadOnlyList<SmtpRecipientResult> recipients,
            Exception? error)
        {
            this.Success = success;
            this.Response = response;
            this.Recipients = recipients ?? Array.Empty<SmtpRecipientResult>();
            this.Error = error;
        }

        /// <summary>
        ///     Gets a value indicating whether the message was accepted for
        ///     delivery by the server.
        /// </summary>
        public bool Success { get; }

        /// <summary>
        ///     Gets the final server response (the reply to the DATA command's
        ///     message body), or null if DATA was not reached.
        /// </summary>
        public SmtpResponse? Response { get; }

        /// <summary>
        ///     Gets the enhanced status code (RFC 3463, e.g. <c>2.0.0</c>,
        ///     <c>5.1.1</c>) from the final server response, or null if the
        ///     server did not provide one or DATA was not reached. This is a
        ///     convenience accessor for <see cref="Response"/>!.<see cref="SmtpResponse.EnhancedStatusCode"/>.
        /// </summary>
        public string? EnhancedStatusCode => this.Response?.EnhancedStatusCode;

        /// <summary>
        ///     Gets the per-recipient results from the RCPT TO commands.
        /// </summary>
        public IReadOnlyList<SmtpRecipientResult> Recipients { get; }

        /// <summary>
        ///     Gets the transport or protocol exception that caused the failure,
        ///     or null if the delivery completed without an exception.
        /// </summary>
        public Exception? Error { get; }

        /// <summary>
        ///     Returns the string representation of this result.
        /// </summary>
        public override string ToString()
        {
            return this.Success ? "Success" : "Failed";
        }
    }
}