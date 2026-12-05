namespace DRIT.Mail.Comparison
{
    using System.Collections.Generic;

    /// <summary>
    /// Holds the list of differences found when comparing two mail-related objects.
    /// </summary>
    public class MailMessageDifferences
    {
        private readonly List<string> differences = new List<string>();

        /// <summary>
        /// Gets a value indicating whether the compared objects are equal
        /// (i.e. no differences were recorded).
        /// </summary>
        public bool AreEqual => this.differences.Count == 0;

        /// <summary>
        /// Gets the read-only list of human-readable difference descriptions.
        /// </summary>
        public IReadOnlyList<string> Differences => this.differences;

        internal void Add(string description)
        {
            this.differences.Add(description);
        }
    }
}
