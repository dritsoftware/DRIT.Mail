namespace DRIT.Mail.Rfc.Dkim
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     Signs messages with DKIM (RFC 6376 §5). The signer adds a DKIM-Signature
    ///     header to a message by computing the body hash, canonicalizing the signed
    ///     headers, and signing the result with an RSA private key.
    /// </summary>
    public sealed class DkimSigner
    {
        private static readonly string[] DefaultSignedHeaders =
        {
            "From", "To", "Subject", "Date", "Message-ID",
        };

        private readonly DkimSignerOptions options;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DkimSigner"/> class with the
        ///     specified options.
        /// </summary>
        public DkimSigner(DkimSignerOptions options)
        {
            this.options = options ?? throw new ArgumentNullException(nameof(options));

            if (string.IsNullOrEmpty(options.Domain))
            {
                throw new DkimException("DKIM signer options must specify a domain.");
            }

            if (string.IsNullOrEmpty(options.Selector))
            {
                throw new DkimException("DKIM signer options must specify a selector.");
            }

            if (options.PrivateKey == null)
            {
                throw new DkimException("DKIM signer options must specify a private key.");
            }
        }

        /// <summary>
        ///     Signs the given raw message bytes and returns the signed message bytes.
        ///     This is the preferred overload because DKIM operates on the exact byte
        ///     representation of the message.
        /// </summary>
        public byte[] Sign(byte[] messageBytes)
        {
            if (messageBytes == null)
            {
                throw new ArgumentNullException(nameof(messageBytes));
            }

            DkimParsedMessage message = DkimMessageParser.Parse(messageBytes);
            string dkimHeader = this.BuildDkimSignatureHeader(message);
            byte[] dkimHeaderBytes = Encoding.ASCII.GetBytes(dkimHeader);

            byte[] result = new byte[dkimHeaderBytes.Length + messageBytes.Length];
            Array.Copy(dkimHeaderBytes, 0, result, 0, dkimHeaderBytes.Length);
            Array.Copy(messageBytes, 0, result, dkimHeaderBytes.Length, messageBytes.Length);
            return result;
        }

        /// <summary>
        ///     Signs the message read from <paramref name="input"/> and writes the signed
        ///     message to <paramref name="output"/>.
        /// </summary>
        public void Sign(Stream input, Stream output)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            byte[] messageBytes = ReadAllBytes(input);
            byte[] signed = this.Sign(messageBytes);
            output.Write(signed, 0, signed.Length);
        }

        /// <summary>
        ///     Signs a <see cref="MimeMessage"/> by serializing it first, then signing the
        ///     serialized bytes. The result is a new <see cref="MimeMessage"/> with the
        ///     DKIM-Signature header prepended.
        /// </summary>
        public MimeMessage Sign(MimeMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            byte[] messageBytes;
            using (var memory = new MemoryStream())
            {
                message.Write(memory);
                messageBytes = memory.ToArray();
            }

            byte[] signedBytes = this.Sign(messageBytes);
            using (var memory = new MemoryStream(signedBytes))
            {
                return MimeMessage.Load(memory);
            }
        }

        private string BuildDkimSignatureHeader(DkimParsedMessage message)
        {
            IReadOnlyList<string> signedHeaders = this.ResolveSignedHeaders(message);

            string bodyHash = DkimBodyHasher.Compute(
                message.Body,
                this.options.BodyCanonicalization,
                this.options.Algorithm,
                this.options.BodyLength);

            DateTimeOffset now = DateTimeOffset.UtcNow;
            DateTimeOffset? expiration = this.options.Expiration.HasValue
                ? now + this.options.Expiration.Value
                : (DateTimeOffset?)null;

            var header = new DkimSignatureHeader(
                version: 1,
                algorithm: this.options.Algorithm,
                signature: null,
                bodyHash: bodyHash,
                headerCanonicalization: this.options.HeaderCanonicalization,
                bodyCanonicalization: this.options.BodyCanonicalization,
                domain: this.options.Domain,
                signedHeaders: signedHeaders,
                identity: this.options.Identity,
                bodyLength: this.options.BodyLength,
                queryMethod: "dns/txt",
                selector: this.options.Selector,
                timestamp: this.options.IncludeTimestamp ? now : (DateTimeOffset?)null,
                expiration: expiration,
                copiedHeaders: Array.Empty<string>());

            byte[] headerHash = DkimHeaderHasher.Compute(
                message,
                header,
                this.options.HeaderCanonicalization,
                this.options.Algorithm);

            byte[] signature = this.SignHash(headerHash);

            var signedHeader = new DkimSignatureHeader(
                version: header.Version,
                algorithm: header.Algorithm,
                signature: Convert.ToBase64String(signature),
                bodyHash: header.BodyHash,
                headerCanonicalization: header.HeaderCanonicalization,
                bodyCanonicalization: header.BodyCanonicalization,
                domain: header.Domain,
                signedHeaders: header.SignedHeaders,
                identity: header.Identity,
                bodyLength: header.BodyLength,
                queryMethod: header.QueryMethod,
                selector: header.Selector,
                timestamp: header.Timestamp,
                expiration: header.Expiration,
                copiedHeaders: header.CopiedHeaders);

            string unfolded = signedHeader.ToString(includeSignature: true);
            return DkimSignatureFormatter.Format(unfolded);
        }

        private byte[] SignHash(byte[] hash)
        {
            HashAlgorithmName hashName = this.options.Algorithm == DkimSigningAlgorithm.RsaSha1
                ? HashAlgorithmName.SHA1
                : HashAlgorithmName.SHA256;

            return this.options.PrivateKey!.SignHash(hash, hashName, RSASignaturePadding.Pkcs1);
        }

        private IReadOnlyList<string> ResolveSignedHeaders(DkimParsedMessage message)
        {
            List<string> result;
            if (this.options.SignedHeaders != null && this.options.SignedHeaders.Count > 0)
            {
                result = new List<string>(this.options.SignedHeaders);
            }
            else
            {
                result = new List<string>(DefaultSignedHeaders);
            }

            bool hasFrom = result.Any(h => string.Equals(h, "From", StringComparison.OrdinalIgnoreCase));
            if (!hasFrom)
            {
                result.Insert(0, "From");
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
    }
}