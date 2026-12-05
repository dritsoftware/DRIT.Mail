namespace DRIT.Mail.Rfc.Smtp.Auth
{
    using System;
    using System.Collections.Generic;

    using DRIT.Mail.Rfc.Sasl;

    /// <summary>
    ///     Selects the appropriate SASL authenticator for SMTP. Delegates
    ///     mechanism selection to the shared
    ///     <see cref="SaslAuthenticatorFactory"/> and creates SMTP-specific
    ///     authenticator instances that use SMTP wire framing.
    /// </summary>
    internal static class SmtpAuthenticatorFactory
    {
        /// <summary>
        ///     Creates an authenticator for the specified mechanism.
        /// </summary>
        /// <param name="mechanism">The SASL mechanism name (upper-cased).</param>
        /// <returns>The authenticator, or null if the mechanism is XOAUTH2
        ///     (which requires an <see cref="SmtpOAuth2Token"/>, not
        ///     <see cref="SmtpCredentials"/>).</returns>
        public static ISmtpAuthenticator? Create(string mechanism)
        {
            switch (mechanism)
            {
                case "PLAIN":
                    return new SmtpPlainAuthenticator();
                case "LOGIN":
                    return new SmtpLoginAuthenticator();
                case "CRAM-MD5":
                    return new SmtpCramMd5Authenticator();
                case "XOAUTH2":
                    return null;
                default:
                    return null;
            }
        }

        /// <summary>
        ///     Selects a mechanism from the server's advertised list based on
        ///     the client's preference. Delegates to
        ///     <see cref="SaslAuthenticatorFactory.Select"/> with an
        ///     <see cref="SmtpAuthenticationException"/> error factory.
        /// </summary>
        public static string Select(
            IReadOnlyCollection<string> serverMechanisms,
            SmtpAuthenticationMechanism preferred,
            bool isEncrypted,
            bool requireEncryption)
        {
            return SaslAuthenticatorFactory.Select(
                serverMechanisms,
                ToSaslMechanism(preferred),
                isEncrypted,
                requireEncryption,
                msg => new SmtpAuthenticationException(msg));
        }

        private static SaslAuthenticationMechanism ToSaslMechanism(
            SmtpAuthenticationMechanism mechanism)
        {
            switch (mechanism)
            {
                case SmtpAuthenticationMechanism.Auto:
                    return SaslAuthenticationMechanism.Auto;
                case SmtpAuthenticationMechanism.Plain:
                    return SaslAuthenticationMechanism.Plain;
                case SmtpAuthenticationMechanism.Login:
                    return SaslAuthenticationMechanism.Login;
                case SmtpAuthenticationMechanism.CramMd5:
                    return SaslAuthenticationMechanism.CramMd5;
                case SmtpAuthenticationMechanism.XOAuth2:
                    return SaslAuthenticationMechanism.XOAuth2;
                default:
                    throw new ArgumentException(
                        "Unknown mechanism: " + mechanism, nameof(mechanism));
            }
        }
    }
}
