namespace DRIT.Mail.Rfc.Mime
{
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    ///     A group address (RFC 5322 §3.4), consisting of a display name and a list of
    ///     mailbox members (e.g. <c>Friends: alice@example.com, bob@example.com;</c>).
    /// </summary>
    public sealed class GroupAddress : InternetAddress
    {
        private readonly List<MailboxAddress> members;

        /// <summary>
        ///     Initializes a new instance of the <see cref="GroupAddress"/> class.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public GroupAddress(string? name)
        {
            this.Name = name;
            this.members = new List<MailboxAddress>();
        }

        /// <summary>
        ///     Gets the mailbox members of this group.
        /// </summary>
        public IReadOnlyList<MailboxAddress> Members => this.members;

        /// <summary>
        ///     Adds a mailbox to this group.
        /// </summary>
        /// <param name="mailbox">Specifies the mailbox value.</param>
        public void Add(MailboxAddress mailbox)
        {
            this.members.Add(mailbox);
        }

        /// <summary>
        /// Processes the to string data.
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(this.Name ?? string.Empty);
            sb.Append(": ");
            for (int i = 0; i < this.members.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(", ");
                }

                sb.Append(this.members[i].ToString());
            }

            sb.Append(";");
            return sb.ToString();
        }
    }
}
