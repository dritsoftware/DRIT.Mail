namespace DRIT.Mail.Mapi.API.Contacts
{
    using DRIT.Mail.Mapi;

    /// <summary>
    /// Provides mapi contact address functionality.
    /// </summary>
    public class MapiContactAddress : AbstractAddress
    {
        private MapiContact _contact;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiContactAddress"/> class.
        /// </summary>
        /// <param name="contact">Specifies the contact value.</param>
        public MapiContactAddress(MapiContact contact)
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
                return _contact.PostalAddress;
            }
        }

        /// <summary>
        /// Gets or sets the city value.
        /// </summary>
        public override string City
        {
            get
            {
                return _contact.Locality;
            }

            set
            {
                _contact.Locality = value;
            }
        }

        /// <summary>
        /// Gets or sets the country value.
        /// </summary>
        public override string Country
        {
            get
            {
                return _contact.Country;
            }

            set
            {
                _contact.Country = value;
            }
        }

        /// <summary>
        /// Gets or sets the country code value.
        /// </summary>
        public override string CountryCode
        {
            get
            {
                return _contact.AddressCountryCode;
            }

            set
            {
                _contact.AddressCountryCode = value;
            }
        }

        /// <summary>
        /// Gets or sets the postal code value.
        /// </summary>
        public override string PostalCode
        {
            get
            {
                return _contact.PostalCode;
            }

            set
            {
                _contact.PostalCode = value;
            }
        }

        /// <summary>
        /// Gets or sets the post office box value.
        /// </summary>
        public override string PostOfficeBox
        {
            get
            {
                return _contact.PostOfficeBox;
            }

            set
            {
                _contact.PostOfficeBox = value;
            }
        }

        /// <summary>
        /// Gets or sets the state or province value.
        /// </summary>
        public override string StateOrProvince
        {
            get
            {
                return _contact.StateOrProvince;
            }

            set
            {
                _contact.StateOrProvince = value;
            }
        }

        /// <summary>
        /// Gets or sets the street value.
        /// </summary>
        public override string Street
        {
            get
            {
                return _contact.StreetAddress;
            }

            set
            {
                _contact.StreetAddress = value;
            }
        }
    }
}
