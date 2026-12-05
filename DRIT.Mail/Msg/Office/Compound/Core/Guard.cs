using System;

namespace DRIT.Mail.Msg.Office.Compound.Core
{
    /// <summary>
    /// Argument and state validation utilities.
    /// </summary>
    internal static class Guard
    {
        /// <summary>
        /// Throws <see cref="CompoundException"/> with <see cref="CompoundErrorCode.InvalidArgument"/>
        /// if <paramref name="condition"/> is false.
        /// </summary>
        /// <param name="condition">Specifies the condition value.</param>
        /// <param name="parameterName">The parameter name used by the operation.</param>
        /// <param name="message">The message to process.</param>
        internal static void Requires(bool condition, string parameterName, string message)
        {
            if (!condition)
                throw new CompoundException(CompoundErrorCode.InvalidArgument, $"{parameterName}: {message}");
        }

        /// <summary>
        /// Throws <see cref="ArgumentNullException"/> if <paramref name="value"/> is null.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="parameterName">The parameter name used by the operation.</param>
        internal static void NotNull(object? value, string parameterName)
        {
            if (value == null)
                throw new ArgumentNullException(parameterName);
        }

        /// <summary>
        /// Throws <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="parameterName">The parameter name used by the operation.</param>
        internal static void NotNegative(int value, string parameterName)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(parameterName, value, "Value must be non-negative.");
        }

        /// <summary>
        /// Throws <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="parameterName">The parameter name used by the operation.</param>
        internal static void NotNegative(long value, string parameterName)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(parameterName, value, "Value must be non-negative.");
        }

        /// <summary>
        /// Throws <see cref="CompoundException"/> with <see cref="CompoundErrorCode.CorruptedState"/>
        /// if <paramref name="condition"/> is false.
        /// </summary>
        /// <param name="condition">Specifies the condition value.</param>
        /// <param name="message">The message to process.</param>
        internal static void AssertState(bool condition, string message)
        {
            if (!condition)
                throw new CompoundException(CompoundErrorCode.CorruptedState, message);
        }
    }
}
