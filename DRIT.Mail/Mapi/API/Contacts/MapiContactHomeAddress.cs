namespace DRIT.Mail.Mapi.API.Contacts
{
    using DRIT.Mail.Mapi;

    /// <summary>
    /// Represents the MapiContactHomeAddress class.
    /// </summary>
    public class MapiContactHomeAddress : AbstractAddress
    {
        private MapiContact _contact;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiContactHomeAddress"/> class.
        /// </summary>
        public MapiContactHomeAddress(MapiContact contact)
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
                return _contact.HomeAddress;
            }
        }

        /// <summary>
        /// The City method.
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
        /// The Country method.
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
        /// The CountryCode method.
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
        /// The PostalCode method.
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
        /// The PostOfficeBox method.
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
        /// The StateOrProvince method.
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
        /// The Street method.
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
