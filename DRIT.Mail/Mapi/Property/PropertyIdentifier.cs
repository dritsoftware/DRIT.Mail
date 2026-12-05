namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    /// Defines the available property identifier values.
    /// </summary>
    internal enum PropertyIdentifier : ushort
    {
        //PST SPECIFIC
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
        /// Identifies the MAPI property tag for importance.
        /// </summary>
        PidTagImportance = 0x0017,
        /// <summary>
        /// Identifies the MAPI property tag for message class.
        /// </summary>
        PidTagMessageClass = 0x001A,
        /// <summary>
        /// Identifies the MAPI property tag for originator delivery report requested.
        /// </summary>
        PidTagOriginatorDeliveryReportRequested = 0x0023,
        /// <summary>
        /// Identifies the MAPI property tag for priority.
        /// </summary>
        PidTagPriority = 0x0026,
        /// <summary>
        /// Identifies the MAPI property tag for read receipt requested.
        /// </summary>
        PidTagReadReceiptRequested = 0x0029,
        /// <summary>
        /// Identifies the MAPI property tag for recipient reassignment prohibited.
        /// </summary>
        PidTagRecipientReassignmentProhibited = 0x002B,
        /// <summary>
        /// Identifies the MAPI property tag for original sensitivity.
        /// </summary>
        PidTagOriginalSensitivity = 0x002E,
        /// <summary>
        /// Identifies the MAPI property tag for sensitivity.
        /// </summary>
        PidTagSensitivity = 0x0036,
        /// <summary>
        /// Identifies the MAPI property tag for subject.
        /// </summary>
        PidTagSubject = 0x0037,
        /// <summary>
        /// Identifies the MAPI property tag for client submit time.
        /// </summary>
        PidTagClientSubmitTime = 0x0039,
        /// <summary>
        /// Identifies the MAPI property tag for sent representing search key.
        /// </summary>
        PidTagSentRepresentingSearchKey = 0x003B,
        /// <summary>
        /// Identifies the MAPI property tag for received by entry id.
        /// </summary>
        PidTagReceivedByEntryId = 0x003F,
        /// <summary>
        /// Identifies the MAPI property tag for received by name.
        /// </summary>
        PidTagReceivedByName = 0x0040,
        /// <summary>
        /// Identifies the MAPI property tag for sent representing entry id.
        /// </summary>
        PidTagSentRepresentingEntryId = 0x0041,
        /// <summary>
        /// Identifies the MAPI property tag for sent representing name.
        /// </summary>
        PidTagSentRepresentingName = 0x0042,
        /// <summary>
        /// Identifies the MAPI property tag for received representing entry id.
        /// </summary>
        PidTagReceivedRepresentingEntryId = 0x0043,
        /// <summary>
        /// Identifies the MAPI property tag for received representing name.
        /// </summary>
        PidTagReceivedRepresentingName = 0x0044,
        /// <summary>
        /// Identifies the MAPI property tag for original subject.
        /// </summary>
        PidTagOriginalSubject = 0x0049,
        /// <summary>
        /// Identifies the MAPI property tag for original author name.
        /// </summary>
        PidTagOriginalAuthorName = 0x004D,
        /// <summary>
        /// Identifies the MAPI property tag for reply recipient names.
        /// </summary>
        PidTagReplyRecipientNames = 0x0050,
        /// <summary>
        /// Identifies the MAPI property tag for received by search key.
        /// </summary>
        PidTagReceivedBySearchKey = 0x0051,
        /// <summary>
        /// Identifies the MAPI property tag for received representing search key.
        /// </summary>
        PidTagReceivedRepresentingSearchKey = 0x0052,
        /// <summary>
        /// Identifies the MAPI property tag for read receipt search key.
        /// </summary>
        PidTagReadReceiptSearchKey = 0x0053,
        /// <summary>
        /// Identifies the MAPI property tag for report search key.
        /// </summary>
        PidTagReportSearchKey = 0x0054,
        /// <summary>
        /// Identifies the MAPI property tag for original delivery time.
        /// </summary>
        PidTagOriginalDeliveryTime = 0x0055,
        /// <summary>
        /// Identifies the MAPI property tag for original author search key.
        /// </summary>
        PidTagOriginalAuthorSearchKey = 0x0056,
        /// <summary>
        /// Identifies the MAPI property tag for message to me.
        /// </summary>
        PidTagMessageToMe = 0x0057,
        /// <summary>
        /// Identifies the MAPI property tag for message cc me.
        /// </summary>
        PidTagMessageCcMe = 0x0058,
        /// <summary>
        /// Identifies the MAPI property tag for message recipient me.
        /// </summary>
        PidTagMessageRecipientMe = 0x0059,
        /// <summary>
        /// Identifies the MAPI property tag for original sender name.
        /// </summary>
        PidTagOriginalSenderName = 0x005A,

        /// <summary>
        /// Identifies the MAPI property tag for original sender entry id.
        /// </summary>
        PidTagOriginalSenderEntryId = 0x005B,

        /// <summary>
        /// Identifies the MAPI property tag for original sender search key.
        /// </summary>
        PidTagOriginalSenderSearchKey = 0x005C,

        /// <summary>
        /// Identifies the MAPI property tag for original sent representing name.
        /// </summary>
        PidTagOriginalSentRepresentingName = 0x005D,

        /// <summary>
        /// Identifies the MAPI property tag for original sent representing entry id.
        /// </summary>
        PidTagOriginalSentRepresentingEntryId = 0x005E,

        /// <summary>
        /// Identifies the MAPI property tag for original sent representing search key.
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
        /// Identifies the MAPI property tag for owner appoment id.
        /// </summary>
        PidTagOwnerAppomentId = 0x0062,

        /// <summary>
        /// Identifies the MAPI property tag for response requested.
        /// </summary>
        PidTagResponseRequested = 0x0063,

        /// <summary>
        /// Identifies the MAPI property tag for sent representing address type.
        /// </summary>
        PidTagSentRepresentingAddressType = 0x0064,

        /// <summary>
        /// Identifies the MAPI property tag for sent representing email address.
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
        /// Identifies the MAPI property tag for original sent representing address type.
        /// </summary>
        PidTagOriginalSentRepresentingAddressType = 0x0068,

        /// <summary>
        /// Identifies the MAPI property tag for original sent representing email address.
        /// </summary>
        PidTagOriginalSentRepresentingEmailAddress = 0x0069,

        /// <summary>
        /// Identifies the MAPI property tag for conversation topic.
        /// </summary>
        PidTagConversationTopic = 0x0070,

        /// <summary>
        /// Identifies the MAPI property tag for conversation index.
        /// </summary>
        PidTagConversationIndex = 0x0071,

        /// <summary>
        /// Identifies the MAPI property tag for original display bcc.
        /// </summary>
        PidTagOriginalDisplayBcc = 0x0072,

        /// <summary>
        /// Identifies the MAPI property tag for original display cc.
        /// </summary>
        PidTagOriginalDisplayCc = 0x0073,

        /// <summary>
        /// Identifies the MAPI property tag for original display to.
        /// </summary>
        PidTagOriginalDisplayTo = 0x0074,

        /// <summary>
        /// Identifies the MAPI property tag for received by address type.
        /// </summary>
        PidTagReceivedByAddressType = 0x0075,

        /// <summary>
        /// Identifies the MAPI property tag for received by email address.
        /// </summary>
        PidTagReceivedByEmailAddress = 0x0076,

        /// <summary>
        /// Identifies the MAPI property tag for received representing address type.
        /// </summary>
        PidTagReceivedRepresentingAddressType = 0x0077,

        /// <summary>
        /// Identifies the MAPI property tag for received representing email address.
        /// </summary>
        PidTagReceivedRepresentingEmailAddress = 0x0078,

        /// <summary>
        /// Identifies the MAPI property tag for original author address type.
        /// </summary>
        PidTagOriginalAuthorAddressType = 0x0079,

        /// <summary>
        /// Identifies the MAPI property tag for original author email address.
        /// </summary>
        PidTagOriginalAuthorEmailAddress = 0x007A,

        /// <summary>
        /// Identifies the MAPI property tag for originally intended recip addrtype.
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
        /// Identifies the MAPI property tag for delegation.
        /// </summary>
        PidTagDelegation = 0x007E,

        /// <summary>
        /// Identifies the MAPI property tag for tnef correlation key.
        /// </summary>
        PidTagTnefCorrelationKey = 0x007F,

        /// <summary>
        /// Identifies the MAPI property tag for content integrity check.
        /// </summary>
        PidTagContentIntegrityCheck = 0x0C00,

        /// <summary>
        /// Identifies the MAPI property tag for explicit conversion.
        /// </summary>
        PidTagExplicitConversion = 0x0C01,

        /// <summary>
        /// Identifies the MAPI property tag for originator non delivery report requested.
        /// </summary>
        PidTagOriginatorNonDeliveryReportRequested = 0x0c08,

        /// <summary>
        /// Identifies the MAPI property tag for recipient type.
        /// </summary>
        PidTagRecipientType = 0x0C15,

        /// <summary>
        /// Identifies the MAPI property tag for reply requested.
        /// </summary>
        PidTagReplyRequested = 0x0C17,

        /// <summary>
        /// Identifies the MAPI property tag for sender entry id.
        /// </summary>
        PidTagSenderEntryId = 0x0C19,

        /// <summary>
        /// Identifies the MAPI property tag for sender name.
        /// </summary>
        PidTagSenderName = 0x0C1A,

        /// <summary>
        /// Identifies the MAPI property tag for sender search key.
        /// </summary>
        PidTagSenderSearchKey = 0x0C1D,

        /// <summary>
        /// Identifies the MAPI property tag for sender address type.
        /// </summary>
        PidTagSenderAddressType = 0x0C1E,

        /// <summary>
        /// Identifies the MAPI property tag for sender email address.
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
        /// Identifies the MAPI property tag for correlate.
        /// </summary>
        PidTagCorrelate = 0x0E0C,

        /// <summary>
        /// Identifies the MAPI property tag for correlate mtsid.
        /// </summary>
        PidTagCorrelateMtsid = 0x0E0D,

        /// <summary>
        /// Identifies the MAPI property tag for discrete values.
        /// </summary>
        PidTagDiscreteValues = 0x0E0E,

        /// <summary>
        /// Identifies the MAPI property tag for responsibility.
        /// </summary>
        PidTagResponsibility = 0x0E0F,

        /// <summary>
        /// Identifies the MAPI property tag for spooler status.
        /// </summary>
        PidTagSpoolerStatus = 0x0E10,

        /// <summary>
        /// Stores the pr transport status value used by this type.
        /// </summary>
        PR_TRANSPORT_STATUS = 0x0E11,

        /// <summary>
        /// Stores the pr message recipients value used by this type.
        /// </summary>
        PR_MESSAGE_RECIPIENTS = 0x0E12,

        /// <summary>
        /// Stores the pr message attachments value used by this type.
        /// </summary>
        PR_MESSAGE_ATTACHMENTS = 0x0E13,

        /// <summary>
        /// Identifies the MAPI property tag for submit flags.
        /// </summary>
        PidTagSubmitFlags = 0x0E14,

        /// <summary>
        /// Stores the pr recipient status value used by this type.
        /// </summary>
        PR_RECIPIENT_STATUS = 0x0E15,

        /// <summary>
        /// Stores the pr transport key value used by this type.
        /// </summary>
        PR_TRANSPORT_KEY = 0x0E16,

        /// <summary>
        /// Identifies the MAPI property tag for message status.
        /// </summary>
        PidTagMessageStatus = 0x0E17,

        /// <summary>
        /// Stores the pr message download time value used by this type.
        /// </summary>
        PR_MESSAGE_DOWNLOAD_TIME = 0x0E18,

        /// <summary>
        /// Stores the pr creation version value used by this type.
        /// </summary>
        PR_CREATION_VERSION = 0x0E19,

        /// <summary>
        /// Stores the pr modify version value used by this type.
        /// </summary>
        PR_MODIFY_VERSION = 0x0E1A,

        /// <summary>
        /// Stores the pr hasattach value used by this type.
        /// </summary>
        PR_HASATTACH = 0x0E1B,

        /// <summary>
        /// Identifies the MAPI property tag for body crc.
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
        /// Identifies the MAPI property tag for internet article number.
        /// </summary>
        PidTagInternetArticleNumber = 0x0E23,

        /// <summary>
        /// Stores the pr newsgroup name value used by this type.
        /// </summary>
        PR_NEWSGROUP_NAME = 0x0E24,

        /// <summary>
        /// Stores the pr originating mta certificate value used by this type.
        /// </summary>
        PR_ORIGINATING_MTA_CERTIFICATE = 0x0E25,

        /// <summary>
        /// Stores the pr proof of submission value used by this type.
        /// </summary>
        PR_PROOF_OF_SUBMISSION = 0x0E26,

        /// <summary>
        /// Identifies the MAPI property tag for security descriptor.
        /// </summary>
        PidTagSecurityDescriptor = 0x0E27,

        /// <summary>
        /// Stores the pr primary send acct value used by this type.
        /// </summary>
        PR_PRIMARY_SEND_ACCT = 0x0E28,

        /// <summary>
        /// Stores the pr next send acct value used by this type.
        /// </summary>
        PR_NEXT_SEND_ACCT = 0x0E29,

        /// <summary>
        /// Identifies the MAPI property tag for repl itemid.
        /// </summary>
        PidTagReplItemid = 0x0E30,
        /// <summary>
        /// Identifies the MAPI property tag for repl changenum.
        /// </summary>
        PidTagReplChangenum = 0x0E33,
        /// <summary>
        /// Identifies the MAPI property tag for repl version history.
        /// </summary>
        PidTagReplVersionHistory = 0x0E34,
        /// <summary>
        /// Identifies the MAPI property tag for repl flags.
        /// </summary>
        PidTagReplFlags = 0x0E38,
        /// <summary>
        /// Identifies the MAPI property tag for repl copiedfrom versionhistory.
        /// </summary>
        PidTagReplCopiedfromVersionhistory = 0x0E3C,

        /// <summary>
        /// Identifies the MAPI property tag for repl copiedfrom itemid.
        /// </summary>
        PidTagReplCopiedfromItemid = 0x0E3D,

        /// <summary>
        /// Stores the pr creator sid value used by this type.
        /// </summary>
        PR_CREATOR_SID = 0x0E58,

        /// <summary>
        /// Stores the pr last modifier sid value used by this type.
        /// </summary>
        PR_LAST_MODIFIER_SID = 0x0E59,

        /// <summary>
        /// Stores the pr mime handler classid value used by this type.
        /// </summary>
        PR_MIME_HANDLER_CLASSID = 0x0E5E,

        /// <summary>
        /// Stores the pr url comp name postfix value used by this type.
        /// </summary>
        PR_URL_COMP_NAME_POSTFIX = 0x0E61,

        /// <summary>
        /// Identifies the MAPI property tag for url comp name set.
        /// </summary>
        PidTagUrlCompNameSet = 0x0E62,

        /// <summary>
        /// Stores the pr subfolder ct value used by this type.
        /// </summary>
        PR_SUBFOLDER_CT = 0x0E63,

        /// <summary>
        /// Stores the pr deleted subfolder ct value used by this type.
        /// </summary>
        PR_DELETED_SUBFOLDER_CT = 0x0E64,

        /// <summary>
        /// Stores the pr delete time value used by this type.
        /// </summary>
        PR_DELETE_TIME = 0x0E66,

        /// <summary>
        /// Stores the pr age limit value used by this type.
        /// </summary>
        PR_AGE_LIMIT = 0x0E67,

        /// <summary>
        /// Identifies the MAPI property tag for trust sender.
        /// </summary>
        PidTagTrustSender = 0x0E79,

        /// <summary>
        /// Stores the pr attach virus scan info value used by this type.
        /// </summary>
        PR_ATTACH_VIRUS_SCAN_INFO = 0x0E96,

        /// <summary>
        /// Identifies the MAPI property tag for access.
        /// </summary>
        PidTagAccess = 0x0FF4,

        /// <summary>
        /// Identifies the MAPI property tag for row type.
        /// </summary>
        PidTagRowType = 0x0FF5,

        /// <summary>
        /// Identifies the MAPI property tag for instance key.
        /// </summary>
        PidTagInstanceKey = 0x0FF6,

        /// <summary>
        /// Identifies the MAPI property tag for access level.
        /// </summary>
        PidTagAccessLevel = 0x0FF7,

        /// <summary>
        /// Identifies the MAPI property tag for mapping signature.
        /// </summary>
        PidTagMappingSignature = 0x0FF8,

        /// <summary>
        /// Identifies the MAPI property tag for record key.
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
        /// Identifies the MAPI property tag for icon.
        /// </summary>
        PidTagIcon = 0x0FFD,

        /// <summary>
        /// Identifies the MAPI property tag for object type.
        /// </summary>
        PidTagObjectType = 0x0FFE,

        /// <summary>
        /// Identifies the MAPI property tag for entry id.
        /// </summary>
        PidTagEntryId = 0x0FFF,
        /// <summary>
        /// Identifies the MAPI property tag for body.
        /// </summary>
        PidTagBody = 0x1000,
        /// <summary>
        /// Identifies the MAPI property tag for report text.
        /// </summary>
        PidTagReportText = 0x1001,

        /// <summary>
        /// Identifies the MAPI property tag for originator and distribution list expansion history.
        /// </summary>
        PidTagOriginatorAndDistributionListExpansionHistory = 0x1002,

        /// <summary>
        /// Identifies the MAPI property tag for reporting distribution list name.
        /// </summary>
        PidTagReportingDistributionListName = 0x1003,

        /// <summary>
        /// Identifies the MAPI property tag for reporting message transfer agent certificate.
        /// </summary>
        PidTagReportingMessageTransferAgentCertificate = 0x1004,

        /// <summary>
        /// Identifies the MAPI property tag for rtf sync body crc.
        /// </summary>
        PidTagRtfSyncBodyCrc = 0x1006,

        /// <summary>
        /// Identifies the MAPI property tag for rtf sync body count.
        /// </summary>
        PidTagRtfSyncBodyCount = 0x1007,

        /// <summary>
        /// Identifies the MAPI property tag for rtf sync body tag.
        /// </summary>
        PidTagRtfSyncBodyTag = 0x1008,

        /// <summary>
        /// Identifies the MAPI property tag for rtf compressed.
        /// </summary>
        PidTagRtfCompressed = 0x1009,

        /// <summary>
        /// Identifies the MAPI property tag for rtf sync prefix count.
        /// </summary>
        PidTagRtfSyncPrefixCount = 0x1010,

        /// <summary>
        /// Identifies the MAPI property tag for rtf sync trailing count.
        /// </summary>
        PidTagRtfSyncTrailingCount = 0x1011,

        /// <summary>
        /// Identifies the MAPI property tag for originally intended recip entry id.
        /// </summary>
        PidTagOriginallyIntendedRecipEntryId = 0x1012,
        /// <summary>
        /// Identifies the MAPI property tag for body html.
        /// </summary>
        PidTagBodyHtml = 0x1013,
        /// <summary>
        /// Identifies the MAPI property tag for native body.
        /// </summary>
        PidTagNativeBody = 0x1016,
        /// <summary>
        /// Identifies the MAPI property tag for internet message id.
        /// </summary>
        PidTagInternetMessageId = 0x1035,

        /// <summary>
        /// Identifies the MAPI property tag for internet references.
        /// </summary>
        PidTagInternetReferences = 0x1039,

        /// <summary>
        /// Identifies the MAPI property tag for in reply to id.
        /// </summary>
        PidTagInReplyToId = 0x1042,

        /// <summary>
        /// Identifies the MAPI property tag for icon index.
        /// </summary>
        PidTagIconIndex = 0x1080,

        /// <summary>
        /// Identifies the MAPI property tag for last verb executed.
        /// </summary>
        PidTagLastVerbExecuted = 0x1081,

        /// <summary>
        /// Identifies the MAPI property tag for last verb execution time.
        /// </summary>
        PidTagLastVerbExecutionTime = 0x1082,

        /// <summary>
        /// Identifies the MAPI property tag for block status.
        /// </summary>
        PidTagBlockStatus = 0x1096,
        /// <summary>
        /// Identifies the MAPI property tag for item temporary flags.
        /// </summary>
        PidTagItemTemporaryFlags = 0x1097,
        /// <summary>
        /// Identifies the MAPI property tag for icalendar start time.
        /// </summary>
        PidTagICalendarStartTime = 0x10C3,

        /// <summary>
        /// Identifies the MAPI property tag for icalendar end time.
        /// </summary>
        PidTagICalendarEndTime = 0x10C4,

        /// <summary>
        /// Stores the unknown 10 f2 value used by this type.
        /// </summary>
        Unknown_10F2 = 0x10F2,

        /// <summary>
        /// Identifies the MAPI property tag for url comp name.
        /// </summary>
        PidTagUrlCompName = 0x10F3,

        /// <summary>
        /// Identifies the MAPI property tag for attribute hidden.
        /// </summary>
        PidTagAttributeHidden = 0x10F4,

        /// <summary>
        /// Identifies the MAPI property tag for attribute system.
        /// </summary>
        PidTagAttributeSystem = 0x10F5,

        /// <summary>
        /// Identifies the MAPI property tag for attribute read only.
        /// </summary>
        PidTagAttributeReadOnly = 0x10F6,
        /// <summary>
        /// Identifies the MAPI property tag for rowid.
        /// </summary>
        PidTagRowid = 0x3000,
        /// <summary>
        /// Identifies the MAPI property tag for display name.
        /// </summary>
        PidTagDisplayName = 0x3001,
        
        /// <summary>
        /// Identifies the MAPI property tag for address type.
        /// </summary>
        PidTagAddressType = 0x3002,
        /// <summary>
        /// Identifies the MAPI property tag for email address.
        /// </summary>
        PidTagEmailAddress = 0x3003,
        /// <summary>
        /// Identifies the MAPI property tag for comment.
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
        /// Identifies the MAPI property tag for last modification time.
        /// </summary>
        PidTagLastModificationTime = 0x3008,

        /// <summary>
        /// Identifies the MAPI property tag for resource flags.
        /// </summary>
        PidTagResourceFlags = 0x3009,

        /// <summary>
        /// Identifies the MAPI property tag for provider display.
        /// </summary>
        PidTagProviderDisplay = 0x3006,

        /// <summary>
        /// Identifies the MAPI property tag for search key.
        /// </summary>
        PidTagSearchKey = 0x300B,

        /// <summary>
        /// Identifies the MAPI property tag for provider uid.
        /// </summary>
        PidTagProviderUid = 0x300C,

        /// <summary>
        /// Identifies the MAPI property tag for provider ordinal.
        /// </summary>
        PidTagProviderOrdinal = 0x300D,
        /// <summary>
        /// Identifies the MAPI property tag for content count.
        /// </summary>
        PidTagContentCount = 0x3602,
        /// <summary>
        /// Identifies the MAPI property tag for content unread count.
        /// </summary>
        PidTagContentUnreadCount = 0x3603,
        /// <summary>
        /// Identifies the MAPI property tag for associated content count.
        /// </summary>
        PidTagAssociatedContentCount = 0x3617,
        /// <summary>
        /// Identifies the MAPI property tag for attach data object.
        /// </summary>
        PidTagAttachDataObject = 0x3701,
        /// <summary>
        /// Identifies the MAPI property tag for attach filename.
        /// </summary>
        PidTagAttachFilename = 0x3704,
        /// <summary>
        /// Identifies the MAPI property tag for attach method.
        /// </summary>
        PidTagAttachMethod = 0x3705,
        /// <summary>
        /// Identifies the MAPI property tag for attach long filename.
        /// </summary>
        PidTagAttachLongFilename = 0x3707,
        /// <summary>
        /// Identifies the MAPI property tag for account.
        /// </summary>
        PidTagAccount = 0x3A00,
        /// <summary>
        /// Identifies the MAPI property tag for recipient display name.
        /// </summary>
        PidTagRecipientDisplayName = 0x5FF6,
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
        PidTagMapiFormComposeCommand = 0x682f,
        
        /// <summary>
        /// Identifies the MAPI property tag for smtp address.
        /// </summary>
        PidTagSmtpAddress = 0x39FE,
    }
}
