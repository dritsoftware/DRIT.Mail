namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    /// <summary>
    ///     
    /// </summary>
    public enum AddressBookEntryIDType
    {
        /// <summary>
        ///     Local mail user
        /// </summary>
        LocalMailUser = 0x00000000,

        /// <summary>
        ///     Distribution list
        /// </summary>
        DistributionList = 0x00000001,

        /// <summary>
        ///     Bulletin board or public folder
        /// </summary>
        BulletinBoardOrPublicFolder = 0x00000002,

        /// <summary>
        ///     Automated mailbox
        /// </summary>
        AutomatedMailbox = 0x00000003,

        /// <summary>
        ///     Organizational mailbox
        /// </summary>
        OrganizationalMailbox = 0x00000004,

        /// <summary>
        ///     Private distribution list
        /// </summary>
        PrivateDistributionList = 0x00000005,

        /// <summary>
        ///     Remote mail user
        /// </summary>
        RemoteMailUser = 0x00000006,

        /// <summary>
        ///     Container
        /// </summary>
        Container = 0x00000100,

        /// <summary>
        ///     Template
        /// </summary>
        Template = 0x00000101,

        /// <summary>
        ///     One-off user
        /// </summary>
        OneOffUser = 0x00000102,

        /// <summary>
        ///    Search
        /// </summary>
        Search = 0x00000200
    }
}
