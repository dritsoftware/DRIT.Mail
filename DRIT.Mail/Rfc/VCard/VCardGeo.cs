namespace DRIT.Mail.Rfc.VCard
{
    /// <summary>
    ///     A geographic position, the value of the <c>GEO</c> property (RFC 6350 §6.5.2,
    ///     RFC 2426 §3.4.2). Serialized as <c>latitude;longitude</c>.
    /// </summary>
    public sealed class VCardGeo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="VCardGeo"/> class.
        /// </summary>
        /// <param name="latitude">The latitude in decimal degrees.</param>
        /// <param name="longitude">The longitude in decimal degrees.</param>
        public VCardGeo(double latitude, double longitude)
        {
            this.Latitude = latitude;
            this.Longitude = longitude;
        }

        /// <summary>
        ///     Gets the latitude in decimal degrees.
        /// </summary>
        public double Latitude { get; }

        /// <summary>
        ///     Gets the longitude in decimal degrees.
        /// </summary>
        public double Longitude { get; }

        /// <summary>
        /// Processes the to string data.
        /// </summary>
        public override string ToString()
        {
            return this.Latitude + ";" + this.Longitude;
        }
    }
}
