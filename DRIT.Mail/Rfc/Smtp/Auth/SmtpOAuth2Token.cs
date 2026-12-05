namespace DRIT.Mail.Rfc.Smtp.Auth
{
    /// <summary>
    ///     An OAuth 2.0 access token for SMTP authentication via the XOAUTH2
    ///     SASL mechanism. A type-forward subclass of
    ///     <see cref="DRIT.Mail.Rfc.Sasl.SaslOAuth2Token"/>. Existing SMTP
    ///     code and tests reference <see cref="SmtpOAuth2Token"/> unchanged;
    ///     the shared <c>SaslOAuth2Token</c> is used by POP3 and IMAP.
    /// </summary>
    public sealed class SmtpOAuth2Token : DRIT.Mail.Rfc.Sasl.SaslOAuth2Token
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpOAuth2Token"/> class.
        /// </summary>
        /// <param name="userName">
        ///     The user name (email address) associated with the token.
        /// </param>
        /// <param name="accessToken">The OAuth 2.0 access token.</param>
        public SmtpOAuth2Token(string userName, string accessToken)
            : base(userName, accessToken)
        {
        }
    }
}
