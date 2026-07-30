using System.Collections.Generic;
using DRIT.Mail.Msg.Office.Compound.Core;

namespace DRIT.Mail.Msg.Office.Compound.Validation
{
    /// <summary>
    /// Severity level of a validation issue.
    /// </summary>
    internal enum ValidationSeverity
    {
        /// <summary>Informational observation.</summary>
        Info,

        /// <summary>Potential issue that may cause problems.</summary>
        Warning,

        /// <summary>Definite structural error.</summary>
        Error,
    }

    /// <summary>
    /// A single validation issue found during compound file analysis.
    /// </summary>
    internal sealed class ValidationIssue
    {
        internal ValidationIssue(ValidationSeverity severity, CompoundErrorCode code, string message)
        {
            Severity = severity;
            Code = code;
            Message = message;
        }

        internal ValidationSeverity Severity { get; }
        internal CompoundErrorCode Code { get; }
        internal string Message { get; }
    }

    /// <summary>
    /// Report produced by the validation subsystem.
    /// </summary>
    internal sealed class ValidationReport
    {
        private readonly List<ValidationIssue> _issues = new List<ValidationIssue>();

        internal IReadOnlyList<ValidationIssue> Issues => _issues;

        internal bool HasErrors => _issues.Exists(i => i.Severity == ValidationSeverity.Error);

        internal bool HasWarnings => _issues.Exists(i => i.Severity == ValidationSeverity.Warning);

        internal void Add(ValidationIssue issue)
        {
            _issues.Add(issue);
        }

        internal void Add(ValidationSeverity severity, CompoundErrorCode code, string message)
        {
            _issues.Add(new ValidationIssue(severity, code, message));
        }
    }
}