namespace DRIT.Mail.Rfc.ICal
{
    using System.Globalization;

    /// <summary>
    ///     A geographic position (RFC 5545 §3.8.1.6), the value of the <c>GEO</c> property.
    ///     Serialized as <c>latitude;longitude</c> in decimal degrees.
    /// </summary>
    public sealed class ICalGeo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ICalGeo"/> class.
        /// </summary>
        /// <param name="latitude">The latitude in decimal degrees.</param>
        /// <param name="longitude">The longitude in decimal degrees.</param>
        public ICalGeo(double latitude, double longitude)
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
            return FormatDouble(this.Latitude) + ";" + FormatDouble(this.Longitude);
        }

        private static string FormatDouble(double value)
        {
            return value.ToString("0.######", CultureInfo.InvariantCulture);
        }
    }
}
