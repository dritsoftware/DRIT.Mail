namespace DRIT.Mail.Mapi.API.Contacts
{
    using DRIT.Mail.Mapi;

    /// <summary>
    /// Represents the MapiContactAddress class.
    /// </summary>
    public class MapiContactAddress : AbstractAddress
    {
        private MapiContact _contact;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiContactAddress"/> class.
        /// </summary>
        public MapiContactAddress(MapiContact contact)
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
                return _contact.PostalAddress;
            }
        }

        /// <summary>
        /// The City method.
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
        /// The Country method.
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
        /// The CountryCode method.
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
        /// The PostalCode method.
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
        /// The PostOfficeBox method.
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
        /// The StateOrProvince method.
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
        /// The Street method.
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
