namespace DRIT.Mail.Mapi.API.Contacts
{
    using DRIT.Mail.Mapi;

    /// <summary>
    /// Represents the MapiContactWorkAddress class.
    /// </summary>
    public class MapiContactWorkAddress : AbstractAddress
    {
        private MapiContact _contact;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiContactWorkAddress"/> class.
        /// </summary>
        public MapiContactWorkAddress(MapiContact contact)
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
                return _contact.WorkAddress;
            }
        }

        /// <summary>
        /// The City method.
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
        /// The Country method.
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
        /// The CountryCode method.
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
        /// The PostalCode method.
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
        /// The PostOfficeBox method.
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
        /// The StateOrProvince method.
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
        /// The Street method.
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
