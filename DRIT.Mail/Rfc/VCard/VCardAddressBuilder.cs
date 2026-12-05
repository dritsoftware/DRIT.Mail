namespace DRIT.Mail.Rfc.VCard
{
    using System.Collections.Generic;

    /// <summary>
    ///     Builder for constructing a <see cref="VCardAddress"/>.
    /// </summary>
    public sealed class VCardAddressBuilder
    {
        private string? postOfficeBox;
        private string? extendedAddress;
        private string? street;
        private string? locality;
        private string? region;
        private string? postalCode;
        private string? country;
        private string? label;
        private readonly List<VCardAddressType> types = new List<VCardAddressType>();
        private bool isPreferred;

        /// <summary>
        ///     Sets the post office box.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public VCardAddressBuilder PostOfficeBox(string? value)
        {
            this.postOfficeBox = value;
            return this;
        }

        /// <summary>
        ///     Sets the extended address (e.g. apartment number).
        /// </summary>
        /// <param name="value">The value to process.</param>
        public VCardAddressBuilder ExtendedAddress(string? value)
        {
            this.extendedAddress = value;
            return this;
        }

        /// <summary>
        ///     Sets the street address.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public VCardAddressBuilder Street(string? value)
        {
            this.street = value;
            return this;
        }

        /// <summary>
        ///     Sets the locality (city).
        /// </summary>
        /// <param name="value">The value to process.</param>
        public VCardAddressBuilder Locality(string? value)
        {
            this.locality = value;
            return this;
        }

        /// <summary>
        ///     Sets the region (state or province).
        /// </summary>
        /// <param name="value">The value to process.</param>
        public VCardAddressBuilder Region(string? value)
        {
            this.region = value;
            return this;
        }

        /// <summary>
        ///     Sets the postal code (ZIP code).
        /// </summary>
        /// <param name="value">The value to process.</param>
        public VCardAddressBuilder PostalCode(string? value)
        {
            this.postalCode = value;
            return this;
        }

        /// <summary>
        ///     Sets the country name.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public VCardAddressBuilder Country(string? value)
        {
            this.country = value;
            return this;
        }

        /// <summary>
        ///     Sets a free-text label for the address.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public VCardAddressBuilder Label(string? value)
        {
            this.label = value;
            return this;
        }

        /// <summary>
        ///     Adds address types (e.g. <see cref="VCardAddressType.Home"/>).
        /// </summary>
        /// <param name="types">Specifies the types value.</param>
        public VCardAddressBuilder Types(params VCardAddressType[] types)
        {
            this.types.AddRange(types);
            return this;
        }

        /// <summary>
        ///     Marks this address as preferred.
        /// </summary>
        /// <param name="preferred">Specifies the preferred value.</param>
        public VCardAddressBuilder Preferred(bool preferred = true)
        {
            this.isPreferred = preferred;
            return this;
        }

        /// <summary>
        ///     Builds the <see cref="VCardAddress"/>.
        /// </summary>
        public VCardAddress Build()
        {
            return new VCardAddress(
                this.postOfficeBox,
                this.extendedAddress,
                this.street,
                this.locality,
                this.region,
                this.postalCode,
                this.country,
                this.label,
                this.types,
                this.isPreferred);
        }
    }
}
