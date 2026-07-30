namespace DRIT.Mail.Mapi.API.Contacts
{
    using DRIT.Mail.Mapi;

    /// <summary>
    /// Represents the MapiContactOtherAddress class.
    /// </summary>
    public class MapiContactOtherAddress : AbstractAddress
    {
        private MapiContact _contact;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiContactOtherAddress"/> class.
        /// </summary>
        public MapiContactOtherAddress(MapiContact contact)
        {
            _contact = contact;
        }

        /// <summary>
        /// The CompleteAddress method.
        /// </summary>
        public override string CompleteAddress
        {
            get
            {
                return _contact.OtherAddress;
            }
        }

        /// <summary>
        /// The City method.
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
        /// The Country method.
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
        /// The CountryCode method.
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
        /// The PostalCode method.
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
        /// The PostOfficeBox method.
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
        /// The StateOrProvince method.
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
        /// The Street method.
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
