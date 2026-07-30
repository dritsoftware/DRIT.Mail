namespace DRIT.Mail.Rfc.Smtp
{
    /// <summary>
    ///     The result of a single <c>RCPT TO</c> command within a message
    ///     delivery. Immutable.
    /// </summary>
    public sealed class SmtpRecipientResult
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpRecipientResult"/> class.
        /// </summary>
        /// <param name="address">The recipient email address.</param>
        /// <param name="accepted">Whether the server accepted the recipient.</param>
        /// <param name="response">The server reply to the RCPT TO command, or null.</param>
        public SmtpRecipientResult(string address, bool accepted, SmtpResponse? response)
        {
            this.Address = address;
            this.Accepted = accepted;
            this.Response = response;
        }

        /// <summary>
        ///     Gets the recipient email address.
        /// </summary>
        public string Address { get; }

        /// <summary>
        ///     Gets a value indicating whether the server accepted the recipient.
        /// </summary>
        public bool Accepted { get; }

        /// <summary>
        ///     Gets the server reply to the RCPT TO command, or null if no
        ///     reply was received.
        /// </summary>
        public SmtpResponse? Response { get; }

        /// <summary>
        ///     Returns the string representation of this result.
        /// </summary>
        public override string ToString()
        {
            return this.Address + ": " + (this.Accepted ? "accepted" : "rejected");
        }
    }
}