namespace DRIT.Mail.Rfc.Dkim
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Rfc.Crypto;
    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     Verifies DKIM signatures (RFC 6376 §6). The verifier finds all DKIM-Signature
    ///     headers in a message, retrieves the public key from DNS, recomputes the body
    ///     hash and header hash, and verifies the RSA signature.
    /// </summary>
    public sealed class DkimVerifier
    {
        private readonly IDkimKeyResolver keyResolver;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DkimVerifier"/> class with the
        ///     default DNS-based key resolver.
        /// </summary>
        public DkimVerifier()
            : this(new DkimDnsKeyResolver())
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DkimVerifier"/> class with the
        ///     specified key resolver.
        /// </summary>
        public DkimVerifier(IDkimKeyResolver keyResolver)
        {
            this.keyResolver = keyResolver ?? throw new ArgumentNullException(nameof(keyResolver));
        }

        /// <summary>
        ///     Verifies the DKIM signatures in the given raw message bytes.
        /// </summary>
        public DkimVerificationResult Verify(byte[] messageBytes)
        {
            if (messageBytes == null)
            {
                throw new ArgumentNullException(nameof(messageBytes));
            }

            DkimParsedMessage message = DkimMessageParser.Parse(messageBytes);
            List<DkimRawHeader> dkimHeaders = FindDkimSignatureHeaders(message);

            if (dkimHeaders.Count == 0)
            {
                return DkimVerificationResult.None();
            }

            var results = new List<DkimSignatureResult>(dkimHeaders.Count);
            foreach (DkimRawHeader rawHeader in dkimHeaders)
            {
                DkimSignatureResult result = this.VerifyOne(message, rawHeader);
                results.Add(result);
            }

            return new DkimVerificationResult(results);
        }

        /// <summary>
        ///     Verifies the DKIM signatures in the message read from the given stream.
        /// </summary>
        public DkimVerificationResult Verify(Stream messageStream)
        {
            if (messageStream == null)
            {
                throw new ArgumentNullException(nameof(messageStream));
            }

            byte[] bytes = ReadAllBytes(messageStream);
            return this.Verify(bytes);
        }

        /// <summary>
        ///     Verifies the DKIM signatures in a <see cref="MimeMessage"/>. The message is
        ///     serialized first; this overload is only valid for unmodified messages.
        /// </summary>
        public DkimVerificationResult Verify(MimeMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            byte[] bytes;
            using (var memory = new MemoryStream())
            {
                message.Write(memory);
                bytes = memory.ToArray();
            }

            return this.Verify(bytes);
        }

        private static List<DkimRawHeader> FindDkimSignatureHeaders(DkimParsedMessage message)
        {
            var result = new List<DkimRawHeader>();
            foreach (DkimRawHeader header in message.Headers)
            {
                if (string.Equals(header.Name, "DKIM-Signature", StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(header);
                }
            }

            return result;
        }

        private static byte[] ReadAllBytes(Stream stream)
        {
            using (var memory = new MemoryStream())
            {
                stream.CopyTo(memory);
                return memory.ToArray();
            }
        }

        private DkimSignatureResult VerifyOne(DkimParsedMessage message, DkimRawHeader rawDkimHeader)
        {
            string headerValue = ExtractHeaderValue(rawDkimHeader);

            DkimSignatureHeader header;
            try
            {
                header = DkimSignatureHeader.Parse(headerValue);
            }
            catch (DkimException ex)
            {
                return DkimSignatureResult.Failed(null, DkimVerificationStatus.Permerror, "Failed to parse DKIM-Signature: " + ex.Message);
            }

            if (header.Version != 1)
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Permerror, "DKIM version must be 1.");
            }

            if (header.SignedHeaders.Count == 0)
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Permerror, "h= tag is empty.");
            }

            if (!header.SignedHeaders.Any(h => string.Equals(h, "From", StringComparison.OrdinalIgnoreCase)))
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Permerror, "From header must be signed.");
            }

            if (header.Identity != null)
            {
                if (!ValidateIdentityDomain(header.Identity, header.Domain))
                {
                    return DkimSignatureResult.Failed(header, DkimVerificationStatus.Permerror, "i= domain does not match d=.");
                }
            }

            DateTimeOffset now = DateTimeOffset.UtcNow;
            if (header.Timestamp.HasValue && header.Timestamp.Value > now.AddMinutes(1))
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Failed, "Signature timestamp is in the future.");
            }

            if (header.Expiration.HasValue && header.Expiration.Value < now)
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Failed, "Signature has expired.");
            }

            if (header.BodyHash == null)
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Permerror, "bh= tag is missing.");
            }

            if (header.Signature == null)
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Permerror, "b= tag is missing.");
            }

            string computedBodyHash = DkimBodyHasher.Compute(
                message.Body,
                header.BodyCanonicalization,
                header.Algorithm,
                header.BodyLength);

            if (!string.Equals(computedBodyHash, header.BodyHash, StringComparison.Ordinal))
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Failed, "Body hash mismatch (bh=).");
            }

            DkimKeyRecord? keyRecord;
            try
            {
                keyRecord = this.keyResolver.Resolve(header.Selector, header.Domain);
            }
            catch (DkimException ex)
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Temperror, "DNS lookup failed: " + ex.Message);
            }

            if (keyRecord == null)
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Permerror, "No DKIM key record found in DNS.");
            }

            if (keyRecord.IsRevoked)
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Permerror, "DKIM key has been revoked (p= empty).");
            }

            if (!string.Equals(keyRecord.KeyType, "rsa", StringComparison.OrdinalIgnoreCase))
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Permerror, "Unsupported key type: " + keyRecord.KeyType);
            }

            if (keyRecord.HashAlgorithms.Count > 0)
            {
                string algoName = header.Algorithm == DkimSigningAlgorithm.RsaSha256 ? "sha256" : "sha1";
                bool hashOk = keyRecord.HashAlgorithms.Any(h => string.Equals(h.Trim(), algoName, StringComparison.OrdinalIgnoreCase));
                if (!hashOk)
                {
                    return DkimSignatureResult.Failed(header, DkimVerificationStatus.Permerror, "Hash algorithm not allowed by key record.");
                }
            }

            if (keyRecord.IsTesting)
            {
                return DkimSignatureResult.Skipped(header, "Key record is in testing mode (t=y).");
            }

            RSAParameters publicKey;
            try
            {
                byte[] keyDer = Convert.FromBase64String(keyRecord.PublicKey!);
                publicKey = RsaKeyReader.ReadPkcs1PublicKey(keyDer);
            }
            catch (Exception ex) when (ex is FormatException || ex is CryptoException)
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Permerror, "Failed to parse public key: " + ex.Message);
            }

            byte[] headerHash = DkimHeaderHasher.Compute(
                message,
                header,
                header.HeaderCanonicalization,
                header.Algorithm);

            byte[] signatureBytes;
            try
            {
                signatureBytes = Convert.FromBase64String(header.Signature);
            }
            catch (FormatException)
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Permerror, "b= tag is not valid base64.");
            }

            using var rsa = RSA.Create();
            try
            {
                rsa.ImportParameters(publicKey);
            }
            catch (CryptographicException ex)
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Permerror, "Failed to import public key: " + ex.Message);
            }

            HashAlgorithmName hashName = header.Algorithm == DkimSigningAlgorithm.RsaSha1
                ? HashAlgorithmName.SHA1
                : HashAlgorithmName.SHA256;

            bool verified;
            try
            {
                verified = rsa.VerifyHash(headerHash, signatureBytes, hashName, RSASignaturePadding.Pkcs1);
            }
            catch (CryptographicException)
            {
                verified = false;
            }

            if (!verified)
            {
                return DkimSignatureResult.Failed(header, DkimVerificationStatus.Failed, "Signature verification failed (b=).");
            }

            return DkimSignatureResult.Passed(header);
        }

        private static string ExtractHeaderValue(DkimRawHeader rawHeader)
        {
            byte[] raw = rawHeader.RawBytes;
            int colonIndex = -1;
            for (int i = 0; i < raw.Length; i++)
            {
                if (raw[i] == ':')
                {
                    colonIndex = i;
                    break;
                }
            }

            if (colonIndex < 0)
            {
                return string.Empty;
            }

            int valueStart = colonIndex + 1;
            int valueEnd = raw.Length;
            while (valueEnd > 0 && (raw[valueEnd - 1] == 0x0D || raw[valueEnd - 1] == 0x0A))
            {
                valueEnd--;
            }

            return Encoding.ASCII.GetString(raw, valueStart, valueEnd - valueStart);
        }

        private static bool ValidateIdentityDomain(string identity, string domain)
        {
            int at = identity.LastIndexOf('@');
            string idDomain;
            if (at < 0)
            {
                idDomain = identity;
            }
            else
            {
                idDomain = identity.Substring(at + 1);
            }

            if (string.Equals(idDomain, domain, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return idDomain.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase);
        }
    }
}