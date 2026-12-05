namespace DRIT.Mail.Rfc.Crypto.Cms
{
    using System;
    using System.Collections.Generic;

    using DRIT.Mail.Rfc.Crypto.Asn1;

    /// <summary>
    ///     Writes CMS structures to DER-encoded bytes (RFC 5652). Serializes SignedData and
    ///     EnvelopedData. SET OF elements are sorted per DER requirements.
    /// </summary>
    public static class CmsWriter
    {
        /// <summary>
        ///     Serializes a SignedData structure to DER-encoded bytes.
        /// </summary>
        /// <param name="data">The data to process.</param>
        public static byte[] WriteSignedData(SignedData data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteInt32(data.Version);

                w.WriteSet(digestSet =>
                {
                    foreach (var alg in data.DigestAlgorithms)
                    {
                        WriteAlgorithmIdentifier(digestSet, alg);
                    }
                });

                WriteEncapsulatedContentInfo(w, data.EncapContentInfo);

                if (data.Certificates.Count > 0)
                {
                    var certContent = new AsnWriter();
                    foreach (byte[] cert in data.Certificates)
                    {
                        certContent.WriteEncoded(cert);
                    }

                    w.WriteImplicitConstructed(0, certContent.ToArray());
                }

                w.WriteSet(signerSet =>
                {
                    var encodedSigners = new List<byte[]>();
                    foreach (var signerInfo in data.SignerInfos)
                    {
                        var signerWriter = new AsnWriter();
                        WriteSignerInfo(signerWriter, signerInfo);
                        encodedSigners.Add(signerWriter.ToArray());
                    }

                    encodedSigners.Sort(ByteArrayComparer);
                    foreach (byte[] encoded in encodedSigners)
                    {
                        signerSet.WriteEncoded(encoded);
                    }
                });
            });

            return writer.ToArray();
        }

        /// <summary>
        ///     Serializes an EnvelopedData structure to DER-encoded bytes.
        /// </summary>
        /// <param name="data">The data to process.</param>
        public static byte[] WriteEnvelopedData(EnvelopedData data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteInt32(data.Version);

                w.WriteSet(recipientSet =>
                {
                    foreach (var recipientInfo in data.RecipientInfos)
                    {
                        WriteRecipientInfo(recipientSet, recipientInfo);
                    }
                });

                WriteEncryptedContentInfo(w, data.EncryptedContentInfo);
            });

            return writer.ToArray();
        }

        /// <summary>
        ///     Wraps content in a ContentInfo envelope and serializes to DER-encoded bytes.
        /// </summary>
        /// <param name="contentType">The content type used by the operation.</param>
        /// <param name="content">Specifies the content value.</param>
        public static byte[] WriteContentInfo(string contentType, byte[]? content)
        {
            if (contentType == null)
            {
                throw new ArgumentNullException(nameof(contentType));
            }

            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteOid(contentType);
                if (content != null)
                {
                    w.WriteExplicit(0, explicitWriter => explicitWriter.WriteEncoded(content));
                }
            });

            return writer.ToArray();
        }

        internal static void WriteAlgorithmIdentifier(AsnWriter writer, AlgorithmIdentifier alg)
        {
            writer.WriteSequence(w =>
            {
                w.WriteOid(alg.Oid);
                if (alg.Parameters != null)
                {
                    w.WriteEncoded(alg.Parameters);
                }
            });
        }

        internal static void WriteEncapsulatedContentInfo(AsnWriter writer, EncapsulatedContentInfo encap)
        {
            writer.WriteSequence(w =>
            {
                w.WriteOid(encap.ContentType);
                if (encap.Content != null)
                {
                    w.WriteExplicit(0, explicitWriter => explicitWriter.WriteOctetString(encap.Content));
                }
            });
        }

        internal static void WriteEncryptedContentInfo(AsnWriter writer, EncryptedContentInfo enc)
        {
            writer.WriteSequence(w =>
            {
                w.WriteOid(enc.ContentType);
                WriteAlgorithmIdentifier(w, enc.ContentEncryptionAlgorithm);
                if (enc.EncryptedContent != null)
                {
                    w.WriteImplicit(0, enc.EncryptedContent);
                }
            });
        }

        internal static void WriteSignerInfo(AsnWriter writer, SignerInfo signer)
        {
            writer.WriteSequence(w =>
            {
                w.WriteInt32(signer.Version);
                WriteSignerIdentifier(w, signer.Sid);
                WriteAlgorithmIdentifier(w, signer.DigestAlgorithm);

                if (signer.SignedAttributes != null && signer.SignedAttributes.Count > 0)
                {
                    byte[] attrs = EncodeAttributes(signer.SignedAttributes);
                    w.WriteImplicitConstructed(0, attrs);
                }

                WriteAlgorithmIdentifier(w, signer.SignatureAlgorithm);
                w.WriteOctetString(signer.Signature);

                if (signer.UnsignedAttributes != null && signer.UnsignedAttributes.Count > 0)
                {
                    byte[] attrs = EncodeAttributes(signer.UnsignedAttributes);
                    w.WriteImplicitConstructed(1, attrs);
                }
            });
        }

        internal static void WriteSignerIdentifier(AsnWriter writer, SignerIdentifier sid)
        {
            if (sid.Type == SignerIdentifierType.IssuerAndSerialNumber)
            {
                writer.WriteSequence(w =>
                {
                    w.WriteEncoded(sid.IssuerName!);
                    w.WriteInteger(sid.SerialNumber!);
                });
            }
            else
            {
                writer.WriteImplicit(0, sid.SubjectKeyIdentifier!);
            }
        }

        internal static void WriteRecipientInfo(AsnWriter writer, RecipientInfo recipient)
        {
            writer.WriteSequence(w =>
            {
                w.WriteInt32(recipient.Version);
                WriteSignerIdentifier(w, recipient.Rid);
                WriteAlgorithmIdentifier(w, recipient.KeyEncryptionAlgorithm);
                w.WriteOctetString(recipient.EncryptedKey);
            });
        }

        internal static byte[] EncodeAttributes(IReadOnlyList<CmsAttribute> attributes)
        {
            var encodedAttrs = new List<byte[]>();
            foreach (var attr in attributes)
            {
                var attrWriter = new AsnWriter();
                attrWriter.WriteSequence(w =>
                {
                    w.WriteOid(attr.Oid);
                    w.WriteSet(valueSet =>
                    {
                        foreach (byte[] value in attr.Values)
                        {
                            valueSet.WriteEncoded(value);
                        }
                    });
                });
                encodedAttrs.Add(attrWriter.ToArray());
            }

            encodedAttrs.Sort(ByteArrayComparer);

            var result = new AsnWriter();
            foreach (byte[] encoded in encodedAttrs)
            {
                result.WriteEncoded(encoded);
            }

            return result.ToArray();
        }

        /// <summary>
        ///     Encodes attributes as a DER <c>SET OF</c> (tag 0x31, length, the attributes in DER
        ///     order). This is the form the signature over the signed attributes is made over
        ///     (RFC 5652 §5.4); in the SignerInfo the same content is stored with the tag [0].
        /// </summary>
        internal static byte[] EncodeAttributesSet(IReadOnlyList<CmsAttribute> attributes)
        {
            byte[] content = EncodeAttributes(attributes);
            byte[] length = Asn1.DerLength.Encode(content.Length);
            byte[] result = new byte[1 + length.Length + content.Length];
            result[0] = 0x31;
            Array.Copy(length, 0, result, 1, length.Length);
            Array.Copy(content, 0, result, 1 + length.Length, content.Length);
            return result;
        }

        internal static int ByteArrayComparer(byte[] a, byte[] b)
        {
            int len = Math.Min(a.Length, b.Length);
            for (int i = 0; i < len; i++)
            {
                int cmp = a[i].CompareTo(b[i]);
                if (cmp != 0)
                {
                    return cmp;
                }
            }

            return a.Length.CompareTo(b.Length);
        }
    }
}
