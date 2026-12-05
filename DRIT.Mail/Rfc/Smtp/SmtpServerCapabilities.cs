namespace DRIT.Mail.Rfc.Smtp
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;

    /// <summary>
    ///     Extensions advertised by the server in its EHLO response. Immutable.
    ///     Populated by <see cref="Parse"/> from the EHLO reply.
    /// </summary>
    public sealed class SmtpServerCapabilities
    {
        private static readonly SmtpServerCapabilities EmptyInstance = new SmtpServerCapabilities(
            false, false, false, false, false, null, Array.Empty<string>(), string.Empty);

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpServerCapabilities"/> class.
        /// </summary>
        public SmtpServerCapabilities(
            bool supportsPipelining,
            bool supportsStartTls,
            bool supportsEightBitMime,
            bool supportsSmtpUtf8,
            bool supportsEnhancedStatusCodes,
            long? maxMessageSize,
            IReadOnlyCollection<string> authMechanisms,
            string serverName)
        {
            this.SupportsPipelining = supportsPipelining;
            this.SupportsStartTls = supportsStartTls;
            this.SupportsEightBitMime = supportsEightBitMime;
            this.SupportsSmtpUtf8 = supportsSmtpUtf8;
            this.SupportsEnhancedStatusCodes = supportsEnhancedStatusCodes;
            this.MaxMessageSize = maxMessageSize;
            this.AuthMechanisms = authMechanisms ?? Array.Empty<string>();
            this.ServerName = serverName ?? string.Empty;
        }

        /// <summary>
        ///     Gets an empty capabilities instance, used before the EHLO
        ///     response has been received or when the server falls back to HELO.
        /// </summary>
        public static SmtpServerCapabilities Empty => EmptyInstance;

        /// <summary>
        ///     Gets a value indicating whether the server supports the PIPELINING
        ///     extension (RFC 2920).
        /// </summary>
        public bool SupportsPipelining { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports the STARTTLS
        ///     extension (RFC 3207).
        /// </summary>
        public bool SupportsStartTls { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports the 8BITMIME
        ///     extension (RFC 1652).
        /// </summary>
        public bool SupportsEightBitMime { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports the SMTPUTF8
        ///     extension (RFC 6531).
        /// </summary>
        public bool SupportsSmtpUtf8 { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports the
        ///     ENHANCEDSTATUSCODES extension (RFC 3463).
        /// </summary>
        public bool SupportsEnhancedStatusCodes { get; }

        /// <summary>
        ///     Gets the maximum message size in bytes advertised by the server
        ///     (SIZE extension, RFC 1870), or null if the server did not
        ///     advertise a limit.
        /// </summary>
        public long? MaxMessageSize { get; }

        /// <summary>
        ///     Gets the SASL authentication mechanisms advertised by the server
        ///     (AUTH extension, RFC 4954), upper-cased. Empty if the server
        ///     does not advertise AUTH.
        /// </summary>
        public IReadOnlyCollection<string> AuthMechanisms { get; }

        /// <summary>
        ///     Gets the server name extracted from the first line of the EHLO
        ///     response (typically the server's hostname).
        /// </summary>
        public string ServerName { get; }

        /// <summary>
        ///     Parses an EHLO response into an <see cref="SmtpServerCapabilities"/> instance.
        /// </summary>
        /// <param name="ehloResponse">The positive EHLO reply.</param>
        /// <returns>The parsed capabilities.</returns>
        /// <exception cref="ArgumentNullException">
        ///     Thrown if <paramref name="ehloResponse"/> is null.
        /// </exception>
        public static SmtpServerCapabilities Parse(SmtpResponse ehloResponse)
        {
            if (ehloResponse == null)
            {
                throw new ArgumentNullException(nameof(ehloResponse));
            }

            if (ehloResponse.Lines.Count == 0)
            {
                return Empty;
            }

            string serverName = ExtractServerName(ehloResponse.Lines[0]);

            bool pipelining = false;
            bool startTls = false;
            bool eightBitMime = false;
            bool smtpUtf8 = false;
            bool enhancedStatusCodes = false;
            long? maxSize = null;
            var authMechanisms = new List<string>();

            for (int i = 1; i < ehloResponse.Lines.Count; i++)
            {
                string line = ehloResponse.Lines[i];
                string name = line;
                string args = string.Empty;

                int space = line.IndexOf(' ');
                if (space >= 0)
                {
                    name = line.Substring(0, space);
                    args = line.Substring(space + 1).Trim();
                }

                switch (name.ToUpperInvariant())
                {
                    case SmtpExtensionNames.Pipelining:
                        pipelining = true;
                        break;
                    case SmtpExtensionNames.StartTls:
                        startTls = true;
                        break;
                    case SmtpExtensionNames.EightBitMime:
                        eightBitMime = true;
                        break;
                    case SmtpExtensionNames.SmtpUtf8:
                        smtpUtf8 = true;
                        break;
                    case SmtpExtensionNames.EnhancedStatusCodes:
                        enhancedStatusCodes = true;
                        break;
                    case SmtpExtensionNames.Size:
                        if (long.TryParse(args, NumberStyles.Integer, CultureInfo.InvariantCulture, out long size))
                        {
                            maxSize = size;
                        }

                        break;
                    case SmtpExtensionNames.Auth:
                        if (!string.IsNullOrEmpty(args))
                        {
                            string[] mechanisms = args.Split(' ');
                            foreach (string mech in mechanisms)
                            {
                                string trimmed = mech.Trim();
                                if (trimmed.Length > 0)
                                {
                                    authMechanisms.Add(trimmed.ToUpperInvariant());
                                }
                            }
                        }

                        break;
                }
            }

            return new SmtpServerCapabilities(
                pipelining, startTls, eightBitMime, smtpUtf8, enhancedStatusCodes,
                maxSize, authMechanisms, serverName);
        }

        private static string ExtractServerName(string firstLine)
        {
            if (string.IsNullOrEmpty(firstLine))
            {
                return string.Empty;
            }

            int space = firstLine.IndexOf(' ');
            return space >= 0 ? firstLine.Substring(0, space) : firstLine;
        }
    }
}
