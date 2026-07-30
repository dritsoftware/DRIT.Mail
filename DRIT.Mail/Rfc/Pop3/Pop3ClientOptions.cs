namespace DRIT.Mail.Rfc.Pop3
{
    using System;
    using System.Net.Security;

    using DRIT.Mail.Rfc.Sasl;

    /// <summary>
    ///     Configuration for <see cref="Pop3Client"/>. Mutable during
    ///     construction; set all properties before calling
    ///     <see cref="Pop3Client.Connect"/>.
    /// </summary>
    public sealed class Pop3ClientOptions
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3ClientOptions"/> class.
        /// </summary>
        /// <param name="host">The POP3 server hostname.</param>
        /// <param name="port">The POP3 server port (110, 995).</param>
        public Pop3ClientOptions(string host, int port)
        {
            if (string.IsNullOrEmpty(host))
            {
                throw new ArgumentNullException(nameof(host));
            }

            if (port < 1 || port > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(port), "Port must be between 1 and 65535.");
            }

            this.Host = host;
            this.Port = port;
        }

        /// <summary>
        ///     Gets the POP3 server hostname.
        /// </summary>
        public string Host { get; }

        /// <summary>
        ///     Gets the POP3 server port.
        /// </summary>
        public int Port { get; }

        /// <summary>
        ///     Gets or sets the timeout for connect, read, and write operations.
        ///     Default is 30 seconds.
        /// </summary>
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        ///     Gets or sets the TLS mode. Default is <see cref="Pop3SslMode.Auto"/>.
        /// </summary>
        public Pop3SslMode SslMode { get; set; } = Pop3SslMode.Auto;

        /// <summary>
        ///     Gets or sets the credentials for POP3 authentication, or null to
        ///     skip authentication.
        /// </summary>
        public SaslCredentials? Credentials { get; set; }

        /// <summary>
        ///     Gets or sets the OAuth 2.0 access token for XOAUTH2
        ///     authentication, or null to use password-based credentials.
        ///     When set, this takes precedence over
        ///     <see cref="Credentials"/> for mechanism selection.
        /// </summary>
        public SaslOAuth2Token? OAuth2Token { get; set; }

        /// <summary>
        ///     Gets or sets the preferred authentication mechanism. Default is
        ///     <see cref="SaslAuthenticationMechanism.Auto"/>.
        /// </summary>
        public SaslAuthenticationMechanism PreferredAuth { get; set; } = SaslAuthenticationMechanism.Auto;

        /// <summary>
        ///     Gets or sets a custom SSL certificate validation callback, or null
        ///     to use the platform default chain validation.
        /// </summary>
        public RemoteCertificateValidationCallback? CertificateValidationCallback { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether <see cref="Pop3Client"/>
        ///     should automatically connect if not already connected. Default is true.
        /// </summary>
        public bool AutoConnect { get; set; } = true;

        /// <summary>
        ///     Gets or sets a value indicating whether <see cref="Pop3Client.Connect"/>
        ///     should automatically authenticate after connecting. Default is true.
        /// </summary>
        public bool AutoAuthenticate { get; set; } = true;

        /// <summary>
        ///     Gets or sets a value indicating whether to prefer APOP
        ///     authentication over USER/PASS when the server supports it.
        ///     Default is true.
        /// </summary>
        public bool UseApop { get; set; } = true;

        /// <summary>
        ///     Gets or sets a value indicating whether authentication is refused
        ///     over an unencrypted connection. Default is false.
        /// </summary>
        public bool RequireEncryption { get; set; }
    }
}