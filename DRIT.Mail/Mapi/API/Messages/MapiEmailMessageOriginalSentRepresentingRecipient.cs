namespace DRIT.Mail.Mapi.API.Messages
{
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Structures.OXCDATA;

    /// <summary>
    /// Represents the MapiEmailMessageOriginalSentRepresentingRecipient class.
    /// </summary>
    public class MapiEmailMessageOriginalSentRepresentingRecipient : IRecipient
    {
        private readonly MapiEmailMessage _mapiEmailMessage;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiEmailMessageOriginalSentRepresentingRecipient"/> class.
        /// </summary>
        public MapiEmailMessageOriginalSentRepresentingRecipient(MapiEmailMessage mapiEmailMessage)
        {
            _mapiEmailMessage = mapiEmailMessage;
        }

        /// <summary>
        /// The DisplayName method.
        /// </summary>
        public string DisplayName
        {
            get
            {
                return _mapiEmailMessage.OriginalSentRepresentingName;
            }

            set
            {
                _mapiEmailMessage.OriginalSentRepresentingName = value;
            }
        }

        /// <summary>
        /// The AddressType method.
        /// </summary>
        public string AddressType
        {
            get
            {
                return _mapiEmailMessage.OriginalSentRepresentingAddressType;
            }

            set
            {
                _mapiEmailMessage.OriginalSentRepresentingAddressType = value;
                UpdateSearchKey();
            }
        }

        /// <summary>
        /// The EmailAddress method.
        /// </summary>
        public string EmailAddress
        {
            get
            {
                return _mapiEmailMessage.OriginalSentRepresentingEmailAddress;
            }

            set
            {
                _mapiEmailMessage.OriginalSentRepresentingEmailAddress = value;
                UpdateSearchKey();
            }
        }

        private AddressBookEntryId _entryId;

        /// <summary>
        /// The EntryId method.
        /// </summary>
        public AddressBookEntryId EntryId
        {
            get
            {
                if (_entryId == null)
                {
                    _entryId = new AddressBookEntryId();
                    var value = _mapiEmailMessage.OriginalSentRepresentingEntryId;
                    _entryId.Read(value);
                }

                return _entryId;
            }
        }

        /// <summary>
        /// The SearchKey method.
        /// </summary>
        public string SearchKey
        {
            get
            {
                if (_mapiEmailMessage.OriginalSentRepresentingSearchKey == null)
                {
                    return null;
                }
                return Encoding.ASCII.GetString(_mapiEmailMessage.OriginalSentRepresentingSearchKey);
            }

            private set
            {
                _mapiEmailMessage.OriginalSentRepresentingSearchKey = Encoding.ASCII.GetBytes(value);
            }
        }

        private void UpdateSearchKey()
        {
            if (!string.IsNullOrEmpty(AddressType) && !string.IsNullOrEmpty(EmailAddress))
            {
                SearchKey = string.Format("{0}:{1}\0", AddressType.ToUpper(), EmailAddress.ToUpper());
            }
        }
    }
}
