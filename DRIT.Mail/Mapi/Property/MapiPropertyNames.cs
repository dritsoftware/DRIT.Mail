namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    /// Represents the MapiPropertyNames class.
    /// </summary>
    internal class MapiPropertyNames
    {
        /// <summary>
        ///     Was originally meant to contain an X.400 identifier of an interpersonal message. No longer supported.
        /// </summary>
        public const ushort PR_IPM_ID = 0x0018;

        /// <summary>
        /// The PR_REDIRECTION_HISTORY method.
        /// </summary>
        public const ushort PR_REDIRECTION_HISTORY = 0x002c;

        /// <summary>
        /// The PR_RELATED_IPMS method.
        /// </summary>
        public const ushort PR_RELATED_IPMS = 0x002d;

        /// <summary>
        /// The PR_LANGUAGES method.
        /// </summary>
        public const ushort PR_LANGUAGES = 0x002F;

        /// <summary>
        /// The PR_REPORT_TIME method.
        /// </summary>
        public const ushort PR_REPORT_TIME = 0x0032;

        /// <summary>
        /// The PR_RETURNED_IPM method.
        /// </summary>
        public const ushort PR_RETURNED_IPM = 0x0033;

        /// <summary>
        /// The PR_INCOMPLETE_COPY method.
        /// </summary>
        public const ushort PR_INCOMPLETE_COPY = 0x0035;

        /// <summary>
        /// The PR_X400_CONTENT_TYPE method.
        /// </summary>
        public const ushort PR_X400_CONTENT_TYPE = 0x003C;

        /// <summary>
        /// The PR_NON_RECEIPT_REASON method.
        /// </summary>
        public const ushort PR_NON_RECEIPT_REASON = 0x003E;

        /// <summary>
        /// The PR_DISC_VAL method.
        /// </summary>
        public const ushort PR_DISC_VAL = 0x004a;

        /// <summary>
        /// The PR_PROVIDER_SUBMIT_TIME method.
        /// </summary>
        public const ushort PR_PROVIDER_SUBMIT_TIME = 0x0048;

        /// <summary>
        /// The PR_TRANSPORT_STATUS method.
        /// </summary>
        public const ushort PR_TRANSPORT_STATUS = 0x0E11;

        /// <summary>
        /// The PR_RECIPIENT_STATUS method.
        /// </summary>
        public const ushort PR_RECIPIENT_STATUS = 0x0E15;

        /// <summary>
        /// The PR_TRANSPORT_KEY method.
        /// </summary>
        public const ushort PR_TRANSPORT_KEY = 0x0E16;

        /// <summary>
        /// The PR_MESSAGE_DOWNLOAD_TIME method.
        /// </summary>
        public const ushort PR_MESSAGE_DOWNLOAD_TIME = 0x0E18;

        /// <summary>
        /// The PR_CREATION_VERSION method.
        /// </summary>
        public const ushort PR_CREATION_VERSION = 0x0E19;

        /// <summary>
        /// The PR_MODIFY_VERSION method.
        /// </summary>
        public const ushort PR_MODIFY_VERSION = 0x0E1A;

        /// <summary>
        /// The PR_NEWSGROUP_NAME method.
        /// </summary>
        public const ushort PR_NEWSGROUP_NAME = 0x0E24;

        /// <summary>
        /// The PR_ORIGINATING_MTA_CERTIFICATE method.
        /// </summary>
        public const ushort PR_ORIGINATING_MTA_CERTIFICATE = 0x0E25;

        /// <summary>
        /// The PR_PROOF_OF_SUBMISSION method.
        /// </summary>
        public const ushort PR_PROOF_OF_SUBMISSION = 0x0E26;

        /// <summary>
        /// The PR_CREATOR_SID method.
        /// </summary>
        public const ushort PR_CREATOR_SID = 0x0E58;

        /// <summary>
        /// The PR_LAST_MODIFIER_SID method.
        /// </summary>
        public const ushort PR_LAST_MODIFIER_SID = 0x0E59;

        /// <summary>
        /// The PR_MIME_HANDLER_CLASSID method.
        /// </summary>
        public const ushort PR_MIME_HANDLER_CLASSID = 0x0E5E;

        /// <summary>
        /// The PR_URL_COMP_NAME_POSTFIX method.
        /// </summary>
        public const ushort PR_URL_COMP_NAME_POSTFIX = 0x0E61;

        /// <summary>
        /// The PR_SUBFOLDER_CT method.
        /// </summary>
        public const ushort PR_SUBFOLDER_CT = 0x0E63;

        /// <summary>
        /// The PR_DELETED_SUBFOLDER_CT method.
        /// </summary>
        public const ushort PR_DELETED_SUBFOLDER_CT = 0x0E64;

        /// <summary>
        /// The PR_DELETE_TIME method.
        /// </summary>
        public const ushort PR_DELETE_TIME = 0x0E66;

        /// <summary>
        /// The PR_AGE_LIMIT method.
        /// </summary>
        public const ushort PR_AGE_LIMIT = 0x0E67;

        /// <summary>
        /// The PR_ATTACH_VIRUS_SCAN_INFO method.
        /// </summary>
        public const ushort PR_ATTACH_VIRUS_SCAN_INFO = 0x0E96;

        /// <summary>
        /// The PR_FORM_VERSION method.
        /// </summary>
        public const ushort PR_FORM_VERSION = 0x3301;

        /// <summary>
        /// The PR_FORM_CLSID method.
        /// </summary>
        public const ushort PR_FORM_CLSID = 0x3302;

        /// <summary>
        /// The PR_FORM_CONTACT_NAME method.
        /// </summary>
        public const ushort PR_FORM_CONTACT_NAME = 0x3303;

        /// <summary>
        /// The PR_SEARCH method.
        /// </summary>
        public const ushort PR_SEARCH = 0x3607;

        /// <summary>
        /// The PR_SELECTABLE method.
        /// </summary>
        public const ushort PR_SELECTABLE = 0x3609;

        /// <summary>
        /// The PR_STATUS method.
        /// </summary>
        public const ushort PR_STATUS = 0x360B;

        /// <summary>
        /// The PR_ANR method.
        /// </summary>
        public const ushort PR_ANR = 0x360C;

        /// <summary>
        /// The PR_CONTENTS_SORT_ORDER method.
        /// </summary>
        public const ushort PR_CONTENTS_SORT_ORDER = 0x360D;

        /// <summary>
        /// The PR_CONTAINER_HIERARCHY method.
        /// </summary>
        public const ushort PR_CONTAINER_HIERARCHY = 0x360E;

        /// <summary>
        /// The PR_CONTAINER_CONTENTS method.
        /// </summary>
        public const ushort PR_CONTAINER_CONTENTS = 0x360F;

        /// <summary>
        /// The PR_FOLDER_ASSOCIATED_CONTENTS method.
        /// </summary>
        public const ushort PR_FOLDER_ASSOCIATED_CONTENTS = 0x3610;

        /// <summary>
        /// The PR_DEF_CREATE_DL method.
        /// </summary>
        public const ushort PR_DEF_CREATE_DL = 0x3611;

        /// <summary>
        /// The PR_DEF_CREATE_MAILUSER method.
        /// </summary>
        public const ushort PR_DEF_CREATE_MAILUSER = 0x3612;

        /// <summary>
        /// The PR_CONTAINER_MODIFY_VERSION method.
        /// </summary>
        public const ushort PR_CONTAINER_MODIFY_VERSION = 0x3614;

        /// <summary>
        /// The PR_PACKED_NAME_PROPS method.
        /// </summary>
        public const ushort PR_PACKED_NAME_PROPS = 0x361C;

        /// <summary>
        ///     Offline reminders folder entry identifier
        ///     Contains folder information reference to “Offline Reminders”
        /// </summary>
        public const ushort PR_REMINDERS_OFFLINE_ENTRYID = 0x36d5;

        /// <summary>
        /// The PR_OWN_STORE_ENTRYID method.
        /// </summary>
        public const ushort PR_OWN_STORE_ENTRYID = 0x3E06;

        /// <summary>
        /// The PR_PROFILE_TRANSPORT_FLAGS method.
        /// </summary>
        public const ushort PR_PROFILE_TRANSPORT_FLAGS = 0x6605;
    }
}
