namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    /// <summary>
    /// Defines the available recipient row display type values.
    /// </summary>
    internal enum RecipientRowDisplayType
    {
        /// <summary>
        ///     A messaging user
        /// </summary>
        MessagingUser = 0,

        /// <summary>
        ///     A distribution list
        /// </summary>
        DistributionList = 1,

        /// <summary>
        ///     A forum, such as a bulletin board service or a public or shared folder
        /// </summary>
        Forum = 2,

        /// <summary>
        ///     An automated agent
        /// </summary>
        AutomatedAgent = 3,

        /// <summary>
        ///     An Address Book object defined for a large group, such as helpdesk, accounting, coordinator, or department
        /// </summary>
        AddressBook = 4,

        /// <summary>
        ///     A private, personally administered distribution list
        /// </summary>
        PrivateDistributionList = 5,

        /// <summary>
        ///     An Address Book object known to be from a foreign or remote messaging system.
        /// </summary>
        ForeignAddressBook = 6
    }
}
