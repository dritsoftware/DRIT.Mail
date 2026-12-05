namespace DRIT.Mail.Mapi.API.Contacts
{
    using DRIT.Mail.Mapi;

    /// <summary>
    /// Provides mapi contact other address functionality.
    /// </summary>
    public class MapiContactOtherAddress : AbstractAddress
    {
        private MapiContact _contact;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiContactOtherAddress"/> class.
        /// </summary>
        /// <param name="contact">Specifies the contact value.</param>
        public MapiContactOtherAddress(MapiContact contact)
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
                return _contact.OtherAddress;
            }
        }

        /// <summary>
        /// Gets or sets the city value.
        /// </summary>
        public override string City
        {
            get
            {
                return _contact.OtherAddressCity;
            }

            set
            {
                _contact.OtherAddressCity = value;
            }
        }

        /// <summary>
        /// Gets or sets the country value.
        /// </summary>
        public override string Country
        {
            get
            {
                return _contact.OtherAddressCountry;
            }

            set
            {
                _contact.OtherAddressCountry = value;
            }
        }

        /// <summary>
        /// Gets or sets the country code value.
        /// </summary>
        public override string CountryCode
        {
            get
            {
                return _contact.OtherAddressCountryCode;
            }

            set
            {
                _contact.OtherAddressCountryCode = value;
            }
        }

        /// <summary>
        /// Gets or sets the postal code value.
        /// </summary>
        public override string PostalCode
        {
            get
            {
                return _contact.OtherAddressPostalCode;
            }

            set
            {
                _contact.OtherAddressPostalCode = value;
            }
        }

        /// <summary>
        /// Gets or sets the post office box value.
        /// </summary>
        public override string PostOfficeBox
        {
            get
            {
                return _contact.OtherAddressPostOfficeBox;
            }

            set
            {
                _contact.OtherAddressPostOfficeBox = value;
            }
        }

        /// <summary>
        /// Gets or sets the state or province value.
        /// </summary>
        public override string StateOrProvince
        {
            get
            {
                return _contact.OtherAddressStateOrProvince;
            }

            set
            {
                _contact.OtherAddressStateOrProvince = value;
            }
        }

        /// <summary>
        /// Gets or sets the street value.
        /// </summary>
        public override string Street
        {
            get
            {
                return _contact.OtherAddressStreet;
            }

            set
            {
                _contact.OtherAddressStreet = value;
            }
        }
    }
}
