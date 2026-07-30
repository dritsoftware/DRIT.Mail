namespace DRIT.Mail.Mapi.API
{
    using System;

    /// <summary>
    ///     Flags that control how an attachment is rendered within a message body.
    /// </summary>
    /// <remarks>
    ///     Maps to <c>PidTagAttachFlags</c> as specified in MS-OXCMSG 2.2.2.10.
    /// </remarks>
    [Flags]
    public enum AttachFlagValues
    {
        /// <summary>
        ///     The Attachment object is not available to be rendered in HTML.
        /// </summary>
        InvisibleInHtml = 0x00000001,

        /// <summary>
        ///     The Attachment object is not available to be rendered in RTF.
        /// </summary>
        InvisibleInRtf = 0x00000002,

        /// <summary>
        ///     The Attachment object is referenced and rendered within the
        ///     HTML body of the associated Message object. More details are
        ///     specified in the PidTagBodyHtml property (section 2.2.1.56.3).
        /// </summary>
        RenderedInBody = 0x00000004
    }
}
