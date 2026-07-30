namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    /// <summary>
    ///     This enumeration specifies the type of address.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXCDATA 2.8.3.1 RecipientFlags Field
    /// </remarks>
    internal enum RecipientFlagAddressType : uint
    {
        /// <summary>
        /// The no type.
        /// </summary>
        NoType = 0,

        /// <summary>
        /// The X500DN method.
        /// </summary>
        X500DN = 1,

        /// <summary>
        /// The MsMail method.
        /// </summary>
        MsMail = 2,

        /// <summary>
        /// The SMTP method.
        /// </summary>
        SMTP = 3,

        /// <summary>
        /// The Fax method.
        /// </summary>
        Fax = 4,

        /// <summary>
        /// The ProfessionalOfficeSystem method.
        /// </summary>
        ProfessionalOfficeSystem = 5,

        /// <summary>
        /// The PersonalDistributionList1 method.
        /// </summary>
        PersonalDistributionList1 = 6,

        /// <summary>
        /// The PersonalDistributionList2 method.
        /// </summary>
        PersonalDistributionList2 = 7
    }
}
