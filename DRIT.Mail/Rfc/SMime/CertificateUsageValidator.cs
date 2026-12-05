namespace DRIT.Mail.Rfc.SMime
{
    using System;
    using System.Security.Cryptography.X509Certificates;

    using DRIT.Mail.Rfc.Crypto.X509;

    /// <summary>
    ///     Checks that the certificate of a signer may sign mail (RFC 8550 §4.4.2 and §4.4.4): a key usage extension, when
    ///     there is one, has to allow <c>digitalSignature</c> or <c>nonRepudiation</c>, and an extended key usage extension,
    ///     when there is one, has to contain email protection or any purpose. A certificate without these extensions may
    ///     sign.
    /// </summary>
    internal static class CertificateUsageValidator
    {
        internal const string EmailProtectionOid = "1.3.6.1.5.5.7.3.4";

        internal const string AnyExtendedKeyUsageOid = "2.5.29.37.0";

        private const string KeyUsageOid = "2.5.29.15";

        private const string ExtendedKeyUsageOid = "2.5.29.37";

        internal static SMimeSignatureStatus Check(X509CertificateInfo signer, out string? error)
        {
            error = null;
            try
            {
                using (var certificate = new X509Certificate2(signer.RawData))
                {
                    foreach (X509Extension extension in certificate.Extensions)
                    {
                        string? oid = extension.Oid?.Value;
                        if (string.Equals(oid, KeyUsageOid, StringComparison.Ordinal))
                        {
                            var keyUsage = new X509KeyUsageExtension(extension, extension.Critical);
                            if ((keyUsage.KeyUsages & (X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.NonRepudiation)) == 0)
                            {
                                error = "The key usage of the signer certificate (" + keyUsage.KeyUsages + ") does not allow digitalSignature or nonRepudiation.";
                                return SMimeSignatureStatus.CertificateUsageNotAllowed;
                            }
                        }
                        else if (string.Equals(oid, ExtendedKeyUsageOid, StringComparison.Ordinal))
                        {
                            var extendedKeyUsage = new X509EnhancedKeyUsageExtension(extension, extension.Critical);
                            bool allowed = false;
                            foreach (var usage in extendedKeyUsage.EnhancedKeyUsages)
                            {
                                if (string.Equals(usage.Value, EmailProtectionOid, StringComparison.Ordinal)
                                    || string.Equals(usage.Value, AnyExtendedKeyUsageOid, StringComparison.Ordinal))
                                {
                                    allowed = true;
                                    break;
                                }
                            }

                            if (!allowed)
                            {
                                error = "The extended key usage of the signer certificate does not contain email protection (" + EmailProtectionOid + ").";
                                return SMimeSignatureStatus.CertificateUsageNotAllowed;
                            }
                        }
                    }
                }

                return SMimeSignatureStatus.Valid;
            }
            catch (Exception ex)
            {
                // the extensions are read by the platform; one that it cannot read does not allow anything
                error = "The key usage of the signer certificate could not be read: " + ex.Message;
                return SMimeSignatureStatus.CertificateUsageNotAllowed;
            }
        }
    }
}
