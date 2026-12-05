namespace DRIT.Mail.Rfc.Dkim
{
    /// <summary>
    ///     The outcome of verifying a single DKIM-Signature (RFC 6376 §6).
    /// </summary>
    public enum DkimVerificationStatus
    {
        /// <summary>
        ///     The signature was verified successfully.
        /// </summary>
        Passed,

        /// <summary>
        ///     The signature failed verification (body hash mismatch, signature
        ///     mismatch, or another hard failure).
        /// </summary>
        Failed,

        /// <summary>
        ///     A temporary error occurred (e.g., DNS timeout). The verifier may retry later.
        /// </summary>
        Temperror,

        /// <summary>
        ///     A permanent error occurred (malformed signature, malformed key, unsupported
        ///     algorithm).
        /// </summary>
        Permerror,

        /// <summary>
        ///     No DKIM-Signature header was found in the message.
        /// </summary>
        None,

        /// <summary>
        ///     The key record has the testing flag (t=y) set. The signature is syntactically
        ///     valid but must not be used for enforcement.
        /// </summary>
        Skipped,
    }
}
