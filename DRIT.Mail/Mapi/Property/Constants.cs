namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    ///     
    /// </summary>
    internal class Constants
    {
        #region Message object envelope property 0x0001 - 0x0BFF

        /// <summary>
        /// Identifies the MAPI property tag for acknowledgement mode.
        /// </summary>
        public const ushort PidTagAcknowledgementMode = 0x0001;

        /// <summary>
        /// Identifies the MAPI property tag for alternate recipient allowed.
        /// </summary>
        public const ushort PidTagAlternateRecipientAllowed = 0x0002;

        /// <summary>
        /// Identifies the MAPI property tag for authorizing users.
        /// </summary>
        public const ushort PidTagAuthorizingUsers = 0x0003;

        /// <summary>
        ///     Contains text included in an automatically-generated message.
        /// </summary>
        public const ushort PidTagAutoForwardComment = 0x0004;

        /// <summary>
        ///     Indicates that a Message object has been automatically generated or automatically forwarded.
        /// </summary>
        public const ushort PidTagAutoForwarded = 0x0005;

        /// <summary>
        /// Identifies the MAPI property tag for deferred delivery time.
        /// </summary>
        public const ushort PidTagDeferredDeliveryTime = 0x000F;

        /// <summary>
        /// Identifies the MAPI property tag for deliver time.
        /// </summary>
        public const ushort PidTagDeliverTime = 0x0010;

        /// <summary>
        ///     Message expiry time
        ///     Filetime
        ///     Contains the date and time when the
        ///     messaging system can invalidate the
        ///     content of a message.
        /// </summary>
        public const ushort PidTagExpiryTime = 0x0015;

        /// <summary>
        ///     Implicit message text conversions prohibited
        /// </summary>
        public const ushort PidTagImplicitConversionProhibited = 0x0016;

        /// <summary>
        ///     Importance
        ///     Contains a value that indicates the
        ///     message sender's opinion of the
        ///     importance of a message.
        /// </summary>
        public const ushort PidTagImportance = 0x0017;

        /// <summary>
        /// Identifies the MAPI property tag for latest delivery time.
        /// </summary>
        public const ushort PidTagLatestDeliveryTime = 0x0019;

        /// <summary>
        ///     Contains a text string that identifies the
        ///     sender-defined message class.
        /// </summary>
        public const ushort PidTagMessageClass = 0x001A;

        /// <summary>
        ///     Message delivery identifier
        /// </summary>
        public const ushort PidTagMessageDeliveryId = 0x001B;

        /// <summary>
        ///     Message security label
        /// </summary>
        public const ushort PidTagMessageSecurityLabel = 0x001e;

        /// <summary>
        ///     Obsolete message identifiers
        ///     Contains the identifiers of messages that
        ///     this message supersedes.
        /// </summary>
        public const ushort PidTagObsoletedMessageIds = 0x001f;

        /// <summary>
        ///     Originally intended recipient name
        ///     Contains the encoded name of the
        ///     originally intended recipient of an
        ///     autoforwarded message.
        /// </summary>
        public const ushort PidTagOriginallyIntendedRecipientName = 0x0020;

        /// <summary>
        ///     Message text original encoded
        ///     information types (EITS)
        /// </summary>
        public const ushort PidTagOriginalEits = 0x0021;

        /// <summary>
        ///     Originator certificate
        ///     Contains an ASN.1 authentication
        ///     certificate
        /// </summary>
        public const ushort PidTagOriginatorCertificate = 0x0022;

        /// <summary>
        ///     Originator delivery report requested
        ///     Contains TRUE if a message sender
        ///     requests a delivery report for a particular
        ///     recipient from the messaging system
        ///     before the message is placed in the
        ///     message store.
        /// </summary>
        public const ushort PidTagOriginatorDeliveryReportRequested = 0x0023;

        /// <summary>
        ///     Originator return address
        ///     Contains the binary-encoded return
        ///     address of the message originator
        /// </summary>
        public const ushort PidTagOriginatorReturnAddress = 0x0024;

        /// <summary>
        ///     Contains the search key that is used to
        ///     correlate the original message and the
        ///     reports about the original message.
        ///     Contains a GUID
        /// </summary>
        public const ushort PidTagParentKey = 0x0025;

        /// <summary>
        ///     Priority
        /// </summary>
        public const ushort PidTagPriority = 0x0026;

        /// <summary>
        ///     Origin verification value
        ///     Contains a binary verification value that
        ///     enables a delivery report recipient to
        ///     verify the origin of the original message.
        /// </summary>
        public const ushort PidTagOriginCheck = 0x0027;

        /// <summary>
        ///     ASN.1 proof of submission requested
        /// </summary>
        public const ushort PidTagProofOfSubmissionRequested = 0x0028;

        /// <summary>
        ///     Contains TRUE if a message sender wants
        ///     the messaging system to generate a read
        ///     report when the recipient has read a
        ///     message.
        /// </summary>
        public const ushort PidTagReadReceiptRequested = 0x0029;

        /// <summary>
        ///     Contains the date and time a delivery
        ///     report is generated.
        /// </summary>
        public const ushort PidTagReceiptTime = 0x002a;
        /// <summary>
        ///     Specifies whether adding additional
        ///     recipients, when forwarding the message,
        ///     is prohibited for the e-mail message.
        /// </summary>
        public const ushort PidTagRecipientReassignmentProhibited = 0x002B;

        /// <summary>
        ///     Contains the sensitivity value assigned by
        ///     the sender of the first version of a
        ///     message that is, the message before being
        ///     forwarded or replied to.
        /// </summary>
        public const ushort PidTagOriginalSensitivity = 0x002E;

        

        /// <summary>
        ///     Specifies the reply deadline on a message.
        /// </summary>
        public const ushort PidTagReplyTime = 0x0030;

        /// <summary>
        ///     Contains a binary tag value that the
        ///     messaging system should copy to any
        ///     report generated for the message.
        /// </summary>
        public const ushort PidTagReportTag = 0x0031;

        

        /// <summary>
        ///     Security
        /// </summary>
        public const ushort PidTagSecurity = 0x0034;

        

        /// <summary>
        ///     Contains a value that indicates the
        ///     message sender's opinion of the sensitivity
        ///     of a message.
        /// </summary>
        public const ushort PidTagSensitivity = 0x0036;

        /// <summary>
        ///     Contains the full subject of a message.
        ///     The subject can start with 2 characters of
        ///     control codes see section: 10.2 Subject
        ///     control codes
        /// </summary>
        public const ushort PidTagSubject = 0x0037;

        /// <summary>
        ///  Contains a binary value that is copied
        ///  from the message for which a report is
        ///  being generated.
        /// </summary>
        public const ushort PidTagSubjectMessageId = 0x0038;

        /// <summary>
        ///  Contains the date and time the message sender submitted a message. 
        /// </summary>
        public const ushort PidTagClientSubmitTime = 0x0039;

        /// <summary>
        /// Identifies the MAPI property tag for report name.
        /// </summary>
        public const ushort PidTagReportName = 0x003A;

        /// <summary>
        ///     Contains ASCII NUL-terminated string.
        ///     Contains the search key for the messaging
        ///     user represented by the sender.
        /// </summary>
        public const ushort PidTagSentRepresentingSearchKey = 0x003B;

        

        /// <summary>
        ///     Contains a subject prefix that typically
        ///     indicates some action on a message, such
        ///     as "FW: " for forwarding.
        /// </summary>
        public const ushort PidTagSubjectPrefix = 0x003D;

        

        /// <summary>
        ///     Contains the entry identifier for the
        ///     messaging user represented by the sender.
        /// </summary>
        public const ushort PidTagReceivedByEntryId = 0x003F;

        /// <summary>
        ///     Received by name
        /// </summary>
        public const ushort PidTagReceivedByName = 0x0040;

        /// <summary>
        ///     Contains recipient/sender structure
        /// </summary>
        public const ushort PidTagSentRepresentingEntryId = 0x0041;

        /// <summary>
        ///     ASCII or Unicode string
        ///     Contains the display name for the
        ///     messaging user represented by the sender.
        /// </summary>
        public const ushort PidTagSentRepresentingName = 0x0042;

        /// <summary>
        /// Identifies the MAPI property tag for received representing entry id.
        /// </summary>
        public const ushort PidTagReceivedRepresentingEntryId = 0x0043;

        /// <summary>
        /// Identifies the MAPI property tag for received representing name.
        /// </summary>
        public const ushort PidTagReceivedRepresentingName = 0x0044;

        /// <summary>
        /// Identifies the MAPI property tag for report entry id.
        /// </summary>
        public const ushort PidTagReportEntryId = 0x0045;

        /// <summary>
        /// Identifies the MAPI property tag for read receipt entry id.
        /// </summary>
        public const ushort PidTagReadReceiptEntryId = 0x0046;

        /// <summary>
        /// Identifies the MAPI property tag for message submission id.
        /// </summary>
        public const ushort PidTagMessageSubmissionId = 0x0047;

        /// <summary>
        ///     Contains the subject of an original
        ///     message for use in a report about the
        ///     message.
        /// </summary>
        public const ushort PidTagOriginalSubject = 0x0049;

        

        /// <summary>
        /// Identifies the MAPI property tag for original message class.
        /// </summary>
        public const ushort PidTagOriginalMessageClass = 0x004B;

        /// <summary>
        ///     Contains the entry identifier of the author
        ///     of the first version of a message, that is,
        ///     the message before being forwarded or
        ///     replied to.
        /// </summary>
        public const ushort PidTagOriginalAuthorEntryId = 0x004C;

        /// <summary>
        ///     Contains the display name of the author of
        ///     the first version of a message, that is, the
        ///     message before being forwarded or replied to.
        /// </summary>
        public const ushort PidTagOriginalAuthorName = 0x004D;

        /// <summary>
        ///     Contains the original submission date and time of the message in the report.
        /// </summary>
        public const ushort PidTagOriginalSubmitTime = 0x004E;

        /// <summary>
        /// Identifies the MAPI property tag for reply recipient entries.
        /// </summary>
        public const ushort PidTagReplyRecipientEntries = 0x004F;

        /// <summary>
        /// Identifies the MAPI property tag for reply recipient names.
        /// </summary>
        public const ushort PidTagReplyRecipientNames = 0x0050;

        /// <summary>
        /// Identifies the MAPI property tag for received by search key.
        /// </summary>
        public const ushort PidTagReceivedBySearchKey = 0x0051;

        /// <summary>
        /// Identifies the MAPI property tag for received representing search key.
        /// </summary>
        public const ushort PidTagReceivedRepresentingSearchKey = 0x0052;

        /// <summary>
        /// Identifies the MAPI property tag for read receipt search key.
        /// </summary>
        public const ushort PidTagReadReceiptSearchKey = 0x0053;

        /// <summary>
        /// Identifies the MAPI property tag for report search key.
        /// </summary>
        public const ushort PidTagReportSearchKey = 0x0054;

        /// <summary>
        /// Identifies the MAPI property tag for original delivery time.
        /// </summary>
        public const ushort PidTagOriginalDeliveryTime = 0x0055;

        /// <summary>
        /// Identifies the MAPI property tag for original author search key.
        /// </summary>
        public const ushort PidTagOriginalAuthorSearchKey = 0x0056;

        /// <summary>
        ///     Contains TRUE if this messaging user is
        ///     specifically named as a primary (To)
        ///     recipient of this message and is not part of
        ///     a distribution list.
        /// </summary>
        public const ushort PidTagMessageToMe = 0x0057;

        /// <summary>
        /// Identifies the MAPI property tag for message cc me.
        /// </summary>
        public const ushort PidTagMessageCcMe = 0x0058;

        /// <summary>
        /// Identifies the MAPI property tag for message recipient me.
        /// </summary>
        public const ushort PidTagMessageRecipientMe = 0x0059;

        /// <summary>
        /// Identifies the MAPI property tag for original sender name.
        /// </summary>
        public const ushort PidTagOriginalSenderName = 0x005A;

        /// <summary>
        /// Identifies the MAPI property tag for original sender entry id.
        /// </summary>
        public const ushort PidTagOriginalSenderEntryId = 0x005B;

        /// <summary>
        /// Identifies the MAPI property tag for original sender search key.
        /// </summary>
        public const ushort PidTagOriginalSenderSearchKey = 0x005C;

        /// <summary>
        /// Identifies the MAPI property tag for original sent representing name.
        /// </summary>
        public const ushort PidTagOriginalSentRepresentingName = 0x005D;

        /// <summary>
        /// Identifies the MAPI property tag for original sent representing entry id.
        /// </summary>
        public const ushort PidTagOriginalSentRepresentingEntryId = 0x005E;

        /// <summary>
        /// Identifies the MAPI property tag for original sent representing search key.
        /// </summary>
        public const ushort PidTagOriginalSentRepresentingSearchKey = 0x005F;

        /// <summary>
        ///     Appointment start date and time
        /// </summary>
        public const ushort PidTagStartDate = 0x0060;

        /// <summary>
        ///     Appointment end date and time
        /// </summary>
        public const ushort PidTagEndDate = 0x0061;

        /// <summary>
        /// Identifies the MAPI property tag for owner appointment id.
        /// </summary>
        public const ushort PidTagOwnerAppointmentId = 0x0062;

        /// <summary>
        /// Identifies the MAPI property tag for response requested.
        /// </summary>
        public const ushort PidTagResponseRequested = 0x0063;

        /// <summary>
        /// Identifies the MAPI property tag for sent representing address type.
        /// </summary>
        public const ushort PidTagSentRepresentingAddressType = 0x0064;

        /// <summary>
        /// Identifies the MAPI property tag for sent representing email address.
        /// </summary>
        public const ushort PidTagSentRepresentingEmailAddress = 0x0065;

        /// <summary>
        ///     Contains the address type of the sender of
        ///     the first version of a message, that is, the
        ///     message before being forwarded or replied to.
        /// </summary>
        public const ushort PidTagOriginalSenderAddressType = 0x0066;

        /// <summary>
        ///     Contains the e-mail address of the sender
        ///     of the first version of a message, that is,
        ///     the message before being forwarded or
        ///     replied to.
        /// </summary>
        public const ushort PidTagOriginalSenderEmailAddress = 0x0067;

        /// <summary>
        /// Identifies the MAPI property tag for original sent representing address type.
        /// </summary>
        public const ushort PidTagOriginalSentRepresentingAddressType = 0x0068;

        /// <summary>
        /// Identifies the MAPI property tag for original sent representing email address.
        /// </summary>
        public const ushort PidTagOriginalSentRepresentingEmailAddress = 0x0069;

        /// <summary>
        /// Identifies the MAPI property tag for conversation topic.
        /// </summary>
        public const ushort PidTagConversationTopic = 0x0070;

        /// <summary>
        /// Identifies the MAPI property tag for conversation index.
        /// </summary>
        public const ushort PidTagConversationIndex = 0x0071;

        /// <summary>
        /// Identifies the MAPI property tag for original display bcc.
        /// </summary>
        public const ushort PidTagOriginalDisplayBcc = 0x0072;

        /// <summary>
        /// Identifies the MAPI property tag for original display cc.
        /// </summary>
        public const ushort PidTagOriginalDisplayCc = 0x0073;

        /// <summary>
        /// Identifies the MAPI property tag for original display to.
        /// </summary>
        public const ushort PidTagOriginalDisplayTo = 0x0074;

        /// <summary>
        /// Identifies the MAPI property tag for received by address type.
        /// </summary>
        public const ushort PidTagReceivedByAddressType = 0x0075;

        /// <summary>
        /// Identifies the MAPI property tag for received by email address.
        /// </summary>
        public const ushort PidTagReceivedByEmailAddress = 0x0076;

        /// <summary>
        /// Identifies the MAPI property tag for received representing address type.
        /// </summary>
        public const ushort PidTagReceivedRepresentingAddressType = 0x0077;

        /// <summary>
        /// Identifies the MAPI property tag for received representing email address.
        /// </summary>
        public const ushort PidTagReceivedRepresentingEmailAddress = 0x0078;

        /// <summary>
        /// Identifies the MAPI property tag for original author address type.
        /// </summary>
        public const ushort PidTagOriginalAuthorAddressType = 0x0079;

        /// <summary>
        /// Identifies the MAPI property tag for original author email address.
        /// </summary>
        public const ushort PidTagOriginalAuthorEmailAddress = 0x007A;

        /// <summary>
        /// Identifies the MAPI property tag for originally intended recip addrtype.
        /// </summary>
        public const ushort PidTagOriginallyIntendedRecipAddrtype = 0x007B;

        /// <summary>
        ///     Contains the e-mail address of the originally intended recipient of an autoforwarded message.
        /// </summary>
        public const ushort PidTagOriginallyIntendedRecipEmailAddress = 0x007C;

        /// <summary>
        ///     Contains transport-specific message envelope information. These contain the SMTP e-mail headers.
        /// </summary>
        public const ushort PidTagTransportMessageHeaders = 0x007D;

        /// <summary>
        /// Identifies the MAPI property tag for delegation.
        /// </summary>
        public const ushort PidTagDelegation = 0x007E;

        /// <summary>
        /// Identifies the MAPI property tag for tnef correlation key.
        /// </summary>
        public const ushort PidTagTnefCorrelationKey = 0x007F;

        /// <summary>
        /// Identifies the MAPI property tag for report disposition.
        /// </summary>
        public const ushort PidTagReportDisposition = 0x0080;

        /// <summary>
        /// Identifies the MAPI property tag for report disposition mode.
        /// </summary>
        public const ushort PidTagReportDispositionMode = 0x0081;
        #endregion

        #region Recipient properties (0x0C00 – 0x0DFF)

        /// <summary>
        /// Identifies the MAPI property tag for content integrity check.
        /// </summary>
        public const ushort PidTagContentIntegrityCheck = 0x0C00;

        /// <summary>
        /// Identifies the MAPI property tag for explicit conversion.
        /// </summary>
        public const ushort PidTagExplicitConversion = 0x0C01;

        /// <summary>
        /// Identifies the MAPI property tag for non delivery report reason code.
        /// </summary>
        public const ushort PidTagNonDeliveryReportReasonCode = 0x0C04;

        /// <summary>
        /// Identifies the MAPI property tag for non delivery report diag code.
        /// </summary>
        public const ushort PidTagNonDeliveryReportDiagCode = 0x0C05;

        /// <summary>
        /// Identifies the MAPI property tag for non receipt notification requested.
        /// </summary>
        public const ushort PidTagNonReceiptNotificationRequested = 0x0C06;

        /// <summary>
        /// Identifies the MAPI property tag for originator non delivery report requested.
        /// </summary>
        public const ushort PidTagOriginatorNonDeliveryReportRequested = 0x0c08;

        /// <summary>
        /// Identifies the MAPI property tag for recipient type.
        /// </summary>
        public const ushort PidTagRecipientType = 0x0C15;

        /// <summary>
        /// Identifies the MAPI property tag for reply requested.
        /// </summary>
        public const ushort PidTagReplyRequested = 0x0C17;

        /// <summary>
        /// Identifies the MAPI property tag for sender entry id.
        /// </summary>
        public const ushort PidTagSenderEntryId = 0x0C19;

        /// <summary>
        /// Identifies the MAPI property tag for non delivery report status code.
        /// </summary>
        public const ushort PidTagNonDeliveryReportStatusCode = 0x0C20;

        /// <summary>
        /// Identifies the MAPI property tag for remote message transfer agent.
        /// </summary>
        public const ushort PidTagRemoteMessageTransferAgent = 0x0C21;

        /// <summary>
        /// Identifies the MAPI property tag for sender name.
        /// </summary>
        public const ushort PidTagSenderName = 0x0C1A;

        /// <summary>
        /// Identifies the MAPI property tag for sender search key.
        /// </summary>
        public const ushort PidTagSenderSearchKey = 0x0C1D;

        /// <summary>
        /// Identifies the MAPI property tag for sender address type.
        /// </summary>
        public const ushort PidTagSenderAddressType = 0x0C1E;

        /// <summary>
        /// Identifies the MAPI property tag for sender email address.
        /// </summary>
        public const ushort PidTagSenderEmailAddress = 0x0C1F;

        #endregion

        #region Non-transmittable message properties (0x0E00 – 0x0FFF)

        /// <summary>
        ///     Contain the current version of a messagestore.
        /// </summary>
        public const ushort PidTagCurrentVersion = 0x0E00;

        /// <summary>
        ///     Contains TRUE if a client application wants MAPI to delete the associated message after submission.
        /// </summary>
        public const ushort PidTagDeleteAfterSubmit = 0x0E01;

        /// <summary>
        ///     Contains an list of the display names of any blind carbon copy (BCC) message recipients, separated by semicolons (;).
        /// </summary>
        public const ushort PidTagDisplayBcc = 0x0E02;

        /// <summary>
        ///     Contains an list of the display names of any carbon copy (CC) message recipients, separated by semicolons (;).
        /// </summary>
        public const ushort PidTagDisplayCc = 0x0E03;

        /// <summary>
        ///     Contains a list of the display names of the primary (To) message recipients, separated by semicolons (;)
        /// </summary>
        public const ushort PidTagDisplayTo = 0x0E04;

        /// <summary>
        /// Identifies the MAPI property tag for parent display.
        /// </summary>
        public const ushort PidTagParentDisplay = 0x0E05;

        /// <summary>
        ///     Contains a copy of the original message's delivery date and time in a thread.
        /// </summary>
        public const ushort PidTagMessageDeliveryTime = 0x0E06;

        /// <summary>
        ///     Contains a bitmask of flags that indicate the origin and current state of a message.
        /// </summary>
        public const ushort PidTagMessageFlags = 0x0E07;

        /// <summary>
        ///     Contains the sum, in bytes, of the sizes of all properties on a message object.
        /// </summary>
        public const ushort PidTagMessageSize = 0x0E08;

        /// <summary>
        ///     Contains the entry identifier of the folder that contains a folder or message.
        /// </summary>
        public const ushort PidTagParentEntryId = 0x0E09;

        /// <summary>
        ///     Contains the entry identifier of the folder where the message should be moved after submission.
        /// </summary>
        public const ushort PidTagSentMailEntryId = 0x0E0A;

        /// <summary>
        /// Identifies the MAPI property tag for correlate.
        /// </summary>
        public const ushort PidTagCorrelate = 0x0E0C;

        /// <summary>
        /// Identifies the MAPI property tag for correlate mtsid.
        /// </summary>
        public const ushort PidTagCorrelateMtsid = 0x0E0D;

        /// <summary>
        /// Identifies the MAPI property tag for discrete values.
        /// </summary>
        public const ushort PidTagDiscreteValues = 0x0E0E;

        /// <summary>
        /// Identifies the MAPI property tag for responsibility.
        /// </summary>
        public const ushort PidTagResponsibility = 0x0E0F;

        /// <summary>
        /// Identifies the MAPI property tag for spooler status.
        /// </summary>
        public const ushort PidTagSpoolerStatus = 0x0E10;

        /// <summary>
        /// Identifies the MAPI property tag for message recipients.
        /// </summary>
        public const ushort PidTagMessageRecipients = 0x0E12;

        /// <summary>
        /// Identifies the MAPI property tag for message attachments.
        /// </summary>
        public const ushort PidTagMessageAttachments = 0x0E13;

        /// <summary>
        /// Identifies the MAPI property tag for submit flags.
        /// </summary>
        public const ushort PidTagSubmitFlags = 0x0E14;

        /// <summary>
        /// Identifies the MAPI property tag for message status.
        /// </summary>
        public const ushort PidTagMessageStatus = 0x0E17;

        

        /// <summary>
        /// Identifies the MAPI property tag for has attachments.
        /// </summary>
        public const ushort PidTagHasAttachments = 0x0E1B;

        /// <summary>
        /// Identifies the MAPI property tag for body crc.
        /// </summary>
        public const ushort PidTagBodyCrc = 0x0E1C;

        /// <summary>
        ///     Contains the message subject with any prefix removed.
        /// </summary>
        public const ushort PidTagNormalizedSubject = 0x0E1D;

        /// <summary>
        ///     Compressed RTF message body in sync with plain text
        /// </summary>
        public const ushort PidTagRtfInSync = 0x0E1F;

        /// <summary>
        ///     Contains the sum, in bytes, of the sizes of all properties on an attachment.
        /// </summary>
        public const ushort PidTagAttachSize = 0x0E20;

        /// <summary>
        ///     Contains a number that uniquely identifies the attachment within its parent message.
        /// </summary>
        public const ushort PidTagAttachNumber = 0x0E21;

        /// <summary>
        ///     Needs preprocessing
        /// </summary>
        public const ushort PidTagPreprocess = 0x0E22;

        /// <summary>
        /// Identifies the MAPI property tag for internet article number.
        /// </summary>
        public const ushort PidTagInternetArticleNumber = 0x0E23;

        /// <summary>
        /// Identifies the MAPI property tag for security descriptor.
        /// </summary>
        public const ushort PidTagSecurityDescriptor = 0x0E27;

        /// <summary>
        /// Identifies the MAPI property tag for primary send account.
        /// </summary>
        public const ushort PidTagPrimarySendAccount = 0x0E28;

        /// <summary>
        /// Identifies the MAPI property tag for next send acct.
        /// </summary>
        public const ushort PidTagNextSendAcct = 0x0E29;

        /// <summary>
        /// Identifies the MAPI property tag for exchange remote header.
        /// </summary>
        public const ushort PidTagExchangeRemoteHeader = 0x0E2A;

        /// <summary>
        /// Identifies the MAPI property tag for to do item flags.
        /// </summary>
        public const ushort PidTagToDoItemFlags = 0x0E2B;
        /// <summary>
        ///     Replication Item ID.
        /// </summary>
        public const ushort PidTagReplItemid = 0x0E30;

        /// <summary>
        ///     Replication Change Number.
        /// </summary>
        public const ushort PidTagReplChangenum = 0x0E33;

        /// <summary>
        ///     Replication Version History.
        /// </summary>
        public const ushort PidTagReplVersionHistory = 0x0E34;

        /// <summary>
        /// Identifies the MAPI property tag for repl flags.
        /// </summary>
        public const ushort PidTagReplFlags = 0x0E38;

        /// <summary>
        /// Identifies the MAPI property tag for repl copiedfrom versionhistory.
        /// </summary>
        public const ushort PidTagReplCopiedfromVersionhistory = 0x0E3C;

        /// <summary>
        /// Identifies the MAPI property tag for repl copiedfrom itemid.
        /// </summary>
        public const ushort PidTagReplCopiedfromItemid = 0x0E3D;

        /// <summary>
        /// Identifies the MAPI property tag for url comp name set.
        /// </summary>
        public const ushort PidTagUrlCompNameSet = 0x0E62;

        /// <summary>
        /// Identifies the MAPI property tag for read.
        /// </summary>
        public const ushort PidTagRead = 0x0E69;

        /// <summary>
        /// Identifies the MAPI property tag for trust sender.
        /// </summary>
        public const ushort PidTagTrustSender = 0x0E79;

        /// <summary>
        /// Identifies the MAPI property tag for access.
        /// </summary>
        public const ushort PidTagAccess = 0x0FF4;

        /// <summary>
        /// Identifies the MAPI property tag for row type.
        /// </summary>
        public const ushort PidTagRowType = 0x0FF5;

        /// <summary>
        /// Identifies the MAPI property tag for instance key.
        /// </summary>
        public const ushort PidTagInstanceKey = 0x0FF6;

        /// <summary>
        /// Identifies the MAPI property tag for access level.
        /// </summary>
        public const ushort PidTagAccessLevel = 0x0FF7;

        /// <summary>
        /// Identifies the MAPI property tag for mapping signature.
        /// </summary>
        public const ushort PidTagMappingSignature = 0x0FF8;

        /// <summary>
        /// Identifies the MAPI property tag for record key.
        /// </summary>
        public const ushort PidTagRecordKey = 0x0FF9;

        /// <summary>
        ///     Contains the unique binary-comparable identifier (record key) of the message store in which an object resides.
        /// </summary>
        public const ushort PidTagStoreRecordKey = 0x0FFA;

        /// <summary>
        ///     Contains the unique entry identifier of the message store where an object resides.
        /// </summary>
        public const ushort PidTagStoreEntryId = 0x0FFB;

        /// <summary>
        ///     Contains a bitmap of a half-size icon (16 × 16 ICO) for a form.
        /// </summary>
        public const ushort PidTagMiniIcon = 0x0FFC;

        /// <summary>
        /// Identifies the MAPI property tag for icon.
        /// </summary>
        public const ushort PidTagIcon = 0x0FFD;

        /// <summary>
        /// Identifies the MAPI property tag for object type.
        /// </summary>
        public const ushort PidTagObjectType = 0x0FFE;

        /// <summary>
        /// Identifies the MAPI property tag for entry id.
        /// </summary>
        public const ushort PidTagEntryId = 0x0FFF;

        #endregion

        #region Message content properties (0x1000 – 0x2FFF)

        /// <summary>
        ///     Contains the message text.
        /// </summary>
        public const ushort PidTagBody = 0x1000;

        /// <summary>
        ///     Contains optional text for a report generated by the messaging system.
        /// </summary>
        public const ushort PidTagReportText = 0x1001;

        /// <summary>
        /// Identifies the MAPI property tag for originator and distribution list expansion history.
        /// </summary>
        public const ushort PidTagOriginatorAndDistributionListExpansionHistory = 0x1002;

        /// <summary>
        /// Identifies the MAPI property tag for reporting distribution list name.
        /// </summary>
        public const ushort PidTagReportingDistributionListName = 0x1003;

        /// <summary>
        /// Identifies the MAPI property tag for reporting message transfer agent certificate.
        /// </summary>
        public const ushort PidTagReportingMessageTransferAgentCertificate = 0x1004;

        /// <summary>
        /// Identifies the MAPI property tag for rtf sync body crc.
        /// </summary>
        public const ushort PidTagRtfSyncBodyCrc = 0x1006;

        /// <summary>
        /// Identifies the MAPI property tag for rtf sync body count.
        /// </summary>
        public const ushort PidTagRtfSyncBodyCount = 0x1007;

        /// <summary>
        /// Identifies the MAPI property tag for rtf sync body tag.
        /// </summary>
        public const ushort PidTagRtfSyncBodyTag = 0x1008;

        /// <summary>
        /// Identifies the MAPI property tag for rtf compressed.
        /// </summary>
        public const ushort PidTagRtfCompressed = 0x1009;

        /// <summary>
        /// Identifies the MAPI property tag for rtf sync prefix count.
        /// </summary>
        public const ushort PidTagRtfSyncPrefixCount = 0x1010;

        /// <summary>
        /// Identifies the MAPI property tag for rtf sync trailing count.
        /// </summary>
        public const ushort PidTagRtfSyncTrailingCount = 0x1011;

        /// <summary>
        /// Identifies the MAPI property tag for originally intended recip entry id.
        /// </summary>
        public const ushort PidTagOriginallyIntendedRecipEntryId = 0x1012;

        /// <summary>
        /// Identifies the MAPI property tag for body html.
        /// </summary>
        public const ushort PidTagBodyHtml = 0x1013;

        /// <summary>
        ///     Indicates the best available format for storing the message body (PtypInteger32, MS-OXCMSG 2.2.1.56.2).
        /// </summary>
        public const ushort PidTagNativeBody = 0x1016;

        /// <summary>
        /// Identifies the MAPI property tag for html.
        /// </summary>
        public const ushort PidTagHtml = 0x1013;

        /// <summary>
        /// Identifies the MAPI property tag for body content location.
        /// </summary>
        public const ushort PidTagBodyContentLocation = 0x1014;

        /// <summary>
        /// Identifies the MAPI property tag for body content id.
        /// </summary>
        public const ushort PidTagBodyContentId = 0x1015;

        /// <summary>
        /// Identifies the MAPI property tag for internet message id.
        /// </summary>
        public const ushort PidTagInternetMessageId = 0x1035;

        /// <summary>
        /// Identifies the MAPI property tag for internet references.
        /// </summary>
        public const ushort PidTagInternetReferences = 0x1039;

        /// <summary>
        /// Identifies the MAPI property tag for in reply to id.
        /// </summary>
        public const ushort PidTagInReplyToId = 0x1042;

        /// <summary>
        /// Identifies the MAPI property tag for list help.
        /// </summary>
        public const ushort PidTagListHelp = 0x1043;

        /// <summary>
        /// Identifies the MAPI property tag for list subscribe.
        /// </summary>
        public const ushort PidTagListSubscribe = 0x1044;

        /// <summary>
        /// Identifies the MAPI property tag for list unsubscribe.
        /// </summary>
        public const ushort PidTagListUnsubscribe = 0x1045;

        /// <summary>
        /// Identifies the MAPI property tag for original message id.
        /// </summary>
        public const ushort PidTagOriginalMessageId = 0x1046;

        /// <summary>
        /// Identifies the MAPI property tag for icon index.
        /// </summary>
        public const ushort PidTagIconIndex = 0x1080;

        /// <summary>
        /// Identifies the MAPI property tag for last verb executed.
        /// </summary>
        public const ushort PidTagLastVerbExecuted = 0x1081;

        /// <summary>
        /// Identifies the MAPI property tag for last verb execution time.
        /// </summary>
        public const ushort PidTagLastVerbExecutionTime = 0x1082;

        /// <summary>
        /// Identifies the MAPI property tag for flag status.
        /// </summary>
        public const ushort PidTagFlagStatus = 0x1090;

        /// <summary>
        /// Identifies the MAPI property tag for flag complete time.
        /// </summary>
        public const ushort PidTagFlagCompleteTime = 0x1091;

        /// <summary>
        /// Identifies the MAPI property tag for followup icon.
        /// </summary>
        public const ushort PidTagFollowupIcon = 0x1095;

        /// <summary>
        /// Identifies the MAPI property tag for block status.
        /// </summary>
        public const ushort PidTagBlockStatus = 0x1096;

        /// <summary>
        /// Identifies the MAPI property tag for item temporary flags.
        /// </summary>
        public const ushort PidTagItemTemporaryFlags = 0x1097;

        /// <summary>
        /// Identifies the MAPI property tag for icalendar start time.
        /// </summary>
        public const ushort PidTagICalendarStartTime = 0x10C3;

        /// <summary>
        /// Identifies the MAPI property tag for icalendar end time.
        /// </summary>
        public const ushort PidTagICalendarEndTime = 0x10C4;

        /// <summary>
        /// Identifies the MAPI property tag for url comp name.
        /// </summary>
        public const ushort PidTagUrlCompName = 0x10F3;

        /// <summary>
        /// Identifies the MAPI property tag for attribute hidden.
        /// </summary>
        public const ushort PidTagAttributeHidden = 0x10F4;

        /// <summary>
        /// Identifies the MAPI property tag for attribute system.
        /// </summary>
        public const ushort PidTagAttributeSystem = 0x10F5;

        /// <summary>
        /// Identifies the MAPI property tag for attribute read only.
        /// </summary>
        public const ushort PidTagAttributeReadOnly = 0x10F6;

        #endregion

        #region Multi-purpose property (0x3000 – 0x33FF)

        /// <summary>
        ///     Contains a unique identifier for a recipient in a recipient table or status table.
        /// </summary>
        public const ushort PidTagRowid = 0x3000;

        /// <summary>
        ///     Display name
        /// </summary>
        public const ushort PidTagDisplayName = 0x3001;

        /// <summary>
        /// Identifies the MAPI property tag for address type.
        /// </summary>
        public const ushort PidTagAddressType = 0x3002;

        /// <summary>
        /// Identifies the MAPI property tag for email address.
        /// </summary>
        public const ushort PidTagEmailAddress = 0x3003;

        /// <summary>
        /// Contains a comment about the purpose or content of an object. 
        /// </summary>
        public const ushort PidTagComment = 0x3004;

        /// <summary>
        ///     Contains an integer that represents the relative level of indentation, or depth, of an object in a hierarchy table.
        /// </summary>
        public const ushort PidTagDepth = 0x3005;

        /// <summary>
        ///     Contains the display name of a provider.
        /// </summary>
        public const ushort PidTagProviderDisplayName = 0x3006;

        /// <summary>
        ///     
        /// </summary>
        public const ushort PidTagCreationTime = 0x3007;

        /// <summary>
        /// Identifies the MAPI property tag for last modification time.
        /// </summary>
        public const ushort PidTagLastModificationTime = 0x3008;

        /// <summary>
        /// Identifies the MAPI property tag for resource flags.
        /// </summary>
        public const ushort PidTagResourceFlags = 0x3009;

        /// <summary>
        /// Identifies the MAPI property tag for provider display.
        /// </summary>
        public const ushort PidTagProviderDisplay = 0x3006;

        /// <summary>
        /// Identifies the MAPI property tag for search key.
        /// </summary>
        public const ushort PidTagSearchKey = 0x300B;

        /// <summary>
        /// Identifies the MAPI property tag for provider uid.
        /// </summary>
        public const ushort PidTagProviderUid = 0x300C;

        /// <summary>
        /// Identifies the MAPI property tag for provider ordinal.
        /// </summary>
        public const ushort PidTagProviderOrdinal = 0x300D;

        /// <summary>
        /// Identifies the MAPI property tag for target entry id.
        /// </summary>
        public const ushort PidTagTargetEntryId = 0x3010;

        /// <summary>
        /// Identifies the MAPI property tag for conversation id.
        /// </summary>
        public const ushort PidTagConversationId = 0x3013;

        /// <summary>
        /// Identifies the MAPI property tag for archive tag.
        /// </summary>
        public const ushort PidTagArchiveTag = 0x3018;

        /// <summary>
        /// Identifies the MAPI property tag for policy tag.
        /// </summary>
        public const ushort PidTagPolicyTag = 0x3019;

        /// <summary>
        /// Identifies the MAPI property tag for retention period.
        /// </summary>
        public const ushort PidTagRetentionPeriod = 0x301A;

        /// <summary>
        /// Identifies the MAPI property tag for start date etc.
        /// </summary>
        public const ushort PidTagStartDateEtc = 0x301B;

        /// <summary>
        /// Identifies the MAPI property tag for retention date.
        /// </summary>
        public const ushort PidTagRetentionDate = 0x301C;

        /// <summary>
        /// Identifies the MAPI property tag for retention flags.
        /// </summary>
        public const ushort PidTagRetentionFlags = 0x301D;

        /// <summary>
        /// Identifies the MAPI property tag for archive period.
        /// </summary>
        public const ushort PidTagArchivePeriod = 0x301E;

        /// <summary>
        /// Identifies the MAPI property tag for archive date.
        /// </summary>
        public const ushort PidTagArchiveDate = 0x301F;

        /// <summary>
        /// Identifies the MAPI property tag for conversation index tracking.
        /// </summary>
        public const ushort PidTagConversationIndexTracking = 0x3016;

        /// <summary>
        /// Identifies the MAPI property tag for valid folder mask.
        /// </summary>
        public const ushort PidTagValidFolderMask = 0x35df;

        /// <summary>
        /// Contains the IEntry identifier of the predefined common view folder. 
        /// </summary>
        public const ushort PidTagCommonViewsEntryId = 0x35E6;

        /// <summary>
        ///     IPM sub tree root folder entry identifier
        ///     Binary data
        ///     Contains the entry identifier of the root of
        ///     the ushorterpersonal message (IPM) folder
        ///     subtree in the message store's folder tree.
        ///     See section: 5.4 The entry identifier
        ///     structure (ENTRYID)
        /// </summary>
        public const ushort PidTagIpmSubtreeEntryId = 0x35e0;

        #endregion

        #region Message store properties 0x3400 - 0x35FF

        /// <summary>
        /// Identifies the MAPI property tag for ipm sub tree entry id.
        /// </summary>
        public const ushort PidTagIpmSubTreeEntryId = 0x35E0;

        /// <summary>
        ///     Entry identifier of the Inbox special folder.
        /// </summary>
        public const ushort PidTagIpmInboxEntryId = 0x35E1;

        /// <summary>
        ///     Entry identifier of the Outbox special folder.
        /// </summary>
        public const ushort PidTagIpmOutboxEntryId = 0x35E2;

        /// <summary>
        /// Identifies the MAPI property tag for ipm wastebasket entry id.
        /// </summary>
        public const ushort PidTagIpmWastebasketEntryId = 0x35E3;

        /// <summary>
        ///     Entry identifier of the Sent Items special folder.
        /// </summary>
        public const ushort PidTagIpmSentMailEntryId = 0x35E4;

        /// <summary>
        /// Identifies the MAPI property tag for finder entry id.
        /// </summary>
        public const ushort PidTagFinderEntryId = 0x35E7;
        #endregion

        #region Folder and address book container properties (0x3600 – 0x36ff)

        /// <summary>
        ///     Address book container capabilities flags
        /// </summary>
        public const ushort PidTagContainerFlags = 0x3600;

        /// <summary>
        ///     Contains a constant that indicates the folder type
        /// </summary>
        public const ushort PidTagFolderType = 0x3601;

        /// <summary>
        ///     Number of content items
        ///     Contains the number of messages in a folder, as computed by the message store.
        /// </summary>
        public const ushort PidTagContentCount = 0x3602;

        /// <summary>
        ///     Number of unread content items
        ///     Contains the number of unread messages in a folder, as computed by the message store.
        /// </summary>
        public const ushort PidTagContentUnreadCount = 0x3603;

        /// <summary>
        /// Identifies the MAPI property tag for create templates.
        /// </summary>
        public const ushort PidTagCreateTemplates = 0x3604;

        /// <summary>
        /// Identifies the MAPI property tag for details table.
        /// </summary>
        public const ushort PidTagDetailsTable = 0x3605;

        /// <summary>
        ///     Contains TRUE if a folder contains subfolders.
        /// </summary>
        public const ushort PidTagSubfolders = 0x360A;

        /// <summary>
        /// Identifies the MAPI property tag for container hierarchy.
        /// </summary>
        public const ushort PidTagContainerHierarchy = 0x360E;

        /// <summary>
        /// Identifies the MAPI property tag for folder associated contents.
        /// </summary>
        public const ushort PidTagFolderAssociatedContents = 0x3610;

        /// <summary>
        ///     Contains a text string describing the type of a folder. 
        ///     Although this property is generally ignored, versions of Exchange
        ///     Server prior to Exchange Server 2003
        ///     Mailbox Manager expect this property to be present.
        /// </summary>
        public const ushort PidTagContainerClass = 0x3613;

        /// <summary>
        /// Identifies the MAPI property tag for ab provider id.
        /// </summary>
        public const ushort PidTagAbProviderId = 0x3615;

        /// <summary>
        /// Identifies the MAPI property tag for default view entry id.
        /// </summary>
        public const ushort PidTagDefaultViewEntryId = 0x3616;

        /// <summary>
        /// Identifies the MAPI property tag for associated content count.
        /// </summary>
        public const ushort PidTagAssociatedContentCount = 0x3617;

        /// <summary>
        ///     Calendar folder entry identifier
        ///     Contains the entry identifier of the Outlook Calendar folder.
        /// </summary>
        public const ushort PidTagIpmAppointmentEntryId = 0x36D0;

        /// <summary>
        ///     Contact folder entry identifier
        ///     Contains the entry identifier of the Outlook Contacts folder.
        /// </summary>
        public const ushort PidTagIpmContactEntryId = 0x36d1;

        /// <summary>
        ///     Journal folder entry identifier
        ///     Contains the entry identifier of the Outlook Journal folder.
        /// </summary>
        public const ushort PidTagIpmJournalEntryId = 0x36d2;

        /// <summary>
        ///     Notes folder entry identifier
        ///     Contains the entry identifier of the Outlook Notes folder.
        /// </summary>
        public const ushort PidTagIpmNoteEntryId = 0x36d3;

        /// <summary>
        ///     Tasks folder entry identifier
        ///     Contains the entry identifier of the Outlook Tasks folder.
        /// </summary>
        public const ushort PidTagIpmTaskEntryId = 0x36d4;

        /// <summary>
        ///     Online reminders folder entry identifier
        ///     Contains folder information reference to “Online Reminders”
        /// </summary>
        public const ushort PidTagRemindersOnlineEntryId = 0x36d5;

        /// <summary>
        ///     Drafts folder entry identifier
        ///     Contains the entry identifier of the Outlook Drafts folder.
        /// </summary>
        public const ushort PidTagIpmDraftsEntryId = 0x36d7;

        /// <summary>
        ///     Additional REN folder entry identifiers
        ///     A multi-valued property that specifies the entry identifiers of certain special folders.
        /// </summary>
        public const ushort PidTagAdditionalRenEntryIds = 0x36d8;

        /// <summary>
        /// Identifies the MAPI property tag for additional ren entry ids ex.
        /// </summary>
        public const ushort PidTagAdditionalRenEntryIdsEx = 0x36d9;

        /// <summary>
        /// Identifies the MAPI property tag for extended folder flags.
        /// </summary>
        public const ushort PidTagExtendedFolderFlags = 0x36DA;

        /// <summary>
        ///     Folder web view information
        ///     Contains the URL for the home page of a folder.
        /// </summary>
        public const ushort PidTagFolderWebViewInfo = 0x36DF;
        #endregion

        #region Attachment properties 0x3700 - 0x38FF

        /// <summary>
        /// Identifies the MAPI property tag for attach data binary.
        /// </summary>
        public const ushort PidTagAttachDataBinary = 0x3701;

        /// <summary>
        /// Identifies the MAPI property tag for attach encoding.
        /// </summary>
        public const ushort PidTagAttachEncoding = 0x3702;

        /// <summary>
        /// Identifies the MAPI property tag for attach extension.
        /// </summary>
        public const ushort PidTagAttachExtension = 0x3703;

        /// <summary>
        /// Identifies the MAPI property tag for attach filename.
        /// </summary>
        public const ushort PidTagAttachFilename = 0x3704;

        /// <summary>
        /// Identifies the MAPI property tag for attach method.
        /// </summary>
        public const ushort PidTagAttachMethod = 0x3705;

        /// <summary>
        /// Identifies the MAPI property tag for attach long filename.
        /// </summary>
        public const ushort PidTagAttachLongFilename = 0x3707;

        /// <summary>
        /// Identifies the MAPI property tag for attach pathname.
        /// </summary>
        public const ushort PidTagAttachPathname = 0x3708;

        /// <summary>
        /// Identifies the MAPI property tag for attach rendering.
        /// </summary>
        public const ushort PidTagAttachRendering = 0x3709;

        /// <summary>
        /// Identifies the MAPI property tag for attach tag.
        /// </summary>
        public const ushort PidTagAttachTag = 0x370A;

        /// <summary>
        /// Identifies the MAPI property tag for rendering position.
        /// </summary>
        public const ushort PidTagRenderingPosition = 0x370B;

        /// <summary>
        /// Identifies the MAPI property tag for attach transport name.
        /// </summary>
        public const ushort PidTagAttachTransportName = 0x370C;

        /// <summary>
        /// Identifies the MAPI property tag for attach long pathname.
        /// </summary>
        public const ushort PidTagAttachLongPathname = 0x370D;

        /// <summary>
        /// Identifies the MAPI property tag for attach mime tag.
        /// </summary>
        public const ushort PidTagAttachMimeTag = 0x370E;

        /// <summary>
        /// Identifies the MAPI property tag for attach additional information.
        /// </summary>
        public const ushort PidTagAttachAdditionalInformation = 0x370F;

        /// <summary>
        /// Identifies the MAPI property tag for attach content base.
        /// </summary>
        public const ushort PidTagAttachContentBase = 0x3711;

        /// <summary>
        /// Identifies the MAPI property tag for attach content id.
        /// </summary>
        public const ushort PidTagAttachContentId = 0x3712;

        /// <summary>
        /// Identifies the MAPI property tag for attach content location.
        /// </summary>
        public const ushort PidTagAttachContentLocation = 0x3713;

        /// <summary>
        /// Identifies the MAPI property tag for attach flags.
        /// </summary>
        public const ushort PidTagAttachFlags = 0x3714;

        /// <summary>
        /// Identifies the MAPI property tag for attach payload provider guid string.
        /// </summary>
        public const ushort PidTagAttachPayloadProviderGuidString = 0x3719;

        /// <summary>
        /// Identifies the MAPI property tag for attach payload class.
        /// </summary>
        public const ushort PidTagAttachPayloadClass = 0x371A;

        /// <summary>
        /// Identifies the MAPI property tag for text attachment charset.
        /// </summary>
        public const ushort PidTagTextAttachmentCharset = 0x371B;

        #endregion

        #region Address Book object properties 0x3900 - 0x39FF

        /// <summary>
        /// Identifies the MAPI property tag for display type.
        /// </summary>
        public const ushort PidTagDisplayType = 0x3900;

        /// <summary>
        /// Identifies the MAPI property tag for templateid.
        /// </summary>
        public const ushort PidTagTemplateid = 0x3902;

        /// <summary>
        /// Identifies the MAPI property tag for display type ex.
        /// </summary>
        public const ushort PidTagDisplayTypeEx = 0x3905;

        /// <summary>
        /// Identifies the MAPI property tag for smtp address.
        /// </summary>
        public const ushort PidTagSmtpAddress = 0x39FE;

        /// <summary>
        /// Identifies the MAPI property tag for 7 bit display name.
        /// </summary>
        public const ushort PidTag7BitDisplayName = 0x39FF;

        /// <summary>
        /// Identifies the MAPI property tag for address book display name printable.
        /// </summary>
        public const ushort PidTagAddressBookDisplayNamePrintable = 0x39FF;
        #endregion

        #region Mail user object properties 0x3A00 - 0x3BFF

        /// <summary>
        /// Identifies the MAPI property tag for account.
        /// </summary>
        public const ushort PidTagAccount = 0x3A00;

        /// <summary>
        /// Contains a telephone number that the message recipient can use to reach the sender.
        /// </summary>
        public const ushort PidTagCallbackTelephoneNumber = 0x3A02;

        

        /// <summary>
        /// Identifies the MAPI property tag for generation.
        /// </summary>
        public const ushort PidTagGeneration = 0x3A05;

        /// <summary>
        /// Identifies the MAPI property tag for given name.
        /// </summary>
        public const ushort PidTagGivenName = 0x3A06;

        /// <summary>
        /// Identifies the MAPI property tag for government id number.
        /// </summary>
        public const ushort PidTagGovernmentIdNumber = 0x3A07;

        /// <summary>
        /// Identifies the MAPI property tag for business telephone number.
        /// </summary>
        public const ushort PidTagBusinessTelephoneNumber = 0x3A08;

        /// <summary>
        /// Identifies the MAPI property tag for home telephone number.
        /// </summary>
        public const ushort PidTagHomeTelephoneNumber = 0x3A09;

        /// <summary>
        ///     Not in MS-OXPROPS.
        /// </summary>
        public const ushort PidTagOriginalDisplayName = 0x3A13;

        /// <summary>
        /// Identifies the MAPI property tag for initials.
        /// </summary>
        public const ushort PidTagInitials = 0x3A0A;

        /// <summary>
        /// Identifies the MAPI property tag for keyword.
        /// </summary>
        public const ushort PidTagKeyword = 0x3A0B;

        /// <summary>
        /// Identifies the MAPI property tag for language.
        /// </summary>
        public const ushort PidTagLanguage = 0x3A0C;

        /// <summary>
        /// Identifies the MAPI property tag for location.
        /// </summary>
        public const ushort PidTagLocation = 0x3A0D;

        /// <summary>
        /// Identifies the MAPI property tag for message handling system common name.
        /// </summary>
        public const ushort PidTagMessageHandlingSystemCommonName = 0x3A0F;

        /// <summary>
        /// Identifies the MAPI property tag for organizational id number.
        /// </summary>
        public const ushort PidTagOrganizationalIdNumber = 0x3A10;

        /// <summary>
        /// Identifies the MAPI property tag for surname.
        /// </summary>
        public const ushort PidTagSurname = 0x3A11;

        /// <summary>
        /// Identifies the MAPI property tag for postal address.
        /// </summary>
        public const ushort PidTagPostalAddress = 0x3A15;

        /// <summary>
        /// Identifies the MAPI property tag for company name.
        /// </summary>
        public const ushort PidTagCompanyName = 0x3A16;

        /// <summary>
        /// Identifies the MAPI property tag for title.
        /// </summary>
        public const ushort PidTagTitle = 0x3A17;

        /// <summary>
        /// Identifies the MAPI property tag for department name.
        /// </summary>
        public const ushort PidTagDepartmentName = 0x3A18;

        /// <summary>
        /// Identifies the MAPI property tag for office location.
        /// </summary>
        public const ushort PidTagOfficeLocation = 0x3A19;

        /// <summary>
        /// Identifies the MAPI property tag for primary telephone number.
        /// </summary>
        public const ushort PidTagPrimaryTelephoneNumber = 0x3A1A;

        /// <summary>
        /// Identifies the MAPI property tag for business2 telephone number.
        /// </summary>
        public const ushort PidTagBusiness2TelephoneNumber = 0x3A1B;

        /// <summary>
        /// Identifies the MAPI property tag for business2 telephone numbers.
        /// </summary>
        public const ushort PidTagBusiness2TelephoneNumbers = 0x3A1B;

        /// <summary>
        /// Identifies the MAPI property tag for mobile telephone number.
        /// </summary>
        public const ushort PidTagMobileTelephoneNumber = 0x3A1C;

        /// <summary>
        /// Identifies the MAPI property tag for radio telephone number.
        /// </summary>
        public const ushort PidTagRadioTelephoneNumber = 0x3A1D;

        /// <summary>
        ///     Contains the recipient's car telephone number. 
        /// </summary>
        public const ushort PidTagCarTelephoneNumber = 0x3A1E;

        /// <summary>
        /// Identifies the MAPI property tag for other telephone number.
        /// </summary>
        public const ushort PidTagOtherTelephoneNumber = 0x3A1F;

        /// <summary>
        /// Identifies the MAPI property tag for transmittable display name.
        /// </summary>
        public const ushort PidTagTransmittableDisplayName = 0x3A20;

        /// <summary>
        /// Identifies the MAPI property tag for pager telephone number.
        /// </summary>
        public const ushort PidTagPagerTelephoneNumber = 0x3A21;

        /// <summary>
        /// Identifies the MAPI property tag for user certificate.
        /// </summary>
        public const ushort PidTagUserCertificate = 0x3A22;

        /// <summary>
        /// Identifies the MAPI property tag for primary fax number.
        /// </summary>
        public const ushort PidTagPrimaryFaxNumber = 0x3A23;

        /// <summary>
        /// Contains the telephone number of the recipient's business fax machine.
        /// </summary>
        public const ushort PidTagBusinessFaxNumber = 0x3A24;

        /// <summary>
        /// Identifies the MAPI property tag for home fax number.
        /// </summary>
        public const ushort PidTagHomeFaxNumber = 0x3A25;

        /// <summary>
        /// Identifies the MAPI property tag for country.
        /// </summary>
        public const ushort PidTagCountry = 0x3A26;

        /// <summary>
        /// Identifies the MAPI property tag for locality.
        /// </summary>
        public const ushort PidTagLocality = 0x3A27;

        /// <summary>
        /// Identifies the MAPI property tag for state or province.
        /// </summary>
        public const ushort PidTagStateOrProvince = 0x3A28;

        /// <summary>
        /// Identifies the MAPI property tag for street address.
        /// </summary>
        public const ushort PidTagStreetAddress = 0x3A29;

        /// <summary>
        /// Identifies the MAPI property tag for postal code.
        /// </summary>
        public const ushort PidTagPostalCode = 0x3A2A;

        /// <summary>
        /// Identifies the MAPI property tag for post office box.
        /// </summary>
        public const ushort PidTagPostOfficeBox = 0x3A2B;

        /// <summary>
        /// Identifies the MAPI property tag for telex number.
        /// </summary>
        public const ushort PidTagTelexNumber = 0x3A2C;

        /// <summary>
        /// Identifies the MAPI property tag for isdn number.
        /// </summary>
        public const ushort PidTagIsdnNumber = 0x3A2D;

        /// <summary>
        /// Identifies the MAPI property tag for assistant telephone number.
        /// </summary>
        public const ushort PidTagAssistantTelephoneNumber = 0x3A2E;

        /// <summary>
        /// Identifies the MAPI property tag for home2 telephone number.
        /// </summary>
        public const ushort PidTagHome2TelephoneNumber = 0x3A2F;

        /// <summary>
        /// Identifies the MAPI property tag for home2 telephone numbers.
        /// </summary>
        public const ushort PidTagHome2TelephoneNumbers = 0x3A2F;

        /// <summary>
        /// Identifies the MAPI property tag for assistant.
        /// </summary>
        public const ushort PidTagAssistant = 0x3A30;

        /// <summary>
        /// Identifies the MAPI property tag for send rich info.
        /// </summary>
        public const ushort PidTagSendRichInfo = 0x3A40;

        /// <summary>
        /// Identifies the MAPI property tag for wedding anniversary.
        /// </summary>
        public const ushort PidTagWeddingAnniversary = 0x3A41;

        /// <summary>
        /// Identifies the MAPI property tag for birthday.
        /// </summary>
        public const ushort PidTagBirthday = 0x3A42;

        /// <summary>
        /// Identifies the MAPI property tag for hobbies.
        /// </summary>
        public const ushort PidTagHobbies = 0x3A43;

        /// <summary>
        /// Identifies the MAPI property tag for middle name.
        /// </summary>
        public const ushort PidTagMiddleName = 0x3A44;

        /// <summary>
        /// Identifies the MAPI property tag for display name prefix.
        /// </summary>
        public const ushort PidTagDisplayNamePrefix = 0x3A45;

        /// <summary>
        /// Contains the profession of the user.
        /// </summary>
        public const ushort PidTagProfession = 0x3A46;

        /// <summary>
        ///     Contains the name of the mail user's referral.
        /// </summary>
        public const ushort PidTagReferredByName = 0x3A47;

        /// <summary>
        /// Identifies the MAPI property tag for spouse name.
        /// </summary>
        public const ushort PidTagSpouseName = 0x3A48;

        /// <summary>
        /// Identifies the MAPI property tag for computer network name.
        /// </summary>
        public const ushort PidTagComputerNetworkName = 0x3A49;

        /// <summary>
        /// Identifies the MAPI property tag for customer id.
        /// </summary>
        public const ushort PidTagCustomerId = 0x3A4A;

        /// <summary>
        /// Identifies the MAPI property tag for telecommunications device for deaf telephone number.
        /// </summary>
        public const ushort PidTagTelecommunicationsDeviceForDeafTelephoneNumber = 0x3A4B;

        /// <summary>
        /// Identifies the MAPI property tag for ftp site.
        /// </summary>
        public const ushort PidTagFtpSite = 0x3A4C;

        /// <summary>
        /// Identifies the MAPI property tag for gender.
        /// </summary>
        public const ushort PidTagGender = 0x3A4D;

        /// <summary>
        /// Identifies the MAPI property tag for manager name.
        /// </summary>
        public const ushort PidTagManagerName = 0x3A4E;

        /// <summary>
        /// Identifies the MAPI property tag for nickname.
        /// </summary>
        public const ushort PidTagNickname = 0x3A4F;

        /// <summary>
        /// Identifies the MAPI property tag for personal home page.
        /// </summary>
        public const ushort PidTagPersonalHomePage = 0x3A50;

        /// <summary>
        /// Contains the URL of the home page for the business.
        /// </summary>
        public const ushort PidTagBusinessHomePage = 0x3A51;

        /// <summary>
        /// Contains the main telephone number for a company.
        /// </summary>
        public const ushort PidTagCompanyMainTelephoneNumber = 0x3A57;

        /// <summary>
        /// Contains a list of names of children
        /// </summary>
        public const ushort PidTagChildrensNames = 0x3A58;

        /// <summary>
        /// Identifies the MAPI property tag for home address city.
        /// </summary>
        public const ushort PidTagHomeAddressCity = 0x3A59;

        /// <summary>
        /// Identifies the MAPI property tag for home address country.
        /// </summary>
        public const ushort PidTagHomeAddressCountry = 0x3A5A;

        /// <summary>
        /// Identifies the MAPI property tag for home address postal code.
        /// </summary>
        public const ushort PidTagHomeAddressPostalCode = 0x3A5B;

        /// <summary>
        /// Identifies the MAPI property tag for home address state or province.
        /// </summary>
        public const ushort PidTagHomeAddressStateOrProvince = 0x3A5C;

        /// <summary>
        /// Identifies the MAPI property tag for home address street.
        /// </summary>
        public const ushort PidTagHomeAddressStreet = 0x3A5D;

        /// <summary>
        /// Identifies the MAPI property tag for home address post office box.
        /// </summary>
        public const ushort PidTagHomeAddressPostOfficeBox = 0x3A5E;

        /// <summary>
        /// Identifies the MAPI property tag for other address city.
        /// </summary>
        public const ushort PidTagOtherAddressCity = 0x3A5F;

        /// <summary>
        /// Identifies the MAPI property tag for other address country.
        /// </summary>
        public const ushort PidTagOtherAddressCountry = 0x3A60;

        /// <summary>
        /// Identifies the MAPI property tag for other address postal code.
        /// </summary>
        public const ushort PidTagOtherAddressPostalCode = 0x3A61;

        /// <summary>
        /// Identifies the MAPI property tag for other address state or province.
        /// </summary>
        public const ushort PidTagOtherAddressStateOrProvince = 0x3A62;

        /// <summary>
        /// Identifies the MAPI property tag for other address street.
        /// </summary>
        public const ushort PidTagOtherAddressStreet = 0x3A63;

        /// <summary>
        /// Identifies the MAPI property tag for other address post office box.
        /// </summary>
        public const ushort PidTagOtherAddressPostOfficeBox = 0x3A64;

        /// <summary>
        /// Identifies the MAPI property tag for user x509 certificate.
        /// </summary>
        public const ushort PidTagUserX509Certificate = 0x3A70;

        /// <summary>
        /// Identifies the MAPI property tag for send internet encoding.
        /// </summary>
        public const ushort PidTagSendInternetEncoding = 0x3A71;


        #endregion

        #region Distribution list properties 0x3C00 - 0x3CFF


        #endregion

        #region Profile section properties 0x3D00 - 0x3DFF

        #endregion

        #region Status object properties 0x3E00 - 0x3EFF

        #endregion

        /// <summary>
        /// Identifies the MAPI property tag for initial details pane.
        /// </summary>
        public const ushort PidTagInitialDetailsPane = 0x3F08;

        /// <summary>
        /// Identifies the MAPI property tag for internet codepage.
        /// </summary>
        public const ushort PidTagInternetCodepage = 0x3FDE;

        /// <summary>
        /// Identifies the MAPI property tag for auto response suppress.
        /// </summary>
        public const ushort PidTagAutoResponseSuppress = 0x3FDF;

        /// <summary>
        /// Identifies the MAPI property tag for access control list data.
        /// </summary>
        public const ushort PidTagAccessControlListData = 0x3FE0;

        /// <summary>
        /// Identifies the MAPI property tag for delegated by rule.
        /// </summary>
        public const ushort PidTagDelegatedByRule = 0x3FE3;

        /// <summary>
        /// Identifies the MAPI property tag for deferred send number.
        /// </summary>
        public const ushort PidTagDeferredSendNumber = 0x3FEB;

        /// <summary>
        /// Identifies the MAPI property tag for deferred send units.
        /// </summary>
        public const ushort PidTagDeferredSendUnits = 0x3FEC;

        /// <summary>
        /// Identifies the MAPI property tag for expiry number.
        /// </summary>
        public const ushort PidTagExpiryNumber = 0x3FED;

        /// <summary>
        /// Identifies the MAPI property tag for expiry units.
        /// </summary>
        public const ushort PidTagExpiryUnits = 0x3FEE;

        /// <summary>
        /// Identifies the MAPI property tag for deferred send time.
        /// </summary>
        public const ushort PidTagDeferredSendTime = 0x3FEF;

        /// <summary>
        /// Identifies the MAPI property tag for message locale id.
        /// </summary>
        public const ushort PidTagMessageLocaleId = 0x3FF1;

        /// <summary>
        /// Identifies the MAPI property tag for creator name.
        /// </summary>
        public const ushort PidTagCreatorName = 0x3FF8;

        /// <summary>
        /// Identifies the MAPI property tag for creator entry id.
        /// </summary>
        public const ushort PidTagCreatorEntryId = 0x3FF9;

        /// <summary>
        /// Identifies the MAPI property tag for last modifier name.
        /// </summary>
        public const ushort PidTagLastModifierName = 0x3FFA;

        /// <summary>
        /// Identifies the MAPI property tag for last modifier entry id.
        /// </summary>
        public const ushort PidTagLastModifierEntryId = 0x3FFB;

        /// <summary>
        /// Identifies the MAPI property tag for message codepage.
        /// </summary>
        public const ushort PidTagMessageCodepage = 0x3FFD;

        #region Transport-defined envelope properties 0x4000 - 0x57FF

       
        /// <summary>
        /// Identifies the MAPI property tag for sender flags.
        /// </summary>
        public const ushort PidTagSenderFlags = 0x4019;

        /// <summary>
        /// Identifies the MAPI property tag for sent representing flags.
        /// </summary>
        public const ushort PidTagSentRepresentingFlags = 0x401A;

        /// <summary>
        /// Identifies the MAPI property tag for received by flags.
        /// </summary>
        public const ushort PidTagReceivedByFlags = 0x401B;

        /// <summary>
        /// Identifies the MAPI property tag for received representing flags.
        /// </summary>
        public const ushort PidTagReceivedRepresentingFlags = 0x401C;

        /// <summary>
        /// Identifies the MAPI property tag for read receipt email address.
        /// </summary>
        public const ushort PidTagReadReceiptEmailAddress = 0x402A;

        /// <summary>
        /// Identifies the MAPI property tag for read receipt name.
        /// </summary>
        public const ushort PidTagReadReceiptName = 0x402B;

        /// <summary>
        /// Identifies the MAPI property tag for content filter spam confidence level.
        /// </summary>
        public const ushort PidTagContentFilterSpamConfidenceLevel = 0x4076;

        /// <summary>
        /// Identifies the MAPI property tag for sender id status.
        /// </summary>
        public const ushort PidTagSenderIdStatus = 0x4079;

        /// <summary>
        /// Identifies the MAPI property tag for purported sender domain.
        /// </summary>
        public const ushort PidTagPurportedSenderDomain = 0x4083;

        #endregion

        #region Transport-defined recipient properties 0x5800 - 0x5FFF


        /// <summary>
        /// Identifies the MAPI property tag for internet mail override format.
        /// </summary>
        public const ushort PidTagInternetMailOverrideFormat = 0x5902;

        /// <summary>
        /// Identifies the MAPI property tag for message editor format.
        /// </summary>
        public const ushort PidTagMessageEditorFormat = 0x5909;

        /// <summary>
        /// Identifies the MAPI property tag for sender smtp address.
        /// </summary>
        public const ushort PidTagSenderSmtpAddress = 0x5D01;

        /// <summary>
        /// Identifies the MAPI property tag for sent representing smtp address.
        /// </summary>
        public const ushort PidTagSentRepresentingSmtpAddress = 0x5D02;

        /// <summary>
        /// Identifies the MAPI property tag for read receipt smtp address.
        /// </summary>
        public const ushort PidTagReadReceiptSmtpAddress = 0x5D05;

        /// <summary>
        /// Identifies the MAPI property tag for received by smtp address.
        /// </summary>
        public const ushort PidTagReceivedBySmtpAddress = 0x5D07;

        /// <summary>
        /// Identifies the MAPI property tag for received representing smtp address.
        /// </summary>
        public const ushort PidTagReceivedRepresentingSmtpAddress = 0x5D08;

        /// <summary>
        /// Identifies the MAPI property tag for recipient resource state.
        /// </summary>
        public const ushort PidTagRecipientResourceState = 0x5FDE;

        /// <summary>
        /// Identifies the MAPI property tag for recipient order.
        /// </summary>
        public const ushort PidTagRecipientOrder = 0x5FDF;

        /// <summary>
        /// Identifies the MAPI property tag for recipient proposed.
        /// </summary>
        public const ushort PidTagRecipientProposed = 0x5FE1;

        /// <summary>
        /// Identifies the MAPI property tag for recipient proposed start time.
        /// </summary>
        public const ushort PidTagRecipientProposedStartTime = 0x5FE3;

        /// <summary>
        /// Identifies the MAPI property tag for recipient proposed end time.
        /// </summary>
        public const ushort PidTagRecipientProposedEndTime = 0x5FE4;

        /// <summary>
        /// Identifies the MAPI property tag for recipient display name.
        /// </summary>
        public const ushort PidTagRecipientDisplayName = 0x5FF6;

        /// <summary>
        /// Identifies the MAPI property tag for recipient entry id.
        /// </summary>
        public const ushort PidTagRecipientEntryId = 0x5FF7;

        /// <summary>
        /// Identifies the MAPI property tag for recipient track status time.
        /// </summary>
        public const ushort PidTagRecipientTrackStatusTime = 0x5FFB;

        /// <summary>
        /// Identifies the MAPI property tag for recipient flags.
        /// </summary>
        public const ushort PidTagRecipientFlags = 0x5FFD;

        /// <summary>
        /// Identifies the MAPI property tag for recipient track status.
        /// </summary>
        public const ushort PidTagRecipientTrackStatus = 0x5FFF;

        #endregion

        #region User-defined non-transmittable properties

        #endregion
        

        /// <summary>
        /// Identifies the MAPI property tag for mime skeleton.
        /// </summary>
        public const ushort PidTagMimeSkeleton = 0x64F0;

        /// <summary>
        /// Identifies the MAPI property tag for secure submit flags.
        /// </summary>
        public const ushort PidTagSecureSubmitFlags = 0x65C6;

        /// <summary>
        /// Identifies the MAPI property tag for change key.
        /// </summary>
        public const ushort PidTagChangeKey = 0x65E2;

        #region Provider-defined internal non-transmittable property 0x6600 - 0x67FF
        

        /// <summary>
        ///     Contains the first part of the e-mail body contents (short preview)
        /// </summary>
        public const ushort PidTagPstBodyPrefix = 0x6619;

        /// <summary>
        /// Identifies the MAPI property tag for pst hidden count.
        /// </summary>
        public const ushort PidTagPstHiddenCount = 0x6635;

        /// <summary>
        /// Identifies the MAPI property tag for pst hidden unread.
        /// </summary>
        public const ushort PidTagPstHiddenUnread = 0x6636;

        /// <summary>
        /// Identifies the MAPI property tag for rights.
        /// </summary>
        public const ushort PidTagRights = 0x6639;

        /// <summary>
        /// Identifies the MAPI property tag for has rules.
        /// </summary>
        public const ushort PidTagHasRules = 0x663A;

        /// <summary>
        /// Identifies the MAPI property tag for address book entry id.
        /// </summary>
        public const ushort PidTagAddressBookEntryId = 0x663B;

        /// <summary>
        /// Identifies the MAPI property tag for hierarchy change number.
        /// </summary>
        public const ushort PidTagHierarchyChangeNumber = 0x663E;

        /// <summary>
        /// Identifies the MAPI property tag for has named properties.
        /// </summary>
        public const ushort PidTagHasNamedProperties = 0x664A;

        /// <summary>
        /// Identifies the MAPI property tag for deleted on.
        /// </summary>
        public const ushort PidTagDeletedOn = 0x668F;

        /// <summary>
        /// Identifies the MAPI property tag for local commit time.
        /// </summary>
        public const ushort PidTagLocalCommitTime = 0x6709;

        /// <summary>
        /// Identifies the MAPI property tag for local commit time max.
        /// </summary>
        public const ushort PidTagLocalCommitTimeMax = 0x670A;

        /// <summary>
        /// Identifies the MAPI property tag for deleted count total.
        /// </summary>
        public const ushort PidTagDeletedCountTotal = 0x670B;

        /// <summary>
        /// Identifies the MAPI property tag for sent mail svr eid.
        /// </summary>
        public const ushort PidTagSentMailSvrEID = 0x6740;

        /// <summary>
        /// Identifies the MAPI property tag for folder id.
        /// </summary>
        public const ushort PidTagFolderId = 0x6748;

        /// <summary>
        /// Identifies the MAPI property tag for ltp row id.
        /// </summary>
        public const ushort PidTagLtpRowId = 0x67F2;

        /// <summary>
        /// Identifies the MAPI property tag for ltp row ver.
        /// </summary>
        public const ushort PidTagLtpRowVer = 0x67F3;


        #endregion

        #region Message class-defined content property (0x6800 – 0x7BFF)

        #region Offline Address Book

        /// <summary>
        /// Identifies the MAPI property tag for offline address book name.
        /// </summary>
        public const ushort PidTagOfflineAddressBookName = 0x6800;

        /// <summary>
        /// Identifies the MAPI property tag for offline address book sequence.
        /// </summary>
        public const ushort PidTagOfflineAddressBookSequence = 0x6801;

        /// <summary>
        /// Identifies the MAPI property tag for offline address book container guid.
        /// </summary>
        public const ushort PidTagOfflineAddressBookContainerGuid = 0x6802;

        /// <summary>
        /// Identifies the MAPI property tag for offline address book message class.
        /// </summary>
        public const ushort PidTagOfflineAddressBookMessageClass = 0x6803;

        /// <summary>
        /// Identifies the MAPI property tag for offline address book distinguished name.
        /// </summary>
        public const ushort PidTagOfflineAddressBookDistinguishedName = 0x6804;

        /// <summary>
        /// Identifies the MAPI property tag for offline address book truncated properties.
        /// </summary>
        public const ushort PidTagOfflineAddressBookTruncatedProperties = 0x6805;

        #endregion

        #region Search

        

        /// <summary>
        /// Identifies the MAPI property tag for search folder last used.
        /// </summary>
        public const ushort PidTagSearchFolderLastUsed = 0x6834;

        /// <summary>
        /// Identifies the MAPI property tag for search folder expiration.
        /// </summary>
        public const ushort PidTagSearchFolderExpiration = 0x683A;

        /// <summary>
        /// Identifies the MAPI property tag for search folder template id.
        /// </summary>
        public const ushort PidTagSearchFolderTemplateId = 0x6841;

        /// <summary>
        /// Identifies the MAPI property tag for search folder id.
        /// </summary>
        public const ushort PidTagSearchFolderId = 0x6842;

        /// <summary>
        /// Identifies the MAPI property tag for search folder storage type.
        /// </summary>
        public const ushort PidTagSearchFolderStorageType = 0x6846;

        /// <summary>
        /// Identifies the MAPI property tag for search folder tag.
        /// </summary>
        public const ushort PidTagSearchFolderTag = 0x6847;

        /// <summary>
        /// Identifies the MAPI property tag for search folder efp flags.
        /// </summary>
        public const ushort PidTagSearchFolderEfpFlags = 0x6848;
        #endregion
        /// <summary>
        ///     Offline address book name
        ///     Contains the display name of the address list.
        /// </summary>
        

        public const ushort PidTagVoiceMessageDuration = 0x6801;

        /// <summary>
        /// Identifies the MAPI property tag for sender telephone number.
        /// </summary>
        public const ushort PidTagSenderTelephoneNumber = 0x6802;

        

        /// <summary>
        ///     Send recall report
        /// </summary>
        public const ushort PidTagSendOutlookRecallReport = 0x6803;

        /// <summary>
        /// Identifies the MAPI property tag for voice message sender name.
        /// </summary>
        public const ushort PidTagVoiceMessageSenderName = 0x6803;

        /// <summary>
        /// Identifies the MAPI property tag for fax number of pages.
        /// </summary>
        public const ushort PidTagFaxNumberOfPages = 0x6804;

       

        /// <summary>
        /// Identifies the MAPI property tag for voice message attachment order.
        /// </summary>
        public const ushort PidTagVoiceMessageAttachmentOrder = 0x6805;

        /// <summary>
        /// Identifies the MAPI property tag for call id.
        /// </summary>
        public const ushort PidTagCallId = 0x6806;

        /// <summary>
        /// Identifies the MAPI property tag for reporting message transfer agent.
        /// </summary>
        public const ushort PidTagReportingMessageTransferAgent = 0x6820;

        /// <summary>
        /// Identifies the MAPI property tag for mapi form compose command.
        /// </summary>
        public const ushort PidTagMapiFormComposeCommand = 0x682F;

        /// <summary>
        /// Identifies the MAPI property tag for schedule info delegator wants copy.
        /// </summary>
        public const ushort PidTagScheduleInfoDelegatorWantsCopy = 0x6842;

        /// <summary>
        /// Identifies the MAPI property tag for schedule info dont mail delegates.
        /// </summary>
        public const ushort PidTagScheduleInfoDontMailDelegates = 0x6843;

        /// <summary>
        /// Identifies the MAPI property tag for schedule info delegate names.
        /// </summary>
        public const ushort PidTagScheduleInfoDelegateNames = 0x6844;

        /// <summary>
        /// Identifies the MAPI property tag for schedule info delegate entry ids.
        /// </summary>
        public const ushort PidTagScheduleInfoDelegateEntryIds = 0x6845;
        /// <summary>
        ///     Specifies the start time, in UTC, of the publishing range.
        /// </summary>
        public const ushort PidTagFreeBusyPublishStart = 0x6847;

        /// <summary>
        /// Identifies the MAPI property tag for schedule info delegate names w.
        /// </summary>
        public const ushort PidTagScheduleInfoDelegateNamesW = 0x684A;

        /// <summary>
        /// Identifies the MAPI property tag for schedule info delegator wants info.
        /// </summary>
        public const ushort PidTagScheduleInfoDelegatorWantsInfo = 0x684B;

        /// <summary>
        ///     Specifies the end time, in UTC, of the publishing range.
        /// </summary>
        public const ushort PidTagFreeBusyPublishEnd = 0x6848;

        /// <summary>
        /// Identifies the MAPI property tag for free busy count months.
        /// </summary>
        public const ushort PidTagFreeBusyCountMonths = 0x6869;

        /// <summary>
        /// Identifies the MAPI property tag for schedule info appointment tombstone.
        /// </summary>
        public const ushort PidTagScheduleInfoAppointmentTombstone = 0x686A;

        /// <summary>
        /// Identifies the MAPI property tag for delegate flags.
        /// </summary>
        public const ushort PidTagDelegateFlags = 0x686B;

        /// <summary>
        /// Identifies the MAPI property tag for schedule info auto accept appointments.
        /// </summary>
        public const ushort PidTagScheduleInfoAutoAcceptAppointments = 0x686D;

        /// <summary>
        /// Identifies the MAPI property tag for schedule info disallow recurring appts.
        /// </summary>
        public const ushort PidTagScheduleInfoDisallowRecurringAppts = 0x686E;

        /// <summary>
        /// Identifies the MAPI property tag for schedule info disallow overlapping appts.
        /// </summary>
        public const ushort PidTagScheduleInfoDisallowOverlappingAppts = 0x686F;

        #endregion

        /// <summary>
        /// Identifies the MAPI property tag for view descriptor flags.
        /// </summary>
        public const ushort PidTagViewDescriptorFlags = 0x7003;

        /// <summary>
        /// Identifies the MAPI property tag for view descriptor link to.
        /// </summary>
        public const ushort PidTagViewDescriptorLinkTo = 0x7004;

        /// <summary>
        /// Identifies the MAPI property tag for view descriptor view folder.
        /// </summary>
        public const ushort PidTagViewDescriptorViewFolder = 0x7005;

        /// <summary>
        /// Identifies the MAPI property tag for view descriptor name.
        /// </summary>
        public const ushort PidTagViewDescriptorName = 0x7006;

        /// <summary>
        /// Identifies the MAPI property tag for view descriptor version.
        /// </summary>
        public const ushort PidTagViewDescriptorVersion = 0x7007;

        #region Message class-defined non-transmittable property 0x7C00 - 0x7FFF

        /// <summary>
        /// Identifies the MAPI property tag for roaming datatypes.
        /// </summary>
        public const ushort PidTagRoamingDatatypes = 0x7C06;

        /// <summary>
        /// Identifies the MAPI property tag for roaming dictionary.
        /// </summary>
        public const ushort PidTagRoamingDictionary = 0x7C07;

        /// <summary>
        /// Identifies the MAPI property tag for roaming xml stream.
        /// </summary>
        public const ushort PidTagRoamingXmlStream = 0x7C08;

        /// <summary>
        /// Identifies the MAPI property tag for processed.
        /// </summary>
        public const ushort PidTagProcessed = 0x7D01;

        /// <summary>
        /// Identifies the MAPI property tag for exception replace time.
        /// </summary>
        public const ushort PidTagExceptionReplaceTime = 0x7FF9;

        /// <summary>
        /// Identifies the MAPI property tag for attachment link id.
        /// </summary>
        public const ushort PidTagAttachmentLinkId = 0x7FFA;

        /// <summary>
        /// Identifies the MAPI property tag for exception start time.
        /// </summary>
        public const ushort PidTagExceptionStartTime = 0x7FFB;

        /// <summary>
        /// Identifies the MAPI property tag for exception end time.
        /// </summary>
        public const ushort PidTagExceptionEndTime = 0x7FFC;

        /// <summary>
        /// Identifies the MAPI property tag for attachment flags.
        /// </summary>
        public const ushort PidTagAttachmentFlags = 0x7FFD;

        /// <summary>
        /// Identifies the MAPI property tag for attachment hidden.
        /// </summary>
        public const ushort PidTagAttachmentHidden = 0x7FFE;

        /// <summary>
        /// Identifies the MAPI property tag for attachment contact photo.
        /// </summary>
        public const ushort PidTagAttachmentContactPhoto = 0x7FFF;

        #endregion

        /// <summary>
        /// Identifies the MAPI property tag for address book manager distinguished name.
        /// </summary>
        public const ushort PidTagAddressBookManagerDistinguishedName = 0x8005;

        /// <summary>
        /// Identifies the MAPI property tag for address book home message database.
        /// </summary>
        public const ushort PidTagAddressBookHomeMessageDatabase = 0x8006;

        /// <summary>
        /// Identifies the MAPI property tag for address book proxy addresses.
        /// </summary>
        public const ushort PidTagAddressBookProxyAddresses = 0x800F;

        /// <summary>
        /// Identifies the MAPI property tag for address book target address.
        /// </summary>
        public const ushort PidTagAddressBookTargetAddress = 0x8011;

        /// <summary>
        /// Identifies the MAPI property tag for address book object distinguished name.
        /// </summary>
        public const ushort PidTagAddressBookObjectDistinguishedName = 0x803C;

        /// <summary>
        /// Identifies the MAPI property tag for address book delivery content length.
        /// </summary>
        public const ushort PidTagAddressBookDeliveryContentLength = 0x806A;

        /// <summary>
        /// Identifies the MAPI property tag for address book network address.
        /// </summary>
        public const ushort PidTagAddressBookNetworkAddress = 0x8170;

        /// <summary>
        /// Identifies the MAPI property tag for address book x509 certificate.
        /// </summary>
        public const ushort PidTagAddressBookX509Certificate = 0x8C6A;

        /// <summary>
        /// Identifies the MAPI property tag for address book object guid.
        /// </summary>
        public const ushort PidTagAddressBookObjectGuid = 0x8C6D;

        /// <summary>
        /// Identifies the MAPI property tag for address book phonetic given name.
        /// </summary>
        public const ushort PidTagAddressBookPhoneticGivenName = 0x8C8E;

        /// <summary>
        /// Identifies the MAPI property tag for address book phonetic surname.
        /// </summary>
        public const ushort PidTagAddressBookPhoneticSurname = 0x8C8F;

        /// <summary>
        /// Identifies the MAPI property tag for address book phonetic department name.
        /// </summary>
        public const ushort PidTagAddressBookPhoneticDepartmentName = 0x8C90;

        /// <summary>
        /// Identifies the MAPI property tag for address book phonetic company name.
        /// </summary>
        public const ushort PidTagAddressBookPhoneticCompanyName = 0x8C91;

        /// <summary>
        /// Identifies the MAPI property tag for address book phonetic display name.
        /// </summary>
        public const ushort PidTagAddressBookPhoneticDisplayName = 0x8C92;

        /// <summary>
        /// Identifies the MAPI property tag for address book display type extended.
        /// </summary>
        public const ushort PidTagAddressBookDisplayTypeExtended = 0x8C93;

        /// <summary>
        /// Identifies the MAPI property tag for thumbnail photo.
        /// </summary>
        public const ushort PidTagThumbnailPhoto = 0x8C9E;

        /// <summary>
        /// Identifies the MAPI property tag for address book seniority index.
        /// </summary>
        public const ushort PidTagAddressBookSeniorityIndex = 0x8CA0;

        /// <summary>
        /// Identifies the MAPI property tag for address book organizational unit root distinguished name.
        /// </summary>
        public const ushort PidTagAddressBookOrganizationalUnitRootDistinguishedName = 0x8CA8;

        /// <summary>
        /// Identifies the MAPI property tag for address book sender hint translations.
        /// </summary>
        public const ushort PidTagAddressBookSenderHintTranslations = 0x8CAC;

        /// <summary>
        /// Identifies the MAPI property tag for address book moderation enabled.
        /// </summary>
        public const ushort PidTagAddressBookModerationEnabled = 0x8CB5;

        /// <summary>
        /// Identifies the MAPI property tag for spoken name.
        /// </summary>
        public const ushort PidTagSpokenName = 0x8CC2;

        /// <summary>
        /// Identifies the MAPI property tag for address book distribution list member count.
        /// </summary>
        public const ushort PidTagAddressBookDistributionListMemberCount = 0x8CE2;

        /// <summary>
        /// Identifies the MAPI property tag for address book distribution list external member count.
        /// </summary>
        public const ushort PidTagAddressBookDistributionListExternalMemberCount = 0x8CE3;

        #region Common Property Set

        /// <summary>
        /// Identifies the MAPI property tag for prompt send update.
        /// </summary>
        public const ushort PidLidPromptSendUpdate = 0x00008045;

        /// <summary>
        /// Identifies the MAPI property tag for reminder delta.
        /// </summary>
        public const ushort PidLidReminderDelta = 0x00008501;

        /// <summary>
        /// Identifies the MAPI property tag for reminder time.
        /// </summary>
        public const ushort PidLidReminderTime = 0x00008502;

        /// <summary>
        /// Identifies the MAPI property tag for reminder set.
        /// </summary>
        public const ushort PidLidReminderSet = 0x00008503;

        /// <summary>
        /// Identifies the MAPI property tag for private.
        /// </summary>
        public const ushort PidLidPrivate = 0x00008506;

        /// <summary>
        /// Identifies the MAPI property tag for aging dont age me.
        /// </summary>
        public const ushort PidLidAgingDontAgeMe = 0x0000850E;

        /// <summary>
        /// Identifies the MAPI property tag for side effects.
        /// </summary>
        public const ushort PidLidSideEffects = 0x00008510;

        /// <summary>
        /// Identifies the MAPI property tag for smart no attach.
        /// </summary>
        public const ushort PidLidSmartNoAttach = 0x00008514;

        /// <summary>
        /// Identifies the MAPI property tag for common start.
        /// </summary>
        public const ushort PidLidCommonStart = 0x00008516;

        /// <summary>
        /// Identifies the MAPI property tag for common end.
        /// </summary>
        public const ushort PidLidCommonEnd = 0x00008517;

        /// <summary>
        /// Identifies the MAPI property tag for task mode.
        /// </summary>
        public const ushort PidLidTaskMode = 0x00008518;

        /// <summary>
        /// Identifies the MAPI property tag for task global id.
        /// </summary>
        public const ushort PidLidTaskGlobalId = 0x00008519;

        /// <summary>
        /// Identifies the MAPI property tag for reminder override.
        /// </summary>
        public const ushort PidLidReminderOverride = 0x0000851C;

        /// <summary>
        /// Identifies the MAPI property tag for reminder type.
        /// </summary>
        public const ushort PidLidReminderType = 0x0000851D;

        /// <summary>
        /// Identifies the MAPI property tag for reminder play sound.
        /// </summary>
        public const ushort PidLidReminderPlaySound = 0x0000851E;

        /// <summary>
        /// Identifies the MAPI property tag for reminder file parameter.
        /// </summary>
        public const ushort PidLidReminderFileParameter = 0x0000851F;

        /// <summary>
        /// Identifies the MAPI property tag for verb stream.
        /// </summary>
        public const ushort PidLidVerbStream = 0x00008520;

        /// <summary>
        /// Identifies the MAPI property tag for verb response.
        /// </summary>
        public const ushort PidLidVerbResponse = 0x00008524;

        /// <summary>
        /// Identifies the MAPI property tag for auto process state.
        /// </summary>
        public const ushort PidLidAutoProcessState = 0x0000851A;

        /// <summary>
        /// Identifies the MAPI property tag for flag request.
        /// </summary>
        public const ushort PidLidFlagRequest = 0x00008530;

        /// <summary>
        /// Identifies the MAPI property tag for mileage.
        /// </summary>
        public const ushort PidLidMileage = 0x00008534;

        /// <summary>
        ///     PidLidBilling Canonical Property
        /// 
        ///     Contains the billing information associated with an item.
        /// </summary>
        public const ushort PidLidBilling = 0x00008535;

        /// <summary>
        /// Identifies the MAPI property tag for non sendable to.
        /// </summary>
        public const ushort PidLidNonSendableTo = 0x00008536;

        /// <summary>
        /// Identifies the MAPI property tag for non sendable cc.
        /// </summary>
        public const ushort PidLidNonSendableCc = 0x00008537;

        /// <summary>
        /// Identifies the MAPI property tag for non sendable bcc.
        /// </summary>
        public const ushort PidLidNonSendableBcc = 0x00008538;

        /// <summary>
        /// Identifies the MAPI property tag for companies.
        /// </summary>
        public const ushort PidLidCompanies = 0x00008539;

        /// <summary>
        /// Identifies the MAPI property tag for contacts.
        /// </summary>
        public const ushort PidLidContacts = 0x0000853A;

        /// <summary>
        /// Identifies the MAPI property tag for non send to track status.
        /// </summary>
        public const ushort PidLidNonSendToTrackStatus = 0x00008543;

        /// <summary>
        /// Identifies the MAPI property tag for non send cc track status.
        /// </summary>
        public const ushort PidLidNonSendCcTrackStatus = 0x00008544;

        /// <summary>
        /// Identifies the MAPI property tag for non send bcc track status.
        /// </summary>
        public const ushort PidLidNonSendBccTrackStatus = 0x00008545;

        /// <summary>
        /// Identifies the MAPI property tag for current version.
        /// </summary>
        public const ushort PidLidCurrentVersion = 0x00008552;

        /// <summary>
        /// Identifies the MAPI property tag for current version name.
        /// </summary>
        public const ushort PidLidCurrentVersionName = 0x00008554;

        /// <summary>
        /// Identifies the MAPI property tag for reminder signal time.
        /// </summary>
        public const ushort PidLidReminderSignalTime = 0x00008560;

        /// <summary>
        /// Identifies the MAPI property tag for internet account name.
        /// </summary>
        public const ushort PidLidInternetAccountName = 0x00008580;

        /// <summary>
        /// Identifies the MAPI property tag for internet account stamp.
        /// </summary>
        public const ushort PidLidInternetAccountStamp = 0x00008581;

        /// <summary>
        /// Identifies the MAPI property tag for use tnef.
        /// </summary>
        public const ushort PidLidUseTnef = 0x00008582;

        /// <summary>
        /// Identifies the MAPI property tag for contact link search key.
        /// </summary>
        public const ushort PidLidContactLinkSearchKey = 0x00008584;

        /// <summary>
        /// Identifies the MAPI property tag for contact link entry.
        /// </summary>
        public const ushort PidLidContactLinkEntry = 0x00008585;

        /// <summary>
        /// Identifies the MAPI property tag for contact link name.
        /// </summary>
        public const ushort PidLidContactLinkName = 0x00008586;

        /// <summary>
        /// Identifies the MAPI property tag for classified.
        /// </summary>
        public const ushort PidLidClassified = 0x000085B5;

        /// <summary>
        /// Identifies the MAPI property tag for classification.
        /// </summary>
        public const ushort PidLidClassification = 0x000085B6;

        /// <summary>
        /// Identifies the MAPI property tag for classification description.
        /// </summary>
        public const ushort PidLidClassificationDescription = 0x000085B7;

        /// <summary>
        /// Identifies the MAPI property tag for classification guid.
        /// </summary>
        public const ushort PidLidClassificationGuid = 0x000085B8;

        /// <summary>
        /// Identifies the MAPI property tag for classification keep.
        /// </summary>
        public const ushort PidLidClassificationKeep = 0x000085BA;

        /// <summary>
        /// Identifies the MAPI property tag for reference entry id.
        /// </summary>
        public const ushort PidLidReferenceEntryId = 0x000085BD;

        /// <summary>
        /// Identifies the MAPI property tag for valid flag string proof.
        /// </summary>
        public const ushort PidLidValidFlagStringProof = 0x000085BF;

        /// <summary>
        /// Identifies the MAPI property tag for flag string.
        /// </summary>
        public const ushort PidLidFlagString = 0x000085C0;

        /// <summary>
        /// Identifies the MAPI property tag for server processed.
        /// </summary>
        public const ushort PidLidServerProcessed = 0x000085CC;

        /// <summary>
        /// Identifies the MAPI property tag for server processing actions.
        /// </summary>
        public const ushort PidLidServerProcessingActions = 0x000085CD;

        /// <summary>
        /// Identifies the MAPI property tag for categories.
        /// </summary>
        public const ushort PidLidCategories = 0x00009000;
        /// <summary>
        ///     Contains the name of the form associated with this message.
        /// </summary>
        public const ushort PidLidInfoPathFormName = 0x85B1;

        #endregion

        #region Contact Property Set

        /// <summary>
        /// Identifies the MAPI property tag for file under.
        /// </summary>
        public const ushort PidLidFileUnder = 0x00008005;

        /// <summary>
        /// Identifies the MAPI property tag for file under id.
        /// </summary>
        public const ushort PidLidFileUnderId = 0x00008006;

        /// <summary>
        /// Identifies the MAPI property tag for contact item data.
        /// </summary>
        public const ushort PidLidContactItemData = 0x00008007;

        /// <summary>
        /// Identifies the MAPI property tag for department.
        /// </summary>
        public const ushort PidLidDepartment = 0x00008010;

        /// <summary>
        /// Identifies the MAPI property tag for home address.
        /// </summary>
        public const ushort PidLidHomeAddress = 0x0000801A;

        /// <summary>
        /// Identifies the MAPI property tag for work address.
        /// </summary>
        public const ushort PidLidWorkAddress = 0x0000801B;

        /// <summary>
        /// Identifies the MAPI property tag for other address.
        /// </summary>
        public const ushort PidLidOtherAddress = 0x0000801C;

        /// <summary>
        /// Identifies the MAPI property tag for auto log.
        /// </summary>
        public const ushort PidLidAutoLog = 0x00008025;

        /// <summary>
        /// Identifies the MAPI property tag for work address city.
        /// </summary>
        public const ushort PidLidWorkAddressCity = 0x00008046;

        /// <summary>
        /// Identifies the MAPI property tag for work address country.
        /// </summary>
        public const ushort PidLidWorkAddressCountry = 0x00008049;

        /// <summary>
        /// Identifies the MAPI property tag for other address country code.
        /// </summary>
        public const ushort PidLidOtherAddressCountryCode = 0x000080DC;

        /// <summary>
        ///     Specifies which physical address is the mailing address for this contact.
        /// </summary>
        public const ushort PidLidPostalAddressId = 0x00008022;

        /// <summary>
        /// Identifies the MAPI property tag for contact character set.
        /// </summary>
        public const ushort PidLidContactCharacterSet = 0x00008023;

        /// <summary>
        /// Identifies the MAPI property tag for file under list.
        /// </summary>
        public const ushort PidLidFileUnderList = 0x00008026;

        /// <summary>
        ///     Specifies which electronic address properties are set on the Contact object.
        /// </summary>
        public const ushort PidLidAddressBookProviderEmailList = 0x00008028;

        /// <summary>
        ///     Specifies the state of the contact's electronic addresses and represents a set of bit flags.
        /// </summary>
        public const ushort PidLidAddressBookProviderArrayType = 0x00008029;

        /// <summary>
        /// Identifies the MAPI property tag for html.
        /// </summary>
        public const ushort PidLidHtml = 0x0000802B;

        /// <summary>
        /// Identifies the MAPI property tag for yomi first name.
        /// </summary>
        public const ushort PidLidYomiFirstName = 0x0000802C;

        /// <summary>
        /// Identifies the MAPI property tag for yomi last name.
        /// </summary>
        public const ushort PidLidYomiLastName = 0x0000802D;

        /// <summary>
        /// Identifies the MAPI property tag for yomi company name.
        /// </summary>
        public const ushort PidLidYomiCompanyName = 0x0000802E;

        /// <summary>
        /// Identifies the MAPI property tag for business card display definition.
        /// </summary>
        public const ushort PidLidBusinessCardDisplayDefinition = 0x00008040;
   
        /// <summary>
        /// Identifies the MAPI property tag for business card card picture.
        /// </summary>
        public const ushort PidLidBusinessCardCardPicture = 0x00008041;

        /// <summary>
        /// Identifies the MAPI property tag for work address street.
        /// </summary>
        public const ushort PidLidWorkAddressStreet = 0x00008045;

        /// <summary>
        /// Identifies the MAPI property tag for work address state.
        /// </summary>
        public const ushort PidLidWorkAddressState = 0x00008047;

        /// <summary>
        /// Identifies the MAPI property tag for work address postal code.
        /// </summary>
        public const ushort PidLidWorkAddressPostalCode = 0x00008048;

        /// <summary>
        /// Identifies the MAPI property tag for work address post office box.
        /// </summary>
        public const ushort PidLidWorkAddressPostOfficeBox = 0x0000804A;

        /// <summary>
        /// Identifies the MAPI property tag for birthday event entry id.
        /// </summary>
        public const ushort PidLidBirthdayEventEntryId = 0x0000804D;

        /// <summary>
        /// Identifies the MAPI property tag for anniversary event entry id.
        /// </summary>
        public const ushort PidLidAnniversaryEventEntryId = 0x0000804E;

        /// <summary>
        /// Identifies the MAPI property tag for contact user field1.
        /// </summary>
        public const ushort PidLidContactUserField1 = 0x0000804F;

        /// <summary>
        /// Identifies the MAPI property tag for contact user field2.
        /// </summary>
        public const ushort PidLidContactUserField2 = 0x00008050;

        /// <summary>
        /// Identifies the MAPI property tag for contact user field3.
        /// </summary>
        public const ushort PidLidContactUserField3 = 0x00008051;

        /// <summary>
        /// Identifies the MAPI property tag for contact user field4.
        /// </summary>
        public const ushort PidLidContactUserField4 = 0x00008052;

        /// <summary>
        /// Identifies the MAPI property tag for instant messaging address.
        /// </summary>
        public const ushort PidLidInstantMessagingAddress = 0x00008062;

        /// <summary>
        /// Identifies the MAPI property tag for email1 display name.
        /// </summary>
        public const ushort PidLidEmail1DisplayName = 0x00008080;

        /// <summary>
        /// Identifies the MAPI property tag for email1 address type.
        /// </summary>
        public const ushort PidLidEmail1AddressType = 0x00008082;

        /// <summary>
        /// Identifies the MAPI property tag for email1 email address.
        /// </summary>
        public const ushort PidLidEmail1EmailAddress = 0x00008083;

        /// <summary>
        /// Identifies the MAPI property tag for email1 original display name.
        /// </summary>
        public const ushort PidLidEmail1OriginalDisplayName = 0x00008084;

        /// <summary>
        /// Identifies the MAPI property tag for email1 original entry id.
        /// </summary>
        public const ushort PidLidEmail1OriginalEntryId = 0x00008085;

        /// <summary>
        /// Identifies the MAPI property tag for email2 display name.
        /// </summary>
        public const ushort PidLidEmail2DisplayName = 0x00008090;

        /// <summary>
        /// Identifies the MAPI property tag for email2 address type.
        /// </summary>
        public const ushort PidLidEmail2AddressType = 0x00008092;

        /// <summary>
        /// Identifies the MAPI property tag for email2 email address.
        /// </summary>
        public const ushort PidLidEmail2EmailAddress = 0x00008093;

        /// <summary>
        /// Identifies the MAPI property tag for email2 original display name.
        /// </summary>
        public const ushort PidLidEmail2OriginalDisplayName = 0x00008094;

        /// <summary>
        /// Identifies the MAPI property tag for email2 original entry id.
        /// </summary>
        public const ushort PidLidEmail2OriginalEntryId = 0x00008095;

        /// <summary>
        /// Identifies the MAPI property tag for email3 display name.
        /// </summary>
        public const ushort PidLidEmail3DisplayName = 0x000080A0;

        /// <summary>
        /// Identifies the MAPI property tag for email3 address type.
        /// </summary>
        public const ushort PidLidEmail3AddressType = 0x000080A2;

        /// <summary>
        /// Identifies the MAPI property tag for email3 email address.
        /// </summary>
        public const ushort PidLidEmail3EmailAddress = 0x000080A3;

        /// <summary>
        /// Identifies the MAPI property tag for email3 original display name.
        /// </summary>
        public const ushort PidLidEmail3OriginalDisplayName = 0x000080A4;

        /// <summary>
        /// Identifies the MAPI property tag for email3 original entry id.
        /// </summary>
        public const ushort PidLidEmail3OriginalEntryId = 0x000080A5;

        /// <summary>
        /// Identifies the MAPI property tag for fax1 address type.
        /// </summary>
        public const ushort PidLidFax1AddressType = 0x000080B2;

        /// <summary>
        /// Identifies the MAPI property tag for fax1 email address.
        /// </summary>
        public const ushort PidLidFax1EmailAddress = 0x000080B3;

        /// <summary>
        /// Identifies the MAPI property tag for fax1 original display name.
        /// </summary>
        public const ushort PidLidFax1OriginalDisplayName = 0x000080B4;

        /// <summary>
        /// Identifies the MAPI property tag for fax1 original entry id.
        /// </summary>
        public const ushort PidLidFax1OriginalEntryId = 0x000080B5;

        /// <summary>
        /// Identifies the MAPI property tag for fax2 address type.
        /// </summary>
        public const ushort PidLidFax2AddressType = 0x000080C2;

        /// <summary>
        /// Identifies the MAPI property tag for fax2 email address.
        /// </summary>
        public const ushort PidLidFax2EmailAddress = 0x000080C3;

        /// <summary>
        /// Identifies the MAPI property tag for fax2 original display name.
        /// </summary>
        public const ushort PidLidFax2OriginalDisplayName = 0x000080C4;

        /// <summary>
        /// Identifies the MAPI property tag for fax2 original entry id.
        /// </summary>
        public const ushort PidLidFax2OriginalEntryId = 0x000080C5;

        /// <summary>
        /// Identifies the MAPI property tag for fax3 address type.
        /// </summary>
        public const ushort PidLidFax3AddressType = 0x000080D2;

        /// <summary>
        /// Identifies the MAPI property tag for fax3 email address.
        /// </summary>
        public const ushort PidLidFax3EmailAddress = 0x000080D3;

        /// <summary>
        /// Identifies the MAPI property tag for fax3 original display name.
        /// </summary>
        public const ushort PidLidFax3OriginalDisplayName = 0x000080D4;

        /// <summary>
        /// Identifies the MAPI property tag for fax3 original entry id.
        /// </summary>
        public const ushort PidLidFax3OriginalEntryId = 0x000080D5;

        /// <summary>
        /// Identifies the MAPI property tag for free busy location.
        /// </summary>
        public const ushort PidLidFreeBusyLocation = 0x000080D8;

        /// <summary>
        /// Identifies the MAPI property tag for home address country code.
        /// </summary>
        public const ushort PidLidHomeAddressCountryCode = 0x000080DA;

        /// <summary>
        /// Identifies the MAPI property tag for work address country code.
        /// </summary>
        public const ushort PidLidWorkAddressCountryCode = 0x000080DB;

        /// <summary>
        /// Identifies the MAPI property tag for address country code.
        /// </summary>
        public const ushort PidLidAddressCountryCode = 0x000080DD;

        /// <summary>
        /// Identifies the MAPI property tag for birthday local.
        /// </summary>
        public const ushort PidLidBirthdayLocal = 0x000080DE;

        /// <summary>
        /// Identifies the MAPI property tag for wedding anniversary local.
        /// </summary>
        public const ushort PidLidWeddingAnniversaryLocal = 0x000080DF;

        #endregion

        #region Appointment Property Set

        /// <summary>
        /// Identifies the MAPI property tag for send meeting as ical.
        /// </summary>
        public const ushort PidLidSendMeetingAsIcal = 0x00008200;

        /// <summary>
        /// Identifies the MAPI property tag for appointment sequence.
        /// </summary>
        public const ushort PidLidAppointmentSequence = 0x00008201;

        /// <summary>
        /// Identifies the MAPI property tag for appointment sequence time.
        /// </summary>
        public const ushort PidLidAppointmentSequenceTime = 0x00008202;

        /// <summary>
        /// Identifies the MAPI property tag for appointment last sequence.
        /// </summary>
        public const ushort PidLidAppointmentLastSequence = 0x00008203;

        /// <summary>
        /// Identifies the MAPI property tag for change highlight.
        /// </summary>
        public const ushort PidLidChangeHighlight = 0x00008204;

        /// <summary>
        /// Identifies the MAPI property tag for busy status.
        /// </summary>
        public const ushort PidLidBusyStatus = 0x00008205;

        /// <summary>
        /// Identifies the MAPI property tag for fexceptional body.
        /// </summary>
        public const ushort PidLidFExceptionalBody = 0x00008206;

        /// <summary>
        /// Identifies the MAPI property tag for appointment auxiliary flags.
        /// </summary>
        public const ushort PidLidAppointmentAuxiliaryFlags = 0x00008207;

        /// <summary>
        /// Identifies the MAPI property tag for location.
        /// </summary>
        public const ushort PidLidLocation = 0x00008208;

        /// <summary>
        /// Identifies the MAPI property tag for meeting workspace url.
        /// </summary>
        public const ushort PidLidMeetingWorkspaceUrl = 0x00008209;

        /// <summary>
        /// Identifies the MAPI property tag for forward instance.
        /// </summary>
        public const ushort PidLidForwardInstance = 0x0000820A;

        /// <summary>
        /// Identifies the MAPI property tag for linked task items.
        /// </summary>
        public const ushort PidLidLinkedTaskItems = 0x0000820C;

        /// <summary>
        /// Identifies the MAPI property tag for appointment start whole.
        /// </summary>
        public const ushort PidLidAppointmentStartWhole = 0x0000820D;

        /// <summary>
        /// Identifies the MAPI property tag for appointment end whole.
        /// </summary>
        public const ushort PidLidAppointmentEndWhole = 0x0000820E;

        /// <summary>
        /// Identifies the MAPI property tag for appointment start time.
        /// </summary>
        public const ushort PidLidAppointmentStartTime = 0x0000820F;

        /// <summary>
        /// Identifies the MAPI property tag for appointment end time.
        /// </summary>
        public const ushort PidLidAppointmentEndTime = 0x00008210;

        /// <summary>
        /// Identifies the MAPI property tag for appointment end date.
        /// </summary>
        public const ushort PidLidAppointmentEndDate = 0x00008211;

        /// <summary>
        /// Identifies the MAPI property tag for appointment start date.
        /// </summary>
        public const ushort PidLidAppointmentStartDate = 0x00008212;

        /// <summary>
        /// Identifies the MAPI property tag for appointment duration.
        /// </summary>
        public const ushort PidLidAppointmentDuration = 0x00008213;

        /// <summary>
        /// Identifies the MAPI property tag for appointment color.
        /// </summary>
        public const ushort PidLidAppointmentColor = 0x00008214;

        /// <summary>
        /// Identifies the MAPI property tag for appointment sub type.
        /// </summary>
        public const ushort PidLidAppointmentSubType = 0x00008215;

        /// <summary>
        /// Identifies the MAPI property tag for appointment recur.
        /// </summary>
        public const ushort PidLidAppointmentRecur = 0x00008216;

        /// <summary>
        /// Identifies the MAPI property tag for appointment state flags.
        /// </summary>
        public const ushort PidLidAppointmentStateFlags = 0x00008217;

        /// <summary>
        /// Identifies the MAPI property tag for response status.
        /// </summary>
        public const ushort PidLidResponseStatus = 0x00008218;

        /// <summary>
        /// Identifies the MAPI property tag for appointment reply time.
        /// </summary>
        public const ushort PidLidAppointmentReplyTime = 0x00008220;

        /// <summary>
        /// Identifies the MAPI property tag for recurring.
        /// </summary>
        public const ushort PidLidRecurring = 0x00008223;

        /// <summary>
        /// Identifies the MAPI property tag for intended busy status.
        /// </summary>
        public const ushort PidLidIntendedBusyStatus = 0x00008224;

        /// <summary>
        /// Identifies the MAPI property tag for appointment update time.
        /// </summary>
        public const ushort PidLidAppointmentUpdateTime = 0x00008226;

        /// <summary>
        /// Identifies the MAPI property tag for exception replace time.
        /// </summary>
        public const ushort PidLidExceptionReplaceTime = 0x00008228;

        /// <summary>
        /// Identifies the MAPI property tag for finvited.
        /// </summary>
        public const ushort PidLidFInvited = 0x00008229;

        /// <summary>
        /// Identifies the MAPI property tag for appointment reply name.
        /// </summary>
        public const ushort PidLidAppointmentReplyName = 0x00008230;

        /// <summary>
        /// Identifies the MAPI property tag for fexceptional attendees.
        /// </summary>
        public const ushort PidLidFExceptionalAttendees = 0x0000822B;

        /// <summary>
        /// Identifies the MAPI property tag for recurrence type.
        /// </summary>
        public const ushort PidLidRecurrenceType = 0x00008231;

        /// <summary>
        /// Identifies the MAPI property tag for recurrence pattern.
        /// </summary>
        public const ushort PidLidRecurrencePattern = 0x00008232;

        /// <summary>
        /// Identifies the MAPI property tag for time zone struct.
        /// </summary>
        public const ushort PidLidTimeZoneStruct = 0x00008233;

        /// <summary>
        /// Identifies the MAPI property tag for time zone description.
        /// </summary>
        public const ushort PidLidTimeZoneDescription = 0x00008234;

        /// <summary>
        /// Identifies the MAPI property tag for clip start.
        /// </summary>
        public const ushort PidLidClipStart = 0x00008235;

        /// <summary>
        /// Identifies the MAPI property tag for clip end.
        /// </summary>
        public const ushort PidLidClipEnd = 0x00008236;

        /// <summary>
        /// Identifies the MAPI property tag for all attendees string.
        /// </summary>
        public const ushort PidLidAllAttendeesString = 0x00008238;

        /// <summary>
        /// Identifies the MAPI property tag for auto fill location.
        /// </summary>
        public const ushort PidLidAutoFillLocation = 0x0000823A;

        /// <summary>
        /// Identifies the MAPI property tag for to attendees string.
        /// </summary>
        public const ushort PidLidToAttendeesString = 0x0000823B;

        /// <summary>
        /// Identifies the MAPI property tag for cc attendees string.
        /// </summary>
        public const ushort PidLidCcAttendeesString = 0x0000823C;

        /// <summary>
        /// Identifies the MAPI property tag for trust recipient highlights.
        /// </summary>
        public const ushort PidLidTrustRecipientHighlights = 0x0000823E;

        /// <summary>
        /// Identifies the MAPI property tag for conferencing check.
        /// </summary>
        public const ushort PidLidConferencingCheck = 0x00008240;

        /// <summary>
        /// Identifies the MAPI property tag for conferencing type.
        /// </summary>
        public const ushort PidLidConferencingType = 0x00008241;

        /// <summary>
        /// Identifies the MAPI property tag for directory.
        /// </summary>
        public const ushort PidLidDirectory = 0x00008242;

        /// <summary>
        /// Identifies the MAPI property tag for organizer alias.
        /// </summary>
        public const ushort PidLidOrganizerAlias = 0x00008243;

        /// <summary>
        /// Identifies the MAPI property tag for auto start check.
        /// </summary>
        public const ushort PidLidAutoStartCheck = 0x00008244;

        /// <summary>
        /// Identifies the MAPI property tag for auto start when.
        /// </summary>
        public const ushort PidLidAutoStartWhen = 0x00008245;

        /// <summary>
        /// Identifies the MAPI property tag for allow external check.
        /// </summary>
        public const ushort PidLidAllowExternalCheck = 0x00008246;

        /// <summary>
        /// Identifies the MAPI property tag for collaborate doc.
        /// </summary>
        public const ushort PidLidCollaborateDoc = 0x00008247;

        /// <summary>
        /// Identifies the MAPI property tag for net show url.
        /// </summary>
        public const ushort PidLidNetShowUrl = 0x00008248;

        /// <summary>
        /// Identifies the MAPI property tag for online password.
        /// </summary>
        public const ushort PidLidOnlinePassword = 0x00008249;

        /// <summary>
        /// Identifies the MAPI property tag for appointment proposed start whole.
        /// </summary>
        public const ushort PidLidAppointmentProposedStartWhole = 0x00008250;

        /// <summary>
        /// Identifies the MAPI property tag for appointment proposed end whole.
        /// </summary>
        public const ushort PidLidAppointmentProposedEndWhole = 0x00008251;

        /// <summary>
        /// Identifies the MAPI property tag for appointment proposed duration.
        /// </summary>
        public const ushort PidLidAppointmentProposedDuration = 0x00008256;

        /// <summary>
        /// Identifies the MAPI property tag for appointment counter proposal.
        /// </summary>
        public const ushort PidLidAppointmentCounterProposal = 0x00008257;

        /// <summary>
        /// Identifies the MAPI property tag for appointment proposal number.
        /// </summary>
        public const ushort PidLidAppointmentProposalNumber = 0x00008259;

        /// <summary>
        /// Identifies the MAPI property tag for appointment not allow propose.
        /// </summary>
        public const ushort PidLidAppointmentNotAllowPropose = 0x0000825A;

        /// <summary>
        /// Identifies the MAPI property tag for appointment unsendable recipients.
        /// </summary>
        public const ushort PidLidAppointmentUnsendableRecipients = 0x0000825D;

        /// <summary>
        /// Identifies the MAPI property tag for appointment time zone definition start display.
        /// </summary>
        public const ushort PidLidAppointmentTimeZoneDefinitionStartDisplay = 0x0000825E;

        /// <summary>
        /// Identifies the MAPI property tag for appointment time zone definition end display.
        /// </summary>
        public const ushort PidLidAppointmentTimeZoneDefinitionEndDisplay = 0x0000825F;

        /// <summary>
        /// Identifies the MAPI property tag for appointment time zone definition recur.
        /// </summary>
        public const ushort PidLidAppointmentTimeZoneDefinitionRecur = 0x00008260;

        /// <summary>
        /// Identifies the MAPI property tag for forward notification recipients.
        /// </summary>
        public const ushort PidLidForwardNotificationRecipients = 0x00008261;

        #endregion

        #region Meeting Property Set

        /// <summary>
        /// Identifies the MAPI property tag for attendee critical change.
        /// </summary>
        public const ushort PidLidAttendeeCriticalChange = 0x00000001;

        /// <summary>
        /// Identifies the MAPI property tag for where.
        /// </summary>
        public const ushort PidLidWhere = 0x00000002;

        /// <summary>
        /// Identifies the MAPI property tag for global object id.
        /// </summary>
        public const ushort PidLidGlobalObjectId = 0x00000003;

        /// <summary>
        /// Identifies the MAPI property tag for is silent.
        /// </summary>
        public const ushort PidLidIsSilent = 0x00000004;

        /// <summary>
        /// Identifies the MAPI property tag for is recurring.
        /// </summary>
        public const ushort PidLidIsRecurring = 0x00000005;

        /// <summary>
        /// Identifies the MAPI property tag for required attendees.
        /// </summary>
        public const ushort PidLidRequiredAttendees = 0x00000006;

        /// <summary>
        /// Identifies the MAPI property tag for optional attendees.
        /// </summary>
        public const ushort PidLidOptionalAttendees = 0x00000007;

        /// <summary>
        /// Identifies the MAPI property tag for resource attendees.
        /// </summary>
        public const ushort PidLidResourceAttendees = 0x00000008;

        /// <summary>
        /// Identifies the MAPI property tag for delegate mail.
        /// </summary>
        public const ushort PidLidDelegateMail = 0x00000009;

        /// <summary>
        /// Identifies the MAPI property tag for is exception.
        /// </summary>
        public const ushort PidLidIsException = 0x0000000A;

        /// <summary>
        /// Identifies the MAPI property tag for single invite.
        /// </summary>
        public const ushort PidLidSingleInvite = 0x0000000B;

        /// <summary>
        /// Identifies the MAPI property tag for time zone.
        /// </summary>
        public const ushort PidLidTimeZone = 0x0000000C;

        /// <summary>
        /// Identifies the MAPI property tag for start recurrence date.
        /// </summary>
        public const ushort PidLidStartRecurrenceDate = 0x0000000D;

        /// <summary>
        /// Identifies the MAPI property tag for start recurrence time.
        /// </summary>
        public const ushort PidLidStartRecurrenceTime = 0x0000000E;

        /// <summary>
        /// Identifies the MAPI property tag for end recurrence date.
        /// </summary>
        public const ushort PidLidEndRecurrenceDate = 0x0000000F;

        /// <summary>
        /// Identifies the MAPI property tag for end recurrence time.
        /// </summary>
        public const ushort PidLidEndRecurrenceTime = 0x00000010;

        /// <summary>
        /// Identifies the MAPI property tag for day interval.
        /// </summary>
        public const ushort PidLidDayInterval = 0x00000011;

        /// <summary>
        /// Identifies the MAPI property tag for week interval.
        /// </summary>
        public const ushort PidLidWeekInterval = 0x00000012;

        /// <summary>
        /// Identifies the MAPI property tag for month interval.
        /// </summary>
        public const ushort PidLidMonthInterval = 0x00000013;

        /// <summary>
        /// Identifies the MAPI property tag for year interval.
        /// </summary>
        public const ushort PidLidYearInterval = 0x00000014;

        /// <summary>
        /// Identifies the MAPI property tag for client intent.
        /// </summary>
        public const ushort PidLidClientIntent = 0x00000015;

        /// <summary>
        /// Identifies the MAPI property tag for old recurrence type.
        /// </summary>
        public const ushort PidLidOldRecurrenceType = 0x00000018;

        /// <summary>
        /// Identifies the MAPI property tag for owner critical change.
        /// </summary>
        public const ushort PidLidOwnerCriticalChange = 0x0000001A;

        /// <summary>
        /// Identifies the MAPI property tag for calendar type.
        /// </summary>
        public const ushort PidLidCalendarType = 0x0000001C;

        /// <summary>
        /// Identifies the MAPI property tag for all attendees list.
        /// </summary>
        public const ushort PidLidAllAttendeesList = 0x0000001D;

        /// <summary>
        /// Identifies the MAPI property tag for clean global object id.
        /// </summary>
        public const ushort PidLidCleanGlobalObjectId = 0x00000023;

        /// <summary>
        /// Identifies the MAPI property tag for appointment message class.
        /// </summary>
        public const ushort PidLidAppointmentMessageClass = 0x00000024;

        /// <summary>
        /// Identifies the MAPI property tag for meeting type.
        /// </summary>
        public const ushort PidLidMeetingType = 0x00000026;

        /// <summary>
        /// Identifies the MAPI property tag for old location.
        /// </summary>
        public const ushort PidLidOldLocation = 0x00000028;

        /// <summary>
        /// Identifies the MAPI property tag for old when start whole.
        /// </summary>
        public const ushort PidLidOldWhenStartWhole = 0x00000029;

        /// <summary>
        /// Identifies the MAPI property tag for old when end whole.
        /// </summary>
        public const ushort PidLidOldWhenEndWhole = 0x0000002A;
        #endregion

        #region Journal Property Set

        /// <summary>
        /// Identifies the MAPI property tag for log document posted.
        /// </summary>
        public const ushort PidLidLogDocumentPosted = 0x00008711;

        /// <summary>
        /// Identifies the MAPI property tag for log document printed.
        /// </summary>
        public const ushort PidLidLogDocumentPrinted = 0x0000870E;

        /// <summary>
        /// Identifies the MAPI property tag for log document routed.
        /// </summary>
        public const ushort PidLidLogDocumentRouted = 0x00008710;

        /// <summary>
        /// Identifies the MAPI property tag for log document saved.
        /// </summary>
        public const ushort PidLidLogDocumentSaved = 0x0000870F;

        /// <summary>
        /// Identifies the MAPI property tag for log duration.
        /// </summary>
        public const ushort PidLidLogDuration = 0x00008707;

        /// <summary>
        /// Identifies the MAPI property tag for log end.
        /// </summary>
        public const ushort PidLidLogEnd = 0x00008708;

        /// <summary>
        /// Identifies the MAPI property tag for log flags.
        /// </summary>
        public const ushort PidLidLogFlags = 0x0000870C;

        /// <summary>
        /// Identifies the MAPI property tag for log start.
        /// </summary>
        public const ushort PidLidLogStart = 0x00008706;

        /// <summary>
        /// Identifies the MAPI property tag for log type.
        /// </summary>
        public const ushort PidLidLogType = 0x00008700;

        /// <summary>
        /// Identifies the MAPI property tag for log type desc.
        /// </summary>
        public const ushort PidLidLogTypeDesc = 0x00008712;

        #endregion

        #region Task Property Set

        /// <summary>
        /// Identifies the MAPI property tag for task status.
        /// </summary>
        public const ushort PidLidTaskStatus = 0x00008101;

        /// <summary>
        /// Identifies the MAPI property tag for percent complete.
        /// </summary>
        public const ushort PidLidPercentComplete = 0x00008102;

        /// <summary>
        /// Identifies the MAPI property tag for team task.
        /// </summary>
        public const ushort PidLidTeamTask = 0x00008103;

        /// <summary>
        /// Identifies the MAPI property tag for task start date.
        /// </summary>
        public const ushort PidLidTaskStartDate = 0x00008104;

        /// <summary>
        /// Identifies the MAPI property tag for task due date.
        /// </summary>
        public const ushort PidLidTaskDueDate = 0x00008105;

        /// <summary>
        /// Identifies the MAPI property tag for task reset reminder.
        /// </summary>
        public const ushort PidLidTaskResetReminder = 0x00008107;

        /// <summary>
        /// Identifies the MAPI property tag for task accepted.
        /// </summary>
        public const ushort PidLidTaskAccepted = 0x00008108;

        /// <summary>
        /// Identifies the MAPI property tag for task dead occurrence.
        /// </summary>
        public const ushort PidLidTaskDeadOccurrence = 0x00008109;

        /// <summary>
        /// Identifies the MAPI property tag for task date completed.
        /// </summary>
        public const ushort PidLidTaskDateCompleted = 0x0000810F;

        /// <summary>
        /// Identifies the MAPI property tag for task actual effort.
        /// </summary>
        public const ushort PidLidTaskActualEffort = 0x00008110;

        /// <summary>
        /// Identifies the MAPI property tag for task estimated effort.
        /// </summary>
        public const ushort PidLidTaskEstimatedEffort = 0x00008111;

        /// <summary>
        /// Identifies the MAPI property tag for task version.
        /// </summary>
        public const ushort PidLidTaskVersion = 0x00008112;

        /// <summary>
        /// Identifies the MAPI property tag for task state.
        /// </summary>
        public const ushort PidLidTaskState = 0x00008113;

        /// <summary>
        /// Identifies the MAPI property tag for task assigners.
        /// </summary>
        public const ushort PidLidTaskAssigners = 0x00008117;

        /// <summary>
        /// Identifies the MAPI property tag for task complete.
        /// </summary>
        public const ushort PidLidTaskComplete = 0x0000811C;

        /// <summary>
        /// Identifies the MAPI property tag for task fcreator.
        /// </summary>
        public const ushort PidLidTaskFCreator = 0x0000811E;

        /// <summary>
        /// Identifies the MAPI property tag for task owner.
        /// </summary>
        public const ushort PidLidTaskOwner = 0x0000811F;

        /// <summary>
        /// Identifies the MAPI property tag for task multiple recipients.
        /// </summary>
        public const ushort PidLidTaskMultipleRecipients = 0x00008120;

        /// <summary>
        /// Identifies the MAPI property tag for task assigner.
        /// </summary>
        public const ushort PidLidTaskAssigner = 0x00008121;

        /// <summary>
        /// Identifies the MAPI property tag for task last user.
        /// </summary>
        public const ushort PidLidTaskLastUser = 0x00008122;

        /// <summary>
        /// Identifies the MAPI property tag for task ordinal.
        /// </summary>
        public const ushort PidLidTaskOrdinal = 0x00008123;

        /// <summary>
        /// Identifies the MAPI property tag for task ownership.
        /// </summary>
        public const ushort PidLidTaskOwnership = 0x00008129;

        /// <summary>
        /// Identifies the MAPI property tag for task no compute.
        /// </summary>
        public const ushort PidLidTaskNoCompute = 0x00008124;

        /// <summary>
        /// Identifies the MAPI property tag for task last delegate.
        /// </summary>
        public const ushort PidLidTaskLastDelegate = 0x00008125;

        /// <summary>
        /// Identifies the MAPI property tag for task frecurring.
        /// </summary>
        public const ushort PidLidTaskFRecurring = 0x00008126;

        /// <summary>
        /// Identifies the MAPI property tag for task role.
        /// </summary>
        public const ushort PidLidTaskRole = 0x00008127;

        /// <summary>
        /// Identifies the MAPI property tag for task acceptance state.
        /// </summary>
        public const ushort PidLidTaskAcceptanceState = 0x0000812A;

        /// <summary>
        /// Identifies the MAPI property tag for task ffix offline.
        /// </summary>
        public const ushort PidLidTaskFFixOffline = 0x0000812C;

        /// <summary>
        /// Identifies the MAPI property tag for task custom flags.
        /// </summary>
        public const ushort PidLidTaskCustomFlags = 0x00008139;

        /// <summary>
        /// Identifies the MAPI property tag for task history.
        /// </summary>
        public const ushort PidLidTaskHistory = 0x0000811A;

        /// <summary>
        /// Identifies the MAPI property tag for task last update.
        /// </summary>
        public const ushort PidLidTaskLastUpdate = 0x00008115;

        /// <summary>
        /// Identifies the MAPI property tag for task recurrence.
        /// </summary>
        public const ushort PidLidTaskRecurrence = 0x00008116;

        /// <summary>
        /// Identifies the MAPI property tag for task status on complete.
        /// </summary>
        public const ushort PidLidTaskStatusOnComplete = 0x00008119;

        /// <summary>
        /// Identifies the MAPI property tag for task updates.
        /// </summary>
        public const ushort PidLidTaskUpdates = 0x0000811B;

        
        #endregion


        #region Post Rss Property Set

        /// <summary>
        /// Identifies the MAPI property tag for post rss channel link.
        /// </summary>
        public const ushort PidLidPostRssChannelLink = 0x00008900;

        /// <summary>
        /// Identifies the MAPI property tag for post rss item link.
        /// </summary>
        public const ushort PidLidPostRssItemLink = 0x00008901;

        /// <summary>
        /// Identifies the MAPI property tag for post rss item hash.
        /// </summary>
        public const ushort PidLidPostRssItemHash = 0x00008902;

        /// <summary>
        /// Identifies the MAPI property tag for post rss item guid.
        /// </summary>
        public const ushort PidLidPostRssItemGuid = 0x00008903;

        /// <summary>
        /// Identifies the MAPI property tag for post rss channel.
        /// </summary>
        public const ushort PidLidPostRssChannel = 0x00008904;

        /// <summary>
        /// Identifies the MAPI property tag for post rss item xml.
        /// </summary>
        public const ushort PidLidPostRssItemXml = 0x00008905;

        /// <summary>
        /// Identifies the MAPI property tag for post rss subscription.
        /// </summary>
        public const ushort PidLidPostRssSubscription = 0x00008906;

        #endregion


        #region PidName

        /// <summary>
        /// Stores the pid name accept language value used by this type.
        /// </summary>
        public const string PidNameAcceptLanguage = "Accept-Language";

        /// <summary>
        /// Stores the pid name attachment mac content type value used by this type.
        /// </summary>
        public const string PidNameAttachmentMacContentType = "AttachmentMacContentType";

        /// <summary>
        /// Stores the pid name attachment mac info value used by this type.
        /// </summary>
        public const string PidNameAttachmentMacInfo = "AttachmentMacInfo";

        /// <summary>
        /// Stores the pid name content base value used by this type.
        /// </summary>
        public const string PidNameContentBase = "Content-Base";

        /// <summary>
        /// Stores the pid name content class value used by this type.
        /// </summary>
        public const string PidNameContentClass = "Content-Class";

        /// <summary>
        /// Stores the pid name content type value used by this type.
        /// </summary>
        public const string PidNameContentType = "Content-Type";

        /// <summary>
        /// Stores the pid name cross reference value used by this type.
        /// </summary>
        public const string PidNameCrossReference = "Xref";
        /// <summary>
        ///     Contains keywords or categories for the Message object.
        /// </summary>
        public const string PidNameKeywords = "Keywords";

        /// <summary>
        /// Stores the pid name location url value used by this type.
        /// </summary>
        public const string PidNameLocationUrl = "urn:schemas:calendar:locationurl";

        /// <summary>
        /// Stores the pid name xcall id value used by this type.
        /// </summary>
        public const string PidNameXCallId = "X-CallID";

        /// <summary>
        /// Stores the pid name xfax number of pages value used by this type.
        /// </summary>
        public const string PidNameXFaxNumberOfPages = "X-FaxNumberOfPages";

        /// <summary>
        /// Stores the pid name xsender telephone number value used by this type.
        /// </summary>
        public const string PidNameXSenderTelephoneNumber = "X-CallingTelephoneNumber";

        /// <summary>
        /// Stores the pid name xvoice message attachment order value used by this type.
        /// </summary>
        public const string PidNameXVoiceMessageAttachmentOrder = "X-AttachmentOrder";

        /// <summary>
        /// Stores the pid name xvoice message duration value used by this type.
        /// </summary>
        public const string PidNameXVoiceMessageDuration = "X-VoiceMessageDuration";

        /// <summary>
        /// Stores the pid name xvoice message sender name value used by this type.
        /// </summary>
        public const string PidNameXVoiceMessageSenderName = "X-VoiceMessageSenderName";

        #endregion
    }
}
