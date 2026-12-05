namespace DRIT.Mail.Rfc.Crypto.X509
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    using DRIT.Mail.Rfc.Crypto.Asn1;
    using DRIT.Mail.Rfc.Crypto.Cms;

    /// <summary>
    ///     Reads X.509 certificates from DER-encoded bytes (RFC 5280). Extracts the fields
    ///     needed for CMS signing and verification, including the raw tbsCertificate bytes
    ///     for signature verification.
    /// </summary>
    public static class X509CertificateReader
    {
        /// <summary>
        ///     Parses an X.509 certificate from DER-encoded bytes.
        /// </summary>
        /// <param name="der">Specifies the der value.</param>
        public static X509CertificateInfo Read(byte[] der)
        {
            if (der == null)
            {
                throw new ArgumentNullException(nameof(der));
            }

            var reader = new AsnReader(der);
            AsnReader certSeq = reader.ReadSequence();

            byte[] tbsRaw = certSeq.ReadRawTlv();

            AsnReader tbs = new AsnReader(tbsRaw);
            AsnReader tbsSeq = tbs.ReadSequence();

            int version = 1;
            if (tbsSeq.IsContextTag(0))
            {
                AsnReader versionReader = tbsSeq.ReadExplicit(0);
                version = versionReader.ReadInt32() + 1;
            }

            byte[] serialNumber = tbsSeq.ReadInteger();

            AlgorithmIdentifier tbsSignatureAlg = ReadAlgorithmIdentifier(tbsSeq);

            X509Name issuer = ReadName(tbsSeq);

            AsnReader validity = tbsSeq.ReadSequence();
            DateTime notBefore = ReadTime(validity);
            DateTime notAfter = ReadTime(validity);

            X509Name subject = ReadName(tbsSeq);

            SubjectPublicKeyInfo spki = ReadSubjectPublicKeyInfo(tbsSeq);

            while (tbsSeq.HasData)
            {
                tbsSeq.Skip();
            }

            AlgorithmIdentifier outerSignatureAlg = ReadAlgorithmIdentifier(certSeq);

            byte[] signatureValue = certSeq.ReadBitString();

            return new X509CertificateInfo(
                version,
                serialNumber,
                outerSignatureAlg,
                issuer,
                notBefore,
                notAfter,
                subject,
                spki,
                (byte[])der.Clone(),
                tbsRaw);
        }

        internal static AlgorithmIdentifier ReadAlgorithmIdentifier(AsnReader reader)
        {
            AsnReader algSeq = reader.ReadSequence();
            string oid = algSeq.ReadOid();
            byte[]? parameters = null;
            if (algSeq.HasData)
            {
                parameters = algSeq.ReadRawTlv();
            }

            return new AlgorithmIdentifier(oid, parameters);
        }

        internal static X509Name ReadName(AsnReader reader)
        {
            byte[] nameRaw = reader.ReadRawTlv();
            AsnReader nameSeq = new AsnReader(nameRaw);
            AsnReader rdnSequence = nameSeq.ReadSequence();

            var rdns = new List<X509Rdn>();
            while (rdnSequence.HasData)
            {
                AsnReader rdnSet = rdnSequence.ReadSet();
                while (rdnSet.HasData)
                {
                    AsnReader atv = rdnSet.ReadSequence();
                    string oid = atv.ReadOid();
                    string value = ReadDirectoryString(atv);
                    rdns.Add(new X509Rdn(oid, value));
                }
            }

            string rfc4514 = BuildRfc4514String(rdns);

            return new X509Name(nameRaw, rdns, rfc4514);
        }

        internal static SubjectPublicKeyInfo ReadSubjectPublicKeyInfo(AsnReader reader)
        {
            byte[] spkiRaw = reader.ReadRawTlv();
            AsnReader spkiSeq = new AsnReader(spkiRaw);
            AsnReader inner = spkiSeq.ReadSequence();

            AlgorithmIdentifier alg = ReadAlgorithmIdentifier(inner);
            byte[] publicKey = inner.ReadBitString();

            return new SubjectPublicKeyInfo(alg, publicKey);
        }

        internal static DateTime ReadTime(AsnReader reader)
        {
            byte tag = reader.PeekTag();
            if (tag == (byte)AsnUniversalTag.UtcTime)
            {
                return reader.ReadUtcTime();
            }

            if (tag == (byte)AsnUniversalTag.GeneralizedTime)
            {
                return reader.ReadGeneralizedTime();
            }

            throw new X509Exception($"Expected UTCTime or GeneralizedTime, got tag 0x{tag:X2}.");
        }

        private static string ReadDirectoryString(AsnReader reader)
        {
            byte tag = reader.PeekTag();
            switch (tag)
            {
                case (byte)AsnUniversalTag.Utf8String:
                    return reader.ReadUtf8String();
                case (byte)AsnUniversalTag.PrintableString:
                    return reader.ReadPrintableString();
                case (byte)AsnUniversalTag.Ia5String:
                    return reader.ReadIa5String();
                default:
                    (byte t, byte[] content) = reader.ReadTlv();
                    try
                    {
                        return Encoding.UTF8.GetString(content);
                    }
                    catch (Exception)
                    {
                        return Encoding.ASCII.GetString(content);
                    }
            }
        }

        private static string BuildRfc4514String(IReadOnlyList<X509Rdn> rdns)
        {
            var sb = new StringBuilder();
            for (int i = rdns.Count - 1; i >= 0; i--)
            {
                if (sb.Length > 0)
                {
                    sb.Append(',');
                }

                X509Rdn rdn = rdns[i];
                sb.Append(X509Name.GetKeyword(rdn.Oid)).Append('=').Append(X509Name.EscapeRdnValue(rdn.Value));
            }

            return sb.ToString();
        }
    }
}
