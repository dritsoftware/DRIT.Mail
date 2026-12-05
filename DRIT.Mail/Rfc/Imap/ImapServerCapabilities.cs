namespace DRIT.Mail.Rfc.Imap
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     Extensions advertised by the IMAP server in its CAPABILITY response
    ///     (RFC 9051 §6.1.1). Immutable.
    /// </summary>
    public sealed class ImapServerCapabilities
    {
        private static readonly ImapServerCapabilities EmptyInstance =
            new ImapServerCapabilities(
                false, false, false, false, false, false, false, false,
                Array.Empty<string>(), Array.Empty<string>());

        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapServerCapabilities"/> class.
        /// </summary>
        public ImapServerCapabilities(
            bool supportsImap4Rev2,
            bool supportsImap4Rev1,
            bool supportsStartTls,
            bool supportsIdle,
            bool supportsMove,
            bool supportsChildren,
            bool supportsNamespace,
            bool supportsUidPlus,
            IReadOnlyCollection<string> saslMechanisms,
            IReadOnlyCollection<string> all)
        {
            this.SupportsImap4Rev2 = supportsImap4Rev2;
            this.SupportsImap4Rev1 = supportsImap4Rev1;
            this.SupportsStartTls = supportsStartTls;
            this.SupportsIdle = supportsIdle;
            this.SupportsMove = supportsMove;
            this.SupportsChildren = supportsChildren;
            this.SupportsNamespace = supportsNamespace;
            this.SupportsUidPlus = supportsUidPlus;
            this.SaslMechanisms = saslMechanisms ?? Array.Empty<string>();
            this.All = all ?? Array.Empty<string>();
        }

        /// <summary>
        ///     Gets an empty capabilities instance, used before the CAPABILITY
        ///     response has been received.
        /// </summary>
        public static ImapServerCapabilities Empty => EmptyInstance;

        /// <summary>
        ///     Gets a value indicating whether the server supports IMAP4rev2
        ///     (RFC 9051).
        /// </summary>
        public bool SupportsImap4Rev2 { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports IMAP4rev1
        ///     (RFC 3501).
        /// </summary>
        public bool SupportsImap4Rev1 { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports the STARTTLS
        ///     extension (RFC 9051 §6.2.1).
        /// </summary>
        public bool SupportsStartTls { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports the IDLE
        ///     extension (RFC 2177).
        /// </summary>
        public bool SupportsIdle { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports the MOVE
        ///     extension (RFC 6851).
        /// </summary>
        public bool SupportsMove { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports the CHILDREN
        ///     extension (RFC 3348).
        /// </summary>
        public bool SupportsChildren { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports the NAMESPACE
        ///     extension (RFC 2342).
        /// </summary>
        public bool SupportsNamespace { get; }

        /// <summary>
        ///     Gets a value indicating whether the server supports the UIDPLUS
        ///     extension (RFC 4315).
        /// </summary>
        public bool SupportsUidPlus { get; }

        /// <summary>
        ///     Gets the SASL authentication mechanisms advertised by the server
        ///     (<c>AUTH=</c> capability tokens), upper-cased.
        /// </summary>
        public IReadOnlyCollection<string> SaslMechanisms { get; }

        /// <summary>
        ///     Gets all raw capability tokens advertised by the server.
        /// </summary>
        public IReadOnlyCollection<string> All { get; }

        /// <summary>
        ///     Parses a CAPABILITY untagged response line into an
        ///     <see cref="ImapServerCapabilities"/> instance.
        /// </summary>
        /// <param name="capabilityText">
        ///     The text after <c>* CAPABILITY</c> in the response line.
        /// </param>
        /// <returns>The parsed capabilities.</returns>
        public static ImapServerCapabilities Parse(string capabilityText)
        {
            if (string.IsNullOrEmpty(capabilityText))
            {
                return Empty;
            }

            string[] tokens = capabilityText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            bool imap4rev2 = false;
            bool imap4rev1 = false;
            bool startTls = false;
            bool idle = false;
            bool move = false;
            bool children = false;
            bool ns = false;
            bool uidPlus = false;
            var mechanisms = new List<string>();
            var all = new List<string>();

            for (int i = 0; i < tokens.Length; i++)
            {
                string token = tokens[i];
                string upper = token.ToUpperInvariant();
                all.Add(upper);

                switch (upper)
                {
                    case "IMAP4REV2":
                        imap4rev2 = true;
                        break;
                    case "IMAP4REV1":
                        imap4rev1 = true;
                        break;
                    case "STARTTLS":
                        startTls = true;
                        break;
                    case "IDLE":
                        idle = true;
                        break;
                    case "MOVE":
                        move = true;
                        break;
                    case "CHILDREN":
                        children = true;
                        break;
                    case "NAMESPACE":
                        ns = true;
                        break;
                    case "UIDPLUS":
                        uidPlus = true;
                        break;
                    default:
                        if (upper.StartsWith("AUTH=", StringComparison.Ordinal))
                        {
                            string mech = upper.Substring(5);
                            mechanisms.Add(mech);
                        }

                        break;
                }
            }

            return new ImapServerCapabilities(
                imap4rev2, imap4rev1, startTls, idle, move, children, ns, uidPlus,
                mechanisms, all);
        }
    }
}
