namespace DRIT.Mail.Rfc.Sasl
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    ///     Selects the appropriate SASL mechanism based on the server's
    ///     advertised mechanisms, the client's preferred mechanism, and the
    ///     encryption guard. Protocol-agnostic — SMTP, POP3, and IMAP each
    ///     call <see cref="Select"/> with their own exception factory so the
    ///     thrown exception matches the protocol's exception hierarchy.
    /// </summary>
    internal static class SaslAuthenticatorFactory
    {
        /// <summary>
        ///     The preference order for automatic mechanism selection, from
        ///     strongest to weakest. Filtered by what the server advertises
        ///     and the encryption guard.
        /// </summary>
        private static readonly string[] AutoPreference =
        {
            "XOAUTH2",
            "CRAM-MD5",
            "PLAIN",
            "LOGIN",
        };

        /// <summary>
        ///     Mechanisms that transmit credentials in a form vulnerable to
        ///     passive interception. These must not be used over an
        ///     unencrypted connection when <c>requireEncryption</c> is set.
        /// </summary>
        private static readonly HashSet<string> PlaintextMechanisms =
            new HashSet<string> { "PLAIN", "LOGIN" };

        /// <summary>
        ///     Selects a mechanism from the server's advertised list based on
        ///     the client's preference.
        /// </summary>
        /// <param name="serverMechanisms">
        ///     The mechanisms advertised by the server (upper-cased).
        /// </param>
        /// <param name="isEncrypted">
        ///     Whether the connection is encrypted.
        /// </param>
        /// <param name="requireEncryption">
        ///     Whether plaintext mechanisms are refused over unencrypted
        ///     connections.
        /// </param>
        /// <param name="errorFactory">
        ///     A function that creates a protocol-specific exception from an
        ///     error message. Used so SMTP throws
        ///     <c>SmtpAuthenticationException</c>, POP3 throws
        ///     <c>Pop3AuthenticationException</c>, etc.
        /// </param>
        /// <returns>The selected mechanism name (upper-cased).</returns>
        /// <param name="preferred">Specifies the preferred value.</param>
        public static string Select(
            IReadOnlyCollection<string> serverMechanisms,
            SaslAuthenticationMechanism preferred,
            bool isEncrypted,
            bool requireEncryption,
            Func<string, Exception> errorFactory)
        {
            if (errorFactory == null)
            {
                throw new ArgumentNullException(nameof(errorFactory));
            }

            if (serverMechanisms == null || serverMechanisms.Count == 0)
            {
                throw errorFactory(
                    "The server does not advertise any authentication mechanisms.");
            }

            if (preferred != SaslAuthenticationMechanism.Auto)
            {
                string preferredName = GetMechanismName(preferred);
                if (!serverMechanisms.Contains(preferredName))
                {
                    throw errorFactory(
                        $"The server does not advertise the requested mechanism '{preferredName}'.");
                }

                CheckEncryptionGuard(preferredName, isEncrypted, requireEncryption, errorFactory);
                return preferredName;
            }

            foreach (string mech in AutoPreference)
            {
                if (serverMechanisms.Contains(mech))
                {
                    CheckEncryptionGuard(mech, isEncrypted, requireEncryption, errorFactory);
                    return mech;
                }
            }

            throw errorFactory(
                "No common authentication mechanism. Server offers: " +
                string.Join(", ", serverMechanisms) + ".");
        }

        private static void CheckEncryptionGuard(
            string mechanism,
            bool isEncrypted,
            bool requireEncryption,
            Func<string, Exception> errorFactory)
        {
            if (requireEncryption && !isEncrypted && PlaintextMechanisms.Contains(mechanism))
            {
                throw errorFactory(
                    $"Mechanism '{mechanism}' transmits credentials in cleartext and " +
                    "cannot be used over an unencrypted connection (RequireEncryption is set, or AllowInsecureAuthentication is not).");
            }
        }

        private static string GetMechanismName(SaslAuthenticationMechanism mechanism)
        {
            switch (mechanism)
            {
                case SaslAuthenticationMechanism.Plain:
                    return "PLAIN";
                case SaslAuthenticationMechanism.Login:
                    return "LOGIN";
                case SaslAuthenticationMechanism.CramMd5:
                    return "CRAM-MD5";
                case SaslAuthenticationMechanism.XOAuth2:
                    return "XOAUTH2";
                default:
                    throw new ArgumentException(
                        "Unknown mechanism: " + mechanism, nameof(mechanism));
            }
        }
    }
}
