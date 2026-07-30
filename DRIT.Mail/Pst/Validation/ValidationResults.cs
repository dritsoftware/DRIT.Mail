namespace DRIT.Mail.Pst.Validation
{
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    ///     Collects validation issues found while reading or validating a PST file.
    /// </summary>
    /// <remarks>
    /// <para>
    ///     This class maintains two parallel collections:
    /// </para>
    /// <list type="bullet">
    ///     <item>
    ///         <term><see cref="Issues"/></term>
    ///         <description>The structured list of <see cref="ValidationIssue"/> objects with
    ///         severity, layer, component, offset, and node ID. New code should use
    ///         <see cref="AddError"/>, <see cref="AddWarning"/>, and <see cref="AddInfo"/>
    ///         to record issues.</description>
    ///     </item>
    ///     <item>
    ///         <term><see cref="Items"/></term>
    ///         <description>The legacy <see cref="List{T}"/> of message strings. Existing
    ///         code that calls <c>Items.Add(string)</c> continues to work; the string is
    ///         also wrapped in a <see cref="ValidationIssue"/> with
    ///         <see cref="ValidationSeverity.Error"/> and added to <see cref="Issues"/>.
    ///         This property is deprecated in favor of <see cref="Issues"/>.</description>
    ///     </item>
    /// </list>
    /// </remarks>
    public class ValidationResults
    {
        private readonly List<ValidationIssue> _issues;

        private readonly List<string> _items;

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationResults"/> class.
        /// </summary>
        public ValidationResults()
        {
            _issues = new List<ValidationIssue>();
            _items = new List<string>();
        }

        /// <summary>
        ///     Gets the structured list of validation issues.
        /// </summary>
        public List<ValidationIssue> Issues
        {
            get { return _issues; }
        }

        /// <summary>
        ///     Gets the legacy list of validation message strings.
        /// </summary>
        /// <remarks>
        ///     This property is maintained for backward compatibility. Adding a string to
        ///     this list also creates a <see cref="ValidationIssue"/> in <see cref="Issues"/>.
        ///     New code should use <see cref="AddError"/>, <see cref="AddWarning"/>, or
        ///     <see cref="AddInfo"/> instead.
        /// </remarks>
        public List<string> Items
        {
            get { return _items; }
        }

        /// <summary>
        ///     Gets a value indicating whether any <see cref="ValidationSeverity.Error"/>
        ///     issues have been recorded.
        /// </summary>
        public bool HasErrors
        {
            get { return _issues.Any(i => i.Severity == ValidationSeverity.Error); }
        }

        /// <summary>
        ///     Gets a value indicating whether any <see cref="ValidationSeverity.Warning"/>
        ///     issues have been recorded.
        /// </summary>
        public bool HasWarnings
        {
            get { return _issues.Any(i => i.Severity == ValidationSeverity.Warning); }
        }

        /// <summary>
        ///     Gets the number of issues with the specified severity.
        /// </summary>
        /// <param name="severity">The severity to count.</param>
        /// <returns>The number of issues with the specified severity.</returns>
        public int CountBySeverity(ValidationSeverity severity)
        {
            return _issues.Count(i => i.Severity == severity);
        }

        /// <summary>
        ///     Records an error-level validation issue.
        /// </summary>
        /// <param name="layer">The PST layer where the issue was detected.</param>
        /// <param name="component">The component that detected the issue.</param>
        /// <param name="message">A human-readable description of the issue.</param>
        public void AddError(string layer, string component, string message)
        {
            AddIssue(ValidationSeverity.Error, layer, component, message, null, null, null);
        }

        /// <summary>
        ///     Records an error-level validation issue with a file offset.
        /// </summary>
        /// <param name="layer">The PST layer where the issue was detected.</param>
        /// <param name="component">The component that detected the issue.</param>
        /// <param name="message">A human-readable description of the issue.</param>
        /// <param name="offset">The byte offset in the PST file, if known.</param>
        public void AddError(string layer, string component, string message, long? offset)
        {
            AddIssue(ValidationSeverity.Error, layer, component, message, offset, null, null);
        }

        /// <summary>
        ///     Records an error-level validation issue with a file offset and node ID.
        /// </summary>
        /// <param name="layer">The PST layer where the issue was detected.</param>
        /// <param name="component">The component that detected the issue.</param>
        /// <param name="message">A human-readable description of the issue.</param>
        /// <param name="offset">The byte offset in the PST file, if known.</param>
        /// <param name="nodeId">The node or block identifier (NID/BID), if known.</param>
        public void AddError(string layer, string component, string message, long? offset, long? nodeId)
        {
            AddIssue(ValidationSeverity.Error, layer, component, message, offset, nodeId, null);
        }

        /// <summary>
        ///     Records an error-level validation issue from a caught exception.
        /// </summary>
        /// <param name="layer">The PST layer where the issue was detected.</param>
        /// <param name="component">The component that detected the issue.</param>
        /// <param name="message">A human-readable description of the issue.</param>
        /// <param name="exception">The exception that was caught.</param>
        public void AddError(string layer, string component, string message, System.Exception exception)
        {
            AddIssue(ValidationSeverity.Error, layer, component, message, null, null, exception);
        }

        /// <summary>
        ///     Records a warning-level validation issue.
        /// </summary>
        /// <param name="layer">The PST layer where the issue was detected.</param>
        /// <param name="component">The component that detected the issue.</param>
        /// <param name="message">A human-readable description of the issue.</param>
        public void AddWarning(string layer, string component, string message)
        {
            AddIssue(ValidationSeverity.Warning, layer, component, message, null, null, null);
        }

        /// <summary>
        ///     Records a warning-level validation issue with a file offset.
        /// </summary>
        /// <param name="layer">The PST layer where the issue was detected.</param>
        /// <param name="component">The component that detected the issue.</param>
        /// <param name="message">A human-readable description of the issue.</param>
        /// <param name="offset">The byte offset in the PST file, if known.</param>
        public void AddWarning(string layer, string component, string message, long? offset)
        {
            AddIssue(ValidationSeverity.Warning, layer, component, message, offset, null, null);
        }

        /// <summary>
        ///     Records an informational validation issue.
        /// </summary>
        /// <param name="layer">The PST layer where the issue was detected.</param>
        /// <param name="component">The component that detected the issue.</param>
        /// <param name="message">A human-readable description of the issue.</param>
        public void AddInfo(string layer, string component, string message)
        {
            AddIssue(ValidationSeverity.Info, layer, component, message, null, null, null);
        }

        /// <summary>
        ///     Records a fully-specified validation issue.
        /// </summary>
        /// <param name="severity">The severity of the issue.</param>
        /// <param name="layer">The PST layer where the issue was detected.</param>
        /// <param name="component">The component that detected the issue.</param>
        /// <param name="message">A human-readable description of the issue.</param>
        /// <param name="offset">The byte offset in the PST file, if known.</param>
        /// <param name="nodeId">The node or block identifier (NID/BID), if known.</param>
        public void AddIssue(ValidationSeverity severity, string layer, string component,
            string message, long? offset, long? nodeId)
        {
            AddIssue(severity, layer, component, message, offset, nodeId, null);
        }

        /// <summary>
        ///     Records a fully-specified validation issue, including an optional exception.
        /// </summary>
        public void AddIssue(ValidationSeverity severity, string layer, string component,
            string message, long? offset, long? nodeId, System.Exception exception)
        {
            var issue = new ValidationIssue
            {
                Severity = severity,
                Layer = layer,
                Component = component,
                Message = message,
                Offset = offset,
                NodeId = nodeId,
                Exception = exception
            };
            _issues.Add(issue);
            _items.Add(message);
        }

        /// <summary>
        ///     Removes all recorded issues.
        /// </summary>
        public void Clear()
        {
            _issues.Clear();
            _items.Clear();
        }
    }
}
