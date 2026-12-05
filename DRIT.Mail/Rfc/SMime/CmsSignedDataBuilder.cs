namespace DRIT.Mail.Rfc.SMime
{
    using System;
    using System.Collections.Generic;
    using System.Security.Cryptography;

    using DRIT.Mail.Rfc.Crypto.Asn1;
    using DRIT.Mail.Rfc.Crypto.Cms;
    using DRIT.Mail.Rfc.Crypto.X509;

    /// <summary>
    ///     Creates CMS SignedData structures for S/MIME signing (RFC 5652 §5, RFC 5751 §3.4).
    ///     Both detached (eContent absent) and opaque (eContent present) signatures are
    ///     supported. Signed attributes (contentType, messageDigest, signingTime) are always
    ///     included.
    /// </summary>
    internal static class CmsSignedDataBuilder
    {
        /// <summary>
        ///     Creates a detached CMS SignedData (eContent absent). The content to be signed
        ///     is carried outside the SignedData, in the first part of a multipart/signed
        ///     message.
        /// </summary>
        public static byte[] CreateDetached(
            byte[] content,
            RSA privateKey,
            X509CertificateInfo signerCert,
            SMimeDigestAlgorithm digestAlgorithm,
            bool includeSigningTime,
            IReadOnlyList<byte[]>? extraCertificates)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            return Create(content, detached: true, privateKey, signerCert, digestAlgorithm, includeSigningTime, extraCertificates);
        }

        /// <summary>
        ///     Creates an opaque CMS SignedData (eContent present). The content to be signed
        ///     is embedded in the SignedData itself.
        /// </summary>
        public static byte[] CreateOpaque(
            byte[] content,
            RSA privateKey,
            X509CertificateInfo signerCert,
            SMimeDigestAlgorithm digestAlgorithm,
            bool includeSigningTime,
            IReadOnlyList<byte[]>? extraCertificates)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            return Create(content, detached: false, privateKey, signerCert, digestAlgorithm, includeSigningTime, extraCertificates);
        }

        private static byte[] Create(
            byte[] content,
            bool detached,
            RSA privateKey,
            X509CertificateInfo signerCert,
            SMimeDigestAlgorithm digestAlgorithm,
            bool includeSigningTime,
            IReadOnlyList<byte[]>? extraCertificates)
        {
            if (privateKey == null)
            {
                throw new ArgumentNullException(nameof(privateKey));
            }

            if (signerCert == null)
            {
                throw new ArgumentNullException(nameof(signerCert));
            }

            string digestOid = SMimeAlgorithmMap.GetDigestOid(digestAlgorithm);
            string signatureAlgOid = SMimeAlgorithmMap.GetSignatureAlgorithmOid(digestAlgorithm);
            HashAlgorithmName hashName = SMimeAlgorithmMap.GetHashAlgorithmName(digestAlgorithm);

            byte[] digest = ComputeDigest(content, hashName);

            var signedAttributes = BuildSignedAttributes(content, digest, includeSigningTime, detached);
            byte[] signedAttrsDer = CmsWriter.EncodeAttributesSet(signedAttributes);

            byte[] signature = privateKey.SignData(signedAttrsDer, hashName, RSASignaturePadding.Pkcs1);

            var signerIdentifier = new SignerIdentifier(signerCert.Issuer.RawData, signerCert.SerialNumber);

            var signerInfo = new SignerInfo(
                version: 3,
                sid: signerIdentifier,
                digestAlgorithm: new AlgorithmIdentifier(digestOid, WriteNull()),
                signedAttributes: signedAttributes,
                signatureAlgorithm: new AlgorithmIdentifier(signatureAlgOid, WriteNull()),
                signature: signature,
                unsignedAttributes: null);

            var certificates = new List<byte[]> { signerCert.RawData };
            if (extraCertificates != null)
            {
                foreach (byte[] extra in extraCertificates)
                {
                    if (extra != null && extra.Length > 0)
                    {
                        certificates.Add(extra);
                    }
                }
            }

            var encapContentInfo = new EncapsulatedContentInfo(CmsOids.Data, detached ? null : content);

            var signedData = new SignedData(
                version: 3,
                digestAlgorithms: new List<AlgorithmIdentifier> { new AlgorithmIdentifier(digestOid, WriteNull()) },
                encapContentInfo: encapContentInfo,
                certificates: certificates,
                signerInfos: new List<SignerInfo> { signerInfo });

            byte[] signedDataDer = CmsWriter.WriteSignedData(signedData);
            return CmsWriter.WriteContentInfo(CmsOids.SignedData, signedDataDer);
        }

        private static List<CmsAttribute> BuildSignedAttributes(byte[] content, byte[] digest, bool includeSigningTime, bool detached)
        {
            var attributes = new List<CmsAttribute>();

            // contentType attribute: OID 1.2.840.113549.1.9.3, value = id-data OID.
            // For both detached and opaque signatures the encapsulated content type is id-data.
            attributes.Add(new CmsAttribute(
                CmsOids.ContentTypeAttr,
                new[] { WriteOidValue(CmsOids.Data) }));

            // messageDigest attribute: OID 1.2.840.113549.1.9.4, value = digest OCTET STRING.
            attributes.Add(new CmsAttribute(
                CmsOids.MessageDigestAttr,
                new[] { WriteOctetStringValue(digest) }));

            if (includeSigningTime)
            {
                // signingTime attribute: OID 1.2.840.113549.1.9.5, value = UTCTime.
                attributes.Add(new CmsAttribute(
                    CmsOids.SigningTimeAttr,
                    new[] { WriteUtcTimeValue(DateTime.UtcNow) }));
            }

            return attributes;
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

        private static byte[] WriteNull()
        {
            var writer = new AsnWriter();
            writer.WriteNull();
            return writer.ToArray();
        }

        private static byte[] WriteOidValue(string oid)
        {
            var writer = new AsnWriter();
            writer.WriteOid(oid);
            return writer.ToArray();
        }

        private static byte[] WriteOctetStringValue(byte[] value)
        {
            var writer = new AsnWriter();
            writer.WriteOctetString(value);
            return writer.ToArray();
        }

        private static byte[] WriteUtcTimeValue(DateTime value)
        {
            var writer = new AsnWriter();
            writer.WriteUtcTime(value);
            return writer.ToArray();
        }
    }
}
