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
        /// Stores the x500 dn value used by this type.
        /// </summary>
        X500DN = 1,

        /// <summary>
        /// Stores the ms mail value used by this type.
        /// </summary>
        MsMail = 2,

        /// <summary>
        /// Stores the smtp value used by this type.
        /// </summary>
        SMTP = 3,

        /// <summary>
        /// Stores the fax value used by this type.
        /// </summary>
        Fax = 4,

        /// <summary>
        /// Stores the professional office system value used by this type.
        /// </summary>
        ProfessionalOfficeSystem = 5,

        /// <summary>
        /// Stores the personal distribution list1 value used by this type.
        /// </summary>
        PersonalDistributionList1 = 6,

        /// <summary>
        /// Stores the personal distribution list2 value used by this type.
        /// </summary>
        PersonalDistributionList2 = 7
    }
}
