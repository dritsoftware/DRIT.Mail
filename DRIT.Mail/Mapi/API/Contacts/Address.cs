namespace DRIT.Mail.Mapi.API.Contacts
{
    /// <summary>
    /// Provides address functionality.
    /// </summary>
    public class Address : AbstractAddress
    {
        /// <summary>
        /// Gets or sets the complete address value.
        /// </summary>
        public override string CompleteAddress
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// Gets or sets the city value.
        /// </summary>
        public override string City { get; set; }

        /// <summary>
        /// Gets or sets the country value.
        /// </summary>
        public override string Country { get; set; }

        /// <summary>
        /// Gets or sets the country code value.
        /// </summary>
        public override string CountryCode { get; set; }

        /// <summary>
        /// Gets or sets the postal code value.
        /// </summary>
        public override string PostalCode { get; set; }

        /// <summary>
        /// Gets or sets the post office box value.
        /// </summary>
        public override string PostOfficeBox { get; set; }

        /// <summary>
        /// Gets or sets the state or province value.
        /// </summary>
        public override string StateOrProvince { get; set; }

        /// <summary>
        /// Gets or sets the street value.
        /// </summary>
        public override string Street { get; set; }

    }
}
