namespace DRIT.Mail.Rfc.Dkim
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    ///     Result of DKIM verification for a message (RFC 6376 §6). A message may
    ///     contain multiple DKIM-Signature headers; each is verified independently.
    /// </summary>
    public sealed class DkimVerificationResult
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DkimVerificationResult"/> class.
        /// </summary>
        /// <param name="signatures">Specifies the signatures value.</param>
        public DkimVerificationResult(IReadOnlyList<DkimSignatureResult> signatures)
        {
            this.Signatures = signatures ?? Array.Empty<DkimSignatureResult>();
            this.HasValidSignature = this.Signatures.Any(s => s.Status == DkimVerificationStatus.Passed);
        }

        /// <summary>
        ///     Gets the verification result for each DKIM-Signature header in the message.
        /// </summary>
        public IReadOnlyList<DkimSignatureResult> Signatures { get; }

        /// <summary>
        ///     Gets a value indicating whether at least one signature passed verification.
        /// </summary>
        public bool HasValidSignature { get; }

        /// <summary>
        ///     Creates a result indicating no DKIM-Signature header was found.
        /// </summary>
        internal static DkimVerificationResult None()
        {
            var result = new DkimVerificationResult(Array.Empty<DkimSignatureResult>());
            return result;
        }
    }
}
