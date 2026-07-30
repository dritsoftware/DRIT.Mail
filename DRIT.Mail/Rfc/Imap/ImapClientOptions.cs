namespace DRIT.Mail.Rfc.Imap
{
    using System;
    using System.Net.Security;

    using DRIT.Mail.Rfc.Sasl;

    /// <summary>
    ///     Configuration for <see cref="ImapClient"/>. Mutable during
    ///     construction; set all properties before calling
    ///     <see cref="ImapClient.Connect"/>.
    /// </summary>
    public sealed class ImapClientOptions
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapClientOptions"/> class.
        /// </summary>
        /// <param name="host">The IMAP server hostname.</param>
        /// <param name="port">The IMAP server port (143, 993).</param>
        public ImapClientOptions(string host, int port)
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
        ///     Gets the IMAP server hostname.
        /// </summary>
        public string Host { get; }

        /// <summary>
        ///     Gets the IMAP server port.
        /// </summary>
        public int Port { get; }

        /// <summary>
        ///     Gets or sets the timeout for connect, read, and write operations.
        ///     Default is 30 seconds.
        /// </summary>
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        ///     Gets or sets the TLS mode. Default is <see cref="ImapSslMode.Auto"/>.
        /// </summary>
        public ImapSslMode SslMode { get; set; } = ImapSslMode.Auto;

        /// <summary>
        ///     Gets or sets the credentials for IMAP authentication, or null to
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
        ///     Gets or sets a value indicating whether <see cref="ImapClient"/>
        ///     should automatically connect if not already connected. Default is true.
        /// </summary>
        public bool AutoConnect { get; set; } = true;

        /// <summary>
        ///     Gets or sets a value indicating whether
        ///     <see cref="ImapClient.Connect"/> should automatically authenticate
        ///     after connecting. Default is true.
        /// </summary>
        public bool AutoAuthenticate { get; set; } = true;

        /// <summary>
        ///     Gets or sets a value indicating whether authentication is refused
        ///     over an unencrypted connection. Default is false.
        /// </summary>
        public bool RequireEncryption { get; set; }

        /// <summary>
        ///     Gets or sets the interval at which IDLE is re-issued to keep the
        ///     connection alive (RFC 2177). Default is 3 minutes. Used by
        ///     <c>ImapIdleSession</c> in a future phase.
        /// </summary>
        public TimeSpan IdleKeepaliveInterval { get; set; } = TimeSpan.FromMinutes(3);

        /// <summary>
        ///     Gets or sets the maximum number of times IDLE is re-issued before
        ///     giving up. Used by <c>ImapIdleSession</c> in a future phase.
        /// </summary>
        public int IdleReissueLimit { get; set; } = 10;
    }
}