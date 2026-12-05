namespace DRIT.Mail.Pst.MessagingLayer
{
    using System;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;

    /// <summary>
    ///     Fills in the properties that Outlook writes on every message and attachment of a PST file and that clients
    ///     rely on (the attachment indicator in the message flags, the size and the times), when the caller did not set
    ///     them.
    /// </summary>
    internal static class PstMessageDefaults
    {
        private const int DefaultRenderingPosition = -1;

        /// <summary>
        ///     Sets the message flags (including the has-attachment flag), the creation and modification times and the
        ///     message size where they are missing, and keeps the has-attachment flag in line with the attachments.
        /// </summary>
        internal static void ApplyToMessage(MapiMessage message, int attachmentCount)
        {
            int flags = message.MessageFlags ?? 0;
            int expectedFlags = attachmentCount > 0
                ? flags | (int)MessageFlagValues.mfHasAttach
                : flags & ~(int)MessageFlagValues.mfHasAttach;
            if (message.MessageFlags != expectedFlags)
            {
                message.MessageFlags = expectedFlags;
            }

            if (!message.CreationTime.HasValue)
            {
                message.CreationTime = DateTime.UtcNow;
            }

            if (!message.LastModificationTime.HasValue)
            {
                message.LastModificationTime = message.CreationTime;
            }

            if (!message.MessageSize.HasValue)
            {
                message.MessageSize = EstimateSize(message, attachmentCount);
            }
        }

        /// <summary>
        ///     Sets the size, the flags and the rendering position of an attachment where they are missing.
        /// </summary>
        internal static void ApplyToAttachment(MapiAttachment attachment)
        {
            if (!attachment.AttachSize.HasValue)
            {
                byte[] data = attachment.AttachDataBinary;
                if (data != null)
                {
                    attachment.AttachSize = data.Length;
                }
            }

            if (!attachment.AttachFlags.HasValue)
            {
                attachment.AttachFlags = 0;
            }

            if (!attachment.RenderingPosition.HasValue)
            {
                attachment.RenderingPosition = DefaultRenderingPosition;
            }
        }

        /// <summary>
        ///     The size of the property values of the message and of its attachments. The value Outlook writes is an
        ///     approximation of the space the message takes as well.
        /// </summary>
        private static int EstimateSize(MapiMessage message, int attachmentCount)
        {
            long size = 0;
            var reader = message.MapiPropertyReader;
            foreach (ushort propertyId in reader.GetPropertyIds())
            {
                byte[] value = reader.GetValue(propertyId);
                if (value != null)
                {
                    size += value.Length;
                }
            }

            if (attachmentCount > 0)
            {
                foreach (var attachment in message.Attachments)
                {
                    if (attachment != null && attachment.AttachSize.HasValue)
                    {
                        size += attachment.AttachSize.Value;
                    }
                }
            }

            return (int)Math.Min(size, int.MaxValue);
        }
    }
}
