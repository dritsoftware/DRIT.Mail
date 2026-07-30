namespace DRIT.Mail.Rfc.Sasl
{
    using System;

    /// <summary>
    ///     Username and password credentials for SASL authentication.
    ///     Immutable. Used by PLAIN, LOGIN, CRAM-MD5, and other password-based
    ///     SASL mechanisms across SMTP, POP3, and IMAP.
    /// </summary>
    public class SaslCredentials
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SaslCredentials"/> class.
        /// </summary>
        /// <param name="userName">The authentication user name.</param>
        /// <param name="password">The authentication password.</param>
        public SaslCredentials(string userName, string password)
        {
            this.UserName = userName ?? throw new ArgumentNullException(nameof(userName));
            this.Password = password ?? throw new ArgumentNullException(nameof(password));
        }

        /// <summary>
        ///     Gets the authentication user name.
        /// </summary>
        public string UserName { get; }

        /// <summary>
        ///     Gets the authentication password.
        /// </summary>
        public string Password { get; }
    }
}