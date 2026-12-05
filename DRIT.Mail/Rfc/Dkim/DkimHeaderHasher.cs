namespace DRIT.Mail.Rfc.Dkim
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    ///     Computes the DKIM header hash for signing and verification (RFC 6376 §3.7).
    ///     The header hash is computed over the canonicalized signed headers (in the
    ///     order listed in the h= tag, each name taking the last instance that is not yet
    ///     used) followed by the canonicalized DKIM-Signature header itself with the b=
    ///     value emptied and <b>without</b> its terminating CRLF.
    /// </summary>
    internal static class DkimHeaderHasher
    {
        /// <summary>
        ///     Computes the hash for signing: the DKIM-Signature header is the one the signer
        ///     is going to write (folded by <see cref="DkimSignatureFormatter"/>, b= empty).
        /// </summary>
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
        ///     Computes the hash for verification: the DKIM-Signature header is the one that
        ///     was received, byte for byte, with only the value of b= removed.
        /// </summary>
        /// <param name="message">The parsed message.</param>
        /// <param name="header">The parsed signature header (for h=).</param>
        /// <param name="rawSignatureHeader">The raw bytes of the DKIM-Signature header as received.</param>
        /// <param name="headerCanonicalization">The header canonicalization of the signature.</param>
        /// <param name="algorithm">The hash algorithm of the signature.</param>
        public static byte[] ComputeForVerification(
            DkimParsedMessage message,
            DkimSignatureHeader header,
            byte[] rawSignatureHeader,
            DkimCanonicalizationMode headerCanonicalization,
            DkimSigningAlgorithm algorithm)
        {
            byte[] headerData = BuildHeaderData(
                message, header.SignedHeaders, RemoveSignatureValue(rawSignatureHeader), headerCanonicalization);
            return DkimBodyHasher.ComputeHash(headerData, algorithm);
        }

        /// <summary>
        ///     Builds the byte buffer that is hashed for signing: the canonicalized signed
        ///     headers followed by the canonicalized DKIM-Signature header with b= empty.
        /// </summary>
        public static byte[] BuildHeaderData(
            DkimParsedMessage message,
            DkimSignatureHeader header,
            DkimCanonicalizationMode headerCanonicalization)
        {
            byte[] signatureHeader = Encoding.ASCII.GetBytes(DkimSignatureFormatter.Format(header.ToString(includeSignature: false)));
            return BuildHeaderData(message, header.SignedHeaders, signatureHeader, headerCanonicalization);
        }

        /// <summary>
        ///     Removes the value of the b= tag from a raw DKIM-Signature header, leaving
        ///     everything else (folding, spacing, the other tags) as it is. The tag name is
        ///     matched exactly, so bh= is not touched.
        /// </summary>
        /// <param name="rawHeader">The raw header bytes (name, colon, value, CRLF).</param>
        /// <returns>The raw header with an empty b= value.</returns>
        internal static byte[] RemoveSignatureValue(byte[] rawHeader)
        {
            Encoding latin1 = Encoding.GetEncoding(28591);
            string text = latin1.GetString(rawHeader);
            int colon = text.IndexOf(':');
            if (colon < 0)
            {
                return rawHeader;
            }

            var result = new StringBuilder(text.Length);
            result.Append(text, 0, colon + 1);

            int position = colon + 1;
            while (position <= text.Length)
            {
                int semicolon = text.IndexOf(';', position);
                int end = semicolon < 0 ? text.Length : semicolon;
                string segment = text.Substring(position, end - position);

                int equals = segment.IndexOf('=');
                bool isSignature = equals >= 0 && segment.Substring(0, equals).Trim(' ', '\t', '\r', '\n') == "b";
                result.Append(isSignature ? segment.Substring(0, equals + 1) : segment);

                if (semicolon < 0)
                {
                    break;
                }

                result.Append(';');
                position = semicolon + 1;
            }

            return latin1.GetBytes(result.ToString());
        }

        private static byte[] BuildHeaderData(
            DkimParsedMessage message,
            IReadOnlyList<string> signedHeaderNames,
            byte[] rawSignatureHeader,
            DkimCanonicalizationMode headerCanonicalization)
        {
            var buffer = new List<byte>();
            var consumed = new bool[message.Headers.Count];

            foreach (string name in signedHeaderNames)
            {
                // RFC 6376 §5.4.2: the instances of a header are taken from the bottom up.
                for (int i = message.Headers.Count - 1; i >= 0; i--)
                {
                    if (consumed[i])
                    {
                        continue;
                    }

                    DkimRawHeader raw = message.Headers[i];
                    if (string.Equals(raw.Name, name.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        buffer.AddRange(DkimCanonicalizer.CanonicalizeHeader(raw.RawBytes, headerCanonicalization));
                        consumed[i] = true;
                        break;
                    }
                }
            }

            byte[] canonicalizedSignature = DkimCanonicalizer.CanonicalizeHeader(rawSignatureHeader, headerCanonicalization);
            int length = canonicalizedSignature.Length;
            if (length >= 2 && canonicalizedSignature[length - 2] == 0x0D && canonicalizedSignature[length - 1] == 0x0A)
            {
                length -= 2;
            }

            for (int i = 0; i < length; i++)
            {
                buffer.Add(canonicalizedSignature[i]);
            }

            return buffer.ToArray();
        }
    }
}
