namespace DRIT.Mail.Rfc.SMime
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Cryptography.X509Certificates;

    using DRIT.Mail.Rfc.Crypto.X509;

    /// <summary>
    ///     Checks that the certificate of a signer leads to a trusted root (RFC 5280 path validation by the platform).
    /// </summary>
    internal static class CertificateChainValidator
    {
        internal static SMimeSignatureStatus Check(
            X509CertificateInfo signer,
            IEnumerable<byte[]> embeddedCertificates,
            SMimeVerifierOptions options,
            out string? error)
        {
            error = null;
            bool customRoots = options.TrustedRoots != null && options.TrustedRoots.Count > 0;
            var roots = new List<X509Certificate2>();
            var extra = new List<X509Certificate2>();
            try
            {
                if (customRoots)
                {
                    foreach (byte[] root in options.TrustedRoots!)
                    {
                        roots.Add(new X509Certificate2(root));
                    }
                }

                foreach (byte[] der in embeddedCertificates)
                {
                    try
                    {
                        extra.Add(new X509Certificate2(der));
                    }
                    catch (Exception)
                    {
                        // a certificate that cannot be read is not an intermediate
                    }
                }

                using (var leaf = new X509Certificate2(signer.RawData))
                using (var chain = new X509Chain())
                {
                    chain.ChainPolicy.RevocationMode = options.RevocationMode;
                    chain.ChainPolicy.RevocationFlag = X509RevocationFlag.ExcludeRoot;
                    DateTime time = options.VerificationTime ?? DateTime.UtcNow;
                    chain.ChainPolicy.VerificationTime = time.Kind == DateTimeKind.Utc ? time.ToLocalTime() : time;
                    foreach (X509Certificate2 certificate in extra.Concat(roots))
                    {
                        chain.ChainPolicy.ExtraStore.Add(certificate);
                    }

                    if (options.CheckCertificateUsage)
                    {
                        // an intermediate whose extended key usage leaves out email protection limits the signer too
                        chain.ChainPolicy.ApplicationPolicy.Add(new System.Security.Cryptography.Oid(CertificateUsageValidator.EmailProtectionOid));
                    }

                    if (customRoots)
                    {
                        // the roots are decided here, by the list, and not by the store of the system
                        chain.ChainPolicy.VerificationFlags |= X509VerificationFlags.AllowUnknownCertificateAuthority;
                    }

                    chain.Build(leaf);

                    foreach (X509ChainStatus status in chain.ChainStatus)
                    {
                        if (customRoots && (status.Status == X509ChainStatusFlags.UntrustedRoot || status.Status == X509ChainStatusFlags.PartialChain))
                        {
                            continue;
                        }

                        error = "The certificate chain of the signer is not valid: " + status.Status + " (" + (status.StatusInformation ?? string.Empty).Trim() + ").";
                        switch (status.Status)
                        {
                            case X509ChainStatusFlags.Revoked:
                                return SMimeSignatureStatus.CertificateRevoked;
                            case X509ChainStatusFlags.NotTimeValid:
                                return SMimeSignatureStatus.CertificateExpired;
                            case X509ChainStatusFlags.NotValidForUsage:
                                return SMimeSignatureStatus.CertificateUsageNotAllowed;
                            default:
                                return SMimeSignatureStatus.UntrustedCertificate;
                        }
                    }

                    if (customRoots)
                    {
                        X509Certificate2 top = chain.ChainElements[chain.ChainElements.Count - 1].Certificate;
                        bool selfSigned = string.Equals(top.Subject, top.Issuer, StringComparison.Ordinal);
                        if (!selfSigned || !roots.Any(r => string.Equals(r.Thumbprint, top.Thumbprint, StringComparison.OrdinalIgnoreCase)))
                        {
                            error = "The certificate chain of the signer does not end in one of the trusted roots.";
                            return SMimeSignatureStatus.UntrustedCertificate;
                        }
                    }

                    return SMimeSignatureStatus.Valid;
                }
            }
            catch (Exception ex)
            {
                error = "The certificate chain of the signer could not be checked: " + ex.Message;
                return SMimeSignatureStatus.UntrustedCertificate;
            }
            finally
            {
                foreach (X509Certificate2 certificate in roots.Concat(extra))
                {
                    certificate.Dispose();
                }
            }
        }
    }
}
