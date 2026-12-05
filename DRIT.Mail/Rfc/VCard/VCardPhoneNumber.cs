namespace DRIT.Mail.Rfc.VCard
{
    using System.Collections.Generic;

    /// <summary>
    ///     A telephone number, the value of the <c>TEL</c> property (RFC 6350 §6.4.1,
    ///     RFC 2426 §3.3.1).
    /// </summary>
    public sealed class VCardPhoneNumber
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="VCardPhoneNumber"/> class.
        /// </summary>
        /// <param name="number">The telephone number.</param>
        /// <param name="types">The phone types (e.g. <see cref="VCardPhoneType.Work"/>).</param>
        /// <param name="isPreferred"><c>true</c> if this is the preferred phone number.</param>
        public VCardPhoneNumber(string number, IReadOnlyList<VCardPhoneType> types, bool isPreferred)
        {
            this.Number = number;
            this.Types = types;
            this.IsPreferred = isPreferred;
        }

        /// <summary>
        ///     Gets the telephone number.
        /// </summary>
        public string Number { get; }

        /// <summary>
        ///     Gets the phone types (e.g. <see cref="VCardPhoneType.Work"/>,
        ///     <see cref="VCardPhoneType.Cell"/>).
        /// </summary>
        public IReadOnlyList<VCardPhoneType> Types { get; }

        /// <summary>
        ///     Gets a value indicating whether this is the preferred phone number.
        /// </summary>
        public bool IsPreferred { get; }

        /// <summary>
        /// Processes the to string data.
        /// </summary>
        public override string ToString()
        {
            return this.Number;
        }
    }
}
