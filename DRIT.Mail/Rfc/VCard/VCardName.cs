namespace DRIT.Mail.Rfc.VCard
{
    /// <summary>
    ///     A structured name, the value of the <c>N</c> property (RFC 6350 §6.2.2,
    ///     RFC 2426 §3.1.1). The components are separated by semicolons in the serialized
    ///     form: <c>FamilyName;GivenName;AdditionalNames;HonorificPrefixes;HonorificSuffixes</c>.
    /// </summary>
    public sealed class VCardName
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="VCardName"/> class.
        /// </summary>
        /// <param name="familyName">The family (last) name, or null if not specified.</param>
        /// <param name="givenName">The given (first) name, or null if not specified.</param>
        /// <param name="additionalNames">Additional (middle) names, or null if not specified.</param>
        /// <param name="honorificPrefixes">Honorific prefixes (e.g. <c>Dr.</c>), or null if not specified.</param>
        /// <param name="honorificSuffixes">Honorific suffixes (e.g. <c>Jr.</c>), or null if not specified.</param>
        public VCardName(
            string? familyName,
            string? givenName,
            string? additionalNames,
            string? honorificPrefixes,
            string? honorificSuffixes)
        {
            this.FamilyName = familyName;
            this.GivenName = givenName;
            this.AdditionalNames = additionalNames;
            this.HonorificPrefixes = honorificPrefixes;
            this.HonorificSuffixes = honorificSuffixes;
        }

        /// <summary>
        ///     Gets the family (last) name, or null if not specified.
        /// </summary>
        public string? FamilyName { get; }

        /// <summary>
        ///     Gets the given (first) name, or null if not specified.
        /// </summary>
        public string? GivenName { get; }

        /// <summary>
        ///     Gets the additional (middle) names, or null if not specified.
        /// </summary>
        public string? AdditionalNames { get; }

        /// <summary>
        ///     Gets the honorific prefixes (e.g. <c>Dr.</c>), or null if not specified.
        /// </summary>
        public string? HonorificPrefixes { get; }

        /// <summary>
        ///     Gets the honorific suffixes (e.g. <c>Jr.</c>), or null if not specified.
        /// </summary>
        public string? HonorificSuffixes { get; }

        /// <summary>
        /// The ToString method.
        /// </summary>
        public override string ToString()
        {
            return this.FamilyName + ", " + this.GivenName;
        }
    }
}
