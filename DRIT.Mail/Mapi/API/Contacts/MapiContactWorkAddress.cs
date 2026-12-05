namespace DRIT.Mail.Mapi.API.Contacts
{
    using DRIT.Mail.Mapi;

    /// <summary>
    /// Provides mapi contact work address functionality.
    /// </summary>
    public class MapiContactWorkAddress : AbstractAddress
    {
        private MapiContact _contact;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiContactWorkAddress"/> class.
        /// </summary>
        /// <param name="contact">Specifies the contact value.</param>
        public MapiContactWorkAddress(MapiContact contact)
        {
            _contact = contact;
        }

        /// <summary>
        /// Gets or sets the complete address value.
        /// </summary>
        public override string CompleteAddress
        {
            get
            {
                return _contact.WorkAddress;
            }
        }

        /// <summary>
        /// Gets or sets the city value.
        /// </summary>
        public override string City
        {
            get
            {
                return _contact.WorkAddressCity;
            }

            set
            {
                _contact.WorkAddressCity = value;
            }
        }

        /// <summary>
        /// Gets or sets the country value.
        /// </summary>
        public override string Country
        {
            get
            {
                return _contact.WorkAddressCountry;
            }

            set
            {
                _contact.WorkAddressCountry = value;
            }
        }

        /// <summary>
        /// Gets or sets the country code value.
        /// </summary>
        public override string CountryCode
        {
            get
            {
                return _contact.WorkAddressCountryCode;
            }

            set
            {
                _contact.WorkAddressCountryCode = value;
            }
        }

        /// <summary>
        /// Gets or sets the postal code value.
        /// </summary>
        public override string PostalCode
        {
            get
            {
                return _contact.WorkAddressPostalCode;
            }

            set
            {
                _contact.WorkAddressPostalCode = value;
            }
        }

        /// <summary>
        /// Gets or sets the post office box value.
        /// </summary>
        public override string PostOfficeBox
        {
            get
            {
                return _contact.WorkAddressPostOfficeBox;
            }

            set
            {
                _contact.WorkAddressPostOfficeBox = value;
            }
        }

        /// <summary>
        /// Gets or sets the state or province value.
        /// </summary>
        public override string StateOrProvince
        {
            get
            {
                return _contact.WorkAddressState;
            }

            set
            {
                _contact.WorkAddressState = value;
            }
        }

        /// <summary>
        /// Gets or sets the street value.
        /// </summary>
        public override string Street
        {
            get
            {
                return _contact.WorkAddressStreet;
            }

            set
            {
                _contact.WorkAddressStreet = value;
            }
        }
    }
}
