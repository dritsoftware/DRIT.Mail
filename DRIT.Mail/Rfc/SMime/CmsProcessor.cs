namespace DRIT.Mail.Rfc.SMime
{
    using System;
    using System.Collections.Generic;
    using System.Security.Cryptography;

    using DRIT.Mail.Rfc.Crypto;
    using DRIT.Mail.Rfc.Crypto.Asn1;
    using DRIT.Mail.Rfc.Crypto.Cms;
    using DRIT.Mail.Rfc.Crypto.X509;

    /// <summary>
    ///     Decrypts CMS EnvelopedData and verifies CMS SignedData (RFC 5652). Used by the
    ///     S/MIME decryptor and verifier.
    /// </summary>
    internal static class CmsProcessor
    {
        /// <summary>
        ///     Decrypts an EnvelopedData structure using the recipient's RSA private key.
        ///     Returns the decrypted content bytes.
        /// </summary>
        public static byte[] DecryptEnvelopedData(
            EnvelopedData envelopedData,
            RSA recipientPrivateKey,
            X509CertificateInfo recipientCert)
        {
            if (envelopedData == null)
            {
                throw new ArgumentNullException(nameof(envelopedData));
            }

            if (recipientPrivateKey == null)
            {
                throw new ArgumentNullException(nameof(recipientPrivateKey));
            }

            if (recipientCert == null)
            {
                throw new ArgumentNullException(nameof(recipientCert));
            }

            RecipientInfo? recipient = FindRecipient(envelopedData, recipientCert);
            if (recipient == null)
            {
                throw new SMimeException("No matching RecipientInfo found for the supplied certificate.");
            }

            byte[] contentEncryptionKey;
            try
            {
                contentEncryptionKey = recipientPrivateKey.Decrypt(
                    recipient.EncryptedKey,
                    RSAEncryptionPadding.Pkcs1);
            }
            catch (CryptographicException ex)
            {
                throw new SMimeException("Failed to decrypt the content-encryption key.", ex);
            }

            try
            {
                byte[] iv = ExtractIv(envelopedData.EncryptedContentInfo.ContentEncryptionAlgorithm);
                byte[]? encryptedContent = envelopedData.EncryptedContentInfo.EncryptedContent;
                if (encryptedContent == null)
                {
                    throw new SMimeException("Encrypted content is absent from the EnvelopedData.");
                }

                SMimeEncryptionAlgorithm? algorithm =
                    SMimeAlgorithmMap.GetEncryptionAlgorithm(envelopedData.EncryptedContentInfo.ContentEncryptionAlgorithm.Oid);
                if (algorithm == null)
                {
                    throw new SMimeException(
                        "Unsupported content-encryption algorithm: " + envelopedData.EncryptedContentInfo.ContentEncryptionAlgorithm.Oid);
                }

                return CbcDecrypt(algorithm.Value, encryptedContent, contentEncryptionKey, iv);
            }
            finally
            {
                Array.Clear(contentEncryptionKey, 0, contentEncryptionKey.Length);
            }
        }

        /// <summary>
        ///     Verifies a SignedData structure, optionally using detached content. Returns
        ///     one <see cref="SMimeSignatureInfo"/> per SignerInfo.
        /// </summary>
        /// <param name="signedData">The signed data used by the operation.</param>
        /// <param name="detachedContent">The detached content used by the operation.</param>
        /// <param name="options">What is checked besides the signature; null means the defaults of <see cref="SMimeVerifierOptions"/>.</param>
        public static List<SMimeSignatureInfo> VerifySignedData(SignedData signedData, byte[]? detachedContent, SMimeVerifierOptions? options = null)
        {
            if (signedData == null)
            {
                throw new ArgumentNullException(nameof(signedData));
            }

            var results = new List<SMimeSignatureInfo>();

            foreach (var signerInfo in signedData.SignerInfos)
            {
                results.Add(VerifySignerInfo(signedData, signerInfo, detachedContent, options));
            }

            return results;
        }

        private static SMimeSignatureInfo VerifySignerInfo(SignedData signedData, SignerInfo signerInfo, byte[]? detachedContent, SMimeVerifierOptions? options)
        {
            SMimeDigestAlgorithm? digestAlgorithm = ResolveDigestAlgorithm(signerInfo);
            if (digestAlgorithm == null)
            {
                return new SMimeSignatureInfo(
                    SMimeSignatureStatus.Malformed,
                    "Unsupported digest algorithm: " + signerInfo.DigestAlgorithm.Oid,
                    null,
                    SMimeDigestAlgorithm.Sha256,
                    null,
                    null);
            }

            byte[]? content = ResolveContent(signedData, detachedContent);
            if (content == null)
            {
                return new SMimeSignatureInfo(
                    SMimeSignatureStatus.Malformed,
                    "No content available: the SignedData is detached but no detached content was supplied.",
                    null,
                    digestAlgorithm.Value,
                    null,
                    null);
            }

            byte[] computedDigest;
            try
            {
                computedDigest = ComputeDigest(content, SMimeAlgorithmMap.GetHashAlgorithmName(digestAlgorithm.Value));
            }
            catch (Exception ex)
            {
                return new SMimeSignatureInfo(
                    SMimeSignatureStatus.Malformed,
                    "Failed to compute content digest: " + ex.Message,
                    null,
                    digestAlgorithm.Value,
                    null,
                    null);
            }

            DateTimeOffset? signingTime = null;
            if (signerInfo.SignedAttributes != null)
            {
                SMimeSignatureStatus attrStatus = CheckSignedAttributes(
                    signerInfo.SignedAttributes,
                    signedData.EncapContentInfo.ContentType,
                    computedDigest,
                    out signingTime,
                    out string? attrError);

                if (attrStatus != SMimeSignatureStatus.Valid)
                {
                    return new SMimeSignatureInfo(attrStatus, attrError, null, digestAlgorithm.Value, signingTime, null);
                }
            }

            X509CertificateInfo? signerCert = FindSignerCertificate(signedData, signerInfo);

            if (signerCert == null)
            {
                return new SMimeSignatureInfo(
                    SMimeSignatureStatus.NoCertificate,
                    "The signer certificate was not found in the SignedData.",
                    null,
                    digestAlgorithm.Value,
                    signingTime,
                    null);
            }

            byte[] signedDataBytes = GetSignedDataBytes(signerInfo);
            if (signedDataBytes == null)
            {
                return new SMimeSignatureInfo(
                    SMimeSignatureStatus.Malformed,
                    "Signature is over the content directly (no signed attributes), which is not supported.",
                    signerCert,
                    digestAlgorithm.Value,
                    signingTime,
                    signerCert.Subject.Rfc4514String);
            }

            bool signatureValid;
            try
            {
                using (RSA rsa = CreateRsaPublicKey(signerCert))
                {
                    signatureValid = rsa.VerifyData(
                        signedDataBytes,
                        signerInfo.Signature,
                        SMimeAlgorithmMap.GetHashAlgorithmName(digestAlgorithm.Value),
                        RSASignaturePadding.Pkcs1);
                }
            }
            catch (Exception ex)
            {
                return new SMimeSignatureInfo(
                    SMimeSignatureStatus.InvalidSignature,
                    "Signature verification threw an exception: " + ex.Message,
                    signerCert,
                    digestAlgorithm.Value,
                    signingTime,
                    signerCert.Subject.Rfc4514String);
            }

            if (!signatureValid)
            {
                return new SMimeSignatureInfo(
                    SMimeSignatureStatus.InvalidSignature,
                    "The RSA signature does not verify against the signed attributes.",
                    signerCert,
                    digestAlgorithm.Value,
                    signingTime,
                    signerCert.Subject.Rfc4514String);
            }

            // the signature is checked first: a certificate that has expired is not reported for a signature that is bad
            SMimeSignatureStatus certStatus = CheckCertificateValidity(signerCert, options?.VerificationTime, out string? certError);
            if (certStatus == SMimeSignatureStatus.Valid && (options == null || options.CheckCertificateUsage))
            {
                certStatus = CertificateUsageValidator.Check(signerCert, out certError);
            }

            if (certStatus == SMimeSignatureStatus.Valid && options != null && options.CheckCertificateChain)
            {
                certStatus = CertificateChainValidator.Check(signerCert, signedData.Certificates, options, out certError);
            }

            if (certStatus != SMimeSignatureStatus.Valid)
            {
                return new SMimeSignatureInfo(certStatus, certError, signerCert, digestAlgorithm.Value, signingTime, signerCert.Subject.Rfc4514String);
            }

            return new SMimeSignatureInfo(
                SMimeSignatureStatus.Valid,
                null,
                signerCert,
                digestAlgorithm.Value,
                signingTime,
                signerCert.Subject.Rfc4514String);
        }

        private static SMimeDigestAlgorithm? ResolveDigestAlgorithm(SignerInfo signerInfo)
        {
            SMimeDigestAlgorithm? fromDigest = SMimeAlgorithmMap.GetDigestAlgorithm(signerInfo.DigestAlgorithm.Oid);
            if (fromDigest != null)
            {
                return fromDigest;
            }

            return SMimeAlgorithmMap.GetDigestAlgorithmFromSignatureOid(signerInfo.SignatureAlgorithm.Oid);
        }

        private static byte[]? ResolveContent(SignedData signedData, byte[]? detachedContent)
        {
            if (signedData.EncapContentInfo.HasContent)
            {
                return signedData.EncapContentInfo.Content;
            }

            return detachedContent;
        }

        private static SMimeSignatureStatus CheckSignedAttributes(
            IReadOnlyList<CmsAttribute> signedAttributes,
            string encapContentType,
            byte[] computedDigest,
            out DateTimeOffset? signingTime,
            out string? error)
        {
            signingTime = null;
            error = null;

            bool contentTypeOk = false;
            bool messageDigestOk = false;

            foreach (var attr in signedAttributes)
            {
                if (string.Equals(attr.Oid, CmsOids.ContentTypeAttr, StringComparison.Ordinal))
                {
                    if (attr.Values.Count == 0)
                    {
                        error = "contentType attribute has no value.";
                        return SMimeSignatureStatus.Malformed;
                    }

                    string attrContentType = ReadOidValue(attr.Values[0]);
                    if (!string.Equals(attrContentType, encapContentType, StringComparison.Ordinal))
                    {
                        error = "contentType attribute does not match the encapsulated content type.";
                        return SMimeSignatureStatus.InvalidDigest;
                    }

                    contentTypeOk = true;
                }
                else if (string.Equals(attr.Oid, CmsOids.MessageDigestAttr, StringComparison.Ordinal))
                {
                    if (attr.Values.Count == 0)
                    {
                        error = "messageDigest attribute has no value.";
                        return SMimeSignatureStatus.Malformed;
                    }

                    byte[] attrDigest = ReadOctetStringValue(attr.Values[0]);
                    if (!ByteArrayEqual(attrDigest, computedDigest))
                    {
                        error = "messageDigest attribute does not match the computed content digest.";
                        return SMimeSignatureStatus.InvalidDigest;
                    }

                    messageDigestOk = true;
                }
                else if (string.Equals(attr.Oid, CmsOids.SigningTimeAttr, StringComparison.Ordinal))
                {
                    if (attr.Values.Count > 0)
                    {
                        try
                        {
                            signingTime = ReadTimeValue(attr.Values[0]);
                        }
                        catch
                        {
                            // Tolerate an unparseable signing time.
                        }
                    }
                }
            }

            if (!contentTypeOk)
            {
                error = "contentType signed attribute is missing.";
                return SMimeSignatureStatus.Malformed;
            }

            if (!messageDigestOk)
            {
                error = "messageDigest signed attribute is missing.";
                return SMimeSignatureStatus.Malformed;
            }

            return SMimeSignatureStatus.Valid;
        }

        private static X509CertificateInfo? FindSignerCertificate(SignedData signedData, SignerInfo signerInfo)
        {
            foreach (byte[] certDer in signedData.Certificates)
            {
                try
                {
                    X509CertificateInfo cert = X509CertificateReader.Read(certDer);
                    if (SignerMatchesCertificate(signerInfo.Sid, cert))
                    {
                        return cert;
                    }
                }
                catch
                {
                    // Skip unparseable certificates.
                }
            }

            return null;
        }

        private static bool SignerMatchesCertificate(SignerIdentifier sid, X509CertificateInfo cert)
        {
            if (sid.Type != SignerIdentifierType.IssuerAndSerialNumber)
            {
                return false;
            }

            if (!ByteArrayEqual(sid.IssuerName!, cert.Issuer.RawData))
            {
                return false;
            }

            return ByteArrayEqual(sid.SerialNumber!, cert.SerialNumber);
        }

        private static SMimeSignatureStatus CheckCertificateValidity(X509CertificateInfo cert, DateTime? at, out string? error)
        {
            error = null;
            DateTime now = at ?? DateTime.UtcNow;
            if (now < cert.NotBefore)
            {
                error = "Certificate is not yet valid (NotBefore: " + cert.NotBefore.ToString("u") + ").";
                return SMimeSignatureStatus.CertificateNotYetValid;
            }

            if (now > cert.NotAfter)
            {
                error = "Certificate has expired (NotAfter: " + cert.NotAfter.ToString("u") + ").";
                return SMimeSignatureStatus.CertificateExpired;
            }

            return SMimeSignatureStatus.Valid;
        }

        private static byte[]? GetSignedDataBytes(SignerInfo signerInfo)
        {
            if (signerInfo.SignedAttributes == null || signerInfo.SignedAttributes.Count == 0)
            {
                // Signature is over the content directly; the caller handles content. We
                // return null to signal that this case is not supported for direct
                // verification here (the verifier handles it at the message level).
                return null;
            }

            // The signature covers the SET OF as it was written by the signer (RFC 5652 §5.4);
            // only a SignerInfo that was not read has to be encoded.
            return signerInfo.SignedAttributesDer ?? CmsWriter.EncodeAttributesSet(signerInfo.SignedAttributes);
        }

        private static RSA CreateRsaPublicKey(X509CertificateInfo cert)
        {
            RSAParameters parameters = RsaKeyReader.ReadPkcs1PublicKey(cert.SubjectPublicKeyInfo.PublicKey);
            RSA rsa = RSA.Create();
            rsa.ImportParameters(parameters);
            return rsa;
        }

        private static RecipientInfo? FindRecipient(EnvelopedData envelopedData, X509CertificateInfo recipientCert)
        {
            foreach (var recipient in envelopedData.RecipientInfos)
            {
                if (recipient.Rid.Type != SignerIdentifierType.IssuerAndSerialNumber)
                {
                    continue;
                }

                if (ByteArrayEqual(recipient.Rid.IssuerName!, recipientCert.Issuer.RawData) &&
                    ByteArrayEqual(recipient.Rid.SerialNumber!, recipientCert.SerialNumber))
                {
                    return recipient;
                }
            }

            return null;
        }

        private static byte[] ExtractIv(AlgorithmIdentifier contentEncryptionAlgorithm)
        {
            if (contentEncryptionAlgorithm.Parameters == null)
            {
                throw new SMimeException("Content-encryption algorithm is missing the IV parameter.");
            }

            var reader = new AsnReader(contentEncryptionAlgorithm.Parameters);
            return reader.ReadOctetString();
        }

        private static byte[] CbcDecrypt(SMimeEncryptionAlgorithm algorithm, byte[] encryptedContent, byte[] key, byte[] iv)
        {
            using (SymmetricAlgorithm cipher = SMimeAlgorithmMap.CreateCipher(algorithm, key, iv))
            using (var decryptor = cipher.CreateDecryptor())
            {
                return decryptor.TransformFinalBlock(encryptedContent, 0, encryptedContent.Length);
            }
        }

        private static byte[] ComputeDigest(byte[] content, HashAlgorithmName hashName)
        {
            using (var hash = HashAlgorithm.Create(hashName.Name))
            {
                if (hash == null)
                {
                    throw new SMimeException("Could not create hash algorithm: " + hashName.Name);
                }

                return hash.ComputeHash(content);
            }
        }

        private static string ReadOidValue(byte[] derValue)
        {
            var reader = new AsnReader(derValue);
            return reader.ReadOid();
        }

        private static byte[] ReadOctetStringValue(byte[] derValue)
        {
            var reader = new AsnReader(derValue);
            return reader.ReadOctetString();
        }

        private static DateTimeOffset ReadTimeValue(byte[] derValue)
        {
            var reader = new AsnReader(derValue);
            byte tag = reader.PeekTag();
            if (tag == (byte)AsnUniversalTag.UtcTime)
            {
                return new DateTimeOffset(reader.ReadUtcTime(), TimeSpan.Zero);
            }

            return new DateTimeOffset(reader.ReadGeneralizedTime(), TimeSpan.Zero);
        }

        private static bool ByteArrayEqual(byte[] a, byte[] b)
        {
            if (a == null || b == null)
            {
                return ReferenceEquals(a, b);
            }

            if (a.Length != b.Length)
            {
                return false;
            }

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
