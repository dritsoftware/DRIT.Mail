namespace DRIT.Mail.Mapi.API
{
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API.Messages;

    /// <summary>
    /// Represents the Recipient class.
    /// </summary>
    public class Recipient
    {
        private IMapiRecipient _mapiRecipient;

        /// <summary>
        /// Initializes a new instance of the <see cref="Recipient"/> class.
        /// </summary>
        public Recipient(IMapiRecipient mapiRecipient)
        {
            this._mapiRecipient = mapiRecipient;
        }

        /// <summary>
        /// The Type method.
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
        /// The AddressType method.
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
        /// The EmailAddress method.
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
        /// The SearchKey method.
        /// </summary>
        public string SearchKey
        {
            get
            {
                return Encoding.ASCII.GetString(this._mapiRecipient.SearchKey);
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
