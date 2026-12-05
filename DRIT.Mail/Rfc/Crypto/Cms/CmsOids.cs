namespace DRIT.Mail.Rfc.Crypto.Cms
{
    /// <summary>
    ///     CMS content type and algorithm OIDs (RFC 5652, RFC 3370, RFC 3565).
    /// </summary>
    public static class CmsOids
    {
        /// <summary>id-data (1.2.840.113549.1.7.1).</summary>
        public const string Data = "1.2.840.113549.1.7.1";

        /// <summary>id-signedData (1.2.840.113549.1.7.2).</summary>
        public const string SignedData = "1.2.840.113549.1.7.2";

        /// <summary>id-envelopedData (1.2.840.113549.1.7.3).</summary>
        public const string EnvelopedData = "1.2.840.113549.1.7.3";

        /// <summary>rsaEncryption (1.2.840.113549.1.1.1).</summary>
        public const string RsaEncryption = "1.2.840.113549.1.1.1";

        /// <summary>sha256WithRSAEncryption (1.2.840.113549.1.1.11).</summary>
        public const string Sha256WithRsa = "1.2.840.113549.1.1.11";

        /// <summary>sha384WithRSAEncryption (1.2.840.113549.1.1.12).</summary>
        public const string Sha384WithRsa = "1.2.840.113549.1.1.12";

        /// <summary>sha512WithRSAEncryption (1.2.840.113549.1.1.13).</summary>
        public const string Sha512WithRsa = "1.2.840.113549.1.1.13";

        /// <summary>sha1WithRSAEncryption (1.2.840.113549.1.1.5).</summary>
        public const string Sha1WithRsa = "1.2.840.113549.1.1.5";

        /// <summary>id-sha256 (2.16.840.1.101.3.4.2.1).</summary>
        public const string Sha256 = "2.16.840.1.101.3.4.2.1";

        /// <summary>id-sha384 (2.16.840.1.101.3.4.2.2).</summary>
        public const string Sha384 = "2.16.840.1.101.3.4.2.2";

        /// <summary>id-sha512 (2.16.840.1.101.3.4.2.3).</summary>
        public const string Sha512 = "2.16.840.1.101.3.4.2.3";

        /// <summary>id-sha1 (1.3.14.3.2.26).</summary>
        public const string Sha1 = "1.3.14.3.2.26";

        /// <summary>
        ///     Triple DES (EDE3) in CBC mode (des-ede3-cbc).
        /// </summary>
        public const string DesEde3Cbc = "1.2.840.113549.3.7";

        /// <summary>id-aes128-CBC (2.16.840.1.101.3.4.1.2).</summary>
        public const string Aes128Cbc = "2.16.840.1.101.3.4.1.2";

        /// <summary>id-aes192-CBC (2.16.840.1.101.3.4.1.22).</summary>
        public const string Aes192Cbc = "2.16.840.1.101.3.4.1.22";

        /// <summary>id-aes256-CBC (2.16.840.1.101.3.4.1.42).</summary>
        public const string Aes256Cbc = "2.16.840.1.101.3.4.1.42";

        /// <summary>contentType attribute (1.2.840.113549.1.9.3).</summary>
        public const string ContentTypeAttr = "1.2.840.113549.1.9.3";

        /// <summary>messageDigest attribute (1.2.840.113549.1.9.4).</summary>
        public const string MessageDigestAttr = "1.2.840.113549.1.9.4";

        /// <summary>signingTime attribute (1.2.840.113549.1.9.5).</summary>
        public const string SigningTimeAttr = "1.2.840.113549.1.9.5";

        /// <summary>smimeCapabilities attribute (1.2.840.113549.1.9.15).</summary>
        public const string SmimeCapabilitiesAttr = "1.2.840.113549.1.9.15";
    }
}