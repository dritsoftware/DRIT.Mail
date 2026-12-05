namespace DRIT.Mail.Rfc.Crypto.X509
{
    /// <summary>
    ///     Common X.500 attribute type OIDs (RFC 5280 §4.1.2.4).
    /// </summary>
    public static class X509NameOids
    {
        /// <summary>commonName (2.5.4.3).</summary>
        public const string CommonName = "2.5.4.3";

        /// <summary>surname (2.5.4.4).</summary>
        public const string Surname = "2.5.4.4";

        /// <summary>serialNumber (2.5.4.5).</summary>
        public const string SerialNumber = "2.5.4.5";

        /// <summary>countryName (2.5.4.6).</summary>
        public const string Country = "2.5.4.6";

        /// <summary>localityName (2.5.4.7).</summary>
        public const string Locality = "2.5.4.7";

        /// <summary>stateOrProvinceName (2.5.4.8).</summary>
        public const string State = "2.5.4.8";

        /// <summary>organizationName (2.5.4.10).</summary>
        public const string Organization = "2.5.4.10";

        /// <summary>organizationalUnitName (2.5.4.11).</summary>
        public const string OrganizationalUnit = "2.5.4.11";

        /// <summary>title (2.5.4.12).</summary>
        public const string Title = "2.5.4.12";

        /// <summary>emailAddress (1.2.840.113549.1.9.1, pkcs9 emailAddress).</summary>
        public const string EmailAddress = "1.2.840.113549.1.9.1";

        /// <summary>domainComponent (0.9.2342.19200300.100.1.25).</summary>
        public const string DomainComponent = "0.9.2342.19200300.100.1.25";

        /// <summary>userID (0.9.2342.19200300.100.1.1).</summary>
        public const string UserId = "0.9.2342.19200300.100.1.1";
    }
}
