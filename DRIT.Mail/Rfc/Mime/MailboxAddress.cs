namespace DRIT.Mail.Rfc.Mime
{
    /// <summary>
    ///     A single mailbox address (RFC 5322 §3.4.1), consisting of an optional display name
    ///     and an email address (e.g. <c>John Doe &lt;john@example.com&gt;</c>).
    /// </summary>
    public sealed class MailboxAddress : InternetAddress
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="MailboxAddress"/> class.
        /// </summary>
        /// <param name="name">The display name, or null if none.</param>
        /// <param name="address">The email address (e.g. <c>user@domain</c>).</param>
        public MailboxAddress(string? name, string address)
        {
            this.Name = name;
            this.Address = address;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MailboxAddress"/> class with no display name.
        /// </summary>
        /// <param name="address">Specifies the address value.</param>
        public MailboxAddress(string address)
            : this(null, address)
        {
        }

        /// <summary>
        ///     Gets the email address (e.g. <c>user@domain</c>).
        /// </summary>
        public string Address { get; }

        /// <summary>
        ///     Gets the RFC 2047 encoded form of the display name, or null if the name is
        ///     ASCII-only or absent.
        /// </summary>
        public string? EncodedName { get; internal set; }

        /// <summary>
        ///     Returns the string representation of this mailbox address.
        ///     If a display name is present, returns <c>Name &lt;address&gt;</c>; otherwise returns
        ///     the bare address.
        /// </summary>
        public override string ToString()
        {
            if (!string.IsNullOrEmpty(this.Name))
            {
                return this.Name + " <" + this.Address + ">";
            }

            return this.Address;
        }
    }
}
