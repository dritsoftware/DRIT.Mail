namespace DRIT.Mail.Mapi.API
{
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API.Messages;

    /// <summary>
    /// Provides recipient functionality.
    /// </summary>
    public class Recipient
    {
        private IMapiRecipient _mapiRecipient;

        /// <summary>
        /// Initializes a new instance of the <see cref="Recipient"/> class.
        /// </summary>
        /// <param name="mapiRecipient">The mapi recipient used by the operation.</param>
        public Recipient(IMapiRecipient mapiRecipient)
        {
            this._mapiRecipient = mapiRecipient;
        }

        /// <summary>
        /// Gets or sets the type value.
        /// </summary>
        public RecipientType? Type
        {
            get
            {
                if (!this._mapiRecipient.RecipientType.HasValue)
                {
                    return null;
                }
                return (RecipientType)this._mapiRecipient.RecipientType.Value;
            }

            set
            {
                if (value == null)
                {
                    this._mapiRecipient.RecipientType = null;
                    return;
                }

                this._mapiRecipient.RecipientType = (int)value.Value;
            }

        }

        /// <summary>
        ///     
        /// </summary>
        public string DisplayName
        {
            get
            {
                return this._mapiRecipient.DisplayName;
            }

            set
            {
                this._mapiRecipient.DisplayName = value;
            }
        }

        /// <summary>
        /// Gets or sets the address type value.
        /// </summary>
        public string AddressType
        {
            get
            {
                return this._mapiRecipient.AddressType;
            }

            set
            {
                this._mapiRecipient.AddressType = value;
                this.UpdateSearchKey();
            }
        }

        /// <summary>
        /// Gets or sets the email address value.
        /// </summary>
        public string EmailAddress
        {
            get
            {
                return this._mapiRecipient.EmailAddress;
            }

            set
            {
                this._mapiRecipient.EmailAddress = value;
                this.UpdateSearchKey();
            }
        }

        /// <summary>
        /// Gets or sets the search key value.
        /// </summary>
        public string SearchKey
        {
            get
            {
                var key = this._mapiRecipient.SearchKey;
                return key == null ? null : Encoding.ASCII.GetString(key);
            }

            private set
            {
                this._mapiRecipient.SearchKey = Encoding.ASCII.GetBytes(value);
            }
        }

        private void UpdateSearchKey()
        {
            if (!string.IsNullOrEmpty(this.AddressType) && !string.IsNullOrEmpty(this.EmailAddress))
            {
                this.SearchKey = string.Format("{0}:{1}\0", this.AddressType.ToUpper(), this.EmailAddress.ToUpper());
            }       
        }

    }
}
