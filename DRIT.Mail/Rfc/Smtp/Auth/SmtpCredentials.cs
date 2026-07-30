namespace DRIT.Mail.Rfc.Smtp.Auth
{
    /// <summary>
    ///     Username and password credentials for SMTP authentication.
    ///     A type-forward subclass of <see cref="DRIT.Mail.Rfc.Sasl.SaslCredentials"/>.
    ///     Existing SMTP code and tests reference <see cref="SmtpCredentials"/>
    ///     unchanged; the shared <c>SaslCredentials</c> is used by POP3 and IMAP.
    /// </summary>
    public sealed class SmtpCredentials : DRIT.Mail.Rfc.Sasl.SaslCredentials
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpCredentials"/> class.
        /// </summary>
        /// <param name="userName">The authentication user name.</param>
        /// <param name="password">The authentication password.</param>
        public SmtpCredentials(string userName, string password)
            : base(userName, password)
        {
        }
    }
}