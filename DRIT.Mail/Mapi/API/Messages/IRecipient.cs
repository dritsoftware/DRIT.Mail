namespace DRIT.Mail.Mapi.API.Messages
{
    using DRIT.Mail.Mapi.Structures.OXCDATA;

    /// <summary>
    ///     Represents a recipient on a MAPI message, exposing display name, address type,
    ///     e-mail address, address-book entry ID, and search key.
    /// </summary>
    public interface IRecipient
    {
        //RecipientType? Type { get; set; }

        /// <summary>
        ///     Gets or sets the display name of the recipient.
        /// </summary>
        string DisplayName { get; set; }

        /// <summary>
        ///     Gets or sets the address type of the recipient (e.g. <c>SMTP</c>, <c>EX</c>).
        /// </summary>
        string AddressType { get; set; }

        /// <summary>
        ///     Gets or sets the e-mail address of the recipient.
        /// </summary>
        string EmailAddress { get; set; }

        /// <summary>
        ///     Gets the address-book entry identifier for the recipient.
        /// </summary>
        AddressBookEntryId EntryId { get; }

        /// <summary>
        ///     Gets the search key used to locate the recipient in the address book.
        /// </summary>
        string SearchKey { get; }
    }
}
