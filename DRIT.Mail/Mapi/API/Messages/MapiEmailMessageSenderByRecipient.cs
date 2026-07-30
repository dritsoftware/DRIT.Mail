namespace DRIT.Mail.Mapi.API.Messages
{
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Structures.OXCDATA;

    /// <summary>
    /// Represents the MapiEmailMessageSenderRecipient class.
    /// </summary>
    public class MapiEmailMessageSenderRecipient : IRecipient
    {
        private readonly MapiEmailMessage _mapiEmailMessage;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiEmailMessageSenderRecipient"/> class.
        /// </summary>
        public MapiEmailMessageSenderRecipient(MapiEmailMessage mapiEmailMessage)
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
                return _mapiEmailMessage.SenderName;
            }

            set
            {
                _mapiEmailMessage.SenderName = value;
            }
        }

        /// <summary>
        /// The AddressType method.
        /// </summary>
        public string AddressType
        {
            get
            {
                return _mapiEmailMessage.SenderAddressType;
            }

            set
            {
                _mapiEmailMessage.SenderAddressType = value;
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
                return _mapiEmailMessage.SenderEmailAddress;
            }

            set
            {
                _mapiEmailMessage.SenderEmailAddress = value;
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
                    var value = _mapiEmailMessage.SenderEntryId;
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
                if (_mapiEmailMessage.SenderSearchKey == null)
                {
                    return null;
                }
                return Encoding.ASCII.GetString(_mapiEmailMessage.SenderSearchKey);
            }

            private set
            {
                _mapiEmailMessage.SenderSearchKey = Encoding.ASCII.GetBytes(value);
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
