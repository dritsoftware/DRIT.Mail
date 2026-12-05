namespace DRIT.Mail.Rfc.Mime
{
    using System.Collections;
    using System.Collections.Generic;

    /// <summary>
    ///     A list of <see cref="InternetAddress"/> objects, typically used for the From, To, Cc,
    ///     Bcc, or Reply-To header fields.
    /// </summary>
    public sealed class InternetAddressList : IEnumerable<InternetAddress>
    {
        private readonly List<InternetAddress> addresses;

        /// <summary>
        ///     Initializes a new empty <see cref="InternetAddressList"/>.
        /// </summary>
        public InternetAddressList()
        {
            this.addresses = new List<InternetAddress>();
        }

        /// <summary>
        ///     Initializes a new <see cref="InternetAddressList"/> containing the specified addresses.
        /// </summary>
        /// <param name="addresses">Specifies the addresses value.</param>
        public InternetAddressList(IEnumerable<InternetAddress> addresses)
        {
            this.addresses = new List<InternetAddress>(addresses);
        }

        /// <summary>
        ///     Gets the number of addresses in the list.
        /// </summary>
        public int Count => this.addresses.Count;

        /// <summary>
        ///     Gets all <see cref="MailboxAddress"/> entries in this list, flattening any
        ///     <see cref="GroupAddress"/> members.
        /// </summary>
        public IReadOnlyList<MailboxAddress> Mailboxes
        {
            get
            {
                var result = new List<MailboxAddress>();
                foreach (var addr in this.addresses)
                {
                    if (addr is MailboxAddress mailbox)
                    {
                        result.Add(mailbox);
                    }
                    else if (addr is GroupAddress group)
                    {
                        result.AddRange(group.Members);
                    }
                }

                return result;
            }
        }

        /// <summary>
        ///     Adds an address to the list.
        /// </summary>
        /// <param name="address">Specifies the address value.</param>
        public void Add(InternetAddress address)
        {
            this.addresses.Add(address);
        }

        /// <summary>
        ///     Adds multiple addresses to the list.
        /// </summary>
        /// <param name="addresses">Specifies the addresses value.</param>
        public void AddRange(IEnumerable<InternetAddress> addresses)
        {
            this.addresses.AddRange(addresses);
        }

        /// <summary>
        /// Gets the enumerator.
        /// </summary>
        public IEnumerator<InternetAddress> GetEnumerator()
        {
            return this.addresses.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }
    }
}
