namespace DRIT.Mail.Mapi.API
{
    /// <summary>
    ///     Specifies how the attachment data is stored or linked.
    /// </summary>
    /// <remarks>
    ///     Maps to <c>PidTagAttachMethod</c> as specified in MS-OXCMSG 2.2.2.9.
    /// </remarks>
    public enum AttachMethodValue
    {
        /// <summary>No attachment.</summary>
        None = 0x00000000,

        /// <summary>The attachment data is included inline in the message.</summary>
        ByValue = 0x00000001,

        /// <summary>The attachment is a link to a file.</summary>
        ByReference = 0x00000002,

        /// <summary>The attachment is a link to a file; no inline data is present.</summary>
        ByReferenceOnly = 0x00000004,

        /// <summary>The attachment is an embedded MAPI message object.</summary>
        EmbeddedMessage = 0x00000005,

        /// <summary>The attachment is an OLE storage object.</summary>
        Storage = 0x00000006
    }
}
