namespace DRIT.Mail.Mapi.API.Contacts
{
    /// <summary>
    /// Represents the AbstractAddress class.
    /// </summary>
    public abstract class AbstractAddress : IAddress
    {
        /// <summary>
        /// Gets or sets the CompleteAddress.
        /// </summary>
        public abstract string CompleteAddress { get; }

        /// <summary>
        /// Gets or sets the City.
        /// </summary>
        public abstract string City { get; set; }

        /// <summary>
        /// Gets or sets the Country.
        /// </summary>
        public abstract string Country { get; set; }

        /// <summary>
        /// Gets or sets the CountryCode.
        /// </summary>
        public abstract string CountryCode { get; set; }

        /// <summary>
        /// Gets or sets the PostalCode.
        /// </summary>
        public abstract string PostalCode { get; set; }

        /// <summary>
        /// Gets or sets the PostOfficeBox.
        /// </summary>
        public abstract string PostOfficeBox { get; set; }

        /// <summary>
        /// Gets or sets the StateOrProvince.
        /// </summary>
        public abstract string StateOrProvince { get; set; }

        /// <summary>
        /// Gets or sets the Street.
        /// </summary>
        public abstract string Street { get; set; }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public void Set(IAddress address)
        {
            City = address.City;
            Country = address.Country;
            CountryCode = address.CountryCode;
            PostalCode = address.PostalCode;
            PostOfficeBox = address.PostOfficeBox;
            StateOrProvince = address.StateOrProvince;
            Street = address.Street;
        }
    }
}
