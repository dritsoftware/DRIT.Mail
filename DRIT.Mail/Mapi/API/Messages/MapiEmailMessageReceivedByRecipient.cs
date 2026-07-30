namespace DRIT.Mail.Mapi.API.Messages
{
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Structures.OXCDATA;

    /// <summary>
    /// Represents the MapiEmailMessageReceivedByRecipient class.
    /// </summary>
    public class MapiEmailMessageReceivedByRecipient : IRecipient
    {
        private readonly MapiEmailMessage _mapiEmailMessage;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiEmailMessageReceivedByRecipient"/> class.
        /// </summary>
        public MapiEmailMessageReceivedByRecipient(MapiEmailMessage mapiEmailMessage)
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
                return _mapiEmailMessage.ReceivedByName;
            }

            set
            {
                _mapiEmailMessage.ReceivedByName = value;
            }
        }

        /// <summary>
        /// The AddressType method.
        /// </summary>
        public string AddressType
        {
            get
            {
                return _mapiEmailMessage.ReceivedByAddressType;
            }

            set
            {
                _mapiEmailMessage.ReceivedByAddressType = value;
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
                return _mapiEmailMessage.ReceivedByEmailAddress;
            }

            set
            {
                _mapiEmailMessage.ReceivedByEmailAddress = value;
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
                    var value = _mapiEmailMessage.ReceivedByEntryId;
                    if (value != null)
                    {
                        _entryId.Read(value);    
                    }
                    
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
                return Encoding.ASCII.GetString(_mapiEmailMessage.ReceivedBySearchKey);
            }

            private set
            {
                _mapiEmailMessage.ReceivedBySearchKey = Encoding.ASCII.GetBytes(value);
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
