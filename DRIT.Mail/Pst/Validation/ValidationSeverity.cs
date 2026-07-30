namespace DRIT.Mail.Pst.Validation
{
    /// <summary>
    ///     Severity levels for validation issues found while reading or validating a PST file.
    /// </summary>
    public enum ValidationSeverity
    {
        /// <summary>
        ///     Informational message; does not indicate a problem.
        /// </summary>
        Info = 0,

        /// <summary>
        ///     A non-fatal inconsistency that may indicate minor corruption or a non-standard
        ///     but recoverable condition. The file can still be read.
        /// </summary>
        Warning = 1,

        /// <summary>
        ///     A structural error that indicates corruption. The affected component may return
        ///     partial or default data, but the overall read operation continues so that as
        ///     many issues as possible are collected in a single pass.
        /// </summary>
        Error = 2
    }
}