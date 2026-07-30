namespace DRIT.Mail.Rfc.Crypto.Cms
{
    /// <summary>
    ///     Identifies the type of a CMS recipient info.
    /// </summary>
    public enum RecipientInfoType
    {
        /// <summary>KeyTransRecipientInfo (RFC 5652 §6.2.1) — RSA key transport.</summary>
        KeyTransport,

        /// <summary>KeyAgreementRecipientInfo (RFC 5652 §6.2.2).</summary>
        KeyAgreement,

        /// <summary>KEKRecipientInfo (RFC 5652 §6.2.3).</summary>
        Kek,

        /// <summary>PasswordRecipientInfo (RFC 5652 §6.2.4).</summary>
        Password,

        /// <summary>OtherRecipientInfo (RFC 5652 §6.2.5).</summary>
        Other,
    }
}