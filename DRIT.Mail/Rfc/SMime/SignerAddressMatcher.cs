namespace DRIT.Mail.Rfc.SMime
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Security.Cryptography.X509Certificates;
    using System.Text;

    using DRIT.Mail.Rfc.Crypto.Asn1;
    using DRIT.Mail.Rfc.Crypto.X509;
    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Mime.Parsing;

    /// <summary>
    ///     Whether the certificate of a signer belongs to the sender (RFC 8550 §3): the address of the <c>From</c> or
    ///     <c>Sender</c> header has to be one of the email addresses of the certificate, the <c>rfc822Name</c> entries of
    ///     its subject alternative name and, for old certificates, <c>emailAddress</c> in its subject.
    /// </summary>
    internal static class SignerAddressMatcher
    {
        private const string SubjectAlternativeNameOid = "2.5.29.17";

        private const byte Rfc822NameTag = 0x81;

        private static readonly IdnMapping Idn = new IdnMapping();

        /// <summary>The email addresses of the certificate, in the order found, without duplicates.</summary>
        internal static IReadOnlyList<string> GetAddresses(X509CertificateInfo certificate)
        {
            var addresses = new List<string>();
            try
            {
                using (var platform = new X509Certificate2(certificate.RawData))
                {
                    foreach (X509Extension extension in platform.Extensions)
                    {
                        if (!string.Equals(extension.Oid?.Value, SubjectAlternativeNameOid, StringComparison.Ordinal))
                        {
                            continue;
                        }

                        AsnReader names = new AsnReader(extension.RawData).ReadSequence();
                        while (names.HasData)
                        {
                            (byte tag, byte[] content) = names.ReadTlv();
                            if (tag == Rfc822NameTag)
                            {
                                Add(addresses, Encoding.UTF8.GetString(content));
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is AsnException || ex is System.Security.Cryptography.CryptographicException)
            {
                // a name list that cannot be read gives no addresses from it
            }

            foreach (X509Rdn rdn in certificate.Subject.Rdns)
            {
                if (string.Equals(rdn.Oid, X509NameOids.EmailAddress, StringComparison.Ordinal))
                {
                    Add(addresses, rdn.Value);
                }
            }

            return addresses;
        }

        /// <summary>
        ///     Whether the sender of <paramref name="message"/> is one of <paramref name="certificateAddresses"/>: the
        ///     <c>Sender</c> when the message has one and it matches, else every <c>From</c> address. When the signed content
        ///     is a message with its own <c>From</c> (RFC 8551 §3.1), it has to match too. Null when there is no address to
        ///     compare.
        /// </summary>
        internal static bool? Matches(IReadOnlyList<string> certificateAddresses, MimeMessage message, MimeMessage? signedContent)
        {
            var normalized = new HashSet<string>(certificateAddresses.Select(Normalize).Where(a => a.Length > 0), StringComparer.Ordinal);
            bool? outer = MatchesMessage(normalized, message);
            bool? inner = signedContent == null ? null : MatchesMessage(normalized, signedContent);
            if (outer == null)
            {
                return inner;
            }

            return inner == null ? outer : outer.Value && inner.Value;
        }

        private static bool? MatchesMessage(HashSet<string> certificate, MimeMessage message)
        {
            List<string> from = message.From.Mailboxes.Select(m => Normalize(m.Address)).Where(a => a.Length > 0).ToList();
            string? senderHeader = message.Headers.GetValue("Sender");
            string? sender = senderHeader == null
                ? null
                : AddressParser.Parse(senderHeader).Mailboxes.Select(m => Normalize(m.Address)).FirstOrDefault(a => a.Length > 0);

            if (from.Count == 0 && sender == null)
            {
                return null;
            }

            if (sender != null && certificate.Contains(sender))
            {
                return true;
            }

            return from.Count > 0 && from.All(certificate.Contains);
        }

        /// <summary>Lower case; the domain in its ASCII (punycode) form, so that an IDN matches either spelling.</summary>
        private static string Normalize(string address)
        {
            string trimmed = (address ?? string.Empty).Trim().Trim('<', '>');
            int at = trimmed.LastIndexOf('@');
            if (at <= 0 || at == trimmed.Length - 1)
            {
                return trimmed.ToLowerInvariant();
            }

            string domain = trimmed.Substring(at + 1).TrimEnd('.');
            try
            {
                domain = Idn.GetAscii(domain);
            }
            catch (ArgumentException)
            {
                // a domain that is not a valid IDN is compared as it is
            }

            return (trimmed.Substring(0, at) + "@" + domain).ToLowerInvariant();
        }

        private static void Add(List<string> addresses, string address)
        {
            string trimmed = address.Trim();
            if (trimmed.Length > 0 && !addresses.Contains(trimmed, StringComparer.OrdinalIgnoreCase))
            {
                addresses.Add(trimmed);
            }
        }
    }
}
