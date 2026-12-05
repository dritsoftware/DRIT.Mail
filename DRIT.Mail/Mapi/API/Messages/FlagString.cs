namespace DRIT.Mail.Mapi.API.Messages
{
    /// <summary>
    /// Defines the available flag string values.
    /// </summary>
    public enum FlagString
    {
        /// <summary>
        /// Stores the call value used by this type.
        /// </summary>
        Call = 0x00000001,
        /// <summary>
        /// Stores the do not forward value used by this type.
        /// </summary>
        DoNotForward = 0x00000002,
        /// <summary>
        /// Stores the follow up value used by this type.
        /// </summary>
        FollowUp = 0x00000003,
        /// <summary>
        /// Stores the for your information value used by this type.
        /// </summary>
        ForYourInformation = 0x00000004,
        /// <summary>
        /// Stores the forward value used by this type.
        /// </summary>
        Forward = 0x00000005,
        /// <summary>
        /// Stores the no response necessary value used by this type.
        /// </summary>
        NoResponseNecessary = 0x00000006,
        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        Read = 0x00000007,
        /// <summary>
        /// Stores the reply value used by this type.
        /// </summary>
        Reply = 0x00000008,
        /// <summary>
        /// Stores the reply to all value used by this type.
        /// </summary>
        ReplyToAll = 0x00000009,
        /// <summary>
        /// Stores the review value used by this type.
        /// </summary>
        Review = 0x0000000A
    }
}
