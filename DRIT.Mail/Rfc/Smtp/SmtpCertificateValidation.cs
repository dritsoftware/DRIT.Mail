namespace DRIT.Mail.Rfc.Smtp
{
    using System;
    using System.Net.Security;
    using System.Security.Cryptography.X509Certificates;

    /// <summary>
    ///     Provides SSL certificate validation callbacks for use with
    ///     <see cref="SmtpClientOptions.CertificateValidationCallback"/>.
    /// </summary>
    public static class SmtpCertificateValidation
    {
        /// <summary>
        ///     Accepts any certificate, regardless of validity. This callback
        ///     disables all certificate validation and should only be used in
        ///     testing. Never use in production.
        /// </summary>
        /// <returns>Always <c>true</c>.</returns>
        public static bool AcceptAll(
            object sender,
            X509Certificate? certificate,
            X509Chain? chain,
            SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        /// <summary>
        ///     Validates the server certificate chain and hostname. This is the
        ///     production-safe default. It accepts the certificate only when the
        ///     platform has validated both the chain and the hostname match.
        ///     <para>
        ///         When <see cref="SmtpClient"/> calls
        ///         <see cref="SslStream.AuthenticateAsClient(string)"/> with the
        ///         target hostname, the platform already checks that the
        ///         certificate's Subject CN or Subject Alternative Names match
        ///         the specified hostname. If everything passes,
        ///         <paramref name="sslPolicyErrors"/> will be
        ///         <see cref="SslPolicyErrors.None"/>.
        ///     </para>
        /// </summary>
        /// <returns>
        ///     <c>true</c> if <paramref name="sslPolicyErrors"/> is
        ///     <see cref="SslPolicyErrors.None"/>; otherwise <c>false</c>.
        /// </returns>
        public static bool ValidateChainAndHostname(
            object sender,
            X509Certificate? certificate,
            X509Chain? chain,
            SslPolicyErrors sslPolicyErrors)
        {
            if (sslPolicyErrors == SslPolicyErrors.None)
            {
                return true;
            }

            if ((sslPolicyErrors & SslPolicyErrors.RemoteCertificateNotAvailable) != 0)
            {
                return false;
            }

            if ((sslPolicyErrors & SslPolicyErrors.RemoteCertificateNameMismatch) != 0)
            {
                return false;
            }

            if ((sslPolicyErrors & SslPolicyErrors.RemoteCertificateChainErrors) != 0)
            {
                return false;
            }

            return false;
        }
    }
}
