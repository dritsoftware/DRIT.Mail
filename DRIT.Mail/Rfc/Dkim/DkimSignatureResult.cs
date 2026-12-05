namespace DRIT.Mail.Rfc.Dkim
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     Result of DKIM verification for a single signature (RFC 6376 §6).
    /// </summary>
    public sealed class DkimSignatureResult
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DkimSignatureResult"/> class.
        /// </summary>
        public DkimSignatureResult(
            DkimVerificationStatus status,
            string? failureReason,
            string domain,
            string selector,
            string? identity,
            DkimSigningAlgorithm algorithm,
            DateTimeOffset? signedAt,
            DateTimeOffset? expiresAt,
            IReadOnlyList<string> signedHeaders)
        {
            this.Status = status;
            this.FailureReason = failureReason;
            this.Domain = domain;
            this.Selector = selector;
            this.Identity = identity;
            this.Algorithm = algorithm;
            this.SignedAt = signedAt;
            this.ExpiresAt = expiresAt;
            this.SignedHeaders = signedHeaders;
        }

        /// <summary>
        ///     Gets the verification status.
        /// </summary>
        public DkimVerificationStatus Status { get; }

        /// <summary>
        ///     Gets the failure reason, or null if the signature passed.
        /// </summary>
        public string? FailureReason { get; }

        /// <summary>
        ///     Gets the signing domain (d= tag).
        /// </summary>
        public string Domain { get; }

        /// <summary>
        ///     Gets the selector (s= tag).
        /// </summary>
        public string Selector { get; }

        /// <summary>
        ///     Gets the signer identity (i= tag), or null if absent.
        /// </summary>
        public string? Identity { get; }

        /// <summary>
        ///     Gets the signing algorithm (a= tag).
        /// </summary>
        public DkimSigningAlgorithm Algorithm { get; }

        /// <summary>
        ///     Gets the signing timestamp (t= tag), or null if absent.
        /// </summary>
        public DateTimeOffset? SignedAt { get; }

        /// <summary>
        ///     Gets the signature expiration (x= tag), or null if absent.
        /// </summary>
        public DateTimeOffset? ExpiresAt { get; }

        /// <summary>
        ///     Gets the signed header fields (h= tag).
        /// </summary>
        public IReadOnlyList<string> SignedHeaders { get; }

        /// <summary>
        ///     Gets the number of bytes of the canonicalized body that the signature covers (the <c>l=</c> tag), or null
        ///     when the signature covers the whole body.
        /// </summary>
        public long? SignedBodyLength { get; internal set; }

        /// <summary>
        ///     Gets the number of bytes of the canonicalized body after <see cref="SignedBodyLength"/>: text that the
        ///     signature does not cover (it may have been added after signing). Zero when the signature covers the whole
        ///     body; null when the body was not checked (the signature failed before).
        /// </summary>
        public long? UnsignedBodyLength { get; internal set; }

        /// <summary>
        ///     Creates a successful result.
        /// </summary>
        /// <param name="header">Specifies the header value.</param>
        internal static DkimSignatureResult Passed(DkimSignatureHeader header)
        {
            return new DkimSignatureResult(
                DkimVerificationStatus.Passed,
                null,
                header.Domain,
                header.Selector,
                header.Identity,
                header.Algorithm,
                header.Timestamp,
                header.Expiration,
                header.SignedHeaders);
        }

        /// <summary>
        ///     Creates a failed result with the given reason.
        /// </summary>
        /// <param name="header">Specifies the header value.</param>
        /// <param name="status">Specifies the status value.</param>
        /// <param name="reason">Specifies the reason value.</param>
        internal static DkimSignatureResult Failed(DkimSignatureHeader? header, DkimVerificationStatus status, string reason)
        {
            return new DkimSignatureResult(
                status,
                reason,
                header?.Domain ?? string.Empty,
                header?.Selector ?? string.Empty,
                header?.Identity,
                header?.Algorithm ?? DkimSigningAlgorithm.RsaSha256,
                header?.Timestamp,
                header?.Expiration,
                header?.SignedHeaders ?? Array.Empty<string>());
        }

        /// <summary>
        ///     Creates a skipped result (testing mode).
        /// </summary>
        /// <param name="header">Specifies the header value.</param>
        /// <param name="reason">Specifies the reason value.</param>
        internal static DkimSignatureResult Skipped(DkimSignatureHeader header, string reason)
        {
            return new DkimSignatureResult(
                DkimVerificationStatus.Skipped,
                reason,
                header.Domain,
                header.Selector,
                header.Identity,
                header.Algorithm,
                header.Timestamp,
                header.Expiration,
                header.SignedHeaders);
        }
    }
}
