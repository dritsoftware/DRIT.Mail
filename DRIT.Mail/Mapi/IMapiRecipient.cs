namespace DRIT.Mail.Mapi
{
    using System;

    /// <summary>
    /// Defines the IMapiRecipient interface.
    /// </summary>
    public interface IMapiRecipient
    {
        /// <summary>
        /// The AddressType method.
        /// </summary>
        string AddressType { get; set; }

        /// <summary>
        /// The DisplayName method.
        /// </summary>
        string DisplayName { get; set; }

        /// <summary>
        /// The DisplayType method.
        /// </summary>
        int? DisplayType { get; set; }

        /// <summary>
        /// The EmailAddress method.
        /// </summary>
        string EmailAddress { get; set; }

        /// <summary>
        /// The EntryID method.
        /// </summary>
        byte[] EntryID { get; set; }

        /// <summary>
        /// The ObjectType method.
        /// </summary>
        int? ObjectType { get; set; }

        /// <summary>
        /// The RecipientType method.
        /// </summary>
        int? RecipientType { get; set; }

        /// <summary>
        /// The Responsibility method.
        /// </summary>
        bool? Responsibility { get; set; }

        /// <summary>
        /// The SearchKey method.
        /// </summary>
        byte[] SearchKey { get; set; }

        /// <summary>
        /// The SendRichInfo method.
        /// </summary>
        bool? SendRichInfo { get; set; }

        #region MS-OXOCAL 2.2.4.10 RecipientRow Properties

        /// <summary>
        /// The ResponseRequested method.
        /// </summary>
        bool? ResponseRequested { get; set; }

        /// <summary>
        /// The ResponseStatus method.
        /// </summary>
        int? ResponseStatus { get; set; }

        /// <summary>
        /// The RecipientFlags method.
        /// </summary>
        int? RecipientFlags { get; set; }

        /// <summary>
        /// The RecipientTrackStatus method.
        /// </summary>
        int? RecipientTrackStatus { get; set; }

        /// <summary>
        /// The RecipientTrackStatusTime method.
        /// </summary>
        DateTime? RecipientTrackStatusTime { get; set; }

        /// <summary>
        /// The RecipientProposed method.
        /// </summary>
        bool? RecipientProposed { get; set; }

        /// <summary>
        /// The RecipientProposedStartTime method.
        /// </summary>
        DateTime? RecipientProposedStartTime { get; set; }

        /// <summary>
        /// The RecipientProposedEndTime method.
        /// </summary>
        DateTime? RecipientProposedEndTime { get; set; }

        #endregion
    }
}
