namespace DRIT.Mail.Pst.Validation
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    ///     Applies repair actions to validation issues found in a PST file.
    /// </summary>
    /// <remarks>
    /// <para>
    ///     After reading a PST file and collecting <see cref="ValidationIssue"/> objects
    ///     via <see cref="AbstractPstFile.Validate"/>, this class iterates all issues
    ///     that have a non-null <see cref="ValidationIssue.RepairAction"/> and applies
    ///     them. After all repairs are applied, the caller should re-validate to confirm
    ///     the issues are resolved.
    /// </para>
    /// <para>
    ///     Not all issues are repairable. An issue is only repairable if the read-path
    ///     code that detected it also set a <see cref="ValidationIssue.RepairAction"/>
    ///     delegate. Issues without a repair action are skipped.
    /// </para>
    /// </remarks>
    public class PstRepair
    {
        private readonly ValidationResults _results;

        /// <summary>
        ///     Initializes a new instance of <see cref="PstRepair"/> with the specified
        ///     validation results.
        /// </summary>
        /// <param name="results">The validation results containing issues to repair.</param>
        public PstRepair(ValidationResults results)
        {
            if (results == null)
            {
                throw new ArgumentNullException(nameof(results));
            }
            _results = results;
        }

        /// <summary>
        ///     Gets the number of issues that have an associated repair action.
        /// </summary>
        public int RepairableIssueCount
        {
            get { return _results.Issues.Count(i => i.IsRepairable); }
        }

        /// <summary>
        ///     Gets the list of repair results, populated after <see cref="ApplyRepairs"/>
        ///     is called.
        /// </summary>
        public List<RepairResult> RepairResults { get; } = new List<RepairResult>();

        /// <summary>
        ///     Applies all repair actions for issues that have one.
        /// </summary>
        /// <returns>
        ///     The number of repairs successfully applied.
        /// </returns>
        /// <remarks>
        ///     Each repair action is invoked in a try/catch. If a repair throws, the
        ///     exception is recorded in <see cref="RepairResults"/> and the next repair
        ///     is attempted. This ensures one failed repair does not prevent others.
        /// </remarks>
        public int ApplyRepairs()
        {
            int applied = 0;
            RepairResults.Clear();

            foreach (var issue in _results.Issues.Where(i => i.IsRepairable).ToList())
            {
                var result = new RepairResult
                {
                    Issue = issue
                };

                try
                {
                    issue.RepairAction(issue);
                    result.Success = true;
                    applied++;
                }
                catch (Exception ex)
                {
                    result.Success = false;
                    result.Error = ex;
                }

                RepairResults.Add(result);
            }

            return applied;
        }
    }

    /// <summary>
    ///     Represents the result of applying a single repair action.
    /// </summary>
    public class RepairResult
    {
        /// <summary>
        ///     The issue that was repaired (or attempted).
        /// </summary>
        public ValidationIssue Issue { get; set; }

        /// <summary>
        ///     <see langword="true"/> if the repair was applied successfully;
        ///     <see langword="false"/> if the repair threw an exception.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        ///     The exception thrown by the repair action, if it failed.
        ///     <see langword="null"/> if the repair succeeded.
        /// </summary>
        public Exception Error { get; set; }

        /// <summary>
        ///     Returns a string representation of this repair result.
        /// </summary>
        public override string ToString()
        {
            if (Success)
            {
                return string.Format("Repaired: {0}", Issue);
            }
            return string.Format("Failed to repair: {0} — {1}", Issue, Error != null ? Error.Message : "unknown error");
        }
    }
}