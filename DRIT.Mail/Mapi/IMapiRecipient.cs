namespace DRIT.Mail.Mapi
{
    using System;

    /// <summary>
    /// Defines operations for imapi recipient.
    /// </summary>
    public interface IMapiRecipient
    {
        /// <summary>
        /// Gets or sets the address type value.
        /// </summary>
        string AddressType { get; set; }

        /// <summary>
        /// Gets or sets the display name value.
        /// </summary>
        string DisplayName { get; set; }

        /// <summary>
        /// Gets or sets the display type value.
        /// </summary>
        int? DisplayType { get; set; }

        /// <summary>
        /// Gets or sets the email address value.
        /// </summary>
        string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the entry id value.
        /// </summary>
        byte[] EntryID { get; set; }

        /// <summary>
        /// Gets or sets the object type value.
        /// </summary>
        int? ObjectType { get; set; }

        /// <summary>
        /// Gets or sets the recipient type value.
        /// </summary>
        int? RecipientType { get; set; }

        /// <summary>
        /// Gets or sets the responsibility value.
        /// </summary>
        bool? Responsibility { get; set; }

        /// <summary>
        /// Gets or sets the search key value.
        /// </summary>
        byte[] SearchKey { get; set; }

        /// <summary>
        /// Gets or sets the send rich info value.
        /// </summary>
        bool? SendRichInfo { get; set; }

        #region MS-OXOCAL 2.2.4.10 RecipientRow Properties

        /// <summary>
        /// Gets or sets the response requested value.
        /// </summary>
        bool? ResponseRequested { get; set; }

        /// <summary>
        /// Gets or sets the response status value.
        /// </summary>
        int? ResponseStatus { get; set; }

        /// <summary>
        /// Gets or sets the recipient flags value.
        /// </summary>
        int? RecipientFlags { get; set; }

        /// <summary>
        /// Gets or sets the recipient track status value.
        /// </summary>
        int? RecipientTrackStatus { get; set; }

        /// <summary>
        /// Gets or sets the recipient track status time value.
        /// </summary>
        DateTime? RecipientTrackStatusTime { get; set; }

        /// <summary>
        /// Gets or sets the recipient proposed value.
        /// </summary>
        bool? RecipientProposed { get; set; }

        /// <summary>
        /// Gets or sets the recipient proposed start time value.
        /// </summary>
        DateTime? RecipientProposedStartTime { get; set; }

        /// <summary>
        /// Gets or sets the recipient proposed end time value.
        /// </summary>
        DateTime? RecipientProposedEndTime { get; set; }

        #endregion
    }
}
