namespace DRIT.Mail.Rfc.Pop3
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     Extensions advertised by the POP3 server in its CAPA response
    ///     (RFC 2449). Immutable.
    /// </summary>
    public sealed class Pop3ServerCapabilities
    {
        private static readonly Pop3ServerCapabilities EmptyInstance =
            new Pop3ServerCapabilities(false, false, false, false, Array.Empty<string>(), null);

        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3ServerCapabilities"/> class.
        /// </summary>
        public Pop3ServerCapabilities(
            bool supportsStls,
            bool supportsUidl,
            bool supportsTop,
            bool supportsSasl,
            IReadOnlyCollection<string> saslMechanisms,
            string? implementation)
        {
            this.SupportsStls = supportsStls;
            this.SupportsUidl = supportsUidl;
            this.SupportsTop = supportsTop;
            this.SupportsSasl = supportsSasl;
            this.SaslMechanisms = saslMechanisms ?? Array.Empty<string>();
            this.Implementation = implementation;
        }

        /// <summary>
        ///     Gets an empty capabilities instance, used before the CAPA
        ///     response has been received.
        /// </summary>
        public static Pop3ServerCapabilities Empty => EmptyInstance;

        /// <summary>
        ///     Gets a value indicating whether the server supports the STLS
        ///     extension (RFC 2595).
        /// </summary>
        public bool SupportsStls { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports the UIDL
        ///     extension (RFC 1939 §7).
        /// </summary>
        public bool SupportsUidl { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports the TOP
        ///     extension (RFC 1939 §6).
        /// </summary>
        public bool SupportsTop { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports the SASL
        ///     AUTH extension (RFC 5034).
        /// </summary>
        public bool SupportsSasl { get; }

        /// <summary>
        ///     Gets the SASL authentication mechanisms advertised by the server
        ///     (AUTH extension, RFC 5034), upper-cased. Empty if the server
        ///     does not advertise SASL.
        /// </summary>
        public IReadOnlyCollection<string> SaslMechanisms { get; }

        /// <summary>
        ///     Gets the server implementation string from the CAPA response,
        ///     or null if not advertised.
        /// </summary>
        public string? Implementation { get; }

        /// <summary>
        ///     Parses a CAPA response body into a
        ///     <see cref="Pop3ServerCapabilities"/> instance.
        /// </summary>
        /// <param name="bodyLines">
        ///     The de-dot-stuffed body lines of the CAPA response.
        /// </param>
        /// <returns>The parsed capabilities.</returns>
        public static Pop3ServerCapabilities Parse(IReadOnlyList<string> bodyLines)
        {
            if (bodyLines == null || bodyLines.Count == 0)
            {
                return Empty;
            }

            bool stls = false;
            bool uidl = false;
            bool top = false;
            bool sasl = false;
            var mechanisms = new List<string>();
            string? implementation = null;

            for (int i = 0; i < bodyLines.Count; i++)
            {
                string line = bodyLines[i];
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
                    case "STLS":
                        stls = true;
                        break;
                    case "UIDL":
                        uidl = true;
                        break;
                    case "TOP":
                        top = true;
                        break;
                    case "SASL":
                        sasl = true;
                        if (!string.IsNullOrEmpty(args))
                        {
                            string[] parts = args.Split(' ');
                            foreach (string part in parts)
                            {
                                string trimmed = part.Trim();
                                if (trimmed.Length > 0)
                                {
                                    mechanisms.Add(trimmed.ToUpperInvariant());
                                }
                            }
                        }

                        break;
                    case "IMPLEMENTATION":
                        implementation = args;
                        break;
                }
            }

            return new Pop3ServerCapabilities(stls, uidl, top, sasl, mechanisms, implementation);
        }
    }
}
