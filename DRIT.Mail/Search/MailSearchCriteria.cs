namespace DRIT.Mail.Search
{
    using System;

    /// <summary>
    /// Provides mail search criteria functionality.
    /// </summary>
    public class MailSearchCriteria
    {
        /// <summary>
        /// Gets or sets the subject contains value.
        /// </summary>
        public string SubjectContains { get; set; }

        /// <summary>
        /// Gets or sets the text that the sender (the display name or an address) has to contain; the case is ignored.
        /// </summary>
        public string FromContains { get; set; }

        /// <summary>
        /// Gets or sets the earliest time of sending (inclusive). A <see cref="DateTimeKind.Local"/> or
        /// <see cref="DateTimeKind.Unspecified"/> time is a local time and a <see cref="DateTimeKind.Utc"/> time is UTC.
        /// The time of sending is the submit time of the message, or its delivery time when it has none (a draft that
        /// was never sent has neither and does not match a date criterion).
        /// </summary>
        public DateTime? SentAfter { get; set; }

        /// <summary>
        /// Gets or sets the latest time of sending (inclusive), with the same rules as <see cref="SentAfter"/>.
        /// </summary>
        public DateTime? SentBefore { get; set; }

        /// <summary>
        /// Gets a value indicating whether this object has attachments.
        /// </summary>
        public bool? HasAttachments { get; set; }

        /// <summary>
        /// Processes the matches data.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public bool Matches(Mapi.MapiMessage message)
        {
            if (message == null) return false;

            if (!string.IsNullOrEmpty(this.SubjectContains))
            {
                var subject = message.Subject ?? string.Empty;
                if (subject.IndexOf(this.SubjectContains, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(this.FromContains))
            {
                // the name or any of the addresses of the sender
                if (!Contains(message.SenderName, this.FromContains)
                    && !Contains(message.SenderEmailAddress, this.FromContains)
                    && !Contains(message.SenderSmtpAddress, this.FromContains))
                {
                    return false;
                }
            }

            if (this.SentAfter.HasValue || this.SentBefore.HasValue)
            {
                var submitTime = message.GetNullableTime(Mapi.Property.Constants.PidTagClientSubmitTime)
                    ?? message.GetNullableTime(Mapi.Property.Constants.PidTagMessageDeliveryTime);
                if (!submitTime.HasValue)
                {
                    return false;
                }

                // the times of a message are UTC; the criteria are compared as UTC too, whatever their kind
                DateTime sent = DateTime.SpecifyKind(submitTime.Value, submitTime.Value.Kind == DateTimeKind.Local ? DateTimeKind.Local : DateTimeKind.Utc).ToUniversalTime();
                if (this.SentAfter.HasValue && sent < this.SentAfter.Value.ToUniversalTime())
                {
                    return false;
                }

                if (this.SentBefore.HasValue && sent > this.SentBefore.Value.ToUniversalTime())
                {
                    return false;
                }
            }

            if (this.HasAttachments.HasValue)
            {
                bool hasAttachments = message.Attachments != null && message.Attachments.Count > 0;
                if (hasAttachments != this.HasAttachments.Value)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool Contains(string text, string value)
        {
            return !string.IsNullOrEmpty(text) && text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
