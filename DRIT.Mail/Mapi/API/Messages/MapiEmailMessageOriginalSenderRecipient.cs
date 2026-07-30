namespace DRIT.Mail.Mapi.API.Messages
{
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Structures.OXCDATA;

    /// <summary>
    /// Represents the MapiEmailMessageOriginalSenderRecipient class.
    /// </summary>
    public class MapiEmailMessageOriginalSenderRecipient : IRecipient
    {
        private readonly MapiEmailMessage _mapiEmailMessage;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiEmailMessageOriginalSenderRecipient"/> class.
        /// </summary>
        public MapiEmailMessageOriginalSenderRecipient(MapiEmailMessage mapiEmailMessage)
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
                return _mapiEmailMessage.OriginalSenderName;
            }

            set
            {
                _mapiEmailMessage.OriginalSenderName = value;
            }
        }

        /// <summary>
        /// The AddressType method.
        /// </summary>
        public string AddressType
        {
            get
            {
                return _mapiEmailMessage.OriginalSenderAddressType;
            }

            set
            {
                _mapiEmailMessage.OriginalSenderAddressType = value;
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
                return _mapiEmailMessage.OriginalSenderEmailAddress;
            }

            set
            {
                _mapiEmailMessage.OriginalSenderEmailAddress = value;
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
                    var value = _mapiEmailMessage.OriginalSenderEntryId;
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
                if (_mapiEmailMessage.OriginalSenderSearchKey == null)
                {
                    return null;
                }
                return Encoding.ASCII.GetString(_mapiEmailMessage.OriginalSenderSearchKey);
            }

            private set
            {
                _mapiEmailMessage.OriginalSenderSearchKey = Encoding.ASCII.GetBytes(value);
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
