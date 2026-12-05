namespace DRIT.Mail.Rfc.Mime
{
    /// <summary>
    ///     Base class for Internet mail addresses (RFC 5322 §3.4). An InternetAddress is either
    ///     a <see cref="MailboxAddress"/> (a single mailbox) or a <see cref="GroupAddress"/>
    ///     (a named group of mailboxes).
    /// </summary>
    public abstract class InternetAddress
    {
        /// <summary>
        ///     Gets the display name associated with this address, or null if none.
        /// </summary>
        public string? Name { get; protected set; }

        /// <summary>
        /// Processes the to string data.
        /// </summary>
        public abstract override string ToString();
    }
}
