namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    /// Defines the PropertyIdentifier enumeration.
    /// </summary>
    internal enum PropertyIdentifier : ushort
    {
        //PST SPECIFIC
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
        /// The PidTagImportance method.
        /// </summary>
        PidTagImportance = 0x0017,
        /// <summary>
        /// The PidTagMessageClass method.
        /// </summary>
        PidTagMessageClass = 0x001A,
        /// <summary>
        /// The PidTagOriginatorDeliveryReportRequested method.
        /// </summary>
        PidTagOriginatorDeliveryReportRequested = 0x0023,
        /// <summary>
        /// The PidTagPriority method.
        /// </summary>
        PidTagPriority = 0x0026,
        /// <summary>
        /// The PidTagReadReceiptRequested method.
        /// </summary>
        PidTagReadReceiptRequested = 0x0029,
        /// <summary>
        /// The PidTagRecipientReassignmentProhibited method.
        /// </summary>
        PidTagRecipientReassignmentProhibited = 0x002B,
        /// <summary>
        /// The PidTagOriginalSensitivity method.
        /// </summary>
        PidTagOriginalSensitivity = 0x002E,
        /// <summary>
        /// The PidTagSensitivity method.
        /// </summary>
        PidTagSensitivity = 0x0036,
        /// <summary>
        /// The PidTagSubject method.
        /// </summary>
        PidTagSubject = 0x0037,
        /// <summary>
        /// The PidTagClientSubmitTime method.
        /// </summary>
        PidTagClientSubmitTime = 0x0039,
        /// <summary>
        /// The PidTagSentRepresentingSearchKey method.
        /// </summary>
        PidTagSentRepresentingSearchKey = 0x003B,
        /// <summary>
        /// The PidTagReceivedByEntryId method.
        /// </summary>
        PidTagReceivedByEntryId = 0x003F,
        /// <summary>
        /// The PidTagReceivedByName method.
        /// </summary>
        PidTagReceivedByName = 0x0040,
        /// <summary>
        /// The PidTagSentRepresentingEntryId method.
        /// </summary>
        PidTagSentRepresentingEntryId = 0x0041,
        /// <summary>
        /// The PidTagSentRepresentingName method.
        /// </summary>
        PidTagSentRepresentingName = 0x0042,
        /// <summary>
        /// The PidTagReceivedRepresentingEntryId method.
        /// </summary>
        PidTagReceivedRepresentingEntryId = 0x0043,
        /// <summary>
        /// The PidTagReceivedRepresentingName method.
        /// </summary>
        PidTagReceivedRepresentingName = 0x0044,
        /// <summary>
        /// The PidTagOriginalSubject method.
        /// </summary>
        PidTagOriginalSubject = 0x0049,
        /// <summary>
        /// The PidTagOriginalAuthorName method.
        /// </summary>
        PidTagOriginalAuthorName = 0x004D,
        /// <summary>
        /// The PidTagReplyRecipientNames method.
        /// </summary>
        PidTagReplyRecipientNames = 0x0050,
        /// <summary>
        /// The PidTagReceivedBySearchKey method.
        /// </summary>
        PidTagReceivedBySearchKey = 0x0051,
        /// <summary>
        /// The PidTagReceivedRepresentingSearchKey method.
        /// </summary>
        PidTagReceivedRepresentingSearchKey = 0x0052,
        /// <summary>
        /// The PidTagReadReceiptSearchKey method.
        /// </summary>
        PidTagReadReceiptSearchKey = 0x0053,
        /// <summary>
        /// The PidTagReportSearchKey method.
        /// </summary>
        PidTagReportSearchKey = 0x0054,
        /// <summary>
        /// The PidTagOriginalDeliveryTime method.
        /// </summary>
        PidTagOriginalDeliveryTime = 0x0055,
        /// <summary>
        /// The PidTagOriginalAuthorSearchKey method.
        /// </summary>
        PidTagOriginalAuthorSearchKey = 0x0056,
        /// <summary>
        /// The PidTagMessageToMe method.
        /// </summary>
        PidTagMessageToMe = 0x0057,
        /// <summary>
        /// The PidTagMessageCcMe method.
        /// </summary>
        PidTagMessageCcMe = 0x0058,
        /// <summary>
        /// The PidTagMessageRecipientMe method.
        /// </summary>
        PidTagMessageRecipientMe = 0x0059,
        /// <summary>
        /// The PidTagOriginalSenderName method.
        /// </summary>
        PidTagOriginalSenderName = 0x005A,

        /// <summary>
        /// The PidTagOriginalSenderEntryId method.
        /// </summary>
        PidTagOriginalSenderEntryId = 0x005B,

        /// <summary>
        /// The PidTagOriginalSenderSearchKey method.
        /// </summary>
        PidTagOriginalSenderSearchKey = 0x005C,

        /// <summary>
        /// The PidTagOriginalSentRepresentingName method.
        /// </summary>
        PidTagOriginalSentRepresentingName = 0x005D,

        /// <summary>
        /// The PidTagOriginalSentRepresentingEntryId method.
        /// </summary>
        PidTagOriginalSentRepresentingEntryId = 0x005E,

        /// <summary>
        /// The PidTagOriginalSentRepresentingSearchKey method.
        /// </summary>
        PidTagOriginalSentRepresentingSearchKey = 0x005F,

        /// <summary>
        ///     Appointment start date and time
        /// </summary>
        PidTagStartDate = 0x0060,

        /// <summary>
        ///     Appointment end date and time
        /// </summary>
        PidTagEndDate = 0x0061,

        /// <summary>
        /// The PidTagOwnerAppomentId method.
        /// </summary>
        PidTagOwnerAppomentId = 0x0062,

        /// <summary>
        /// The PidTagResponseRequested method.
        /// </summary>
        PidTagResponseRequested = 0x0063,

        /// <summary>
        /// The PidTagSentRepresentingAddressType method.
        /// </summary>
        PidTagSentRepresentingAddressType = 0x0064,

        /// <summary>
        /// The PidTagSentRepresentingEmailAddress method.
        /// </summary>
        PidTagSentRepresentingEmailAddress = 0x0065,

        /// <summary>
        ///     Contains the address type of the sender of
        ///     the first version of a message, that is, the
        ///     message before being forwarded or replied to.
        /// </summary>
        PidTagOriginalSenderAddressType = 0x0066,

        /// <summary>
        ///     Contains the e-mail address of the sender
        ///     of the first version of a message, that is,
        ///     the message before being forwarded or
        ///     replied to.
        /// </summary>
        PidTagOriginalSenderEmailAddress = 0x0067,

        /// <summary>
        /// The PidTagOriginalSentRepresentingAddressType method.
        /// </summary>
        PidTagOriginalSentRepresentingAddressType = 0x0068,

        /// <summary>
        /// The PidTagOriginalSentRepresentingEmailAddress method.
        /// </summary>
        PidTagOriginalSentRepresentingEmailAddress = 0x0069,

        /// <summary>
        /// The PidTagConversationTopic method.
        /// </summary>
        PidTagConversationTopic = 0x0070,

        /// <summary>
        /// The PidTagConversationIndex method.
        /// </summary>
        PidTagConversationIndex = 0x0071,

        /// <summary>
        /// The PidTagOriginalDisplayBcc method.
        /// </summary>
        PidTagOriginalDisplayBcc = 0x0072,

        /// <summary>
        /// The PidTagOriginalDisplayCc method.
        /// </summary>
        PidTagOriginalDisplayCc = 0x0073,

        /// <summary>
        /// The PidTagOriginalDisplayTo method.
        /// </summary>
        PidTagOriginalDisplayTo = 0x0074,

        /// <summary>
        /// The PidTagReceivedByAddressType method.
        /// </summary>
        PidTagReceivedByAddressType = 0x0075,

        /// <summary>
        /// The PidTagReceivedByEmailAddress method.
        /// </summary>
        PidTagReceivedByEmailAddress = 0x0076,

        /// <summary>
        /// The PidTagReceivedRepresentingAddressType method.
        /// </summary>
        PidTagReceivedRepresentingAddressType = 0x0077,

        /// <summary>
        /// The PidTagReceivedRepresentingEmailAddress method.
        /// </summary>
        PidTagReceivedRepresentingEmailAddress = 0x0078,

        /// <summary>
        /// The PidTagOriginalAuthorAddressType method.
        /// </summary>
        PidTagOriginalAuthorAddressType = 0x0079,

        /// <summary>
        /// The PidTagOriginalAuthorEmailAddress method.
        /// </summary>
        PidTagOriginalAuthorEmailAddress = 0x007A,

        /// <summary>
        /// The PidTagOriginallyIntendedRecipAddrtype method.
        /// </summary>
        PidTagOriginallyIntendedRecipAddrtype = 0x007B,

        /// <summary>
        ///     Contains the e-mail address of the originally intended recipient of an autoforwarded message.
        /// </summary>
        PidTagOriginallyIntendedRecipEmailAddress = 0x007C,

        /// <summary>
        ///     Contains transport-specific message envelope information. These contain the SMTP e-mail headers.
        /// </summary>
        PidTagTransportMessageHeaders = 0x007D,

        /// <summary>
        /// The PidTagDelegation method.
        /// </summary>
        PidTagDelegation = 0x007E,

        /// <summary>
        /// The PidTagTnefCorrelationKey method.
        /// </summary>
        PidTagTnefCorrelationKey = 0x007F,

        /// <summary>
        /// The PidTagContentIntegrityCheck method.
        /// </summary>
        PidTagContentIntegrityCheck = 0x0C00,

        /// <summary>
        /// The PidTagExplicitConversion method.
        /// </summary>
        PidTagExplicitConversion = 0x0C01,

        /// <summary>
        /// The PidTagOriginatorNonDeliveryReportRequested method.
        /// </summary>
        PidTagOriginatorNonDeliveryReportRequested = 0x0c08,

        /// <summary>
        /// The PidTagRecipientType method.
        /// </summary>
        PidTagRecipientType = 0x0C15,

        /// <summary>
        /// The PidTagReplyRequested method.
        /// </summary>
        PidTagReplyRequested = 0x0C17,

        /// <summary>
        /// The PidTagSenderEntryId method.
        /// </summary>
        PidTagSenderEntryId = 0x0C19,

        /// <summary>
        /// The PidTagSenderName method.
        /// </summary>
        PidTagSenderName = 0x0C1A,

        /// <summary>
        /// The PidTagSenderSearchKey method.
        /// </summary>
        PidTagSenderSearchKey = 0x0C1D,

        /// <summary>
        /// The PidTagSenderAddressType method.
        /// </summary>
        PidTagSenderAddressType = 0x0C1E,

        /// <summary>
        /// The PidTagSenderEmailAddress method.
        /// </summary>
        PidTagSenderEmailAddress = 0x0C1F,

        /// <summary>
        ///     Contain the current version of a messagestore.
        /// </summary>
        PidTagCurrentVersion = 0x0E00,

        /// <summary>
        ///     Contains TRUE if a client application wants MAPI to delete the associated message after submission.
        /// </summary>
        PidTagDeleteAfterSubmit = 0x0E01,

        /// <summary>
        ///     Contains an list of the display names of any blind carbon copy (BCC) message recipients, separated by semicolons (;).
        /// </summary>
        PidTagDisplayBcc = 0x0E02,

        /// <summary>
        ///     Contains an list of the display names of any carbon copy (CC) message recipients, separated by semicolons (;).
        /// </summary>
        PidTagDisplayCc = 0x0E03,

        /// <summary>
        ///     Contains a list of the display names of the primary (To) message recipients, separated by semicolons (;)
        /// </summary>
        PidTagDisplayTo = 0x0E04,

        /// <summary>
        ///     Contains a copy of the original message's delivery date and time in a thread.
        /// </summary>
        PidTagMessageDeliveryTime = 0x0E06,

        /// <summary>
        ///     Contains a bitmask of flags that indicate the origin and current state of a message.
        /// </summary>
        PidTagMessageFlags = 0x0E07,

        /// <summary>
        ///     Contains the sum, in bytes, of the sizes of all properties on a message object.
        /// </summary>
        PidTagMessageSize = 0x0E08,

        /// <summary>
        ///     Contains the entry identifier of the folder that contains a folder or message.
        /// </summary>
        PidTagParentEntryId = 0x0E09,

        /// <summary>
        ///     Contains the entry identifier of the folder where the message should be moved after submission.
        /// </summary>
        PidTagSentMailEntryId = 0x0E0A,

        /// <summary>
        /// The PidTagCorrelate method.
        /// </summary>
        PidTagCorrelate = 0x0E0B,

        /// <summary>
        /// The PidTagCorrelateMtsid method.
        /// </summary>
        PidTagCorrelateMtsid = 0x0E0C,

        /// <summary>
        /// The PidTagDiscreteValues method.
        /// </summary>
        PidTagDiscreteValues = 0x0E0E,

        /// <summary>
        /// The PidTagResponsibility method.
        /// </summary>
        PidTagResponsibility = 0x0E0F,

        /// <summary>
        /// The PidTagSpoolerStatus method.
        /// </summary>
        PidTagSpoolerStatus = 0x0E10,

        /// <summary>
        /// The PR_TRANSPORT_STATUS method.
        /// </summary>
        PR_TRANSPORT_STATUS = 0x0E11,

        /// <summary>
        /// The PR_MESSAGE_RECIPIENTS method.
        /// </summary>
        PR_MESSAGE_RECIPIENTS = 0x0E12,

        /// <summary>
        /// The PR_MESSAGE_ATTACHMENTS method.
        /// </summary>
        PR_MESSAGE_ATTACHMENTS = 0x0E13,

        /// <summary>
        /// The PidTagSubmitFlags method.
        /// </summary>
        PidTagSubmitFlags = 0x0E14,

        /// <summary>
        /// The PR_RECIPIENT_STATUS method.
        /// </summary>
        PR_RECIPIENT_STATUS = 0x0E15,

        /// <summary>
        /// The PR_TRANSPORT_KEY method.
        /// </summary>
        PR_TRANSPORT_KEY = 0x0E16,

        /// <summary>
        /// The PidTagMessageStatus method.
        /// </summary>
        PidTagMessageStatus = 0x0E17,

        /// <summary>
        /// The PR_MESSAGE_DOWNLOAD_TIME method.
        /// </summary>
        PR_MESSAGE_DOWNLOAD_TIME = 0x0E18,

        /// <summary>
        /// The PR_CREATION_VERSION method.
        /// </summary>
        PR_CREATION_VERSION = 0x0E19,

        /// <summary>
        /// The PR_MODIFY_VERSION method.
        /// </summary>
        PR_MODIFY_VERSION = 0x0E1A,

        /// <summary>
        /// The PR_HASATTACH method.
        /// </summary>
        PR_HASATTACH = 0x0E1B,

        /// <summary>
        /// The PidTagBodyCrc method.
        /// </summary>
        PidTagBodyCrc = 0x0E1C,

        /// <summary>
        ///     Contains the message subject with any prefix removed.
        /// </summary>
        PidTagNormalizedSubject = 0x0E1D,

        /// <summary>
        ///     Compressed RTF message body in sync with plain text
        /// </summary>
        PidTagRtfInSync = 0x0E1F,

        /// <summary>
        ///     Contains the sum, in bytes, of the sizes of all properties on an attachment.
        /// </summary>
        PidTagAttachSize = 0x0E20,

        /// <summary>
        ///     Contains a number that uniquely identifies the attachment within its parent message.
        /// </summary>
        PidTagAttachNumber = 0x0E21,

        /// <summary>
        ///     Needs preprocessing
        /// </summary>
        PidTagPreprocess = 0x0E22,

        /// <summary>
        /// The PidTagInternetArticleNumber method.
        /// </summary>
        PidTagInternetArticleNumber = 0x0E23,

        /// <summary>
        /// The PR_NEWSGROUP_NAME method.
        /// </summary>
        PR_NEWSGROUP_NAME = 0x0E24,

        /// <summary>
        /// The PR_ORIGINATING_MTA_CERTIFICATE method.
        /// </summary>
        PR_ORIGINATING_MTA_CERTIFICATE = 0x0E25,

        /// <summary>
        /// The PR_PROOF_OF_SUBMISSION method.
        /// </summary>
        PR_PROOF_OF_SUBMISSION = 0x0E26,

        /// <summary>
        /// The PidTagSecurityDescriptor method.
        /// </summary>
        PidTagSecurityDescriptor = 0x0E27,

        /// <summary>
        /// The PR_PRIMARY_SEND_ACCT method.
        /// </summary>
        PR_PRIMARY_SEND_ACCT = 0x0E28,

        /// <summary>
        /// The PR_NEXT_SEND_ACCT method.
        /// </summary>
        PR_NEXT_SEND_ACCT = 0x0E29,

        /// <summary>
        /// The PidTagReplItemid method.
        /// </summary>
        PidTagReplItemid = 0x0E30,
        /// <summary>
        /// The PidTagReplChangenum method.
        /// </summary>
        PidTagReplChangenum = 0x0E33,
        /// <summary>
        /// The PidTagReplVersionHistory method.
        /// </summary>
        PidTagReplVersionHistory = 0x0E34,
        /// <summary>
        /// The PidTagReplFlags method.
        /// </summary>
        PidTagReplFlags = 0x0E38,
        /// <summary>
        /// The PidTagReplCopiedfromVersionhistory method.
        /// </summary>
        PidTagReplCopiedfromVersionhistory = 0x0E3C,

        /// <summary>
        /// The PidTagReplCopiedfromItemid method.
        /// </summary>
        PidTagReplCopiedfromItemid = 0x0E3D,

        /// <summary>
        /// The PR_CREATOR_SID method.
        /// </summary>
        PR_CREATOR_SID = 0x0E58,

        /// <summary>
        /// The PR_LAST_MODIFIER_SID method.
        /// </summary>
        PR_LAST_MODIFIER_SID = 0x0E59,

        /// <summary>
        /// The PR_MIME_HANDLER_CLASSID method.
        /// </summary>
        PR_MIME_HANDLER_CLASSID = 0x0E5E,

        /// <summary>
        /// The PR_URL_COMP_NAME_POSTFIX method.
        /// </summary>
        PR_URL_COMP_NAME_POSTFIX = 0x0E61,

        /// <summary>
        /// The PidTagUrlCompNameSet method.
        /// </summary>
        PidTagUrlCompNameSet = 0x0E62,

        /// <summary>
        /// The PR_SUBFOLDER_CT method.
        /// </summary>
        PR_SUBFOLDER_CT = 0x0E63,

        /// <summary>
        /// The PR_DELETED_SUBFOLDER_CT method.
        /// </summary>
        PR_DELETED_SUBFOLDER_CT = 0x0E64,

        /// <summary>
        /// The PR_DELETE_TIME method.
        /// </summary>
        PR_DELETE_TIME = 0x0E66,

        /// <summary>
        /// The PR_AGE_LIMIT method.
        /// </summary>
        PR_AGE_LIMIT = 0x0E67,

        /// <summary>
        /// The PidTagTrustSender method.
        /// </summary>
        PidTagTrustSender = 0x0E79,

        /// <summary>
        /// The PR_ATTACH_VIRUS_SCAN_INFO method.
        /// </summary>
        PR_ATTACH_VIRUS_SCAN_INFO = 0x0E96,

        /// <summary>
        /// The PidTagAccess method.
        /// </summary>
        PidTagAccess = 0x0FF4,

        /// <summary>
        /// The PidTagRowType method.
        /// </summary>
        PidTagRowType = 0x0FF5,

        /// <summary>
        /// The PidTagInstanceKey method.
        /// </summary>
        PidTagInstanceKey = 0x0FF6,

        /// <summary>
        /// The PidTagAccessLevel method.
        /// </summary>
        PidTagAccessLevel = 0x0FF7,

        /// <summary>
        /// The PidTagMappingSignature method.
        /// </summary>
        PidTagMappingSignature = 0x0FF8,

        /// <summary>
        /// The PidTagRecordKey method.
        /// </summary>
        PidTagRecordKey = 0x0FF9,

        /// <summary>
        ///     Contains the unique binary-comparable identifier (record key) of the message store in which an object resides.
        /// </summary>
        PidTagStoreRecordKey = 0x0FFA,

        /// <summary>
        ///     Contains the unique entry identifier of the message store where an object resides.
        /// </summary>
        PidTagStoreEntryId = 0x0FFB,

        /// <summary>
        ///     Contains a bitmap of a half-size icon (16 × 16 ICO) for a form.
        /// </summary>
        PidTagMiniIcon = 0x0FFC,

        /// <summary>
        /// The PidTagIcon method.
        /// </summary>
        PidTagIcon = 0x0FFD,

        /// <summary>
        /// The PidTagObjectType method.
        /// </summary>
        PidTagObjectType = 0x0FFE,

        /// <summary>
        /// The PidTagEntryId method.
        /// </summary>
        PidTagEntryId = 0x0FFF,
        /// <summary>
        /// The PidTagBody method.
        /// </summary>
        PidTagBody = 0x1000,
        /// <summary>
        /// The PidTagReportText method.
        /// </summary>
        PidTagReportText = 0x1001,

        /// <summary>
        /// The PidTagOriginatorAndDistributionListExpansionHistory method.
        /// </summary>
        PidTagOriginatorAndDistributionListExpansionHistory = 0x1002,

        /// <summary>
        /// The PidTagReportingDistributionListName method.
        /// </summary>
        PidTagReportingDistributionListName = 0x1003,

        /// <summary>
        /// The PidTagReportingMessageTransferAgentCertificate method.
        /// </summary>
        PidTagReportingMessageTransferAgentCertificate = 0x1004,

        /// <summary>
        /// The PidTagRtfSyncBodyCrc method.
        /// </summary>
        PidTagRtfSyncBodyCrc = 0x1006,

        /// <summary>
        /// The PidTagRtfSyncBodyCount method.
        /// </summary>
        PidTagRtfSyncBodyCount = 0x1007,

        /// <summary>
        /// The PidTagRtfSyncBodyTag method.
        /// </summary>
        PidTagRtfSyncBodyTag = 0x1008,

        /// <summary>
        /// The PidTagRtfCompressed method.
        /// </summary>
        PidTagRtfCompressed = 0x1009,

        /// <summary>
        /// The PidTagRtfSyncPrefixCount method.
        /// </summary>
        PidTagRtfSyncPrefixCount = 0x1010,

        /// <summary>
        /// The PidTagRtfSyncTrailingCount method.
        /// </summary>
        PidTagRtfSyncTrailingCount = 0x1011,

        /// <summary>
        /// The PidTagOriginallyIntendedRecipEntryId method.
        /// </summary>
        PidTagOriginallyIntendedRecipEntryId = 0x1012,
        /// <summary>
        /// The PidTagBodyHtml method.
        /// </summary>
        PidTagBodyHtml = 0x1013,
        /// <summary>
        /// The PidTagInternetMessageId method.
        /// </summary>
        PidTagInternetMessageId = 0x1035,

        /// <summary>
        /// The PidTagInternetReferences method.
        /// </summary>
        PidTagInternetReferences = 0x1039,

        /// <summary>
        /// The PidTagInReplyToId method.
        /// </summary>
        PidTagInReplyToId = 0x1042,

        /// <summary>
        /// The PidTagIconIndex method.
        /// </summary>
        PidTagIconIndex = 0x1080,

        /// <summary>
        /// The PidTagLastVerbExecuted method.
        /// </summary>
        PidTagLastVerbExecuted = 0x1081,

        /// <summary>
        /// The PidTagLastVerbExecutionTime method.
        /// </summary>
        PidTagLastVerbExecutionTime = 0x1082,

        /// <summary>
        /// The PidTagBlockStatus method.
        /// </summary>
        PidTagBlockStatus = 0x1096,
        /// <summary>
        /// The PidTagItemTemporaryFlags method.
        /// </summary>
        PidTagItemTemporaryFlags = 0x1097,
        /// <summary>
        /// The PidTagICalendarStartTime method.
        /// </summary>
        PidTagICalendarStartTime = 0x10C3,

        /// <summary>
        /// The PidTagICalendarEndTime method.
        /// </summary>
        PidTagICalendarEndTime = 0x10C4,

        /// <summary>
        /// The Unknown_10F2 method.
        /// </summary>
        Unknown_10F2 = 0x10F2,

        /// <summary>
        /// The PidTagUrlCompName method.
        /// </summary>
        PidTagUrlCompName = 0x10F3,

        /// <summary>
        /// The PidTagAttributeHidden method.
        /// </summary>
        PidTagAttributeHidden = 0x10F4,

        /// <summary>
        /// The PidTagAttributeSystem method.
        /// </summary>
        PidTagAttributeSystem = 0x10F5,

        /// <summary>
        /// The PidTagAttributeReadOnly method.
        /// </summary>
        PidTagAttributeReadOnly = 0x10F6,
        /// <summary>
        /// The PidTagRowid method.
        /// </summary>
        PidTagRowid = 0x3000,
        /// <summary>
        /// The PidTagDisplayName method.
        /// </summary>
        PidTagDisplayName = 0x3001,
        
        /// <summary>
        /// The PidTagAddressType method.
        /// </summary>
        PidTagAddressType = 0x3002,
        /// <summary>
        /// The PidTagEmailAddress method.
        /// </summary>
        PidTagEmailAddress = 0x3003,
        /// <summary>
        /// The PidTagComment method.
        /// </summary>
        PidTagComment = 0x3004,

        /// <summary>
        ///     Contains an integer that represents the relative level of indentation, or depth, of an object in a hierarchy table.
        /// </summary>
        PidTagDepth = 0x3005,

        /// <summary>
        ///     Contains the display name of a provider.
        /// </summary>
        PidTagProviderDisplayName = 0x3006,

        /// <summary>
        ///     
        /// </summary>
        PidTagCreationTime = 0x3007,

        /// <summary>
        /// The PidTagLastModificationTime method.
        /// </summary>
        PidTagLastModificationTime = 0x3008,

        /// <summary>
        /// The PidTagResourceFlags method.
        /// </summary>
        PidTagResourceFlags = 0x3009,

        /// <summary>
        /// The PidTagProviderDisplay method.
        /// </summary>
        PidTagProviderDisplay = 0x300A,

        /// <summary>
        /// The PidTagSearchKey method.
        /// </summary>
        PidTagSearchKey = 0x300B,

        /// <summary>
        /// The PidTagProviderUid method.
        /// </summary>
        PidTagProviderUid = 0x300C,

        /// <summary>
        /// The PidTagProviderOrdinal method.
        /// </summary>
        PidTagProviderOrdinal = 0x300D,
        /// <summary>
        /// The PidTagContentCount method.
        /// </summary>
        PidTagContentCount = 0x3602,
        /// <summary>
        /// The PidTagContentUnreadCount method.
        /// </summary>
        PidTagContentUnreadCount = 0x3603,
        /// <summary>
        /// The PidTagAssociatedContentCount method.
        /// </summary>
        PidTagAssociatedContentCount = 0x3617,
        /// <summary>
        /// The PidTagAttachDataObject method.
        /// </summary>
        PidTagAttachDataObject = 0x3701,
        /// <summary>
        /// The PidTagAttachFilename method.
        /// </summary>
        PidTagAttachFilename = 0x3704,
        /// <summary>
        /// The PidTagAttachMethod method.
        /// </summary>
        PidTagAttachMethod = 0x3705,
        /// <summary>
        /// The PidTagAttachLongFilename method.
        /// </summary>
        PidTagAttachLongFilename = 0x3707,
        /// <summary>
        /// The PidTagAccount method.
        /// </summary>
        PidTagAccount = 0x3A00,
        /// <summary>
        /// The PidTagRecipientDisplayName method.
        /// </summary>
        PidTagRecipientDisplayName = 0x5FF6,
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
        PidTagMapiFormComposeCommand = 0x682f,
        
        /// <summary>
        /// The PidTagSmtpAddress method.
        /// </summary>
        PidTagSmtpAddress = 0x39FE,
    }
}
