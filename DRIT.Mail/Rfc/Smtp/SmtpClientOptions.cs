namespace DRIT.Mail.Rfc.Smtp
{
    using System;
    using System.Net.Security;

    using DRIT.Mail.Rfc.Smtp.Auth;

    /// <summary>
    ///     Configuration for <see cref="SmtpClient"/>. Mutable during
    ///     construction; set all properties before calling
    ///     <see cref="SmtpClient.Connect"/>.
    /// </summary>
    public sealed class SmtpClientOptions
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpClientOptions"/> class.
        /// </summary>
        /// <param name="host">The SMTP server hostname.</param>
        /// <param name="port">The SMTP server port (25, 587, or 465).</param>
        public SmtpClientOptions(string host, int port)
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
        ///     Gets the SMTP server hostname.
        /// </summary>
        public string Host { get; }

        /// <summary>
        ///     Gets the SMTP server port.
        /// </summary>
        public int Port { get; }

        /// <summary>
        ///     Gets or sets the timeout for connect, read, and write operations.
        ///     Default is 30 seconds.
        /// </summary>
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        ///     Gets or sets the client domain name sent in the EHLO/HELO greeting.
        ///     If null, <see cref="Environment.MachineName"/> is used.
        /// </summary>
        public string? ClientDomain { get; set; }

        /// <summary>
        ///     Gets or sets the TLS mode. Default is <see cref="SmtpSslMode.Auto"/>: TLS when the server offers it,
        ///     otherwise plain, which a man in the middle can bring about by removing STARTTLS from the reply of the
        ///     server. Use <see cref="SmtpSslMode.StartTls"/> or <see cref="SmtpSslMode.ImplicitTls"/> (or
        ///     <see cref="RequireEncryption"/>) when the connection must be encrypted.
        /// </summary>
        public SmtpSslMode SslMode { get; set; } = SmtpSslMode.Auto;

        /// <summary>
        ///     Gets or sets the credentials for SMTP authentication, or null to
        ///     skip authentication.
        /// </summary>
        public SmtpCredentials? Credentials { get; set; }

        /// <summary>
        ///     Gets or sets the OAuth 2.0 access token for XOAUTH2
        ///     authentication, or null to use password-based credentials.
        ///     When set, this takes precedence over
        ///     <see cref="Credentials"/> for mechanism selection.
        /// </summary>
        public SmtpOAuth2Token? OAuth2Token { get; set; }

        /// <summary>
        ///     Gets or sets the preferred authentication mechanism. Default is
        ///     <see cref="SmtpAuthenticationMechanism.Auto"/>.
        /// </summary>
        public SmtpAuthenticationMechanism PreferredAuth { get; set; } = SmtpAuthenticationMechanism.Auto;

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
        ///     Gets or sets a value indicating whether <see cref="SmtpClient.Send"/>
        ///     should automatically connect if not already connected. Default is true.
        /// </summary>
        public bool AutoConnect { get; set; } = true;

        /// <summary>
        ///     Gets or sets a value indicating whether <see cref="SmtpClient.Connect"/>
        ///     should automatically authenticate after connecting. Default is true.
        /// </summary>
        public bool AutoAuthenticate { get; set; } = true;

        /// <summary>
        ///     Gets or sets a value indicating whether to use pipelining when the
        ///     server supports it. Default is true.
        /// </summary>
        public bool UsePipelining { get; set; } = true;

        /// <summary>
        ///     Gets or sets a value indicating whether the connection must be encrypted. Default is false. When it is
        ///     true and the connection is still plain after the TLS negotiation (the server does not offer STARTTLS, or
        ///     a man in the middle removed it), <c>Connect</c> throws and nothing is sent or read, and plain-text
        ///     mechanisms are refused. This is the setting that makes <see cref="SmtpSslMode.Auto"/> safe against a
        ///     downgrade; without it only the passwords and tokens are protected
        ///     (see <see cref="AllowInsecureAuthentication"/>).
        /// </summary>
        public bool RequireEncryption { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether a password (PLAIN, LOGIN) or an OAuth 2.0 token may be sent over a
        ///     connection that is not encrypted. Default is false: authentication then fails with an
        ///     <see cref="SmtpAuthenticationException"/> instead of sending the secret in clear text (a server, or a
        ///     man in the middle that removes STARTTLS from the reply, can make the connection stay plain).
        ///     Challenge-response mechanisms (CRAM-MD5) are not affected.
        /// </summary>
        public bool AllowInsecureAuthentication { get; set; }

        /// <summary>
        ///     Gets or sets the longest line that is accepted from the server, in bytes. Default is 16 MiB.
        ///     A longer line is a <see cref="SmtpException"/>.
        /// </summary>
        public int MaxLineLength { get; set; } = 16 * 1024 * 1024;

        /// <summary>
        ///     Gets or sets the maximum number of recipients per message.
        /// Default is 100.
        /// </summary>
        public int MaxRecipientsPerMessage { get; set; } = 100;
    }
}
