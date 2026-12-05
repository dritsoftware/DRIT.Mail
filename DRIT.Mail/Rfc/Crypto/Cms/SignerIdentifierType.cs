namespace DRIT.Mail.Rfc.Crypto.Cms
{
    /// <summary>
    ///     Identifies the type of a CMS signer or recipient identifier.
    /// </summary>
    public enum SignerIdentifierType
    {
        /// <summary>IssuerAndSerialNumber (RFC 5652 §5.2).</summary>
        IssuerAndSerialNumber,

        /// <summary>SubjectKeyIdentifier (RFC 5652 §5.2, [0] IMPLICIT).</summary>
        SubjectKeyIdentifier,
    }
}
