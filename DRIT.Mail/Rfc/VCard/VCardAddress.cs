namespace DRIT.Mail.Rfc.VCard
{
    using System.Collections.Generic;

    /// <summary>
    ///     A delivery address, the value of the <c>ADR</c> property (RFC 6350 §6.3.1,
    ///     RFC 2426 §3.2.1). The structured components are separated by semicolons in the
    ///     serialized form:
    ///     <c>PostOfficeBox;ExtendedAddress;Street;Locality;Region;PostalCode;Country</c>.
    /// </summary>
    public sealed class VCardAddress
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="VCardAddress"/> class.
        /// </summary>
        /// <param name="postOfficeBox">The post office box, or null if not specified.</param>
        /// <param name="extendedAddress">The extended address (e.g. apartment), or null if not specified.</param>
        /// <param name="street">The street address, or null if not specified.</param>
        /// <param name="locality">The locality (city), or null if not specified.</param>
        /// <param name="region">The region (state/province), or null if not specified.</param>
        /// <param name="postalCode">The postal code (ZIP), or null if not specified.</param>
        /// <param name="country">The country name, or null if not specified.</param>
        /// <param name="label">A free-text label for the address, or null if not specified.</param>
        /// <param name="types">The address types (e.g. <see cref="VCardAddressType.Home"/>).</param>
        /// <param name="isPreferred"><c>true</c> if this is the preferred address.</param>
        public VCardAddress(
            string? postOfficeBox,
            string? extendedAddress,
            string? street,
            string? locality,
            string? region,
            string? postalCode,
            string? country,
            string? label,
            IReadOnlyList<VCardAddressType> types,
            bool isPreferred)
        {
            this.PostOfficeBox = postOfficeBox;
            this.ExtendedAddress = extendedAddress;
            this.Street = street;
            this.Locality = locality;
            this.Region = region;
            this.PostalCode = postalCode;
            this.Country = country;
            this.Label = label;
            this.Types = types;
            this.IsPreferred = isPreferred;
        }

        /// <summary>
        ///     Gets the post office box, or null if not specified.
        /// </summary>
        public string? PostOfficeBox { get; }

        /// <summary>
        ///     Gets the extended address (e.g. apartment number), or null if not specified.
        /// </summary>
        public string? ExtendedAddress { get; }

        /// <summary>
        ///     Gets the street address, or null if not specified.
        /// </summary>
        public string? Street { get; }

        /// <summary>
        ///     Gets the locality (city), or null if not specified.
        /// </summary>
        public string? Locality { get; }

        /// <summary>
        ///     Gets the region (state or province), or null if not specified.
        /// </summary>
        public string? Region { get; }

        /// <summary>
        ///     Gets the postal code (ZIP code), or null if not specified.
        /// </summary>
        public string? PostalCode { get; }

        /// <summary>
        ///     Gets the country name, or null if not specified.
        /// </summary>
        public string? Country { get; }

        /// <summary>
        ///     Gets a free-text label for the address, or null if not specified.
        /// </summary>
        public string? Label { get; }

        /// <summary>
        ///     Gets the address types (e.g. <see cref="VCardAddressType.Home"/>,
        ///     <see cref="VCardAddressType.Work"/>).
        /// </summary>
        public IReadOnlyList<VCardAddressType> Types { get; }

        /// <summary>
        ///     Gets a value indicating whether this is the preferred address.
        /// </summary>
        public bool IsPreferred { get; }

        /// <summary>
        /// The ToString method.
        /// </summary>
        public override string ToString()
        {
            return this.Street + ", " + this.Locality + ", " + this.Region + " " + this.PostalCode;
        }
    }
}
