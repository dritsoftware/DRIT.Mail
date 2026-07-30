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
        ///     Gets or sets the TLS mode. Default is <see cref="SmtpSslMode.Auto"/>.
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
        ///     Gets or sets a value indicating whether authentication is refused
        ///     over an unencrypted connection. Default is false.
        /// </summary>
        public bool RequireEncryption { get; set; }

        /// <summary>
        ///     Gets or sets the maximum number of recipients per message.
        /// Default is 100.
        /// </summary>
        public int MaxRecipientsPerMessage { get; set; } = 100;
    }
}