using System;

namespace DRIT.Mail.Msg.Office.Compound.Core
{
    /// <summary>
    /// Represents a structured error produced during compound file operations.
    /// </summary>
    internal sealed class CompoundError
    {
        public CompoundError(CompoundErrorCode code, string message, Exception? innerException = null)
        {
            Code = code;
            Message = message ?? throw new ArgumentNullException(nameof(message));
            InnerException = innerException;
        }

        public CompoundErrorCode Code { get; }
        public string Message { get; }
        public Exception? InnerException { get; }

        public override string ToString()
            => $"[{Code}] {Message}";
    }
}