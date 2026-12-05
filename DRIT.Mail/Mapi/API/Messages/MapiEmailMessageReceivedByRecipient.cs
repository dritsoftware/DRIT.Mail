namespace DRIT.Mail.Mapi.API.Messages
{
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Structures.OXCDATA;

    /// <summary>
    /// Provides mapi email message received by recipient functionality.
    /// </summary>
    public class MapiEmailMessageReceivedByRecipient : IRecipient
    {
        private readonly MapiEmailMessage _mapiEmailMessage;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiEmailMessageReceivedByRecipient"/> class.
        /// </summary>
        /// <param name="mapiEmailMessage">The mapi email message used by the operation.</param>
        public MapiEmailMessageReceivedByRecipient(MapiEmailMessage mapiEmailMessage)
        {
            _mapiEmailMessage = mapiEmailMessage;
        }

        /// <summary>
        /// Gets or sets the display name value.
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
        /// Gets or sets the address type value.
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
        /// Gets or sets the email address value.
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
        /// Gets or sets the entry id value.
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
        /// Gets or sets the search key value.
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
