namespace DRIT.Mail.Pst.Validation
{
    using System;

    /// <summary>
    ///     The exception that is thrown when a PST file is structurally corrupt to the point
    ///     that reading cannot continue (e.g. the header cannot be parsed, or the format
    ///     version is unrecognised).
    /// </summary>
    /// <remarks>
    ///     This exception derives from <see cref="Exception"/>. Most read-path corruption
    ///     should be collected as a <see cref="ValidationIssue"/> rather than thrown.
    ///     <see cref="PstFormatException"/> is reserved for situations where there is no
    ///     safe default to return and continuing would be meaningless.
    /// </remarks>
    public class PstFormatException : Exception
    {
        /// <summary>
        ///     The validation issue that triggered this exception, if available.
        /// </summary>
        public ValidationIssue Issue { get; }

        /// <summary>
        ///     Initializes a new instance of <see cref="PstFormatException"/> with a
        ///     specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public PstFormatException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of <see cref="PstFormatException"/> with a
        ///     specified error message and a reference to the inner exception that is the
        ///     cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public PstFormatException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        ///     Initializes a new instance of <see cref="PstFormatException"/> from a
        ///     <see cref="ValidationIssue"/>.
        /// </summary>
        /// <param name="issue">The validation issue that triggered this exception.</param>
        public PstFormatException(ValidationIssue issue)
            : base(issue != null ? issue.ToString() : "PST format error")
        {
            Issue = issue;
        }
    }
}
