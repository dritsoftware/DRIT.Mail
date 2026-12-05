namespace DRIT.Mail.Rfc.Dkim
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     Options for DKIM signing (RFC 6376 §5).
    /// </summary>
    public sealed class DkimSignerOptions
    {
        /// <summary>
        ///     Gets or sets the signing domain (d= tag).
        /// </summary>
        public string Domain { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the selector (s= tag).
        /// </summary>
        public string Selector { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the RSA private key used to sign the message.
        /// </summary>
        public System.Security.Cryptography.RSA? PrivateKey { get; set; }

        /// <summary>
        ///     Gets or sets the signing algorithm (a= tag). Defaults to RSA-SHA256,
        ///     the required algorithm.
        /// </summary>
        public DkimSigningAlgorithm Algorithm { get; set; } = DkimSigningAlgorithm.RsaSha256;

        /// <summary>
        ///     Gets or sets the header canonicalization mode (c= tag, first part).
        ///     Defaults to relaxed.
        /// </summary>
        public DkimCanonicalizationMode HeaderCanonicalization { get; set; } = DkimCanonicalizationMode.Relaxed;

        /// <summary>
        ///     Gets or sets the body canonicalization mode (c= tag, second part).
        ///     Defaults to relaxed.
        /// </summary>
        public DkimCanonicalizationMode BodyCanonicalization { get; set; } = DkimCanonicalizationMode.Relaxed;

        /// <summary>
        ///     Gets or sets the list of header fields to sign (h= tag). The From header
        ///     is always included. If null, a default set is used.
        /// </summary>
        public IReadOnlyList<string>? SignedHeaders { get; set; }

        /// <summary>
        ///     Gets or sets the signer identity (i= tag). If null, the i= tag is omitted.
        ///     If specified, the domain part must match <see cref="Domain"/>.
        /// </summary>
        public string? Identity { get; set; }

        /// <summary>
        ///     Gets or sets the body length count (l= tag). Null means no limit (the
        ///     entire canonicalized body is hashed).
        /// </summary>
        public long? BodyLength { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether to include the signing timestamp
        ///     (t= tag). Defaults to true.
        /// </summary>
        public bool IncludeTimestamp { get; set; } = true;

        /// <summary>
        ///     Gets or sets the signature expiration (x= tag), relative to the signing
        ///     time. Null means no expiration.
        /// </summary>
        public TimeSpan? Expiration { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether to include copied header fields
        ///     (z= tag) for debugging. Defaults to false.
        /// </summary>
        public bool IncludeCopiedHeaders { get; set; }
    }
}
