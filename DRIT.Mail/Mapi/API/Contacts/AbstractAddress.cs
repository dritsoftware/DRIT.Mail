namespace DRIT.Mail.Mapi.API.Contacts
{
    /// <summary>
    /// Provides abstract address functionality.
    /// </summary>
    public abstract class AbstractAddress : IAddress
    {
        /// <summary>
        /// Gets or sets the complete address value.
        /// </summary>
        public abstract string CompleteAddress { get; }

        /// <summary>
        /// Gets or sets the city value.
        /// </summary>
        public abstract string City { get; set; }

        /// <summary>
        /// Gets or sets the country value.
        /// </summary>
        public abstract string Country { get; set; }

        /// <summary>
        /// Gets or sets the country code value.
        /// </summary>
        public abstract string CountryCode { get; set; }

        /// <summary>
        /// Gets or sets the postal code value.
        /// </summary>
        public abstract string PostalCode { get; set; }

        /// <summary>
        /// Gets or sets the post office box value.
        /// </summary>
        public abstract string PostOfficeBox { get; set; }

        /// <summary>
        /// Gets or sets the state or province value.
        /// </summary>
        public abstract string StateOrProvince { get; set; }

        /// <summary>
        /// Gets or sets the street value.
        /// </summary>
        public abstract string Street { get; set; }

        /// <summary>
        /// Processes the set data.
        /// </summary>
        /// <param name="address">Specifies the address value.</param>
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
