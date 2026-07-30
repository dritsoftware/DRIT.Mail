namespace DRIT.Mail.Mapi.API.Messages
{
    using System;

    /// <summary>
    ///     Identifies the role of a recipient on a MAPI message.
    /// </summary>
    /// <remarks>
    ///     Maps to <c>PidTagRecipientType</c> as specified in MS-OXCMSG.
    /// </remarks>
    [Flags]
    public enum RecipientType : uint
    {
        /// <summary>The entry identifies the message originator.</summary>
        MessageOriginator = 0,

        /// <summary>The recipient is a primary (To:) recipient.</summary>
        PrimaryRecipient = 1,

        /// <summary>The recipient is a Cc recipient.</summary>
        CcRecipient = 2,

        /// <summary>The recipient is a Bcc recipient.</summary>
        BccRecipient = 3,

        /// <summary>Resend flag — deliver to the recipient.</summary>
        ResendDeliver = 0x10000000,

        /// <summary>Resend flag — do not deliver to the recipient.</summary>
        ResendNotDeliver = 0x80000000
    }
}
