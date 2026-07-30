namespace DRIT.Mail.Search
{
    using System;

    /// <summary>
    /// Represents the MailSearchCriteria class.
    /// </summary>
    public class MailSearchCriteria
    {
        /// <summary>
        /// Gets or sets the SubjectContains.
        /// </summary>
        public string SubjectContains { get; set; }

        /// <summary>
        /// Gets or sets the FromContains.
        /// </summary>
        public string FromContains { get; set; }

        /// <summary>
        /// Gets or sets the SentAfter.
        /// </summary>
        public DateTime? SentAfter { get; set; }

        /// <summary>
        /// Gets or sets the SentBefore.
        /// </summary>
        public DateTime? SentBefore { get; set; }

        /// <summary>
        /// Gets or sets the HasAttachments.
        /// </summary>
        public bool? HasAttachments { get; set; }

        /// <summary>
        /// The Matches method.
        /// </summary>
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
                var from = message.SenderName ?? message.SenderEmailAddress ?? string.Empty;
                if (from.IndexOf(this.FromContains, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    return false;
                }
            }

            if (this.SentAfter.HasValue || this.SentBefore.HasValue)
            {
                var submitTime = message.GetNullableTime(Mapi.Property.Constants.PidTagClientSubmitTime);
                if (!submitTime.HasValue)
                {
                    return false;
                }

                if (this.SentAfter.HasValue && submitTime.Value < this.SentAfter.Value)
                {
                    return false;
                }

                if (this.SentBefore.HasValue && submitTime.Value > this.SentBefore.Value)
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
    }
}
