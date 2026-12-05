namespace DRIT.Mail.Rfc.SMime
{
    using System.Collections.Generic;

    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     The result of S/MIME signature verification (RFC 5751 §3.4).
    /// </summary>
    public sealed class SMimeVerificationResult
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SMimeVerificationResult"/> class.
        /// </summary>
        public SMimeVerificationResult(
            bool isSigned,
            IReadOnlyList<SMimeSignatureInfo> signatures,
            MimeMessage? content)
        {
            this.IsSigned = isSigned;
            this.Signatures = signatures;
            this.Content = content;
        }

        /// <summary>
        ///     Gets a value indicating whether the message is S/MIME signed (detached or
        ///     opaque).
        /// </summary>
        public bool IsSigned { get; }

        /// <summary>
        ///     Gets the verification result for each SignerInfo in the SignedData. Empty
        ///     when <see cref="IsSigned"/> is false.
        /// </summary>
        public IReadOnlyList<SMimeSignatureInfo> Signatures { get; }

        /// <summary>
        ///     Gets the extracted content message, or null if the message is not signed or
        ///     the content could not be extracted.
        /// </summary>
        public MimeMessage? Content { get; }

        /// <summary>
        ///     Gets a value indicating whether at least one signature is valid.
        /// </summary>
        public bool HasValidSignature
        {
            get
            {
                foreach (var sig in this.Signatures)
                {
                    if (sig.IsValid)
                    {
                        return true;
                    }
                }

                return false;
            }
        }
    }
}
