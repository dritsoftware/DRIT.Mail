namespace DRIT.Mail.Mapi.API.Contacts
{
    /// <summary>
    /// Represents the Address class.
    /// </summary>
    public class Address : AbstractAddress
    {
        /// <summary>
        /// The CompleteAddress method.
        /// </summary>
        public override string CompleteAddress
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// Gets or sets the City.
        /// </summary>
        public override string City { get; set; }

        /// <summary>
        /// Gets or sets the Country.
        /// </summary>
        public override string Country { get; set; }

        /// <summary>
        /// Gets or sets the CountryCode.
        /// </summary>
        public override string CountryCode { get; set; }

        /// <summary>
        /// Gets or sets the PostalCode.
        /// </summary>
        public override string PostalCode { get; set; }

        /// <summary>
        /// Gets or sets the PostOfficeBox.
        /// </summary>
        public override string PostOfficeBox { get; set; }

        /// <summary>
        /// Gets or sets the StateOrProvince.
        /// </summary>
        public override string StateOrProvince { get; set; }

        /// <summary>
        /// Gets or sets the Street.
        /// </summary>
        public override string Street { get; set; }

    }
}
