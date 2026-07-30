namespace DRIT.Mail.Rfc.VCard
{
    using System.Collections.Generic;

    /// <summary>
    ///     An email address, the value of the <c>EMAIL</c> property (RFC 6350 §6.4.2,
    ///     RFC 2426 §3.3.2).
    /// </summary>
    public sealed class VCardEmail
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="VCardEmail"/> class.
        /// </summary>
        /// <param name="address">The email address.</param>
        /// <param name="types">The email types (e.g. <see cref="VCardEmailType.Internet"/>).</param>
        /// <param name="isPreferred"><c>true</c> if this is the preferred email address.</param>
        public VCardEmail(string address, IReadOnlyList<VCardEmailType> types, bool isPreferred)
        {
            this.Address = address;
            this.Types = types;
            this.IsPreferred = isPreferred;
        }

        /// <summary>
        ///     Gets the email address.
        /// </summary>
        public string Address { get; }

        /// <summary>
        ///     Gets the email types (e.g. <see cref="VCardEmailType.Internet"/>,
        ///     <see cref="VCardEmailType.Work"/>).
        /// </summary>
        public IReadOnlyList<VCardEmailType> Types { get; }

        /// <summary>
        ///     Gets a value indicating whether this is the preferred email address.
        /// </summary>
        public bool IsPreferred { get; }

        /// <summary>
        /// The ToString method.
        /// </summary>
        public override string ToString()
        {
            return this.Address;
        }
    }
}
