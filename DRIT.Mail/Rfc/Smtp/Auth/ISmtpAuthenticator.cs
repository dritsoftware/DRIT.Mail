namespace DRIT.Mail.Rfc.Smtp.Auth
{
    using DRIT.Mail.Rfc.Smtp.Transport;

    /// <summary>
    ///     A SASL authentication mechanism for SMTP (RFC 4954). Each
    ///     implementation performs a single AUTH exchange with the server.
    /// </summary>
    internal interface ISmtpAuthenticator
    {
        /// <summary>
        ///     Gets the SASL mechanism name (e.g. "PLAIN", "LOGIN", "CRAM-MD5",
        ///     "XOAUTH2").
        /// </summary>
        string Mechanism { get; }

        /// <summary>
        ///     Performs the AUTH exchange with the server via the specified
        ///     transport.
        /// </summary>
        /// <param name="transport">The transport to read/write commands.</param>
        /// <param name="credentials">The username/password credentials.</param>
        void Authenticate(ISmtpTransport transport, SmtpCredentials credentials);
    }
}
