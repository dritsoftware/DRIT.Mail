namespace DRIT.Mail.Mapi.API.Messages
{
    /// <summary>
    /// Defines the FlagString enumeration.
    /// </summary>
    public enum FlagString
    {
        /// <summary>
        /// The Call method.
        /// </summary>
        Call = 0x00000001,
        /// <summary>
        /// The DoNotForward method.
        /// </summary>
        DoNotForward = 0x00000002,
        /// <summary>
        /// The FollowUp method.
        /// </summary>
        FollowUp = 0x00000003,
        /// <summary>
        /// The ForYourInformation method.
        /// </summary>
        ForYourInformation = 0x00000004,
        /// <summary>
        /// The Forward method.
        /// </summary>
        Forward = 0x00000005,
        /// <summary>
        /// The NoResponseNecessary method.
        /// </summary>
        NoResponseNecessary = 0x00000006,
        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        Read = 0x00000007,
        /// <summary>
        /// The Reply method.
        /// </summary>
        Reply = 0x00000008,
        /// <summary>
        /// The ReplyToAll method.
        /// </summary>
        ReplyToAll = 0x00000009,
        /// <summary>
        /// The Review method.
        /// </summary>
        Review = 0x0000000A
    }
}
