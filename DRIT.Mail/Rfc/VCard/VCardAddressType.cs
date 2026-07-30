namespace DRIT.Mail.Rfc.VCard
{
    /// <summary>
    ///     Specifies the type of a delivery address (RFC 6350 §6.3.1, RFC 2426 §3.2.1).
    /// </summary>
    public enum VCardAddressType
    {
        /// <summary>
        ///     Domestic delivery address.
        /// </summary>
        Domestic,

        /// <summary>
        ///     International delivery address.
        /// </summary>
        International,

        /// <summary>
        ///     Postal delivery address.
        /// </summary>
        Postal,

        /// <summary>
        ///     Parcel delivery address.
        /// </summary>
        Parcel,

        /// <summary>
        ///     Home address.
        /// </summary>
        Home,

        /// <summary>
        ///     Work address.
        /// </summary>
        Work,
    }
}