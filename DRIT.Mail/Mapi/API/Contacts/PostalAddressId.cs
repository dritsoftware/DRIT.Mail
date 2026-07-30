namespace DRIT.Mail.Mapi.API.Contacts
{
    /// <summary>
    ///     Specifies which physical address is the Mailing Address for this contact.
    /// </summary>
    public enum PostalAddressId
    {
        /// <summary>
        ///     No address is selected as the Mailing Address.
        /// </summary>
        NoAddress = 0x00000000,

        /// <summary>
        ///     The Home Address is the Mailing Address.
        /// </summary>
        HomeAddress = 0x00000001,

        /// <summary>
        ///     The Work Address is the Mailing Address.
        /// </summary>
        WorkAddress = 0x00000002,

        /// <summary>
        ///     The Other Address is the Mailing Address.
        /// </summary>
        OtherAddress = 0x00000003
    }
}
