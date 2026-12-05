namespace DRIT.Mail.Conversion
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// An item (a file or a message) that an import or export could not convert.
    /// </summary>
    public sealed class ConversionFailure
    {
        internal ConversionFailure(string item, Exception exception)
        {
            this.Item = item;
            this.Exception = exception;
        }

        /// <summary>
        /// Gets the file (import) or the message (export: the folder and the subject) that failed.
        /// </summary>
        public string Item { get; }

        /// <summary>
        /// Gets the reason.
        /// </summary>
        public Exception Exception { get; }

        /// <summary>
        /// Gets the message of the reason.
        /// </summary>
        public string Message => this.Exception.Message;

        /// <inheritdoc/>
        public override string ToString()
        {
            return this.Item + ": " + this.Exception.Message;
        }
    }

    /// <summary>
    /// The result of an import into a PST folder: how many items were imported and which ones were not.
    /// </summary>
    public sealed class PstImportResult
    {
        private readonly List<ConversionFailure> failures = new List<ConversionFailure>();
        private readonly List<string> warnings = new List<string>();

        /// <summary>
        /// Gets what was imported with a loss: an item that was converted but not completely (for example an appointment
        /// whose recurrence rule cannot be held by an Outlook recurrence).
        /// </summary>
        public IReadOnlyList<string> Warnings => this.warnings;

        internal IList<string> WarningList => this.warnings;

        /// <summary>
        /// Gets the number of items that were imported.
        /// </summary>
        public int ImportedCount { get; internal set; }

        /// <summary>
        /// Gets the items that could not be imported, with the reason.
        /// </summary>
        public IReadOnlyList<ConversionFailure> Failures => this.failures;

        /// <summary>
        /// Gets a value indicating whether every item was imported.
        /// </summary>
        public bool Succeeded => this.failures.Count == 0;

        /// <summary>
        /// Gets the number of imported items, so that the result can still be used as the count that the import methods
        /// returned before.
        /// </summary>
        /// <param name="result">The result.</param>
        public static implicit operator int(PstImportResult result)
        {
            return result == null ? 0 : result.ImportedCount;
        }

        internal void AddFailure(string item, Exception exception)
        {
            this.failures.Add(new ConversionFailure(item, exception));
        }
    }

    /// <summary>
    /// The result of an export of the messages, contacts or appointments of a PST folder.
    /// </summary>
    public sealed class PstExportResult
    {
        private readonly List<ConversionFailure> failures = new List<ConversionFailure>();

        /// <summary>
        /// Gets the number of files that were written.
        /// </summary>
        public int ExportedCount { get; internal set; }

        /// <summary>
        /// Gets the items that could not be exported, with the reason.
        /// </summary>
        public IReadOnlyList<ConversionFailure> Failures => this.failures;

        /// <summary>
        /// Gets a value indicating whether every item was exported.
        /// </summary>
        public bool Succeeded => this.failures.Count == 0;

        internal void AddFailure(string item, Exception exception)
        {
            this.failures.Add(new ConversionFailure(item, exception));
        }
    }
}
