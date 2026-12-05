namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    ///     2.1.2 Properties
    /// </summary>
    internal enum PstPropertyTag : ushort
    {
        /// <summary>
        /// Identifies the MAPI property tag for nameid bucket count.
        /// </summary>
        PidTagNameidBucketCount = 0x0001,
        /// <summary>
        /// Identifies the MAPI property tag for nameid stream guid.
        /// </summary>
        PidTagNameidStreamGuid = 0x0002,
        /// <summary>
        /// Identifies the MAPI property tag for nameid stream entry.
        /// </summary>
        PidTagNameidStreamEntry = 0x0003,
        /// <summary>
        /// Identifies the MAPI property tag for nameid stream string.
        /// </summary>
        PidTagNameidStreamString = 0x0004,
        /// <summary>
        /// Identifies the MAPI property tag for nameid bucket base.
        /// </summary>
        PidTagNameidBucketBase = 0x1000,
        /// <summary>
        /// Identifies the MAPI property tag for item temporary flags.
        /// </summary>
        PidTagItemTemporaryFlags = 0x1097,
        /// <summary>
        /// Identifies the MAPI property tag for pst body prefix.
        /// </summary>
        PidTagPstBodyPrefix = 0x6619,
        /// <summary>
        /// Identifies the MAPI property tag for pst best body proptag.
        /// </summary>
        PidTagPstBestBodyProptag = 0x661D,
        /// <summary>
        /// Identifies the MAPI property tag for pst lr no restrictions.
        /// </summary>
        PidTagPstLrNoRestrictions = 0x6633,
        /// <summary>
        /// Identifies the MAPI property tag for pst hidden count.
        /// </summary>
        PidTagPstHiddenCount = 0x6635,
        /// <summary>
        /// Identifies the MAPI property tag for pst hidden unread.
        /// </summary>
        PidTagPstHiddenUnread = 0x6636,
        /// <summary>
        /// Identifies the MAPI property tag for latest pst ensure.
        /// </summary>
        PidTagLatestPstEnsure = 0x66FA,
        /// <summary>
        ///     Undocumented PST ensure property written by Outlook when creating a new
        ///     message store. Required for Outlook compatibility. Reference: MS-PST 2.4.3.
        /// </summary>
        PidTagPstEnsure = 0x66FC,
        /// <summary>
        /// Identifies the MAPI property tag for pst ipmsub tree descendant.
        /// </summary>
        PidTagPstIpmsubTreeDescendant = 0x6705,
        /// <summary>
        /// Identifies the MAPI property tag for pst sub tree container.
        /// </summary>
        PidTagPstSubTreeContainer = 0x6772,
        /// <summary>
        /// Identifies the MAPI property tag for ltp parent nid.
        /// </summary>
        PidTagLtpParentNid = 0x67f1,
        /// <summary>
        /// Identifies the MAPI property tag for ltp row id.
        /// </summary>
        PidTagLtpRowId = 0x67f2,
        /// <summary>
        /// Identifies the MAPI property tag for ltp row ver.
        /// </summary>
        PidTagLtpRowVer = 0x67f3,
        /// <summary>
        /// Identifies the MAPI property tag for pst password.
        /// </summary>
        PidTagPstPassword = 0x67ff,
        /// <summary>
        /// Identifies the MAPI property tag for mapi form compose command.
        /// </summary>
        PidTagMapiFormComposeCommand = 0x682f
    }
}
