namespace DRIT.Mail.Rfc.Smtp
{
    /// <summary>
    ///     SASL authentication mechanisms supported by the SMTP client (RFC 4954).
    /// </summary>
    public enum SmtpAuthenticationMechanism
    {
        /// <summary>
        ///     Automatically select the strongest mechanism advertised by the
        ///     server that is compatible with the supplied credentials.
        /// </summary>
        Auto,

        /// <summary>
        ///     SASL PLAIN (RFC 4616). Sends credentials base64-encoded in a
        ///     single round-trip. Must only be used over an encrypted connection.
        /// </summary>
        Plain,

        /// <summary>
        ///     SASL LOGIN (de-facto standard). Two-step challenge-response for
        ///     username and password. Must only be used over an encrypted connection.
        /// </summary>
        Login,

        /// <summary>
        ///     SASL CRAM-MD5 (RFC 2195). Challenge-response HMAC-MD5.
        /// </summary>
        CramMd5,

        /// <summary>
        ///     XOAUTH2 (OAuth 2.0 access token). Used by Gmail and Office 365.
        /// </summary>
        XOAuth2,
    }
}
