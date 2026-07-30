using System;

namespace DRIT.Mail.Msg.Office.Compound.Core
{
    /// <summary>
    /// Exception thrown for compound file errors.
    /// </summary>
    internal sealed class CompoundException : Exception
    {
        public CompoundException(CompoundErrorCode code, string message)
            : base(message)
        {
            Code = code;
        }

        public CompoundException(CompoundErrorCode code, string message, Exception innerException)
            : base(message, innerException)
        {
            Code = code;
        }

        public CompoundErrorCode Code { get; }

        public CompoundError ToError()
            => new CompoundError(Code, Message, this);
    }
}