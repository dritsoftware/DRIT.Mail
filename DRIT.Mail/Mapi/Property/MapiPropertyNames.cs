namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    /// Provides mapi property names functionality.
    /// </summary>
    internal class MapiPropertyNames
    {
        /// <summary>
        ///     Was originally meant to contain an X.400 identifier of an interpersonal message. No longer supported.
        /// </summary>
        public const ushort PR_IPM_ID = 0x0018;

        /// <summary>
        /// Stores the pr redirection history value used by this type.
        /// </summary>
        public const ushort PR_REDIRECTION_HISTORY = 0x002c;

        /// <summary>
        /// Stores the pr related ipms value used by this type.
        /// </summary>
        public const ushort PR_RELATED_IPMS = 0x002d;

        /// <summary>
        /// Stores the pr languages value used by this type.
        /// </summary>
        public const ushort PR_LANGUAGES = 0x002F;

        /// <summary>
        /// Stores the pr report time value used by this type.
        /// </summary>
        public const ushort PR_REPORT_TIME = 0x0032;

        /// <summary>
        /// Stores the pr returned ipm value used by this type.
        /// </summary>
        public const ushort PR_RETURNED_IPM = 0x0033;

        /// <summary>
        /// Stores the pr incomplete copy value used by this type.
        /// </summary>
        public const ushort PR_INCOMPLETE_COPY = 0x0035;

        /// <summary>
        /// Stores the pr x400 content type value used by this type.
        /// </summary>
        public const ushort PR_X400_CONTENT_TYPE = 0x003C;

        /// <summary>
        /// Stores the pr non receipt reason value used by this type.
        /// </summary>
        public const ushort PR_NON_RECEIPT_REASON = 0x003E;

        /// <summary>
        /// Stores the pr disc val value used by this type.
        /// </summary>
        public const ushort PR_DISC_VAL = 0x004a;

        /// <summary>
        /// Stores the pr provider submit time value used by this type.
        /// </summary>
        public const ushort PR_PROVIDER_SUBMIT_TIME = 0x0048;

        /// <summary>
        /// Stores the pr transport status value used by this type.
        /// </summary>
        public const ushort PR_TRANSPORT_STATUS = 0x0E11;

        /// <summary>
        /// Stores the pr recipient status value used by this type.
        /// </summary>
        public const ushort PR_RECIPIENT_STATUS = 0x0E15;

        /// <summary>
        /// Stores the pr transport key value used by this type.
        /// </summary>
        public const ushort PR_TRANSPORT_KEY = 0x0E16;

        /// <summary>
        /// Stores the pr message download time value used by this type.
        /// </summary>
        public const ushort PR_MESSAGE_DOWNLOAD_TIME = 0x0E18;

        /// <summary>
        /// Stores the pr creation version value used by this type.
        /// </summary>
        public const ushort PR_CREATION_VERSION = 0x0E19;

        /// <summary>
        /// Stores the pr modify version value used by this type.
        /// </summary>
        public const ushort PR_MODIFY_VERSION = 0x0E1A;

        /// <summary>
        /// Stores the pr newsgroup name value used by this type.
        /// </summary>
        public const ushort PR_NEWSGROUP_NAME = 0x0E24;

        /// <summary>
        /// Stores the pr originating mta certificate value used by this type.
        /// </summary>
        public const ushort PR_ORIGINATING_MTA_CERTIFICATE = 0x0E25;

        /// <summary>
        /// Stores the pr proof of submission value used by this type.
        /// </summary>
        public const ushort PR_PROOF_OF_SUBMISSION = 0x0E26;

        /// <summary>
        /// Stores the pr creator sid value used by this type.
        /// </summary>
        public const ushort PR_CREATOR_SID = 0x0E58;

        /// <summary>
        /// Stores the pr last modifier sid value used by this type.
        /// </summary>
        public const ushort PR_LAST_MODIFIER_SID = 0x0E59;

        /// <summary>
        /// Stores the pr mime handler classid value used by this type.
        /// </summary>
        public const ushort PR_MIME_HANDLER_CLASSID = 0x0E5E;

        /// <summary>
        /// Stores the pr url comp name postfix value used by this type.
        /// </summary>
        public const ushort PR_URL_COMP_NAME_POSTFIX = 0x0E61;

        /// <summary>
        /// Stores the pr subfolder ct value used by this type.
        /// </summary>
        public const ushort PR_SUBFOLDER_CT = 0x0E63;

        /// <summary>
        /// Stores the pr deleted subfolder ct value used by this type.
        /// </summary>
        public const ushort PR_DELETED_SUBFOLDER_CT = 0x0E64;

        /// <summary>
        /// Stores the pr delete time value used by this type.
        /// </summary>
        public const ushort PR_DELETE_TIME = 0x0E66;

        /// <summary>
        /// Stores the pr age limit value used by this type.
        /// </summary>
        public const ushort PR_AGE_LIMIT = 0x0E67;

        /// <summary>
        /// Stores the pr attach virus scan info value used by this type.
        /// </summary>
        public const ushort PR_ATTACH_VIRUS_SCAN_INFO = 0x0E96;

        /// <summary>
        /// Stores the pr form version value used by this type.
        /// </summary>
        public const ushort PR_FORM_VERSION = 0x3301;

        /// <summary>
        /// Stores the pr form clsid value used by this type.
        /// </summary>
        public const ushort PR_FORM_CLSID = 0x3302;

        /// <summary>
        /// Stores the pr form contact name value used by this type.
        /// </summary>
        public const ushort PR_FORM_CONTACT_NAME = 0x3303;

        /// <summary>
        /// Stores the pr search value used by this type.
        /// </summary>
        public const ushort PR_SEARCH = 0x3607;

        /// <summary>
        /// Stores the pr selectable value used by this type.
        /// </summary>
        public const ushort PR_SELECTABLE = 0x3609;

        /// <summary>
        /// Stores the pr status value used by this type.
        /// </summary>
        public const ushort PR_STATUS = 0x360B;

        /// <summary>
        /// Stores the pr anr value used by this type.
        /// </summary>
        public const ushort PR_ANR = 0x360C;

        /// <summary>
        /// Stores the pr contents sort order value used by this type.
        /// </summary>
        public const ushort PR_CONTENTS_SORT_ORDER = 0x360D;

        /// <summary>
        /// Stores the pr container hierarchy value used by this type.
        /// </summary>
        public const ushort PR_CONTAINER_HIERARCHY = 0x360E;

        /// <summary>
        /// Stores the pr container contents value used by this type.
        /// </summary>
        public const ushort PR_CONTAINER_CONTENTS = 0x360F;

        /// <summary>
        /// Stores the pr folder associated contents value used by this type.
        /// </summary>
        public const ushort PR_FOLDER_ASSOCIATED_CONTENTS = 0x3610;

        /// <summary>
        /// Stores the pr def create dl value used by this type.
        /// </summary>
        public const ushort PR_DEF_CREATE_DL = 0x3611;

        /// <summary>
        /// Stores the pr def create mailuser value used by this type.
        /// </summary>
        public const ushort PR_DEF_CREATE_MAILUSER = 0x3612;

        /// <summary>
        /// Stores the pr container modify version value used by this type.
        /// </summary>
        public const ushort PR_CONTAINER_MODIFY_VERSION = 0x3614;

        /// <summary>
        /// Stores the pr packed name props value used by this type.
        /// </summary>
        public const ushort PR_PACKED_NAME_PROPS = 0x361C;

        /// <summary>
        ///     Offline reminders folder entry identifier
        ///     Contains folder information reference to “Offline Reminders”
        /// </summary>
        public const ushort PR_REMINDERS_OFFLINE_ENTRYID = 0x36d5;

        /// <summary>
        /// Stores the pr own store entryid value used by this type.
        /// </summary>
        public const ushort PR_OWN_STORE_ENTRYID = 0x3E06;

        /// <summary>
        /// Stores the pr profile transport flags value used by this type.
        /// </summary>
        public const ushort PR_PROFILE_TRANSPORT_FLAGS = 0x6605;
    }
}
