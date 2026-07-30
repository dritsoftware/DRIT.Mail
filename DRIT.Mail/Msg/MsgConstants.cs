namespace DRIT.Mail.Msg
{
    internal class MsgConstants
    {
        //attachment constants

        

        internal const string AttachmentStoragePrefix = "__attach_version1.0_#";

        internal const int ATTACH_BY_VALUE = 1;

        internal const int ATTACH_EMBEDDED_MSG = 5;

        internal const string EmbeddedMessageStorageName = "__substg1.0_3701000D";

        //recipient constants

        internal const string RecipientStoragePrefix = "__recip_version1.0_#";

        //not sure why but email address is in this property sometimes cant find any documentation on it

        internal const int MAPI_TO = 1;

        internal const int MAPI_CC = 2;

        //msg constants

        //property stream constants

        internal const string PropertiesStream = "__properties_version1.0";

        

        internal const int PROPERTIES_STREAM_HEADER_EMBEDED = 24;

        internal const int PROPERTIES_STREAM_HEADER_ATTACH_OR_RECIP = 8;

        //name id storage name in root storage

        internal const string NamedPropertyMappingStorageName = "__nameid_version1.0";
    }
}
