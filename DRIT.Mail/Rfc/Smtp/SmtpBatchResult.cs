namespace DRIT.Mail.Rfc.Smtp
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     The result of a batch <see cref="SmtpClient.Send(IEnumerable{MimeMessage})"/>
    ///     operation. Immutable.
    /// </summary>
    public sealed class SmtpBatchResult
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpBatchResult"/> class.
        /// </summary>
        /// <param name="total">The total number of messages in the batch.</param>
        /// <param name="succeeded">The number of messages successfully accepted.</param>
        /// <param name="failed">The number of messages that failed.</param>
        /// <param name="results">Per-message delivery results, in order.</param>
        /// <param name="aborted">
        ///     Whether the batch was aborted early due to a fatal transport
        ///     error or a 421 (service not available) response.
        /// </param>
        public SmtpBatchResult(
            int total,
            int succeeded,
            int failed,
            IReadOnlyList<SmtpDeliveryResult> results,
            bool aborted)
        {
            this.Total = total;
            this.Succeeded = succeeded;
            this.Failed = failed;
            this.Results = results ?? Array.Empty<SmtpDeliveryResult>();
            this.Aborted = aborted;
        }

        /// <summary>
        ///     Gets the total number of messages in the batch.
        /// </summary>
        public int Total { get; }

        /// <summary>
        ///     Gets the number of messages successfully accepted for delivery.
        /// </summary>
        public int Succeeded { get; }

        /// <summary>
        ///     Gets the number of messages that failed.
        /// </summary>
        public int Failed { get; }

        /// <summary>
        ///     Gets the per-message delivery results, in the order the messages
        ///     were supplied.
        /// </summary>
        public IReadOnlyList<SmtpDeliveryResult> Results { get; }

        /// <summary>
        ///     Gets a value indicating whether the batch was aborted early due
        ///     to a fatal transport error or a 421 (service not available)
        ///     response. When <c>true</c>, <see cref="Results"/> contains only
        ///     the messages processed before the abort.
        /// </summary>
        public bool Aborted { get; }

        /// <summary>
        ///     Returns the string representation of this result.
        /// </summary>
        public override string ToString()
        {
            return this.Aborted
                ? $"Aborted: {this.Succeeded}/{this.Total} succeeded"
                : $"Complete: {this.Succeeded}/{this.Total} succeeded";
        }
    }
}