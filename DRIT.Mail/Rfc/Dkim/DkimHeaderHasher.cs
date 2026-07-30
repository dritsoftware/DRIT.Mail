namespace DRIT.Mail.Rfc.Dkim
{
    using System;
    using System.Collections.Generic;
    using System.Security.Cryptography;
    using System.Text;

    /// <summary>
    ///     Computes the DKIM header hash for signing and verification (RFC 6376 §3.7).
    ///     The header hash is computed over the canonicalized signed headers (in the
    ///     order listed in the h= tag) followed by the canonicalized DKIM-Signature
    ///     header itself (with the b= value emptied).
    /// </summary>
    internal static class DkimHeaderHasher
    {
        /// <summary>
        ///     Computes the hash of the signed headers and the DKIM-Signature header
        ///     (with b= emptied), for use in signing or verification.
        /// </summary>
        /// <param name="message">The parsed message.</param>
        /// <param name="header">The DKIM-Signature header (with b= already emptied in its serialized form).</param>
        /// <param name="headerCanonicalization">The header canonicalization mode.</param>
        /// <param name="algorithm">The signing algorithm (determines the hash function).</param>
        /// <returns>The raw hash bytes.</returns>
        public static byte[] Compute(
            DkimParsedMessage message,
            DkimSignatureHeader header,
            DkimCanonicalizationMode headerCanonicalization,
            DkimSigningAlgorithm algorithm)
        {
            byte[] headerData = BuildHeaderData(message, header, headerCanonicalization);
            return DkimBodyHasher.ComputeHash(headerData, algorithm);
        }

        /// <summary>
        ///     Builds the byte buffer that is hashed for signing/verification: the
        ///     canonicalized signed headers (in h= order) followed by the canonicalized
        ///     DKIM-Signature header with b= emptied.
        /// </summary>
        public static byte[] BuildHeaderData(
            DkimParsedMessage message,
            DkimSignatureHeader header,
            DkimCanonicalizationMode headerCanonicalization)
        {
            var buffer = new List<byte>();

            IReadOnlyList<string> signedHeaderNames = header.SignedHeaders;
            var consumed = new bool[message.Headers.Count];

            foreach (string name in signedHeaderNames)
            {
                for (int i = 0; i < message.Headers.Count; i++)
                {
                    if (consumed[i])
                    {
                        continue;
                    }

                    DkimRawHeader raw = message.Headers[i];
                    if (string.Equals(raw.Name, name, StringComparison.OrdinalIgnoreCase))
                    {
                        byte[] canonicalized = DkimCanonicalizer.CanonicalizeHeader(raw.RawBytes, headerCanonicalization);
                        buffer.AddRange(canonicalized);
                        consumed[i] = true;
                        break;
                    }
                }
            }

            string dkimHeaderValue = header.ToString(includeSignature: false);
            byte[] dkimHeaderBytes = Encoding.ASCII.GetBytes("DKIM-Signature:" + dkimHeaderValue + "\r\n");
            byte[] canonicalizedDkim = DkimCanonicalizer.CanonicalizeHeader(dkimHeaderBytes, headerCanonicalization);
            buffer.AddRange(canonicalizedDkim);

            return buffer.ToArray();
        }
    }
}