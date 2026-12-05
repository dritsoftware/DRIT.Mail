namespace DRIT.Mail.Rfc.Crypto.Cms
{
    using System;
    using System.Collections.Generic;

    using DRIT.Mail.Rfc.Crypto.Asn1;
    using DRIT.Mail.Rfc.Crypto.X509;

    /// <summary>
    ///     Reads CMS structures from DER-encoded bytes (RFC 5652). Parses ContentInfo,
    ///     SignedData, and EnvelopedData.
    /// </summary>
    public static class CmsReader
    {
        /// <summary>
        ///     Parses a ContentInfo envelope from DER-encoded bytes.
        /// </summary>
        /// <param name="der">Specifies the der value.</param>
        public static ContentInfo ReadContentInfo(byte[] der)
        {
            if (der == null)
            {
                throw new ArgumentNullException(nameof(der));
            }

            var reader = new AsnReader(der);
            AsnReader seq = reader.ReadSequence();
            string contentType = seq.ReadOid();

            byte[]? content = null;
            if (seq.HasData)
            {
                AsnReader explicitReader = seq.ReadExplicit(0);
                content = explicitReader.ReadRawTlv();
            }

            return new ContentInfo(contentType, content);
        }

        /// <summary>
        ///     Parses a SignedData structure from DER-encoded bytes.
        /// </summary>
        /// <param name="der">Specifies the der value.</param>
        public static SignedData ReadSignedData(byte[] der)
        {
            if (der == null)
            {
                throw new ArgumentNullException(nameof(der));
            }

            var reader = new AsnReader(der);
            AsnReader seq = reader.ReadSequence();

            int version = seq.ReadInt32();

            var digestAlgorithms = new List<AlgorithmIdentifier>();
            AsnReader digestAlgSet = seq.ReadSet();
            while (digestAlgSet.HasData)
            {
                digestAlgorithms.Add(X509CertificateReader.ReadAlgorithmIdentifier(digestAlgSet));
            }

            EncapsulatedContentInfo encapContentInfo = ReadEncapsulatedContentInfo(seq);

            var certificates = new List<byte[]>();
            if (seq.HasData && seq.IsContextTag(0))
            {
                (byte tag, byte[] content) = seq.ReadTlv();
                var certReader = new AsnReader(content);
                while (certReader.HasData)
                {
                    certificates.Add(certReader.ReadRawTlv());
                }
            }

            if (seq.HasData && seq.IsContextTag(1))
            {
                seq.Skip();
            }

            var signerInfos = new List<SignerInfo>();
            AsnReader signerSet = seq.ReadSet();
            while (signerSet.HasData)
            {
                signerInfos.Add(ReadSignerInfo(signerSet));
            }

            return new SignedData(version, digestAlgorithms, encapContentInfo, certificates, signerInfos);
        }

        /// <summary>
        ///     Parses an EnvelopedData structure from DER-encoded bytes.
        /// </summary>
        /// <param name="der">Specifies the der value.</param>
        public static EnvelopedData ReadEnvelopedData(byte[] der)
        {
            if (der == null)
            {
                throw new ArgumentNullException(nameof(der));
            }

            var reader = new AsnReader(der);
            AsnReader seq = reader.ReadSequence();

            int version = seq.ReadInt32();

            if (seq.HasData && seq.IsContextTag(0))
            {
                seq.Skip();
            }

            var recipientInfos = new List<RecipientInfo>();
            AsnReader recipientSet = seq.ReadSet();
            while (recipientSet.HasData)
            {
                recipientInfos.Add(ReadKeyTransRecipientInfo(recipientSet));
            }

            EncryptedContentInfo encryptedContentInfo = ReadEncryptedContentInfo(seq);

            if (seq.HasData && seq.IsContextTag(1))
            {
                seq.Skip();
            }

            return new EnvelopedData(version, recipientInfos, encryptedContentInfo);
        }

        internal static EncapsulatedContentInfo ReadEncapsulatedContentInfo(AsnReader reader)
        {
            AsnReader seq = reader.ReadSequence();
            string contentType = seq.ReadOid();

            byte[]? content = null;
            if (seq.HasData)
            {
                AsnReader explicitReader = seq.ReadExplicit(0);
                content = explicitReader.ReadOctetString();
            }

            return new EncapsulatedContentInfo(contentType, content);
        }

        internal static EncryptedContentInfo ReadEncryptedContentInfo(AsnReader reader)
        {
            AsnReader seq = reader.ReadSequence();
            string contentType = seq.ReadOid();
            AlgorithmIdentifier encAlg = X509CertificateReader.ReadAlgorithmIdentifier(seq);

            byte[]? encryptedContent = null;
            if (seq.HasData && seq.IsContextTag(0))
            {
                (byte tag, byte[] content) = seq.ReadTlv();
                encryptedContent = content;
            }

            return new EncryptedContentInfo(contentType, encAlg, encryptedContent);
        }

        internal static SignerInfo ReadSignerInfo(AsnReader reader)
        {
            AsnReader seq = reader.ReadSequence();
            int version = seq.ReadInt32();
            SignerIdentifier sid = ReadSignerIdentifier(seq);
            AlgorithmIdentifier digestAlgorithm = X509CertificateReader.ReadAlgorithmIdentifier(seq);

            IReadOnlyList<CmsAttribute>? signedAttributes = null;
            byte[]? signedAttributesDer = null;
            if (seq.HasData && seq.IsContextTag(0))
            {
                (byte tag, byte[] content) = seq.ReadTlv();
                signedAttributes = ReadAttributes(content);

                // The signature is made over the SET OF as it was written: tag 0x31 instead of the [0].
                byte[] length = DerLength.Encode(content.Length);
                signedAttributesDer = new byte[1 + length.Length + content.Length];
                signedAttributesDer[0] = 0x31;
                Array.Copy(length, 0, signedAttributesDer, 1, length.Length);
                Array.Copy(content, 0, signedAttributesDer, 1 + length.Length, content.Length);
            }

            AlgorithmIdentifier signatureAlgorithm = X509CertificateReader.ReadAlgorithmIdentifier(seq);
            byte[] signature = seq.ReadOctetString();

            IReadOnlyList<CmsAttribute>? unsignedAttributes = null;
            if (seq.HasData && seq.IsContextTag(1))
            {
                (byte tag, byte[] content) = seq.ReadTlv();
                unsignedAttributes = ReadAttributes(content);
            }

            return new SignerInfo(version, sid, digestAlgorithm, signedAttributes, signatureAlgorithm, signature, unsignedAttributes)
            {
                SignedAttributesDer = signedAttributesDer,
            };
        }

        internal static SignerIdentifier ReadSignerIdentifier(AsnReader reader)
        {
            byte tag = reader.PeekTag();
            if (tag == (byte)AsnUniversalTag.Sequence)
            {
                AsnReader seq = reader.ReadSequence();
                byte[] issuerName = seq.ReadRawTlv();
                byte[] serialNumber = seq.ReadInteger();
                return new SignerIdentifier(issuerName, serialNumber);
            }

            if ((tag & 0xC0) == 0x80 && (tag & 0x1F) == 0)
            {
                (byte t, byte[] content) = reader.ReadTlv();
                return new SignerIdentifier(content);
            }

            throw new CmsException($"Unexpected tag for SignerIdentifier: 0x{tag:X2}.");
        }

        internal static RecipientInfo ReadKeyTransRecipientInfo(AsnReader reader)
        {
            AsnReader seq = reader.ReadSequence();
            int version = seq.ReadInt32();
            SignerIdentifier rid = ReadSignerIdentifier(seq);
            AlgorithmIdentifier keyEncAlg = X509CertificateReader.ReadAlgorithmIdentifier(seq);
            byte[] encryptedKey = seq.ReadOctetString();
            return new RecipientInfo(version, rid, keyEncAlg, encryptedKey);
        }

        internal static IReadOnlyList<CmsAttribute> ReadAttributes(byte[] content)
        {
            var result = new List<CmsAttribute>();
            var reader = new AsnReader(content);
            while (reader.HasData)
            {
                AsnReader attrSeq = reader.ReadSequence();
                string oid = attrSeq.ReadOid();

                var values = new List<byte[]>();
                AsnReader valueSet = attrSeq.ReadSet();
                while (valueSet.HasData)
                {
                    values.Add(valueSet.ReadRawTlv());
                }

                result.Add(new CmsAttribute(oid, values));
            }

            return result;
        }
    }
}
