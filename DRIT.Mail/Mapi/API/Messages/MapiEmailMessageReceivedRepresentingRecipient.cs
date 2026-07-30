namespace DRIT.Mail.Mapi.API.Messages
{
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Structures.OXCDATA;

    /// <summary>
    /// Represents the MapiEmailMessageReceivedRepresentingRecipient class.
    /// </summary>
    public class MapiEmailMessageReceivedRepresentingRecipient : IRecipient
    {
        private readonly MapiEmailMessage _mapiEmailMessage;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiEmailMessageReceivedRepresentingRecipient"/> class.
        /// </summary>
        public MapiEmailMessageReceivedRepresentingRecipient(MapiEmailMessage mapiEmailMessage)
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
                return _mapiEmailMessage.ReceivedRepresentingName;
            }

            set
            {
                _mapiEmailMessage.ReceivedRepresentingName = value;
            }
        }

        /// <summary>
        /// The AddressType method.
        /// </summary>
        public string AddressType
        {
            get
            {
                return _mapiEmailMessage.ReceivedRepresentingAddressType;
            }

            set
            {
                _mapiEmailMessage.ReceivedRepresentingAddressType = value;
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
                return _mapiEmailMessage.ReceivedRepresentingEmailAddress;
            }

            set
            {
                _mapiEmailMessage.ReceivedRepresentingEmailAddress = value;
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
                    var value = _mapiEmailMessage.ReceivedRepresentingEntryId;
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
                if (_mapiEmailMessage.ReceivedRepresentingSearchKey == null)
                {
                    return null;
                }
                return Encoding.ASCII.GetString(_mapiEmailMessage.ReceivedRepresentingSearchKey);
            }

            private set
            {
                _mapiEmailMessage.ReceivedRepresentingSearchKey = Encoding.ASCII.GetBytes(value);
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
