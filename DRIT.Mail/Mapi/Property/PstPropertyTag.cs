namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    ///     2.1.2 Properties
    /// </summary>
    internal enum PstPropertyTag : ushort
    {
        /// <summary>
        /// The PidTagNameidBucketCount method.
        /// </summary>
        PidTagNameidBucketCount = 0x0001,
        /// <summary>
        /// The PidTagNameidStreamGuid method.
        /// </summary>
        PidTagNameidStreamGuid = 0x0002,
        /// <summary>
        /// The PidTagNameidStreamEntry method.
        /// </summary>
        PidTagNameidStreamEntry = 0x0003,
        /// <summary>
        /// The PidTagNameidStreamString method.
        /// </summary>
        PidTagNameidStreamString = 0x0004,
        /// <summary>
        /// The PidTagNameidBucketBase method.
        /// </summary>
        PidTagNameidBucketBase = 0x1000,
        /// <summary>
        /// The PidTagItemTemporaryFlags method.
        /// </summary>
        PidTagItemTemporaryFlags = 0x1097,
        /// <summary>
        /// The PidTagPstBodyPrefix method.
        /// </summary>
        PidTagPstBodyPrefix = 0x6619,
        /// <summary>
        /// The PidTagPstBestBodyProptag method.
        /// </summary>
        PidTagPstBestBodyProptag = 0x661D,
        /// <summary>
        /// The PidTagPstLrNoRestrictions method.
        /// </summary>
        PidTagPstLrNoRestrictions = 0x6633,
        /// <summary>
        /// The PidTagPstHiddenCount method.
        /// </summary>
        PidTagPstHiddenCount = 0x6635,
        /// <summary>
        /// The PidTagPstHiddenUnread method.
        /// </summary>
        PidTagPstHiddenUnread = 0x6636,
        /// <summary>
        /// The PidTagLatestPstEnsure method.
        /// </summary>
        PidTagLatestPstEnsure = 0x66FA,
        /// <summary>
        ///     Undocumented PST ensure property written by Outlook when creating a new
        ///     message store. Required for Outlook compatibility. Reference: MS-PST 2.4.3.
        /// </summary>
        PidTagPstEnsure = 0x66FC,
        /// <summary>
        /// The PidTagPstIpmsubTreeDescendant method.
        /// </summary>
        PidTagPstIpmsubTreeDescendant = 0x6705,
        /// <summary>
        /// The PidTagPstSubTreeContainer method.
        /// </summary>
        PidTagPstSubTreeContainer = 0x6772,
        /// <summary>
        /// The PidTagLtpParentNid method.
        /// </summary>
        PidTagLtpParentNid = 0x67f1,
        /// <summary>
        /// The PidTagLtpRowId method.
        /// </summary>
        PidTagLtpRowId = 0x67f2,
        /// <summary>
        /// The PidTagLtpRowVer method.
        /// </summary>
        PidTagLtpRowVer = 0x67f3,
        /// <summary>
        /// The PidTagPstPassword method.
        /// </summary>
        PidTagPstPassword = 0x67ff,
        /// <summary>
        /// The PidTagMapiFormComposeCommand method.
        /// </summary>
        PidTagMapiFormComposeCommand = 0x682f
    }
}
