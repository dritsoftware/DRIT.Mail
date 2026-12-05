namespace DRIT.Mail.Mapi.API.Contacts
{
    using DRIT.Mail.Mapi;

    /// <summary>
    /// Provides mapi contact home address functionality.
    /// </summary>
    public class MapiContactHomeAddress : AbstractAddress
    {
        private MapiContact _contact;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiContactHomeAddress"/> class.
        /// </summary>
        /// <param name="contact">Specifies the contact value.</param>
        public MapiContactHomeAddress(MapiContact contact)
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
                return _contact.HomeAddress;
            }
        }

        /// <summary>
        /// Gets or sets the city value.
        /// </summary>
        public override string City
        {
            get
            {
                return _contact.HomeAddressCity;
            }

            set
            {
                _contact.HomeAddressCity = value;
            }
        }

        /// <summary>
        /// Gets or sets the country value.
        /// </summary>
        public override string Country
        {
            get
            {
                return _contact.HomeAddressCountry;
            }

            set
            {
                _contact.HomeAddressCountry = value;
            }
        }

        /// <summary>
        /// Gets or sets the country code value.
        /// </summary>
        public override string CountryCode
        {
            get
            {
                return _contact.HomeAddressCountryCode;
            }

            set
            {
                _contact.HomeAddressCountryCode = value;
            }
        }

        /// <summary>
        /// Gets or sets the postal code value.
        /// </summary>
        public override string PostalCode
        {
            get
            {
                return _contact.HomeAddressPostalCode;
            }

            set
            {
                _contact.HomeAddressPostalCode = value;
            }
        }

        /// <summary>
        /// Gets or sets the post office box value.
        /// </summary>
        public override string PostOfficeBox
        {
            get
            {
                return _contact.HomeAddressPostOfficeBox;
            }

            set
            {
                _contact.HomeAddressPostOfficeBox = value;
            }
        }

        /// <summary>
        /// Gets or sets the state or province value.
        /// </summary>
        public override string StateOrProvince
        {
            get
            {
                return _contact.HomeAddressStateOrProvince;
            }

            set
            {
                _contact.HomeAddressStateOrProvince = value;
            }
        }

        /// <summary>
        /// Gets or sets the street value.
        /// </summary>
        public override string Street
        {
            get
            {
                return _contact.HomeAddressStreet;
            }

            set
            {
                _contact.HomeAddressStreet = value;
            }
        }
    }
}
