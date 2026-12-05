namespace DRIT.Mail.Mapi.API.Contacts
{
    /// <summary>
    /// Defines operations for iaddress.
    /// </summary>
    public interface IAddress
    {
        /// <summary>
        ///     Gets the complete address.
        /// </summary>
        string CompleteAddress { get; }

        /// <summary>
        ///     Gets or sets the city or locality portion of the address.
        /// </summary>
        string City { get; set; }

        /// <summary>
        ///     Gets or sets the country or region portion of the address.
        /// </summary>
        string Country { get; set; }

        /// <summary>
        ///     Gets or sets the country/region code portion of the address.
        /// </summary>
        string CountryCode { get; set; }

        /// <summary>
        ///     Gets or sets the postal code (ZIP code) portion of the address.
        /// </summary>
        string PostalCode { get; set; }

        /// <summary>
        ///     Gets or sets the post office box portion of the address.
        /// </summary>
        string PostOfficeBox { get; set; }

        /// <summary>
        ///     Gets or sets the state or province portion of the address.
        /// </summary>
        string StateOrProvince { get; set; }

        /// <summary>
        ///     Gets or sets the street portion of the address. 
        ///     This property can also be used to store 
        ///     the post office box part of the address, if it exists.
        /// </summary>
        string Street { get; set; }

        /// <summary>
        /// Processes the set data.
        /// </summary>
        /// <param name="address">Specifies the address value.</param>
        void Set(IAddress address);
    }
}
