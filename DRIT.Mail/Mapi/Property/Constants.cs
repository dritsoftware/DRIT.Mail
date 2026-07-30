namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    ///     
    /// </summary>
    internal class Constants
    {
        #region Message object envelope property 0x0001 - 0x0BFF

        /// <summary>
        /// The PidTagAcknowledgementMode method.
        /// </summary>
        public const ushort PidTagAcknowledgementMode = 0x0001;

        /// <summary>
        /// The PidTagAlternateRecipientAllowed method.
        /// </summary>
        public const ushort PidTagAlternateRecipientAllowed = 0x0002;

        /// <summary>
        /// The PidTagAuthorizingUsers method.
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
        /// The PidTagDeferredDeliveryTime method.
        /// </summary>
        public const ushort PidTagDeferredDeliveryTime = 0x000F;

        /// <summary>
        /// The PidTagDeliverTime method.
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
        /// The PidTagLatestDeliveryTime method.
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
        public const ushort PidTagProofOfSubmissionRequested = 0x0027;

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
        /// The PidTagReportName method.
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
        /// The PidTagReceivedRepresentingEntryId method.
        /// </summary>
        public const ushort PidTagReceivedRepresentingEntryId = 0x0043;

        /// <summary>
        /// The PidTagReceivedRepresentingName method.
        /// </summary>
        public const ushort PidTagReceivedRepresentingName = 0x0044;

        /// <summary>
        /// The PidTagReportEntryId method.
        /// </summary>
        public const ushort PidTagReportEntryId = 0x0045;

        /// <summary>
        /// The PidTagReadReceiptEntryId method.
        /// </summary>
        public const ushort PidTagReadReceiptEntryId = 0x0046;

        /// <summary>
        /// The PidTagMessageSubmissionId method.
        /// </summary>
        public const ushort PidTagMessageSubmissionId = 0x0047;

        /// <summary>
        ///     Contains the subject of an original
        ///     message for use in a report about the
        ///     message.
        /// </summary>
        public const ushort PidTagOriginalSubject = 0x0049;

        

        /// <summary>
        /// The PidTagOriginalMessageClass method.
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
        /// The PidTagReplyRecipientEntries method.
        /// </summary>
        public const ushort PidTagReplyRecipientEntries = 0x004F;

        /// <summary>
        /// The PidTagReplyRecipientNames method.
        /// </summary>
        public const ushort PidTagReplyRecipientNames = 0x0050;

        /// <summary>
        /// The PidTagReceivedBySearchKey method.
        /// </summary>
        public const ushort PidTagReceivedBySearchKey = 0x0051;

        /// <summary>
        /// The PidTagReceivedRepresentingSearchKey method.
        /// </summary>
        public const ushort PidTagReceivedRepresentingSearchKey = 0x0052;

        /// <summary>
        /// The PidTagReadReceiptSearchKey method.
        /// </summary>
        public const ushort PidTagReadReceiptSearchKey = 0x0053;

        /// <summary>
        /// The PidTagReportSearchKey method.
        /// </summary>
        public const ushort PidTagReportSearchKey = 0x0054;

        /// <summary>
        /// The PidTagOriginalDeliveryTime method.
        /// </summary>
        public const ushort PidTagOriginalDeliveryTime = 0x0055;

        /// <summary>
        /// The PidTagOriginalAuthorSearchKey method.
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
        /// The PidTagMessageCcMe method.
        /// </summary>
        public const ushort PidTagMessageCcMe = 0x0058;

        /// <summary>
        /// The PidTagMessageRecipientMe method.
        /// </summary>
        public const ushort PidTagMessageRecipientMe = 0x0059;

        /// <summary>
        /// The PidTagOriginalSenderName method.
        /// </summary>
        public const ushort PidTagOriginalSenderName = 0x005A;

        /// <summary>
        /// The PidTagOriginalSenderEntryId method.
        /// </summary>
        public const ushort PidTagOriginalSenderEntryId = 0x005B;

        /// <summary>
        /// The PidTagOriginalSenderSearchKey method.
        /// </summary>
        public const ushort PidTagOriginalSenderSearchKey = 0x005C;

        /// <summary>
        /// The PidTagOriginalSentRepresentingName method.
        /// </summary>
        public const ushort PidTagOriginalSentRepresentingName = 0x005D;

        /// <summary>
        /// The PidTagOriginalSentRepresentingEntryId method.
        /// </summary>
        public const ushort PidTagOriginalSentRepresentingEntryId = 0x005E;

        /// <summary>
        /// The PidTagOriginalSentRepresentingSearchKey method.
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
        /// The PidTagOwnerAppointmentId method.
        /// </summary>
        public const ushort PidTagOwnerAppointmentId = 0x0062;

        /// <summary>
        /// The PidTagResponseRequested method.
        /// </summary>
        public const ushort PidTagResponseRequested = 0x0063;

        /// <summary>
        /// The PidTagSentRepresentingAddressType method.
        /// </summary>
        public const ushort PidTagSentRepresentingAddressType = 0x0064;

        /// <summary>
        /// The PidTagSentRepresentingEmailAddress method.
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
        /// The PidTagOriginalSentRepresentingAddressType method.
        /// </summary>
        public const ushort PidTagOriginalSentRepresentingAddressType = 0x0068;

        /// <summary>
        /// The PidTagOriginalSentRepresentingEmailAddress method.
        /// </summary>
        public const ushort PidTagOriginalSentRepresentingEmailAddress = 0x0069;

        /// <summary>
        /// The PidTagConversationTopic method.
        /// </summary>
        public const ushort PidTagConversationTopic = 0x0070;

        /// <summary>
        /// The PidTagConversationIndex method.
        /// </summary>
        public const ushort PidTagConversationIndex = 0x0071;

        /// <summary>
        /// The PidTagOriginalDisplayBcc method.
        /// </summary>
        public const ushort PidTagOriginalDisplayBcc = 0x0072;

        /// <summary>
        /// The PidTagOriginalDisplayCc method.
        /// </summary>
        public const ushort PidTagOriginalDisplayCc = 0x0073;

        /// <summary>
        /// The PidTagOriginalDisplayTo method.
        /// </summary>
        public const ushort PidTagOriginalDisplayTo = 0x0074;

        /// <summary>
        /// The PidTagReceivedByAddressType method.
        /// </summary>
        public const ushort PidTagReceivedByAddressType = 0x0075;

        /// <summary>
        /// The PidTagReceivedByEmailAddress method.
        /// </summary>
        public const ushort PidTagReceivedByEmailAddress = 0x0076;

        /// <summary>
        /// The PidTagReceivedRepresentingAddressType method.
        /// </summary>
        public const ushort PidTagReceivedRepresentingAddressType = 0x0077;

        /// <summary>
        /// The PidTagReceivedRepresentingEmailAddress method.
        /// </summary>
        public const ushort PidTagReceivedRepresentingEmailAddress = 0x0078;

        /// <summary>
        /// The PidTagOriginalAuthorAddressType method.
        /// </summary>
        public const ushort PidTagOriginalAuthorAddressType = 0x0079;

        /// <summary>
        /// The PidTagOriginalAuthorEmailAddress method.
        /// </summary>
        public const ushort PidTagOriginalAuthorEmailAddress = 0x007A;

        /// <summary>
        /// The PidTagOriginallyIntendedRecipAddrtype method.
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
        /// The PidTagDelegation method.
        /// </summary>
        public const ushort PidTagDelegation = 0x007E;

        /// <summary>
        /// The PidTagTnefCorrelationKey method.
        /// </summary>
        public const ushort PidTagTnefCorrelationKey = 0x007F;

        /// <summary>
        /// The PidTagReportDisposition method.
        /// </summary>
        public const ushort PidTagReportDisposition = 0x0080;

        /// <summary>
        /// The PidTagReportDispositionMode method.
        /// </summary>
        public const ushort PidTagReportDispositionMode = 0x0081;
        #endregion

        #region Recipient properties (0x0C00 – 0x0DFF)

        /// <summary>
        /// The PidTagContentIntegrityCheck method.
        /// </summary>
        public const ushort PidTagContentIntegrityCheck = 0x0C00;

        /// <summary>
        /// The PidTagExplicitConversion method.
        /// </summary>
        public const ushort PidTagExplicitConversion = 0x0C01;

        /// <summary>
        /// The PidTagNonDeliveryReportReasonCode method.
        /// </summary>
        public const ushort PidTagNonDeliveryReportReasonCode = 0x0C04;

        /// <summary>
        /// The PidTagNonDeliveryReportDiagCode method.
        /// </summary>
        public const ushort PidTagNonDeliveryReportDiagCode = 0x0C05;

        /// <summary>
        /// The PidTagNonReceiptNotificationRequested method.
        /// </summary>
        public const ushort PidTagNonReceiptNotificationRequested = 0x0C06;

        /// <summary>
        /// The PidTagOriginatorNonDeliveryReportRequested method.
        /// </summary>
        public const ushort PidTagOriginatorNonDeliveryReportRequested = 0x0c08;

        /// <summary>
        /// The PidTagRecipientType method.
        /// </summary>
        public const ushort PidTagRecipientType = 0x0C15;

        /// <summary>
        /// The PidTagReplyRequested method.
        /// </summary>
        public const ushort PidTagReplyRequested = 0x0C17;

        /// <summary>
        /// The PidTagSenderEntryId method.
        /// </summary>
        public const ushort PidTagSenderEntryId = 0x0C19;

        /// <summary>
        /// The PidTagNonDeliveryReportStatusCode method.
        /// </summary>
        public const ushort PidTagNonDeliveryReportStatusCode = 0x0C20;

        /// <summary>
        /// The PidTagRemoteMessageTransferAgent method.
        /// </summary>
        public const ushort PidTagRemoteMessageTransferAgent = 0x0C21;

        /// <summary>
        /// The PidTagSenderName method.
        /// </summary>
        public const ushort PidTagSenderName = 0x0C1A;

        /// <summary>
        /// The PidTagSenderSearchKey method.
        /// </summary>
        public const ushort PidTagSenderSearchKey = 0x0C1D;

        /// <summary>
        /// The PidTagSenderAddressType method.
        /// </summary>
        public const ushort PidTagSenderAddressType = 0x0C1E;

        /// <summary>
        /// The PidTagSenderEmailAddress method.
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
        /// The PidTagParentDisplay method.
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
        /// The PidTagCorrelate method.
        /// </summary>
        public const ushort PidTagCorrelate = 0x0E0B;

        /// <summary>
        /// The PidTagCorrelateMtsid method.
        /// </summary>
        public const ushort PidTagCorrelateMtsid = 0x0E0C;

        /// <summary>
        /// The PidTagDiscreteValues method.
        /// </summary>
        public const ushort PidTagDiscreteValues = 0x0E0E;

        /// <summary>
        /// The PidTagResponsibility method.
        /// </summary>
        public const ushort PidTagResponsibility = 0x0E0F;

        /// <summary>
        /// The PidTagSpoolerStatus method.
        /// </summary>
        public const ushort PidTagSpoolerStatus = 0x0E10;

        /// <summary>
        /// The PidTagMessageRecipients method.
        /// </summary>
        public const ushort PidTagMessageRecipients = 0x0E12;

        /// <summary>
        /// The PidTagMessageAttachments method.
        /// </summary>
        public const ushort PidTagMessageAttachments = 0x0E13;

        /// <summary>
        /// The PidTagSubmitFlags method.
        /// </summary>
        public const ushort PidTagSubmitFlags = 0x0E14;

        /// <summary>
        /// The PidTagMessageStatus method.
        /// </summary>
        public const ushort PidTagMessageStatus = 0x0E17;

        

        /// <summary>
        /// The PidTagHasAttachments method.
        /// </summary>
        public const ushort PidTagHasAttachments = 0x0E1B;

        /// <summary>
        /// The PidTagBodyCrc method.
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
        /// The PidTagInternetArticleNumber method.
        /// </summary>
        public const ushort PidTagInternetArticleNumber = 0x0E23;

        /// <summary>
        /// The PidTagSecurityDescriptor method.
        /// </summary>
        public const ushort PidTagSecurityDescriptor = 0x0E27;

        /// <summary>
        /// The PidTagPrimarySendAccount method.
        /// </summary>
        public const ushort PidTagPrimarySendAccount = 0x0E28;

        /// <summary>
        /// The PidTagNextSendAcct method.
        /// </summary>
        public const ushort PidTagNextSendAcct = 0x0E29;

        /// <summary>
        /// The PidTagExchangeRemoteHeader method.
        /// </summary>
        public const ushort PidTagExchangeRemoteHeader = 0x0E2A;

        /// <summary>
        /// The PidTagToDoItemFlags method.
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
        /// The PidTagReplFlags method.
        /// </summary>
        public const ushort PidTagReplFlags = 0x0E38;

        /// <summary>
        /// The PidTagReplCopiedfromVersionhistory method.
        /// </summary>
        public const ushort PidTagReplCopiedfromVersionhistory = 0x0E3C;

        /// <summary>
        /// The PidTagReplCopiedfromItemid method.
        /// </summary>
        public const ushort PidTagReplCopiedfromItemid = 0x0E3D;

        /// <summary>
        /// The PidTagUrlCompNameSet method.
        /// </summary>
        public const ushort PidTagUrlCompNameSet = 0x0E62;

        /// <summary>
        /// The PidTagRead method.
        /// </summary>
        public const ushort PidTagRead = 0x0E69;

        /// <summary>
        /// The PidTagTrustSender method.
        /// </summary>
        public const ushort PidTagTrustSender = 0x0E79;

        /// <summary>
        /// The PidTagAccess method.
        /// </summary>
        public const ushort PidTagAccess = 0x0FF4;

        /// <summary>
        /// The PidTagRowType method.
        /// </summary>
        public const ushort PidTagRowType = 0x0FF5;

        /// <summary>
        /// The PidTagInstanceKey method.
        /// </summary>
        public const ushort PidTagInstanceKey = 0x0FF6;

        /// <summary>
        /// The PidTagAccessLevel method.
        /// </summary>
        public const ushort PidTagAccessLevel = 0x0FF7;

        /// <summary>
        /// The PidTagMappingSignature method.
        /// </summary>
        public const ushort PidTagMappingSignature = 0x0FF8;

        /// <summary>
        /// The PidTagRecordKey method.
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
        /// The PidTagIcon method.
        /// </summary>
        public const ushort PidTagIcon = 0x0FFD;

        /// <summary>
        /// The PidTagObjectType method.
        /// </summary>
        public const ushort PidTagObjectType = 0x0FFE;

        /// <summary>
        /// The PidTagEntryId method.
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
        /// The PidTagOriginatorAndDistributionListExpansionHistory method.
        /// </summary>
        public const ushort PidTagOriginatorAndDistributionListExpansionHistory = 0x1002;

        /// <summary>
        /// The PidTagReportingDistributionListName method.
        /// </summary>
        public const ushort PidTagReportingDistributionListName = 0x1003;

        /// <summary>
        /// The PidTagReportingMessageTransferAgentCertificate method.
        /// </summary>
        public const ushort PidTagReportingMessageTransferAgentCertificate = 0x1004;

        /// <summary>
        /// The PidTagRtfSyncBodyCrc method.
        /// </summary>
        public const ushort PidTagRtfSyncBodyCrc = 0x1006;

        /// <summary>
        /// The PidTagRtfSyncBodyCount method.
        /// </summary>
        public const ushort PidTagRtfSyncBodyCount = 0x1007;

        /// <summary>
        /// The PidTagRtfSyncBodyTag method.
        /// </summary>
        public const ushort PidTagRtfSyncBodyTag = 0x1008;

        /// <summary>
        /// The PidTagRtfCompressed method.
        /// </summary>
        public const ushort PidTagRtfCompressed = 0x1009;

        /// <summary>
        /// The PidTagRtfSyncPrefixCount method.
        /// </summary>
        public const ushort PidTagRtfSyncPrefixCount = 0x1010;

        /// <summary>
        /// The PidTagRtfSyncTrailingCount method.
        /// </summary>
        public const ushort PidTagRtfSyncTrailingCount = 0x1011;

        /// <summary>
        /// The PidTagOriginallyIntendedRecipEntryId method.
        /// </summary>
        public const ushort PidTagOriginallyIntendedRecipEntryId = 0x1012;

        /// <summary>
        /// The PidTagBodyHtml method.
        /// </summary>
        public const ushort PidTagBodyHtml = 0x1013;

        /// <summary>
        /// The PidTagHtml method.
        /// </summary>
        public const ushort PidTagHtml = 0x1013;

        /// <summary>
        /// The PidTagBodyContentLocation method.
        /// </summary>
        public const ushort PidTagBodyContentLocation = 0x1014;

        /// <summary>
        /// The PidTagBodyContentId method.
        /// </summary>
        public const ushort PidTagBodyContentId = 0x1015;

        /// <summary>
        /// The PidTagInternetMessageId method.
        /// </summary>
        public const ushort PidTagInternetMessageId = 0x1035;

        /// <summary>
        /// The PidTagInternetReferences method.
        /// </summary>
        public const ushort PidTagInternetReferences = 0x1039;

        /// <summary>
        /// The PidTagInReplyToId method.
        /// </summary>
        public const ushort PidTagInReplyToId = 0x1042;

        /// <summary>
        /// The PidTagListHelp method.
        /// </summary>
        public const ushort PidTagListHelp = 0x1043;

        /// <summary>
        /// The PidTagListSubscribe method.
        /// </summary>
        public const ushort PidTagListSubscribe = 0x1044;

        /// <summary>
        /// The PidTagListUnsubscribe method.
        /// </summary>
        public const ushort PidTagListUnsubscribe = 0x1045;

        /// <summary>
        /// The PidTagOriginalMessageId method.
        /// </summary>
        public const ushort PidTagOriginalMessageId = 0x1046;

        /// <summary>
        /// The PidTagIconIndex method.
        /// </summary>
        public const ushort PidTagIconIndex = 0x1080;

        /// <summary>
        /// The PidTagLastVerbExecuted method.
        /// </summary>
        public const ushort PidTagLastVerbExecuted = 0x1081;

        /// <summary>
        /// The PidTagLastVerbExecutionTime method.
        /// </summary>
        public const ushort PidTagLastVerbExecutionTime = 0x1082;

        /// <summary>
        /// The PidTagFlagStatus method.
        /// </summary>
        public const ushort PidTagFlagStatus = 0x1090;

        /// <summary>
        /// The PidTagFlagCompleteTime method.
        /// </summary>
        public const ushort PidTagFlagCompleteTime = 0x1091;

        /// <summary>
        /// The PidTagFollowupIcon method.
        /// </summary>
        public const ushort PidTagFollowupIcon = 0x1095;

        /// <summary>
        /// The PidTagBlockStatus method.
        /// </summary>
        public const ushort PidTagBlockStatus = 0x1096;

        /// <summary>
        /// The PidTagItemTemporaryFlags method.
        /// </summary>
        public const ushort PidTagItemTemporaryFlags = 0x1097;

        /// <summary>
        /// The PidTagICalendarStartTime method.
        /// </summary>
        public const ushort PidTagICalendarStartTime = 0x10C3;

        /// <summary>
        /// The PidTagICalendarEndTime method.
        /// </summary>
        public const ushort PidTagICalendarEndTime = 0x10C4;

        /// <summary>
        /// The PidTagUrlCompName method.
        /// </summary>
        public const ushort PidTagUrlCompName = 0x10F3;

        /// <summary>
        /// The PidTagAttributeHidden method.
        /// </summary>
        public const ushort PidTagAttributeHidden = 0x10F4;

        /// <summary>
        /// The PidTagAttributeSystem method.
        /// </summary>
        public const ushort PidTagAttributeSystem = 0x10F5;

        /// <summary>
        /// The PidTagAttributeReadOnly method.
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
        /// The PidTagAddressType method.
        /// </summary>
        public const ushort PidTagAddressType = 0x3002;

        /// <summary>
        /// The PidTagEmailAddress method.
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
        /// The PidTagLastModificationTime method.
        /// </summary>
        public const ushort PidTagLastModificationTime = 0x3008;

        /// <summary>
        /// The PidTagResourceFlags method.
        /// </summary>
        public const ushort PidTagResourceFlags = 0x3009;

        /// <summary>
        /// The PidTagProviderDisplay method.
        /// </summary>
        public const ushort PidTagProviderDisplay = 0x300A;

        /// <summary>
        /// The PidTagSearchKey method.
        /// </summary>
        public const ushort PidTagSearchKey = 0x300B;

        /// <summary>
        /// The PidTagProviderUid method.
        /// </summary>
        public const ushort PidTagProviderUid = 0x300C;

        /// <summary>
        /// The PidTagProviderOrdinal method.
        /// </summary>
        public const ushort PidTagProviderOrdinal = 0x300D;

        /// <summary>
        /// The PidTagTargetEntryId method.
        /// </summary>
        public const ushort PidTagTargetEntryId = 0x3010;

        /// <summary>
        /// The PidTagConversationId method.
        /// </summary>
        public const ushort PidTagConversationId = 0x3013;

        /// <summary>
        /// The PidTagArchiveTag method.
        /// </summary>
        public const ushort PidTagArchiveTag = 0x3018;

        /// <summary>
        /// The PidTagPolicyTag method.
        /// </summary>
        public const ushort PidTagPolicyTag = 0x3019;

        /// <summary>
        /// The PidTagRetentionPeriod method.
        /// </summary>
        public const ushort PidTagRetentionPeriod = 0x301A;

        /// <summary>
        /// The PidTagStartDateEtc method.
        /// </summary>
        public const ushort PidTagStartDateEtc = 0x301B;

        /// <summary>
        /// The PidTagRetentionDate method.
        /// </summary>
        public const ushort PidTagRetentionDate = 0x301C;

        /// <summary>
        /// The PidTagRetentionFlags method.
        /// </summary>
        public const ushort PidTagRetentionFlags = 0x301D;

        /// <summary>
        /// The PidTagArchivePeriod method.
        /// </summary>
        public const ushort PidTagArchivePeriod = 0x301E;

        /// <summary>
        /// The PidTagArchiveDate method.
        /// </summary>
        public const ushort PidTagArchiveDate = 0x301F;

        /// <summary>
        /// The PidTagConversationIndexTracking method.
        /// </summary>
        public const ushort PidTagConversationIndexTracking = 0x3016;

        /// <summary>
        /// The PidTagValidFolderMask method.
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
        /// The PidTagIpmSubTreeEntryId method.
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
        /// The PidTagIpmWastebasketEntryId method.
        /// </summary>
        public const ushort PidTagIpmWastebasketEntryId = 0x35E3;

        /// <summary>
        ///     Entry identifier of the Sent Items special folder.
        /// </summary>
        public const ushort PidTagIpmSentMailEntryId = 0x35E4;

        /// <summary>
        /// The PidTagFinderEntryId method.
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
        /// The PidTagCreateTemplates method.
        /// </summary>
        public const ushort PidTagCreateTemplates = 0x3604;

        /// <summary>
        /// The PidTagDetailsTable method.
        /// </summary>
        public const ushort PidTagDetailsTable = 0x3605;

        /// <summary>
        ///     Contains TRUE if a folder contains subfolders.
        /// </summary>
        public const ushort PidTagSubfolders = 0x360A;

        /// <summary>
        /// The PidTagContainerHierarchy method.
        /// </summary>
        public const ushort PidTagContainerHierarchy = 0x360E;

        /// <summary>
        /// The PidTagFolderAssociatedContents method.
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
        /// The PidTagAbProviderId method.
        /// </summary>
        public const ushort PidTagAbProviderId = 0x3615;

        /// <summary>
        /// The PidTagDefaultViewEntryId method.
        /// </summary>
        public const ushort PidTagDefaultViewEntryId = 0x3616;

        /// <summary>
        /// The PidTagAssociatedContentCount method.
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
        /// The PidTagAdditionalRenEntryIdsEx method.
        /// </summary>
        public const ushort PidTagAdditionalRenEntryIdsEx = 0x36d9;

        /// <summary>
        /// The PidTagExtendedFolderFlags method.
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
        /// The PidTagAttachDataBinary method.
        /// </summary>
        public const ushort PidTagAttachDataBinary = 0x3701;

        /// <summary>
        /// The PidTagAttachEncoding method.
        /// </summary>
        public const ushort PidTagAttachEncoding = 0x3702;

        /// <summary>
        /// The PidTagAttachExtension method.
        /// </summary>
        public const ushort PidTagAttachExtension = 0x3703;

        /// <summary>
        /// The PidTagAttachFilename method.
        /// </summary>
        public const ushort PidTagAttachFilename = 0x3704;

        /// <summary>
        /// The PidTagAttachMethod method.
        /// </summary>
        public const ushort PidTagAttachMethod = 0x3705;

        /// <summary>
        /// The PidTagAttachLongFilename method.
        /// </summary>
        public const ushort PidTagAttachLongFilename = 0x3707;

        /// <summary>
        /// The PidTagAttachPathname method.
        /// </summary>
        public const ushort PidTagAttachPathname = 0x3708;

        /// <summary>
        /// The PidTagAttachRendering method.
        /// </summary>
        public const ushort PidTagAttachRendering = 0x3709;

        /// <summary>
        /// The PidTagAttachTag method.
        /// </summary>
        public const ushort PidTagAttachTag = 0x370A;

        /// <summary>
        /// The PidTagRenderingPosition method.
        /// </summary>
        public const ushort PidTagRenderingPosition = 0x370B;

        /// <summary>
        /// The PidTagAttachTransportName method.
        /// </summary>
        public const ushort PidTagAttachTransportName = 0x370C;

        /// <summary>
        /// The PidTagAttachLongPathname method.
        /// </summary>
        public const ushort PidTagAttachLongPathname = 0x370D;

        /// <summary>
        /// The PidTagAttachMimeTag method.
        /// </summary>
        public const ushort PidTagAttachMimeTag = 0x370E;

        /// <summary>
        /// The PidTagAttachAdditionalInformation method.
        /// </summary>
        public const ushort PidTagAttachAdditionalInformation = 0x370F;

        /// <summary>
        /// The PidTagAttachContentBase method.
        /// </summary>
        public const ushort PidTagAttachContentBase = 0x3711;

        /// <summary>
        /// The PidTagAttachContentId method.
        /// </summary>
        public const ushort PidTagAttachContentId = 0x3712;

        /// <summary>
        /// The PidTagAttachContentLocation method.
        /// </summary>
        public const ushort PidTagAttachContentLocation = 0x3713;

        /// <summary>
        /// The PidTagAttachFlags method.
        /// </summary>
        public const ushort PidTagAttachFlags = 0x3714;

        /// <summary>
        /// The PidTagAttachPayloadProviderGuidString method.
        /// </summary>
        public const ushort PidTagAttachPayloadProviderGuidString = 0x3719;

        /// <summary>
        /// The PidTagAttachPayloadClass method.
        /// </summary>
        public const ushort PidTagAttachPayloadClass = 0x371A;

        /// <summary>
        /// The PidTagTextAttachmentCharset method.
        /// </summary>
        public const ushort PidTagTextAttachmentCharset = 0x371B;

        #endregion

        #region Address Book object properties 0x3900 - 0x39FF

        /// <summary>
        /// The PidTagDisplayType method.
        /// </summary>
        public const ushort PidTagDisplayType = 0x3900;

        /// <summary>
        /// The PidTagTemplateid method.
        /// </summary>
        public const ushort PidTagTemplateid = 0x3902;

        /// <summary>
        /// The PidTagDisplayTypeEx method.
        /// </summary>
        public const ushort PidTagDisplayTypeEx = 0x3905;

        /// <summary>
        /// The PidTagSmtpAddress method.
        /// </summary>
        public const ushort PidTagSmtpAddress = 0x39FE;

        /// <summary>
        /// The PidTag7BitDisplayName method.
        /// </summary>
        public const ushort PidTag7BitDisplayName = 0x39FF;

        /// <summary>
        /// The PidTagAddressBookDisplayNamePrintable method.
        /// </summary>
        public const ushort PidTagAddressBookDisplayNamePrintable = 0x39FF;
        #endregion

        #region Mail user object properties 0x3A00 - 0x3BFF

        /// <summary>
        /// The PidTagAccount method.
        /// </summary>
        public const ushort PidTagAccount = 0x3A00;

        /// <summary>
        /// Contains a telephone number that the message recipient can use to reach the sender.
        /// </summary>
        public const ushort PidTagCallbackTelephoneNumber = 0x3A02;

        

        /// <summary>
        /// The PidTagGeneration method.
        /// </summary>
        public const ushort PidTagGeneration = 0x3A05;

        /// <summary>
        /// The PidTagGivenName method.
        /// </summary>
        public const ushort PidTagGivenName = 0x3A06;

        /// <summary>
        /// The PidTagGovernmentIdNumber method.
        /// </summary>
        public const ushort PidTagGovernmentIdNumber = 0x3A07;

        /// <summary>
        /// The PidTagBusinessTelephoneNumber method.
        /// </summary>
        public const ushort PidTagBusinessTelephoneNumber = 0x3A08;

        /// <summary>
        /// The PidTagHomeTelephoneNumber method.
        /// </summary>
        public const ushort PidTagHomeTelephoneNumber = 0x3A09;

        /// <summary>
        ///     Not in MS-OXPROPS.
        /// </summary>
        public const ushort PidTagOriginalDisplayName = 0x3A13;

        /// <summary>
        /// The PidTagInitials method.
        /// </summary>
        public const ushort PidTagInitials = 0x3A0A;

        /// <summary>
        /// The PidTagKeyword method.
        /// </summary>
        public const ushort PidTagKeyword = 0x3A0B;

        /// <summary>
        /// The PidTagLanguage method.
        /// </summary>
        public const ushort PidTagLanguage = 0x3A0C;

        /// <summary>
        /// The PidTagLocation method.
        /// </summary>
        public const ushort PidTagLocation = 0x3A0D;

        /// <summary>
        /// The PidTagMessageHandlingSystemCommonName method.
        /// </summary>
        public const ushort PidTagMessageHandlingSystemCommonName = 0x3A0F;

        /// <summary>
        /// The PidTagOrganizationalIdNumber method.
        /// </summary>
        public const ushort PidTagOrganizationalIdNumber = 0x3A10;

        /// <summary>
        /// The PidTagSurname method.
        /// </summary>
        public const ushort PidTagSurname = 0x3A11;

        /// <summary>
        /// The PidTagPostalAddress method.
        /// </summary>
        public const ushort PidTagPostalAddress = 0x3A15;

        /// <summary>
        /// The PidTagCompanyName method.
        /// </summary>
        public const ushort PidTagCompanyName = 0x3A16;

        /// <summary>
        /// The PidTagTitle method.
        /// </summary>
        public const ushort PidTagTitle = 0x3A17;

        /// <summary>
        /// The PidTagDepartmentName method.
        /// </summary>
        public const ushort PidTagDepartmentName = 0x3A18;

        /// <summary>
        /// The PidTagOfficeLocation method.
        /// </summary>
        public const ushort PidTagOfficeLocation = 0x3A19;

        /// <summary>
        /// The PidTagPrimaryTelephoneNumber method.
        /// </summary>
        public const ushort PidTagPrimaryTelephoneNumber = 0x3A1A;

        /// <summary>
        /// The PidTagBusiness2TelephoneNumber method.
        /// </summary>
        public const ushort PidTagBusiness2TelephoneNumber = 0x3A1B;

        /// <summary>
        /// The PidTagBusiness2TelephoneNumbers method.
        /// </summary>
        public const ushort PidTagBusiness2TelephoneNumbers = 0x3A1B;

        /// <summary>
        /// The PidTagMobileTelephoneNumber method.
        /// </summary>
        public const ushort PidTagMobileTelephoneNumber = 0x3A1C;

        /// <summary>
        /// The PidTagRadioTelephoneNumber method.
        /// </summary>
        public const ushort PidTagRadioTelephoneNumber = 0x3A1D;

        /// <summary>
        ///     Contains the recipient's car telephone number. 
        /// </summary>
        public const ushort PidTagCarTelephoneNumber = 0x3A1E;

        /// <summary>
        /// The PidTagOtherTelephoneNumber method.
        /// </summary>
        public const ushort PidTagOtherTelephoneNumber = 0x3A1F;

        /// <summary>
        /// The PidTagTransmittableDisplayName method.
        /// </summary>
        public const ushort PidTagTransmittableDisplayName = 0x3A20;

        /// <summary>
        /// The PidTagPagerTelephoneNumber method.
        /// </summary>
        public const ushort PidTagPagerTelephoneNumber = 0x3A21;

        /// <summary>
        /// The PidTagUserCertificate method.
        /// </summary>
        public const ushort PidTagUserCertificate = 0x3A22;

        /// <summary>
        /// The PidTagPrimaryFaxNumber method.
        /// </summary>
        public const ushort PidTagPrimaryFaxNumber = 0x3A23;

        /// <summary>
        /// Contains the telephone number of the recipient's business fax machine.
        /// </summary>
        public const ushort PidTagBusinessFaxNumber = 0x3A24;

        /// <summary>
        /// The PidTagHomeFaxNumber method.
        /// </summary>
        public const ushort PidTagHomeFaxNumber = 0x3A25;

        /// <summary>
        /// The PidTagCountry method.
        /// </summary>
        public const ushort PidTagCountry = 0x3A26;

        /// <summary>
        /// The PidTagLocality method.
        /// </summary>
        public const ushort PidTagLocality = 0x3A27;

        /// <summary>
        /// The PidTagStateOrProvince method.
        /// </summary>
        public const ushort PidTagStateOrProvince = 0x3A28;

        /// <summary>
        /// The PidTagStreetAddress method.
        /// </summary>
        public const ushort PidTagStreetAddress = 0x3A29;

        /// <summary>
        /// The PidTagPostalCode method.
        /// </summary>
        public const ushort PidTagPostalCode = 0x3A2A;

        /// <summary>
        /// The PidTagPostOfficeBox method.
        /// </summary>
        public const ushort PidTagPostOfficeBox = 0x3A2B;

        /// <summary>
        /// The PidTagTelexNumber method.
        /// </summary>
        public const ushort PidTagTelexNumber = 0x3A2C;

        /// <summary>
        /// The PidTagIsdnNumber method.
        /// </summary>
        public const ushort PidTagIsdnNumber = 0x3A2D;

        /// <summary>
        /// The PidTagAssistantTelephoneNumber method.
        /// </summary>
        public const ushort PidTagAssistantTelephoneNumber = 0x3A2E;

        /// <summary>
        /// The PidTagHome2TelephoneNumber method.
        /// </summary>
        public const ushort PidTagHome2TelephoneNumber = 0x3A2F;

        /// <summary>
        /// The PidTagHome2TelephoneNumbers method.
        /// </summary>
        public const ushort PidTagHome2TelephoneNumbers = 0x3A2F;

        /// <summary>
        /// The PidTagAssistant method.
        /// </summary>
        public const ushort PidTagAssistant = 0x3A30;

        /// <summary>
        /// The PidTagSendRichInfo method.
        /// </summary>
        public const ushort PidTagSendRichInfo = 0x3A40;

        /// <summary>
        /// The PidTagWeddingAnniversary method.
        /// </summary>
        public const ushort PidTagWeddingAnniversary = 0x3A41;

        /// <summary>
        /// The PidTagBirthday method.
        /// </summary>
        public const ushort PidTagBirthday = 0x3A42;

        /// <summary>
        /// The PidTagHobbies method.
        /// </summary>
        public const ushort PidTagHobbies = 0x3A43;

        /// <summary>
        /// The PidTagMiddleName method.
        /// </summary>
        public const ushort PidTagMiddleName = 0x3A44;

        /// <summary>
        /// The PidTagDisplayNamePrefix method.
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
        /// The PidTagSpouseName method.
        /// </summary>
        public const ushort PidTagSpouseName = 0x3A48;

        /// <summary>
        /// The PidTagComputerNetworkName method.
        /// </summary>
        public const ushort PidTagComputerNetworkName = 0x3A49;

        /// <summary>
        /// The PidTagCustomerId method.
        /// </summary>
        public const ushort PidTagCustomerId = 0x3A4A;

        /// <summary>
        /// The PidTagTelecommunicationsDeviceForDeafTelephoneNumber method.
        /// </summary>
        public const ushort PidTagTelecommunicationsDeviceForDeafTelephoneNumber = 0x3A4B;

        /// <summary>
        /// The PidTagFtpSite method.
        /// </summary>
        public const ushort PidTagFtpSite = 0x3A4C;

        /// <summary>
        /// The PidTagGender method.
        /// </summary>
        public const ushort PidTagGender = 0x3A4D;

        /// <summary>
        /// The PidTagManagerName method.
        /// </summary>
        public const ushort PidTagManagerName = 0x3A4E;

        /// <summary>
        /// The PidTagNickname method.
        /// </summary>
        public const ushort PidTagNickname = 0x3A4F;

        /// <summary>
        /// The PidTagPersonalHomePage method.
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
        /// The PidTagHomeAddressCity method.
        /// </summary>
        public const ushort PidTagHomeAddressCity = 0x3A59;

        /// <summary>
        /// The PidTagHomeAddressCountry method.
        /// </summary>
        public const ushort PidTagHomeAddressCountry = 0x3A5A;

        /// <summary>
        /// The PidTagHomeAddressPostalCode method.
        /// </summary>
        public const ushort PidTagHomeAddressPostalCode = 0x3A5B;

        /// <summary>
        /// The PidTagHomeAddressStateOrProvince method.
        /// </summary>
        public const ushort PidTagHomeAddressStateOrProvince = 0x3A5C;

        /// <summary>
        /// The PidTagHomeAddressStreet method.
        /// </summary>
        public const ushort PidTagHomeAddressStreet = 0x3A5D;

        /// <summary>
        /// The PidTagHomeAddressPostOfficeBox method.
        /// </summary>
        public const ushort PidTagHomeAddressPostOfficeBox = 0x3A5E;

        /// <summary>
        /// The PidTagOtherAddressCity method.
        /// </summary>
        public const ushort PidTagOtherAddressCity = 0x3A5F;

        /// <summary>
        /// The PidTagOtherAddressCountry method.
        /// </summary>
        public const ushort PidTagOtherAddressCountry = 0x3A60;

        /// <summary>
        /// The PidTagOtherAddressPostalCode method.
        /// </summary>
        public const ushort PidTagOtherAddressPostalCode = 0x3A61;

        /// <summary>
        /// The PidTagOtherAddressStateOrProvince method.
        /// </summary>
        public const ushort PidTagOtherAddressStateOrProvince = 0x3A62;

        /// <summary>
        /// The PidTagOtherAddressStreet method.
        /// </summary>
        public const ushort PidTagOtherAddressStreet = 0x3A63;

        /// <summary>
        /// The PidTagOtherAddressPostOfficeBox method.
        /// </summary>
        public const ushort PidTagOtherAddressPostOfficeBox = 0x3A64;

        /// <summary>
        /// The PidTagUserX509Certificate method.
        /// </summary>
        public const ushort PidTagUserX509Certificate = 0x3A70;

        /// <summary>
        /// The PidTagSendInternetEncoding method.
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
        /// The PidTagInitialDetailsPane method.
        /// </summary>
        public const ushort PidTagInitialDetailsPane = 0x3F08;

        /// <summary>
        /// The PidTagInternetCodepage method.
        /// </summary>
        public const ushort PidTagInternetCodepage = 0x3FDE;

        /// <summary>
        /// The PidTagAutoResponseSuppress method.
        /// </summary>
        public const ushort PidTagAutoResponseSuppress = 0x3FDF;

        /// <summary>
        /// The PidTagAccessControlListData method.
        /// </summary>
        public const ushort PidTagAccessControlListData = 0x3FE0;

        /// <summary>
        /// The PidTagDelegatedByRule method.
        /// </summary>
        public const ushort PidTagDelegatedByRule = 0x3FE3;

        /// <summary>
        /// The PidTagDeferredSendNumber method.
        /// </summary>
        public const ushort PidTagDeferredSendNumber = 0x3FEB;

        /// <summary>
        /// The PidTagDeferredSendUnits method.
        /// </summary>
        public const ushort PidTagDeferredSendUnits = 0x3FEC;

        /// <summary>
        /// The PidTagExpiryNumber method.
        /// </summary>
        public const ushort PidTagExpiryNumber = 0x3FED;

        /// <summary>
        /// The PidTagExpiryUnits method.
        /// </summary>
        public const ushort PidTagExpiryUnits = 0x3FEE;

        /// <summary>
        /// The PidTagDeferredSendTime method.
        /// </summary>
        public const ushort PidTagDeferredSendTime = 0x3FEF;

        /// <summary>
        /// The PidTagMessageLocaleId method.
        /// </summary>
        public const ushort PidTagMessageLocaleId = 0x3FF1;

        /// <summary>
        /// The PidTagCreatorName method.
        /// </summary>
        public const ushort PidTagCreatorName = 0x3FF8;

        /// <summary>
        /// The PidTagCreatorEntryId method.
        /// </summary>
        public const ushort PidTagCreatorEntryId = 0x3FF9;

        /// <summary>
        /// The PidTagLastModifierName method.
        /// </summary>
        public const ushort PidTagLastModifierName = 0x3FFA;

        /// <summary>
        /// The PidTagLastModifierEntryId method.
        /// </summary>
        public const ushort PidTagLastModifierEntryId = 0x3FFB;

        /// <summary>
        /// The PidTagMessageCodepage method.
        /// </summary>
        public const ushort PidTagMessageCodepage = 0x3FFD;

        #region Transport-defined envelope properties 0x4000 - 0x57FF

       
        /// <summary>
        /// The PidTagSenderFlags method.
        /// </summary>
        public const ushort PidTagSenderFlags = 0x4019;

        /// <summary>
        /// The PidTagSentRepresentingFlags method.
        /// </summary>
        public const ushort PidTagSentRepresentingFlags = 0x401A;

        /// <summary>
        /// The PidTagReceivedByFlags method.
        /// </summary>
        public const ushort PidTagReceivedByFlags = 0x401B;

        /// <summary>
        /// The PidTagReceivedRepresentingFlags method.
        /// </summary>
        public const ushort PidTagReceivedRepresentingFlags = 0x401C;

        /// <summary>
        /// The PidTagReadReceiptEmailAddress method.
        /// </summary>
        public const ushort PidTagReadReceiptEmailAddress = 0x402A;

        /// <summary>
        /// The PidTagReadReceiptName method.
        /// </summary>
        public const ushort PidTagReadReceiptName = 0x402B;

        /// <summary>
        /// The PidTagContentFilterSpamConfidenceLevel method.
        /// </summary>
        public const ushort PidTagContentFilterSpamConfidenceLevel = 0x4076;

        /// <summary>
        /// The PidTagSenderIdStatus method.
        /// </summary>
        public const ushort PidTagSenderIdStatus = 0x4079;

        /// <summary>
        /// The PidTagPurportedSenderDomain method.
        /// </summary>
        public const ushort PidTagPurportedSenderDomain = 0x4083;

        #endregion

        #region Transport-defined recipient properties 0x5800 - 0x5FFF


        /// <summary>
        /// The PidTagInternetMailOverrideFormat method.
        /// </summary>
        public const ushort PidTagInternetMailOverrideFormat = 0x5902;

        /// <summary>
        /// The PidTagMessageEditorFormat method.
        /// </summary>
        public const ushort PidTagMessageEditorFormat = 0x5909;

        /// <summary>
        /// The PidTagSenderSmtpAddress method.
        /// </summary>
        public const ushort PidTagSenderSmtpAddress = 0x5D01;

        /// <summary>
        /// The PidTagSentRepresentingSmtpAddress method.
        /// </summary>
        public const ushort PidTagSentRepresentingSmtpAddress = 0x5D02;

        /// <summary>
        /// The PidTagReadReceiptSmtpAddress method.
        /// </summary>
        public const ushort PidTagReadReceiptSmtpAddress = 0x5D05;

        /// <summary>
        /// The PidTagReceivedBySmtpAddress method.
        /// </summary>
        public const ushort PidTagReceivedBySmtpAddress = 0x5D07;

        /// <summary>
        /// The PidTagReceivedRepresentingSmtpAddress method.
        /// </summary>
        public const ushort PidTagReceivedRepresentingSmtpAddress = 0x5D08;

        /// <summary>
        /// The PidTagRecipientResourceState method.
        /// </summary>
        public const ushort PidTagRecipientResourceState = 0x5FDE;

        /// <summary>
        /// The PidTagRecipientOrder method.
        /// </summary>
        public const ushort PidTagRecipientOrder = 0x5FDF;

        /// <summary>
        /// The PidTagRecipientProposed method.
        /// </summary>
        public const ushort PidTagRecipientProposed = 0x5FE1;

        /// <summary>
        /// The PidTagRecipientProposedStartTime method.
        /// </summary>
        public const ushort PidTagRecipientProposedStartTime = 0x5FE3;

        /// <summary>
        /// The PidTagRecipientProposedEndTime method.
        /// </summary>
        public const ushort PidTagRecipientProposedEndTime = 0x5FE4;

        /// <summary>
        /// The PidTagRecipientDisplayName method.
        /// </summary>
        public const ushort PidTagRecipientDisplayName = 0x5FF6;

        /// <summary>
        /// The PidTagRecipientEntryId method.
        /// </summary>
        public const ushort PidTagRecipientEntryId = 0x5FF7;

        /// <summary>
        /// The PidTagRecipientTrackStatusTime method.
        /// </summary>
        public const ushort PidTagRecipientTrackStatusTime = 0x5FFB;

        /// <summary>
        /// The PidTagRecipientFlags method.
        /// </summary>
        public const ushort PidTagRecipientFlags = 0x5FFD;

        /// <summary>
        /// The PidTagRecipientTrackStatus method.
        /// </summary>
        public const ushort PidTagRecipientTrackStatus = 0x5FFF;

        #endregion

        #region User-defined non-transmittable properties

        #endregion
        

        /// <summary>
        /// The PidTagMimeSkeleton method.
        /// </summary>
        public const ushort PidTagMimeSkeleton = 0x64F0;

        /// <summary>
        /// The PidTagSecureSubmitFlags method.
        /// </summary>
        public const ushort PidTagSecureSubmitFlags = 0x65C6;

        /// <summary>
        /// The PidTagChangeKey method.
        /// </summary>
        public const ushort PidTagChangeKey = 0x65E2;

        #region Provider-defined internal non-transmittable property 0x6600 - 0x67FF
        

        /// <summary>
        ///     Contains the first part of the e-mail body contents (short preview)
        /// </summary>
        public const ushort PidTagPstBodyPrefix = 0x6619;

        /// <summary>
        /// The PidTagPstHiddenCount method.
        /// </summary>
        public const ushort PidTagPstHiddenCount = 0x6635;

        /// <summary>
        /// The PidTagPstHiddenUnread method.
        /// </summary>
        public const ushort PidTagPstHiddenUnread = 0x6636;

        /// <summary>
        /// The PidTagRights method.
        /// </summary>
        public const ushort PidTagRights = 0x6639;

        /// <summary>
        /// The PidTagHasRules method.
        /// </summary>
        public const ushort PidTagHasRules = 0x663A;

        /// <summary>
        /// The PidTagAddressBookEntryId method.
        /// </summary>
        public const ushort PidTagAddressBookEntryId = 0x663B;

        /// <summary>
        /// The PidTagHierarchyChangeNumber method.
        /// </summary>
        public const ushort PidTagHierarchyChangeNumber = 0x663E;

        /// <summary>
        /// The PidTagHasNamedProperties method.
        /// </summary>
        public const ushort PidTagHasNamedProperties = 0x664A;

        /// <summary>
        /// The PidTagDeletedOn method.
        /// </summary>
        public const ushort PidTagDeletedOn = 0x668F;

        /// <summary>
        /// The PidTagLocalCommitTime method.
        /// </summary>
        public const ushort PidTagLocalCommitTime = 0x6709;

        /// <summary>
        /// The PidTagLocalCommitTimeMax method.
        /// </summary>
        public const ushort PidTagLocalCommitTimeMax = 0x670A;

        /// <summary>
        /// The PidTagDeletedCountTotal method.
        /// </summary>
        public const ushort PidTagDeletedCountTotal = 0x670B;

        /// <summary>
        /// The PidTagSentMailSvrEID method.
        /// </summary>
        public const ushort PidTagSentMailSvrEID = 0x6740;

        /// <summary>
        /// The PidTagFolderId method.
        /// </summary>
        public const ushort PidTagFolderId = 0x6748;

        /// <summary>
        /// The PidTagLtpRowId method.
        /// </summary>
        public const ushort PidTagLtpRowId = 0x67F2;

        /// <summary>
        /// The PidTagLtpRowVer method.
        /// </summary>
        public const ushort PidTagLtpRowVer = 0x67F3;


        #endregion

        #region Message class-defined content property (0x6800 – 0x7BFF)

        #region Offline Address Book

        /// <summary>
        /// The PidTagOfflineAddressBookName method.
        /// </summary>
        public const ushort PidTagOfflineAddressBookName = 0x6800;

        /// <summary>
        /// The PidTagOfflineAddressBookSequence method.
        /// </summary>
        public const ushort PidTagOfflineAddressBookSequence = 0x6801;

        /// <summary>
        /// The PidTagOfflineAddressBookContainerGuid method.
        /// </summary>
        public const ushort PidTagOfflineAddressBookContainerGuid = 0x6802;

        /// <summary>
        /// The PidTagOfflineAddressBookMessageClass method.
        /// </summary>
        public const ushort PidTagOfflineAddressBookMessageClass = 0x6803;

        /// <summary>
        /// The PidTagOfflineAddressBookDistinguishedName method.
        /// </summary>
        public const ushort PidTagOfflineAddressBookDistinguishedName = 0x6804;

        /// <summary>
        /// The PidTagOfflineAddressBookTruncatedProperties method.
        /// </summary>
        public const ushort PidTagOfflineAddressBookTruncatedProperties = 0x6805;

        #endregion

        #region Search

        

        /// <summary>
        /// The PidTagSearchFolderLastUsed method.
        /// </summary>
        public const ushort PidTagSearchFolderLastUsed = 0x6834;

        /// <summary>
        /// The PidTagSearchFolderExpiration method.
        /// </summary>
        public const ushort PidTagSearchFolderExpiration = 0x683A;

        /// <summary>
        /// The PidTagSearchFolderTemplateId method.
        /// </summary>
        public const ushort PidTagSearchFolderTemplateId = 0x6841;

        /// <summary>
        /// The PidTagSearchFolderId method.
        /// </summary>
        public const ushort PidTagSearchFolderId = 0x6842;

        /// <summary>
        /// The PidTagSearchFolderStorageType method.
        /// </summary>
        public const ushort PidTagSearchFolderStorageType = 0x6846;

        /// <summary>
        /// The PidTagSearchFolderTag method.
        /// </summary>
        public const ushort PidTagSearchFolderTag = 0x6847;

        /// <summary>
        /// The PidTagSearchFolderEfpFlags method.
        /// </summary>
        public const ushort PidTagSearchFolderEfpFlags = 0x6848;
        #endregion
        /// <summary>
        ///     Offline address book name
        ///     Contains the display name of the address list.
        /// </summary>
        

        public const ushort PidTagVoiceMessageDuration = 0x6801;

        /// <summary>
        /// The PidTagSenderTelephoneNumber method.
        /// </summary>
        public const ushort PidTagSenderTelephoneNumber = 0x6802;

        

        /// <summary>
        ///     Send recall report
        /// </summary>
        public const ushort PidTagSendOutlookRecallReport = 0x6803;

        /// <summary>
        /// The PidTagVoiceMessageSenderName method.
        /// </summary>
        public const ushort PidTagVoiceMessageSenderName = 0x6803;

        /// <summary>
        /// The PidTagFaxNumberOfPages method.
        /// </summary>
        public const ushort PidTagFaxNumberOfPages = 0x6804;

       

        /// <summary>
        /// The PidTagVoiceMessageAttachmentOrder method.
        /// </summary>
        public const ushort PidTagVoiceMessageAttachmentOrder = 0x6805;

        /// <summary>
        /// The PidTagCallId method.
        /// </summary>
        public const ushort PidTagCallId = 0x6806;

        /// <summary>
        /// The PidTagReportingMessageTransferAgent method.
        /// </summary>
        public const ushort PidTagReportingMessageTransferAgent = 0x6820;

        /// <summary>
        /// The PidTagMapiFormComposeCommand method.
        /// </summary>
        public const ushort PidTagMapiFormComposeCommand = 0x682F;

        /// <summary>
        /// The PidTagScheduleInfoDelegatorWantsCopy method.
        /// </summary>
        public const ushort PidTagScheduleInfoDelegatorWantsCopy = 0x6842;

        /// <summary>
        /// The PidTagScheduleInfoDontMailDelegates method.
        /// </summary>
        public const ushort PidTagScheduleInfoDontMailDelegates = 0x6843;

        /// <summary>
        /// The PidTagScheduleInfoDelegateNames method.
        /// </summary>
        public const ushort PidTagScheduleInfoDelegateNames = 0x6844;

        /// <summary>
        /// The PidTagScheduleInfoDelegateEntryIds method.
        /// </summary>
        public const ushort PidTagScheduleInfoDelegateEntryIds = 0x6845;
        /// <summary>
        ///     Specifies the start time, in UTC, of the publishing range.
        /// </summary>
        public const ushort PidTagFreeBusyPublishStart = 0x6847;

        /// <summary>
        /// The PidTagScheduleInfoDelegateNamesW method.
        /// </summary>
        public const ushort PidTagScheduleInfoDelegateNamesW = 0x684A;

        /// <summary>
        /// The PidTagScheduleInfoDelegatorWantsInfo method.
        /// </summary>
        public const ushort PidTagScheduleInfoDelegatorWantsInfo = 0x684B;

        /// <summary>
        ///     Specifies the end time, in UTC, of the publishing range.
        /// </summary>
        public const ushort PidTagFreeBusyPublishEnd = 0x6848;

        /// <summary>
        /// The PidTagFreeBusyCountMonths method.
        /// </summary>
        public const ushort PidTagFreeBusyCountMonths = 0x6869;

        /// <summary>
        /// The PidTagScheduleInfoAppointmentTombstone method.
        /// </summary>
        public const ushort PidTagScheduleInfoAppointmentTombstone = 0x686A;

        /// <summary>
        /// The PidTagDelegateFlags method.
        /// </summary>
        public const ushort PidTagDelegateFlags = 0x686B;

        /// <summary>
        /// The PidTagScheduleInfoAutoAcceptAppointments method.
        /// </summary>
        public const ushort PidTagScheduleInfoAutoAcceptAppointments = 0x686D;

        /// <summary>
        /// The PidTagScheduleInfoDisallowRecurringAppts method.
        /// </summary>
        public const ushort PidTagScheduleInfoDisallowRecurringAppts = 0x686E;

        /// <summary>
        /// The PidTagScheduleInfoDisallowOverlappingAppts method.
        /// </summary>
        public const ushort PidTagScheduleInfoDisallowOverlappingAppts = 0x686F;

        #endregion

        /// <summary>
        /// The PidTagViewDescriptorFlags method.
        /// </summary>
        public const ushort PidTagViewDescriptorFlags = 0x7003;

        /// <summary>
        /// The PidTagViewDescriptorLinkTo method.
        /// </summary>
        public const ushort PidTagViewDescriptorLinkTo = 0x7004;

        /// <summary>
        /// The PidTagViewDescriptorViewFolder method.
        /// </summary>
        public const ushort PidTagViewDescriptorViewFolder = 0x7005;

        /// <summary>
        /// The PidTagViewDescriptorName method.
        /// </summary>
        public const ushort PidTagViewDescriptorName = 0x7006;

        /// <summary>
        /// The PidTagViewDescriptorVersion method.
        /// </summary>
        public const ushort PidTagViewDescriptorVersion = 0x7007;

        #region Message class-defined non-transmittable property 0x7C00 - 0x7FFF

        /// <summary>
        /// The PidTagRoamingDatatypes method.
        /// </summary>
        public const ushort PidTagRoamingDatatypes = 0x7C06;

        /// <summary>
        /// The PidTagRoamingDictionary method.
        /// </summary>
        public const ushort PidTagRoamingDictionary = 0x7C07;

        /// <summary>
        /// The PidTagRoamingXmlStream method.
        /// </summary>
        public const ushort PidTagRoamingXmlStream = 0x7C08;

        /// <summary>
        /// The PidTagProcessed method.
        /// </summary>
        public const ushort PidTagProcessed = 0x7D01;

        /// <summary>
        /// The PidTagExceptionReplaceTime method.
        /// </summary>
        public const ushort PidTagExceptionReplaceTime = 0x7FF9;

        /// <summary>
        /// The PidTagAttachmentLinkId method.
        /// </summary>
        public const ushort PidTagAttachmentLinkId = 0x7FFA;

        /// <summary>
        /// The PidTagExceptionStartTime method.
        /// </summary>
        public const ushort PidTagExceptionStartTime = 0x7FFB;

        /// <summary>
        /// The PidTagExceptionEndTime method.
        /// </summary>
        public const ushort PidTagExceptionEndTime = 0x7FFC;

        /// <summary>
        /// The PidTagAttachmentFlags method.
        /// </summary>
        public const ushort PidTagAttachmentFlags = 0x7FFD;

        /// <summary>
        /// The PidTagAttachmentHidden method.
        /// </summary>
        public const ushort PidTagAttachmentHidden = 0x7FFE;

        /// <summary>
        /// The PidTagAttachmentContactPhoto method.
        /// </summary>
        public const ushort PidTagAttachmentContactPhoto = 0x7FFF;

        #endregion

        /// <summary>
        /// The PidTagAddressBookManagerDistinguishedName method.
        /// </summary>
        public const ushort PidTagAddressBookManagerDistinguishedName = 0x8005;

        /// <summary>
        /// The PidTagAddressBookHomeMessageDatabase method.
        /// </summary>
        public const ushort PidTagAddressBookHomeMessageDatabase = 0x8006;

        /// <summary>
        /// The PidTagAddressBookProxyAddresses method.
        /// </summary>
        public const ushort PidTagAddressBookProxyAddresses = 0x800F;

        /// <summary>
        /// The PidTagAddressBookTargetAddress method.
        /// </summary>
        public const ushort PidTagAddressBookTargetAddress = 0x8011;

        /// <summary>
        /// The PidTagAddressBookObjectDistinguishedName method.
        /// </summary>
        public const ushort PidTagAddressBookObjectDistinguishedName = 0x803C;

        /// <summary>
        /// The PidTagAddressBookDeliveryContentLength method.
        /// </summary>
        public const ushort PidTagAddressBookDeliveryContentLength = 0x806A;

        /// <summary>
        /// The PidTagAddressBookNetworkAddress method.
        /// </summary>
        public const ushort PidTagAddressBookNetworkAddress = 0x8170;

        /// <summary>
        /// The PidTagAddressBookX509Certificate method.
        /// </summary>
        public const ushort PidTagAddressBookX509Certificate = 0x8C6A;

        /// <summary>
        /// The PidTagAddressBookObjectGuid method.
        /// </summary>
        public const ushort PidTagAddressBookObjectGuid = 0x8C6D;

        /// <summary>
        /// The PidTagAddressBookPhoneticGivenName method.
        /// </summary>
        public const ushort PidTagAddressBookPhoneticGivenName = 0x8C8E;

        /// <summary>
        /// The PidTagAddressBookPhoneticSurname method.
        /// </summary>
        public const ushort PidTagAddressBookPhoneticSurname = 0x8C8F;

        /// <summary>
        /// The PidTagAddressBookPhoneticDepartmentName method.
        /// </summary>
        public const ushort PidTagAddressBookPhoneticDepartmentName = 0x8C90;

        /// <summary>
        /// The PidTagAddressBookPhoneticCompanyName method.
        /// </summary>
        public const ushort PidTagAddressBookPhoneticCompanyName = 0x8C91;

        /// <summary>
        /// The PidTagAddressBookPhoneticDisplayName method.
        /// </summary>
        public const ushort PidTagAddressBookPhoneticDisplayName = 0x8C92;

        /// <summary>
        /// The PidTagAddressBookDisplayTypeExtended method.
        /// </summary>
        public const ushort PidTagAddressBookDisplayTypeExtended = 0x8C93;

        /// <summary>
        /// The PidTagThumbnailPhoto method.
        /// </summary>
        public const ushort PidTagThumbnailPhoto = 0x8C9E;

        /// <summary>
        /// The PidTagAddressBookSeniorityIndex method.
        /// </summary>
        public const ushort PidTagAddressBookSeniorityIndex = 0x8CA0;

        /// <summary>
        /// The PidTagAddressBookOrganizationalUnitRootDistinguishedName method.
        /// </summary>
        public const ushort PidTagAddressBookOrganizationalUnitRootDistinguishedName = 0x8CA8;

        /// <summary>
        /// The PidTagAddressBookSenderHintTranslations method.
        /// </summary>
        public const ushort PidTagAddressBookSenderHintTranslations = 0x8CAC;

        /// <summary>
        /// The PidTagAddressBookModerationEnabled method.
        /// </summary>
        public const ushort PidTagAddressBookModerationEnabled = 0x8CB5;

        /// <summary>
        /// The PidTagSpokenName method.
        /// </summary>
        public const ushort PidTagSpokenName = 0x8CC2;

        /// <summary>
        /// The PidTagAddressBookDistributionListMemberCount method.
        /// </summary>
        public const ushort PidTagAddressBookDistributionListMemberCount = 0x8CE2;

        /// <summary>
        /// The PidTagAddressBookDistributionListExternalMemberCount method.
        /// </summary>
        public const ushort PidTagAddressBookDistributionListExternalMemberCount = 0x8CE3;

        #region Common Property Set

        /// <summary>
        /// The PidLidPromptSendUpdate method.
        /// </summary>
        public const ushort PidLidPromptSendUpdate = 0x00008045;

        /// <summary>
        /// The PidLidReminderDelta method.
        /// </summary>
        public const ushort PidLidReminderDelta = 0x00008501;

        /// <summary>
        /// The PidLidReminderTime method.
        /// </summary>
        public const ushort PidLidReminderTime = 0x00008502;

        /// <summary>
        /// The PidLidReminderSet method.
        /// </summary>
        public const ushort PidLidReminderSet = 0x00008503;

        /// <summary>
        /// The PidLidPrivate method.
        /// </summary>
        public const ushort PidLidPrivate = 0x00008506;

        /// <summary>
        /// The PidLidAgingDontAgeMe method.
        /// </summary>
        public const ushort PidLidAgingDontAgeMe = 0x0000850E;

        /// <summary>
        /// The PidLidSideEffects method.
        /// </summary>
        public const ushort PidLidSideEffects = 0x00008510;

        /// <summary>
        /// The PidLidSmartNoAttach method.
        /// </summary>
        public const ushort PidLidSmartNoAttach = 0x00008514;

        /// <summary>
        /// The PidLidCommonStart method.
        /// </summary>
        public const ushort PidLidCommonStart = 0x00008516;

        /// <summary>
        /// The PidLidCommonEnd method.
        /// </summary>
        public const ushort PidLidCommonEnd = 0x00008517;

        /// <summary>
        /// The PidLidTaskMode method.
        /// </summary>
        public const ushort PidLidTaskMode = 0x00008518;

        /// <summary>
        /// The PidLidTaskGlobalId method.
        /// </summary>
        public const ushort PidLidTaskGlobalId = 0x00008519;

        /// <summary>
        /// The PidLidReminderOverride method.
        /// </summary>
        public const ushort PidLidReminderOverride = 0x0000851C;

        /// <summary>
        /// The PidLidReminderType method.
        /// </summary>
        public const ushort PidLidReminderType = 0x0000851D;

        /// <summary>
        /// The PidLidReminderPlaySound method.
        /// </summary>
        public const ushort PidLidReminderPlaySound = 0x0000851E;

        /// <summary>
        /// The PidLidReminderFileParameter method.
        /// </summary>
        public const ushort PidLidReminderFileParameter = 0x0000851F;

        /// <summary>
        /// The PidLidVerbStream method.
        /// </summary>
        public const ushort PidLidVerbStream = 0x00008520;

        /// <summary>
        /// The PidLidVerbResponse method.
        /// </summary>
        public const ushort PidLidVerbResponse = 0x00008524;

        /// <summary>
        /// The PidLidAutoProcessState method.
        /// </summary>
        public const ushort PidLidAutoProcessState = 0x0000851A;

        /// <summary>
        /// The PidLidFlagRequest method.
        /// </summary>
        public const ushort PidLidFlagRequest = 0x00008530;

        /// <summary>
        /// The PidLidMileage method.
        /// </summary>
        public const ushort PidLidMileage = 0x00008534;

        /// <summary>
        ///     PidLidBilling Canonical Property
        /// 
        ///     Contains the billing information associated with an item.
        /// </summary>
        public const ushort PidLidBilling = 0x00008535;

        /// <summary>
        /// The PidLidNonSendableTo method.
        /// </summary>
        public const ushort PidLidNonSendableTo = 0x00008536;

        /// <summary>
        /// The PidLidNonSendableCc method.
        /// </summary>
        public const ushort PidLidNonSendableCc = 0x00008537;

        /// <summary>
        /// The PidLidNonSendableBcc method.
        /// </summary>
        public const ushort PidLidNonSendableBcc = 0x00008538;

        /// <summary>
        /// The PidLidCompanies method.
        /// </summary>
        public const ushort PidLidCompanies = 0x00008539;

        /// <summary>
        /// The PidLidContacts method.
        /// </summary>
        public const ushort PidLidContacts = 0x0000853A;

        /// <summary>
        /// The PidLidNonSendToTrackStatus method.
        /// </summary>
        public const ushort PidLidNonSendToTrackStatus = 0x00008543;

        /// <summary>
        /// The PidLidNonSendCcTrackStatus method.
        /// </summary>
        public const ushort PidLidNonSendCcTrackStatus = 0x00008544;

        /// <summary>
        /// The PidLidNonSendBccTrackStatus method.
        /// </summary>
        public const ushort PidLidNonSendBccTrackStatus = 0x00008545;

        /// <summary>
        /// The PidLidCurrentVersion method.
        /// </summary>
        public const ushort PidLidCurrentVersion = 0x00008552;

        /// <summary>
        /// The PidLidCurrentVersionName method.
        /// </summary>
        public const ushort PidLidCurrentVersionName = 0x00008554;

        /// <summary>
        /// The PidLidReminderSignalTime method.
        /// </summary>
        public const ushort PidLidReminderSignalTime = 0x00008560;

        /// <summary>
        /// The PidLidInternetAccountName method.
        /// </summary>
        public const ushort PidLidInternetAccountName = 0x00008580;

        /// <summary>
        /// The PidLidInternetAccountStamp method.
        /// </summary>
        public const ushort PidLidInternetAccountStamp = 0x00008581;

        /// <summary>
        /// The PidLidUseTnef method.
        /// </summary>
        public const ushort PidLidUseTnef = 0x00008582;

        /// <summary>
        /// The PidLidContactLinkSearchKey method.
        /// </summary>
        public const ushort PidLidContactLinkSearchKey = 0x00008584;

        /// <summary>
        /// The PidLidContactLinkEntry method.
        /// </summary>
        public const ushort PidLidContactLinkEntry = 0x00008585;

        /// <summary>
        /// The PidLidContactLinkName method.
        /// </summary>
        public const ushort PidLidContactLinkName = 0x00008586;

        /// <summary>
        /// The PidLidClassified method.
        /// </summary>
        public const ushort PidLidClassified = 0x000085B5;

        /// <summary>
        /// The PidLidClassification method.
        /// </summary>
        public const ushort PidLidClassification = 0x000085B6;

        /// <summary>
        /// The PidLidClassificationDescription method.
        /// </summary>
        public const ushort PidLidClassificationDescription = 0x000085B7;

        /// <summary>
        /// The PidLidClassificationGuid method.
        /// </summary>
        public const ushort PidLidClassificationGuid = 0x000085B8;

        /// <summary>
        /// The PidLidClassificationKeep method.
        /// </summary>
        public const ushort PidLidClassificationKeep = 0x000085BA;

        /// <summary>
        /// The PidLidReferenceEntryId method.
        /// </summary>
        public const ushort PidLidReferenceEntryId = 0x000085BD;

        /// <summary>
        /// The PidLidValidFlagStringProof method.
        /// </summary>
        public const ushort PidLidValidFlagStringProof = 0x000085BF;

        /// <summary>
        /// The PidLidFlagString method.
        /// </summary>
        public const ushort PidLidFlagString = 0x000085C0;

        /// <summary>
        /// The PidLidServerProcessed method.
        /// </summary>
        public const ushort PidLidServerProcessed = 0x000085CC;

        /// <summary>
        /// The PidLidServerProcessingActions method.
        /// </summary>
        public const ushort PidLidServerProcessingActions = 0x000085CD;

        /// <summary>
        /// The PidLidCategories method.
        /// </summary>
        public const ushort PidLidCategories = 0x00009000;
        /// <summary>
        ///     Contains the name of the form associated with this message.
        /// </summary>
        public const ushort PidLidInfoPathFormName = 0x85B1;

        #endregion

        #region Contact Property Set

        /// <summary>
        /// The PidLidFileUnder method.
        /// </summary>
        public const ushort PidLidFileUnder = 0x00008005;

        /// <summary>
        /// The PidLidFileUnderId method.
        /// </summary>
        public const ushort PidLidFileUnderId = 0x00008006;

        /// <summary>
        /// The PidLidContactItemData method.
        /// </summary>
        public const ushort PidLidContactItemData = 0x00008007;

        /// <summary>
        /// The PidLidDepartment method.
        /// </summary>
        public const ushort PidLidDepartment = 0x00008010;

        /// <summary>
        /// The PidLidHomeAddress method.
        /// </summary>
        public const ushort PidLidHomeAddress = 0x0000801A;

        /// <summary>
        /// The PidLidWorkAddress method.
        /// </summary>
        public const ushort PidLidWorkAddress = 0x0000801B;

        /// <summary>
        /// The PidLidOtherAddress method.
        /// </summary>
        public const ushort PidLidOtherAddress = 0x0000801C;

        /// <summary>
        /// The PidLidAutoLog method.
        /// </summary>
        public const ushort PidLidAutoLog = 0x00008025;

        /// <summary>
        /// The PidLidWorkAddressCity method.
        /// </summary>
        public const ushort PidLidWorkAddressCity = 0x00008046;

        /// <summary>
        /// The PidLidWorkAddressCountry method.
        /// </summary>
        public const ushort PidLidWorkAddressCountry = 0x00008049;

        /// <summary>
        /// The PidLidOtherAddressCountryCode method.
        /// </summary>
        public const ushort PidLidOtherAddressCountryCode = 0x000080DC;

        /// <summary>
        ///     Specifies which physical address is the mailing address for this contact.
        /// </summary>
        public const ushort PidLidPostalAddressId = 0x00008022;

        /// <summary>
        /// The PidLidContactCharacterSet method.
        /// </summary>
        public const ushort PidLidContactCharacterSet = 0x00008023;

        /// <summary>
        /// The PidLidFileUnderList method.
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
        /// The PidLidHtml method.
        /// </summary>
        public const ushort PidLidHtml = 0x0000802B;

        /// <summary>
        /// The PidLidYomiFirstName method.
        /// </summary>
        public const ushort PidLidYomiFirstName = 0x0000802C;

        /// <summary>
        /// The PidLidYomiLastName method.
        /// </summary>
        public const ushort PidLidYomiLastName = 0x0000802D;

        /// <summary>
        /// The PidLidYomiCompanyName method.
        /// </summary>
        public const ushort PidLidYomiCompanyName = 0x0000802E;

        /// <summary>
        /// The PidLidBusinessCardDisplayDefinition method.
        /// </summary>
        public const ushort PidLidBusinessCardDisplayDefinition = 0x00008040;
   
        /// <summary>
        /// The PidLidBusinessCardCardPicture method.
        /// </summary>
        public const ushort PidLidBusinessCardCardPicture = 0x00008041;

        /// <summary>
        /// The PidLidWorkAddressStreet method.
        /// </summary>
        public const ushort PidLidWorkAddressStreet = 0x00008045;

        /// <summary>
        /// The PidLidWorkAddressState method.
        /// </summary>
        public const ushort PidLidWorkAddressState = 0x00008047;

        /// <summary>
        /// The PidLidWorkAddressPostalCode method.
        /// </summary>
        public const ushort PidLidWorkAddressPostalCode = 0x00008048;

        /// <summary>
        /// The PidLidWorkAddressPostOfficeBox method.
        /// </summary>
        public const ushort PidLidWorkAddressPostOfficeBox = 0x0000804A;

        /// <summary>
        /// The PidLidBirthdayEventEntryId method.
        /// </summary>
        public const ushort PidLidBirthdayEventEntryId = 0x0000804D;

        /// <summary>
        /// The PidLidAnniversaryEventEntryId method.
        /// </summary>
        public const ushort PidLidAnniversaryEventEntryId = 0x0000804E;

        /// <summary>
        /// The PidLidContactUserField1 method.
        /// </summary>
        public const ushort PidLidContactUserField1 = 0x0000804F;

        /// <summary>
        /// The PidLidContactUserField2 method.
        /// </summary>
        public const ushort PidLidContactUserField2 = 0x00008050;

        /// <summary>
        /// The PidLidContactUserField3 method.
        /// </summary>
        public const ushort PidLidContactUserField3 = 0x00008051;

        /// <summary>
        /// The PidLidContactUserField4 method.
        /// </summary>
        public const ushort PidLidContactUserField4 = 0x00008052;

        /// <summary>
        /// The PidLidInstantMessagingAddress method.
        /// </summary>
        public const ushort PidLidInstantMessagingAddress = 0x00008062;

        /// <summary>
        /// The PidLidEmail1DisplayName method.
        /// </summary>
        public const ushort PidLidEmail1DisplayName = 0x00008080;

        /// <summary>
        /// The PidLidEmail1AddressType method.
        /// </summary>
        public const ushort PidLidEmail1AddressType = 0x00008082;

        /// <summary>
        /// The PidLidEmail1EmailAddress method.
        /// </summary>
        public const ushort PidLidEmail1EmailAddress = 0x00008083;

        /// <summary>
        /// The PidLidEmail1OriginalDisplayName method.
        /// </summary>
        public const ushort PidLidEmail1OriginalDisplayName = 0x00008084;

        /// <summary>
        /// The PidLidEmail1OriginalEntryId method.
        /// </summary>
        public const ushort PidLidEmail1OriginalEntryId = 0x00008085;

        /// <summary>
        /// The PidLidEmail2DisplayName method.
        /// </summary>
        public const ushort PidLidEmail2DisplayName = 0x00008090;

        /// <summary>
        /// The PidLidEmail2AddressType method.
        /// </summary>
        public const ushort PidLidEmail2AddressType = 0x00008092;

        /// <summary>
        /// The PidLidEmail2EmailAddress method.
        /// </summary>
        public const ushort PidLidEmail2EmailAddress = 0x00008093;

        /// <summary>
        /// The PidLidEmail2OriginalDisplayName method.
        /// </summary>
        public const ushort PidLidEmail2OriginalDisplayName = 0x00008094;

        /// <summary>
        /// The PidLidEmail2OriginalEntryId method.
        /// </summary>
        public const ushort PidLidEmail2OriginalEntryId = 0x00008095;

        /// <summary>
        /// The PidLidEmail3DisplayName method.
        /// </summary>
        public const ushort PidLidEmail3DisplayName = 0x000080A0;

        /// <summary>
        /// The PidLidEmail3AddressType method.
        /// </summary>
        public const ushort PidLidEmail3AddressType = 0x000080A2;

        /// <summary>
        /// The PidLidEmail3EmailAddress method.
        /// </summary>
        public const ushort PidLidEmail3EmailAddress = 0x000080A3;

        /// <summary>
        /// The PidLidEmail3OriginalDisplayName method.
        /// </summary>
        public const ushort PidLidEmail3OriginalDisplayName = 0x000080A4;

        /// <summary>
        /// The PidLidEmail3OriginalEntryId method.
        /// </summary>
        public const ushort PidLidEmail3OriginalEntryId = 0x000080A5;

        /// <summary>
        /// The PidLidFax1AddressType method.
        /// </summary>
        public const ushort PidLidFax1AddressType = 0x000080B2;

        /// <summary>
        /// The PidLidFax1EmailAddress method.
        /// </summary>
        public const ushort PidLidFax1EmailAddress = 0x000080B3;

        /// <summary>
        /// The PidLidFax1OriginalDisplayName method.
        /// </summary>
        public const ushort PidLidFax1OriginalDisplayName = 0x000080B4;

        /// <summary>
        /// The PidLidFax1OriginalEntryId method.
        /// </summary>
        public const ushort PidLidFax1OriginalEntryId = 0x000080B5;

        /// <summary>
        /// The PidLidFax2AddressType method.
        /// </summary>
        public const ushort PidLidFax2AddressType = 0x000080C2;

        /// <summary>
        /// The PidLidFax2EmailAddress method.
        /// </summary>
        public const ushort PidLidFax2EmailAddress = 0x000080C3;

        /// <summary>
        /// The PidLidFax2OriginalDisplayName method.
        /// </summary>
        public const ushort PidLidFax2OriginalDisplayName = 0x000080C4;

        /// <summary>
        /// The PidLidFax2OriginalEntryId method.
        /// </summary>
        public const ushort PidLidFax2OriginalEntryId = 0x000080C5;

        /// <summary>
        /// The PidLidFax3AddressType method.
        /// </summary>
        public const ushort PidLidFax3AddressType = 0x000080D2;

        /// <summary>
        /// The PidLidFax3EmailAddress method.
        /// </summary>
        public const ushort PidLidFax3EmailAddress = 0x000080D3;

        /// <summary>
        /// The PidLidFax3OriginalDisplayName method.
        /// </summary>
        public const ushort PidLidFax3OriginalDisplayName = 0x000080D4;

        /// <summary>
        /// The PidLidFax3OriginalEntryId method.
        /// </summary>
        public const ushort PidLidFax3OriginalEntryId = 0x000080D5;

        /// <summary>
        /// The PidLidFreeBusyLocation method.
        /// </summary>
        public const ushort PidLidFreeBusyLocation = 0x000080D8;

        /// <summary>
        /// The PidLidHomeAddressCountryCode method.
        /// </summary>
        public const ushort PidLidHomeAddressCountryCode = 0x000080DA;

        /// <summary>
        /// The PidLidWorkAddressCountryCode method.
        /// </summary>
        public const ushort PidLidWorkAddressCountryCode = 0x000080DB;

        /// <summary>
        /// The PidLidAddressCountryCode method.
        /// </summary>
        public const ushort PidLidAddressCountryCode = 0x000080DD;

        /// <summary>
        /// The PidLidBirthdayLocal method.
        /// </summary>
        public const ushort PidLidBirthdayLocal = 0x000080DE;

        /// <summary>
        /// The PidLidWeddingAnniversaryLocal method.
        /// </summary>
        public const ushort PidLidWeddingAnniversaryLocal = 0x000080DF;

        #endregion

        #region Appointment Property Set

        /// <summary>
        /// The PidLidSendMeetingAsIcal method.
        /// </summary>
        public const ushort PidLidSendMeetingAsIcal = 0x00008200;

        /// <summary>
        /// The PidLidAppointmentSequence method.
        /// </summary>
        public const ushort PidLidAppointmentSequence = 0x00008201;

        /// <summary>
        /// The PidLidAppointmentSequenceTime method.
        /// </summary>
        public const ushort PidLidAppointmentSequenceTime = 0x00008202;

        /// <summary>
        /// The PidLidAppointmentLastSequence method.
        /// </summary>
        public const ushort PidLidAppointmentLastSequence = 0x00008203;

        /// <summary>
        /// The PidLidChangeHighlight method.
        /// </summary>
        public const ushort PidLidChangeHighlight = 0x00008204;

        /// <summary>
        /// The PidLidBusyStatus method.
        /// </summary>
        public const ushort PidLidBusyStatus = 0x00008205;

        /// <summary>
        /// The PidLidFExceptionalBody method.
        /// </summary>
        public const ushort PidLidFExceptionalBody = 0x00008206;

        /// <summary>
        /// The PidLidAppointmentAuxiliaryFlags method.
        /// </summary>
        public const ushort PidLidAppointmentAuxiliaryFlags = 0x00008207;

        /// <summary>
        /// The PidLidLocation method.
        /// </summary>
        public const ushort PidLidLocation = 0x00008208;

        /// <summary>
        /// The PidLidMeetingWorkspaceUrl method.
        /// </summary>
        public const ushort PidLidMeetingWorkspaceUrl = 0x00008209;

        /// <summary>
        /// The PidLidForwardInstance method.
        /// </summary>
        public const ushort PidLidForwardInstance = 0x0000820A;

        /// <summary>
        /// The PidLidLinkedTaskItems method.
        /// </summary>
        public const ushort PidLidLinkedTaskItems = 0x0000820C;

        /// <summary>
        /// The PidLidAppointmentStartWhole method.
        /// </summary>
        public const ushort PidLidAppointmentStartWhole = 0x0000820D;

        /// <summary>
        /// The PidLidAppointmentEndWhole method.
        /// </summary>
        public const ushort PidLidAppointmentEndWhole = 0x0000820E;

        /// <summary>
        /// The PidLidAppointmentStartTime method.
        /// </summary>
        public const ushort PidLidAppointmentStartTime = 0x0000820F;

        /// <summary>
        /// The PidLidAppointmentEndTime method.
        /// </summary>
        public const ushort PidLidAppointmentEndTime = 0x00008210;

        /// <summary>
        /// The PidLidAppointmentEndDate method.
        /// </summary>
        public const ushort PidLidAppointmentEndDate = 0x00008211;

        /// <summary>
        /// The PidLidAppointmentStartDate method.
        /// </summary>
        public const ushort PidLidAppointmentStartDate = 0x00008212;

        /// <summary>
        /// The PidLidAppointmentDuration method.
        /// </summary>
        public const ushort PidLidAppointmentDuration = 0x00008213;

        /// <summary>
        /// The PidLidAppointmentColor method.
        /// </summary>
        public const ushort PidLidAppointmentColor = 0x00008214;

        /// <summary>
        /// The PidLidAppointmentSubType method.
        /// </summary>
        public const ushort PidLidAppointmentSubType = 0x00008215;

        /// <summary>
        /// The PidLidAppointmentRecur method.
        /// </summary>
        public const ushort PidLidAppointmentRecur = 0x00008216;

        /// <summary>
        /// The PidLidAppointmentStateFlags method.
        /// </summary>
        public const ushort PidLidAppointmentStateFlags = 0x00008217;

        /// <summary>
        /// The PidLidResponseStatus method.
        /// </summary>
        public const ushort PidLidResponseStatus = 0x00008218;

        /// <summary>
        /// The PidLidAppointmentReplyTime method.
        /// </summary>
        public const ushort PidLidAppointmentReplyTime = 0x00008220;

        /// <summary>
        /// The PidLidRecurring method.
        /// </summary>
        public const ushort PidLidRecurring = 0x00008223;

        /// <summary>
        /// The PidLidIntendedBusyStatus method.
        /// </summary>
        public const ushort PidLidIntendedBusyStatus = 0x00008224;

        /// <summary>
        /// The PidLidAppointmentUpdateTime method.
        /// </summary>
        public const ushort PidLidAppointmentUpdateTime = 0x00008226;

        /// <summary>
        /// The PidLidExceptionReplaceTime method.
        /// </summary>
        public const ushort PidLidExceptionReplaceTime = 0x00008228;

        /// <summary>
        /// The PidLidFInvited method.
        /// </summary>
        public const ushort PidLidFInvited = 0x00008229;

        /// <summary>
        /// The PidLidAppointmentReplyName method.
        /// </summary>
        public const ushort PidLidAppointmentReplyName = 0x00008230;

        /// <summary>
        /// The PidLidFExceptionalAttendees method.
        /// </summary>
        public const ushort PidLidFExceptionalAttendees = 0x0000822B;

        /// <summary>
        /// The PidLidRecurrenceType method.
        /// </summary>
        public const ushort PidLidRecurrenceType = 0x00008231;

        /// <summary>
        /// The PidLidRecurrencePattern method.
        /// </summary>
        public const ushort PidLidRecurrencePattern = 0x00008232;

        /// <summary>
        /// The PidLidTimeZoneStruct method.
        /// </summary>
        public const ushort PidLidTimeZoneStruct = 0x00008233;

        /// <summary>
        /// The PidLidTimeZoneDescription method.
        /// </summary>
        public const ushort PidLidTimeZoneDescription = 0x00008234;

        /// <summary>
        /// The PidLidClipStart method.
        /// </summary>
        public const ushort PidLidClipStart = 0x00008235;

        /// <summary>
        /// The PidLidClipEnd method.
        /// </summary>
        public const ushort PidLidClipEnd = 0x00008236;

        /// <summary>
        /// The PidLidAllAttendeesString method.
        /// </summary>
        public const ushort PidLidAllAttendeesString = 0x00008238;

        /// <summary>
        /// The PidLidAutoFillLocation method.
        /// </summary>
        public const ushort PidLidAutoFillLocation = 0x0000823A;

        /// <summary>
        /// The PidLidToAttendeesString method.
        /// </summary>
        public const ushort PidLidToAttendeesString = 0x0000823B;

        /// <summary>
        /// The PidLidCcAttendeesString method.
        /// </summary>
        public const ushort PidLidCcAttendeesString = 0x0000823C;

        /// <summary>
        /// The PidLidTrustRecipientHighlights method.
        /// </summary>
        public const ushort PidLidTrustRecipientHighlights = 0x0000823E;

        /// <summary>
        /// The PidLidConferencingCheck method.
        /// </summary>
        public const ushort PidLidConferencingCheck = 0x00008240;

        /// <summary>
        /// The PidLidConferencingType method.
        /// </summary>
        public const ushort PidLidConferencingType = 0x00008241;

        /// <summary>
        /// The PidLidDirectory method.
        /// </summary>
        public const ushort PidLidDirectory = 0x00008242;

        /// <summary>
        /// The PidLidOrganizerAlias method.
        /// </summary>
        public const ushort PidLidOrganizerAlias = 0x00008243;

        /// <summary>
        /// The PidLidAutoStartCheck method.
        /// </summary>
        public const ushort PidLidAutoStartCheck = 0x00008244;

        /// <summary>
        /// The PidLidAutoStartWhen method.
        /// </summary>
        public const ushort PidLidAutoStartWhen = 0x00008245;

        /// <summary>
        /// The PidLidAllowExternalCheck method.
        /// </summary>
        public const ushort PidLidAllowExternalCheck = 0x00008246;

        /// <summary>
        /// The PidLidCollaborateDoc method.
        /// </summary>
        public const ushort PidLidCollaborateDoc = 0x00008247;

        /// <summary>
        /// The PidLidNetShowUrl method.
        /// </summary>
        public const ushort PidLidNetShowUrl = 0x00008248;

        /// <summary>
        /// The PidLidOnlinePassword method.
        /// </summary>
        public const ushort PidLidOnlinePassword = 0x00008249;

        /// <summary>
        /// The PidLidAppointmentProposedStartWhole method.
        /// </summary>
        public const ushort PidLidAppointmentProposedStartWhole = 0x00008250;

        /// <summary>
        /// The PidLidAppointmentProposedEndWhole method.
        /// </summary>
        public const ushort PidLidAppointmentProposedEndWhole = 0x00008251;

        /// <summary>
        /// The PidLidAppointmentProposedDuration method.
        /// </summary>
        public const ushort PidLidAppointmentProposedDuration = 0x00008256;

        /// <summary>
        /// The PidLidAppointmentCounterProposal method.
        /// </summary>
        public const ushort PidLidAppointmentCounterProposal = 0x00008257;

        /// <summary>
        /// The PidLidAppointmentProposalNumber method.
        /// </summary>
        public const ushort PidLidAppointmentProposalNumber = 0x00008259;

        /// <summary>
        /// The PidLidAppointmentNotAllowPropose method.
        /// </summary>
        public const ushort PidLidAppointmentNotAllowPropose = 0x0000825A;

        /// <summary>
        /// The PidLidAppointmentUnsendableRecipients method.
        /// </summary>
        public const ushort PidLidAppointmentUnsendableRecipients = 0x0000825D;

        /// <summary>
        /// The PidLidAppointmentTimeZoneDefinitionStartDisplay method.
        /// </summary>
        public const ushort PidLidAppointmentTimeZoneDefinitionStartDisplay = 0x0000825E;

        /// <summary>
        /// The PidLidAppointmentTimeZoneDefinitionEndDisplay method.
        /// </summary>
        public const ushort PidLidAppointmentTimeZoneDefinitionEndDisplay = 0x0000825F;

        /// <summary>
        /// The PidLidAppointmentTimeZoneDefinitionRecur method.
        /// </summary>
        public const ushort PidLidAppointmentTimeZoneDefinitionRecur = 0x00008260;

        /// <summary>
        /// The PidLidForwardNotificationRecipients method.
        /// </summary>
        public const ushort PidLidForwardNotificationRecipients = 0x00008261;

        #endregion

        #region Meeting Property Set

        /// <summary>
        /// The PidLidAttendeeCriticalChange method.
        /// </summary>
        public const ushort PidLidAttendeeCriticalChange = 0x00000001;

        /// <summary>
        /// The PidLidWhere method.
        /// </summary>
        public const ushort PidLidWhere = 0x00000002;

        /// <summary>
        /// The PidLidGlobalObjectId method.
        /// </summary>
        public const ushort PidLidGlobalObjectId = 0x00000003;

        /// <summary>
        /// The PidLidIsSilent method.
        /// </summary>
        public const ushort PidLidIsSilent = 0x00000004;

        /// <summary>
        /// The PidLidIsRecurring method.
        /// </summary>
        public const ushort PidLidIsRecurring = 0x00000005;

        /// <summary>
        /// The PidLidRequiredAttendees method.
        /// </summary>
        public const ushort PidLidRequiredAttendees = 0x00000006;

        /// <summary>
        /// The PidLidOptionalAttendees method.
        /// </summary>
        public const ushort PidLidOptionalAttendees = 0x00000007;

        /// <summary>
        /// The PidLidResourceAttendees method.
        /// </summary>
        public const ushort PidLidResourceAttendees = 0x00000008;

        /// <summary>
        /// The PidLidDelegateMail method.
        /// </summary>
        public const ushort PidLidDelegateMail = 0x00000009;

        /// <summary>
        /// The PidLidIsException method.
        /// </summary>
        public const ushort PidLidIsException = 0x0000000A;

        /// <summary>
        /// The PidLidSingleInvite method.
        /// </summary>
        public const ushort PidLidSingleInvite = 0x0000000B;

        /// <summary>
        /// The PidLidTimeZone method.
        /// </summary>
        public const ushort PidLidTimeZone = 0x0000000C;

        /// <summary>
        /// The PidLidStartRecurrenceDate method.
        /// </summary>
        public const ushort PidLidStartRecurrenceDate = 0x0000000D;

        /// <summary>
        /// The PidLidStartRecurrenceTime method.
        /// </summary>
        public const ushort PidLidStartRecurrenceTime = 0x0000000E;

        /// <summary>
        /// The PidLidEndRecurrenceDate method.
        /// </summary>
        public const ushort PidLidEndRecurrenceDate = 0x0000000F;

        /// <summary>
        /// The PidLidEndRecurrenceTime method.
        /// </summary>
        public const ushort PidLidEndRecurrenceTime = 0x00000010;

        /// <summary>
        /// The PidLidDayInterval method.
        /// </summary>
        public const ushort PidLidDayInterval = 0x00000011;

        /// <summary>
        /// The PidLidWeekInterval method.
        /// </summary>
        public const ushort PidLidWeekInterval = 0x00000012;

        /// <summary>
        /// The PidLidMonthInterval method.
        /// </summary>
        public const ushort PidLidMonthInterval = 0x00000013;

        /// <summary>
        /// The PidLidYearInterval method.
        /// </summary>
        public const ushort PidLidYearInterval = 0x00000014;

        /// <summary>
        /// The PidLidClientIntent method.
        /// </summary>
        public const ushort PidLidClientIntent = 0x00000015;

        /// <summary>
        /// The PidLidOldRecurrenceType method.
        /// </summary>
        public const ushort PidLidOldRecurrenceType = 0x00000018;

        /// <summary>
        /// The PidLidOwnerCriticalChange method.
        /// </summary>
        public const ushort PidLidOwnerCriticalChange = 0x0000001A;

        /// <summary>
        /// The PidLidCalendarType method.
        /// </summary>
        public const ushort PidLidCalendarType = 0x0000001C;

        /// <summary>
        /// The PidLidAllAttendeesList method.
        /// </summary>
        public const ushort PidLidAllAttendeesList = 0x0000001D;

        /// <summary>
        /// The PidLidCleanGlobalObjectId method.
        /// </summary>
        public const ushort PidLidCleanGlobalObjectId = 0x00000023;

        /// <summary>
        /// The PidLidAppointmentMessageClass method.
        /// </summary>
        public const ushort PidLidAppointmentMessageClass = 0x00000024;

        /// <summary>
        /// The PidLidMeetingType method.
        /// </summary>
        public const ushort PidLidMeetingType = 0x00000026;

        /// <summary>
        /// The PidLidOldLocation method.
        /// </summary>
        public const ushort PidLidOldLocation = 0x00000028;

        /// <summary>
        /// The PidLidOldWhenStartWhole method.
        /// </summary>
        public const ushort PidLidOldWhenStartWhole = 0x00000029;

        /// <summary>
        /// The PidLidOldWhenEndWhole method.
        /// </summary>
        public const ushort PidLidOldWhenEndWhole = 0x0000002A;
        #endregion

        #region Journal Property Set

        /// <summary>
        /// The PidLidLogDocumentPosted method.
        /// </summary>
        public const ushort PidLidLogDocumentPosted = 0x00008711;

        /// <summary>
        /// The PidLidLogDocumentPrinted method.
        /// </summary>
        public const ushort PidLidLogDocumentPrinted = 0x0000870E;

        /// <summary>
        /// The PidLidLogDocumentRouted method.
        /// </summary>
        public const ushort PidLidLogDocumentRouted = 0x00008710;

        /// <summary>
        /// The PidLidLogDocumentSaved method.
        /// </summary>
        public const ushort PidLidLogDocumentSaved = 0x0000870F;

        /// <summary>
        /// The PidLidLogDuration method.
        /// </summary>
        public const ushort PidLidLogDuration = 0x00008707;

        /// <summary>
        /// The PidLidLogEnd method.
        /// </summary>
        public const ushort PidLidLogEnd = 0x00008708;

        /// <summary>
        /// The PidLidLogFlags method.
        /// </summary>
        public const ushort PidLidLogFlags = 0x0000870C;

        /// <summary>
        /// The PidLidLogStart method.
        /// </summary>
        public const ushort PidLidLogStart = 0x00008706;

        /// <summary>
        /// The PidLidLogType method.
        /// </summary>
        public const ushort PidLidLogType = 0x00008700;

        /// <summary>
        /// The PidLidLogTypeDesc method.
        /// </summary>
        public const ushort PidLidLogTypeDesc = 0x00008712;

        #endregion

        #region Task Property Set

        /// <summary>
        /// The PidLidTaskStatus method.
        /// </summary>
        public const ushort PidLidTaskStatus = 0x00008101;

        /// <summary>
        /// The PidLidPercentComplete method.
        /// </summary>
        public const ushort PidLidPercentComplete = 0x00008102;

        /// <summary>
        /// The PidLidTeamTask method.
        /// </summary>
        public const ushort PidLidTeamTask = 0x00008103;

        /// <summary>
        /// The PidLidTaskStartDate method.
        /// </summary>
        public const ushort PidLidTaskStartDate = 0x00008104;

        /// <summary>
        /// The PidLidTaskDueDate method.
        /// </summary>
        public const ushort PidLidTaskDueDate = 0x00008105;

        /// <summary>
        /// The PidLidTaskResetReminder method.
        /// </summary>
        public const ushort PidLidTaskResetReminder = 0x00008107;

        /// <summary>
        /// The PidLidTaskAccepted method.
        /// </summary>
        public const ushort PidLidTaskAccepted = 0x00008108;

        /// <summary>
        /// The PidLidTaskDeadOccurrence method.
        /// </summary>
        public const ushort PidLidTaskDeadOccurrence = 0x00008109;

        /// <summary>
        /// The PidLidTaskDateCompleted method.
        /// </summary>
        public const ushort PidLidTaskDateCompleted = 0x0000810F;

        /// <summary>
        /// The PidLidTaskActualEffort method.
        /// </summary>
        public const ushort PidLidTaskActualEffort = 0x00008110;

        /// <summary>
        /// The PidLidTaskEstimatedEffort method.
        /// </summary>
        public const ushort PidLidTaskEstimatedEffort = 0x00008111;

        /// <summary>
        /// The PidLidTaskVersion method.
        /// </summary>
        public const ushort PidLidTaskVersion = 0x00008112;

        /// <summary>
        /// The PidLidTaskState method.
        /// </summary>
        public const ushort PidLidTaskState = 0x00008113;

        /// <summary>
        /// The PidLidTaskAssigners method.
        /// </summary>
        public const ushort PidLidTaskAssigners = 0x00008117;

        /// <summary>
        /// The PidLidTaskComplete method.
        /// </summary>
        public const ushort PidLidTaskComplete = 0x0000811C;

        /// <summary>
        /// The PidLidTaskFCreator method.
        /// </summary>
        public const ushort PidLidTaskFCreator = 0x0000811E;

        /// <summary>
        /// The PidLidTaskOwner method.
        /// </summary>
        public const ushort PidLidTaskOwner = 0x0000811F;

        /// <summary>
        /// The PidLidTaskMultipleRecipients method.
        /// </summary>
        public const ushort PidLidTaskMultipleRecipients = 0x00008120;

        /// <summary>
        /// The PidLidTaskAssigner method.
        /// </summary>
        public const ushort PidLidTaskAssigner = 0x00008121;

        /// <summary>
        /// The PidLidTaskLastUser method.
        /// </summary>
        public const ushort PidLidTaskLastUser = 0x00008122;

        /// <summary>
        /// The PidLidTaskOrdinal method.
        /// </summary>
        public const ushort PidLidTaskOrdinal = 0x00008123;

        /// <summary>
        /// The PidLidTaskOwnership method.
        /// </summary>
        public const ushort PidLidTaskOwnership = 0x00008129;

        /// <summary>
        /// The PidLidTaskNoCompute method.
        /// </summary>
        public const ushort PidLidTaskNoCompute = 0x00008124;

        /// <summary>
        /// The PidLidTaskLastDelegate method.
        /// </summary>
        public const ushort PidLidTaskLastDelegate = 0x00008125;

        /// <summary>
        /// The PidLidTaskFRecurring method.
        /// </summary>
        public const ushort PidLidTaskFRecurring = 0x00008126;

        /// <summary>
        /// The PidLidTaskRole method.
        /// </summary>
        public const ushort PidLidTaskRole = 0x00008127;

        /// <summary>
        /// The PidLidTaskAcceptanceState method.
        /// </summary>
        public const ushort PidLidTaskAcceptanceState = 0x0000812A;

        /// <summary>
        /// The PidLidTaskFFixOffline method.
        /// </summary>
        public const ushort PidLidTaskFFixOffline = 0x0000812C;

        /// <summary>
        /// The PidLidTaskCustomFlags method.
        /// </summary>
        public const ushort PidLidTaskCustomFlags = 0x00008139;

        /// <summary>
        /// The PidLidTaskHistory method.
        /// </summary>
        public const ushort PidLidTaskHistory = 0x0000811A;

        /// <summary>
        /// The PidLidTaskLastUpdate method.
        /// </summary>
        public const ushort PidLidTaskLastUpdate = 0x00008115;

        /// <summary>
        /// The PidLidTaskRecurrence method.
        /// </summary>
        public const ushort PidLidTaskRecurrence = 0x00008116;

        /// <summary>
        /// The PidLidTaskStatusOnComplete method.
        /// </summary>
        public const ushort PidLidTaskStatusOnComplete = 0x00008119;

        /// <summary>
        /// The PidLidTaskUpdates method.
        /// </summary>
        public const ushort PidLidTaskUpdates = 0x0000811B;

        
        #endregion


        #region Post Rss Property Set

        /// <summary>
        /// The PidLidPostRssChannelLink method.
        /// </summary>
        public const ushort PidLidPostRssChannelLink = 0x00008900;

        /// <summary>
        /// The PidLidPostRssItemLink method.
        /// </summary>
        public const ushort PidLidPostRssItemLink = 0x00008901;

        /// <summary>
        /// The PidLidPostRssItemHash method.
        /// </summary>
        public const ushort PidLidPostRssItemHash = 0x00008902;

        /// <summary>
        /// The PidLidPostRssItemGuid method.
        /// </summary>
        public const ushort PidLidPostRssItemGuid = 0x00008903;

        /// <summary>
        /// The PidLidPostRssChannel method.
        /// </summary>
        public const ushort PidLidPostRssChannel = 0x00008904;

        /// <summary>
        /// The PidLidPostRssItemXml method.
        /// </summary>
        public const ushort PidLidPostRssItemXml = 0x00008905;

        /// <summary>
        /// The PidLidPostRssSubscription method.
        /// </summary>
        public const ushort PidLidPostRssSubscription = 0x00008906;

        #endregion


        #region PidName

        /// <summary>
        /// The PidNameAcceptLanguage method.
        /// </summary>
        public const string PidNameAcceptLanguage = "Accept-Language";

        /// <summary>
        /// The PidNameAttachmentMacContentType method.
        /// </summary>
        public const string PidNameAttachmentMacContentType = "AttachmentMacContentType";

        /// <summary>
        /// The PidNameAttachmentMacInfo method.
        /// </summary>
        public const string PidNameAttachmentMacInfo = "AttachmentMacInfo";

        /// <summary>
        /// The PidNameContentBase method.
        /// </summary>
        public const string PidNameContentBase = "Content-Base";

        /// <summary>
        /// The PidNameContentClass method.
        /// </summary>
        public const string PidNameContentClass = "Content-Class";

        /// <summary>
        /// The PidNameContentType method.
        /// </summary>
        public const string PidNameContentType = "Content-Type";

        /// <summary>
        /// The PidNameCrossReference method.
        /// </summary>
        public const string PidNameCrossReference = "Xref";
        /// <summary>
        ///     Contains keywords or categories for the Message object.
        /// </summary>
        public const string PidNameKeywords = "Keywords";

        /// <summary>
        /// The PidNameLocationUrl method.
        /// </summary>
        public const string PidNameLocationUrl = "urn:schemas:calendar:locationurl";

        /// <summary>
        /// The PidNameXCallId method.
        /// </summary>
        public const string PidNameXCallId = "X-CallID";

        /// <summary>
        /// The PidNameXFaxNumberOfPages method.
        /// </summary>
        public const string PidNameXFaxNumberOfPages = "X-FaxNumberOfPages";

        /// <summary>
        /// The PidNameXSenderTelephoneNumber method.
        /// </summary>
        public const string PidNameXSenderTelephoneNumber = "X-CallingTelephoneNumber";

        /// <summary>
        /// The PidNameXVoiceMessageAttachmentOrder method.
        /// </summary>
        public const string PidNameXVoiceMessageAttachmentOrder = "X-AttachmentOrder";

        /// <summary>
        /// The PidNameXVoiceMessageDuration method.
        /// </summary>
        public const string PidNameXVoiceMessageDuration = "X-VoiceMessageDuration";

        /// <summary>
        /// The PidNameXVoiceMessageSenderName method.
        /// </summary>
        public const string PidNameXVoiceMessageSenderName = "X-VoiceMessageSenderName";

        #endregion
    }
}
