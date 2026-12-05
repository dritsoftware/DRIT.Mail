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
        ///     Gets or sets the TLS mode. Default is <see cref="ImapSslMode.Auto"/>: TLS when the server offers it,
        ///     otherwise plain, which a man in the middle can bring about by removing STARTTLS from the reply of the
        ///     server. Use <see cref="ImapSslMode.StartTls"/> or <see cref="ImapSslMode.ImplicitTls"/> (or
        ///     <see cref="RequireEncryption"/>) when the connection must be encrypted.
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
        ///     Gets or sets the TLS protocol versions that the handshake (implicit TLS and STARTTLS) may use. The default,
        ///     <see cref="System.Security.Authentication.SslProtocols.None"/>, lets the operating system choose (on .NET
        ///     Framework 4.7 and later); set for example <c>SslProtocols.Tls12 | SslProtocols.Tls13</c> to refuse older
        ///     versions. A server that supports none of them makes the connection fail.
        /// </summary>
        public System.Security.Authentication.SslProtocols SslProtocols { get; set; } = System.Security.Authentication.SslProtocols.None;

        /// <summary>
        ///     Gets or sets a value indicating whether the handshake checks whether the certificate of the server is revoked
        ///     (CRL or OCSP, through the network). The default is <c>false</c>: when the revocation server cannot be
        ///     reached the platform reports the certificate as not valid, and the connection would fail for a reason the
        ///     server cannot fix. A <see cref="CertificateValidationCallback"/> sees the result in its chain.
        /// </summary>
        public bool CheckCertificateRevocation { get; set; }

        /// <summary>
        ///     Gets or sets the client certificates that the handshake may present to a server that asks for one, or null
        ///     for none.
        /// </summary>
        public System.Security.Cryptography.X509Certificates.X509CertificateCollection? ClientCertificates { get; set; }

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
        ///     Gets or sets a value indicating whether the connection must be encrypted. Default is false. When it is
        ///     true and the connection is still plain after the TLS negotiation (the server does not offer STARTTLS, or
        ///     a man in the middle removed it), <c>Connect</c> throws and nothing is sent or read, and plain-text
        ///     mechanisms are refused. This is the setting that makes <see cref="ImapSslMode.Auto"/> safe against a
        ///     downgrade; without it only the passwords and tokens are protected
        ///     (see <see cref="AllowInsecureAuthentication"/>).
        /// </summary>
        public bool RequireEncryption { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether a password (LOGIN, PLAIN) or an OAuth 2.0 token may be sent over a
        ///     connection that is not encrypted. Default is false: authentication then fails with an
        ///     <see cref="ImapAuthenticationException"/> instead of sending the secret in clear text (a server, or a man
        ///     in the middle that removes STARTTLS from the reply, can make the connection stay plain). CRAM-MD5 is not
        ///     affected.
        /// </summary>
        public bool AllowInsecureAuthentication { get; set; }

        /// <summary>
        ///     Gets or sets the longest line that is accepted from the server, in bytes. Default is 16 MiB.
        /// </summary>
        public int MaxLineLength { get; set; } = 16 * 1024 * 1024;

        /// <summary>
        ///     Gets or sets the largest literal (a message, a part) that is accepted from the server, in bytes.
        ///     Default is 512 MiB. A larger one is an <see cref="ImapProtocolException"/>.
        /// </summary>
        public long MaxLiteralSize { get; set; } = 512L * 1024 * 1024;

        /// <summary>
        ///     Gets or sets the interval at which IDLE is ended with <c>DONE</c> and issued again to keep the
        ///     connection alive (RFC 2177: a server may drop a client that is silent for 30 minutes). Default is 3 minutes.
        ///     While IDLE lasts, a read waits for the server for this interval plus <see cref="Timeout"/>. Zero or less
        ///     turns the keepalive off, and then a read waits without a limit.
        /// </summary>
        public TimeSpan IdleKeepaliveInterval { get; set; } = TimeSpan.FromMinutes(3);

        /// <summary>
        ///     Gets or sets how many times in a row the server may end IDLE by itself (not because of the keepalive or
        ///     of a stop) before the session gives up with an error. Default is 10.
        /// </summary>
        public int IdleReissueLimit { get; set; } = 10;
    }
}