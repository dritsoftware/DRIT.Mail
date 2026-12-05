namespace DRIT.Mail.Pst.Validation
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    ///     Turns the exceptions that damaged PST data produces into <see cref="PstFormatException"/>.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         The contract for damaged files: reading a PST either succeeds, or throws a
    ///         <see cref="PstFormatException"/> that names what was being read,
    ///         or, where only one item is affected (a message in a folder), records an error in the file's
    ///         <see cref="ValidationResults"/> and skips the item. No other exception type is meant to escape for
    ///         damaged data.
    ///     </para>
    ///     <para>
    ///         The parsers index into arrays and dictionaries with numbers read from the file, so damage shows up as
    ///         the exceptions listed in <see cref="IsCorruption"/>. They are converted at the points where a caller
    ///         reads (opening the file, listing folders, reading the properties of an item). The original exception
    ///         is kept as the inner exception. Genuine input/output errors (a plain <see cref="IOException"/>), a
    ///         disposed stream and running out of memory are not damage and pass through unchanged.
    ///     </para>
    /// </remarks>
    internal static class PstCorruption
    {
        /// <summary>
        ///     Returns whether an exception is what parsing damaged data produces.
        /// </summary>
        internal static bool IsCorruption(Exception exception)
        {
            return exception is NullReferenceException
                   || exception is IndexOutOfRangeException
                   || exception is ArgumentException
                   || exception is KeyNotFoundException
                   || exception is ArithmeticException
                   || exception is EndOfStreamException
                   || exception is InvalidDataException
                   || exception is InvalidCastException
                   || exception is FormatException
                   || exception is InvalidOperationException && !(exception is ObjectDisposedException);
        }

        /// <summary>
        ///     Creates the exception to throw for damaged data.
        /// </summary>
        /// <param name="exception">The exception that the parser raised.</param>
        /// <param name="whileDoing">What was being read, for example "the properties of an item".</param>
        internal static PstFormatException ToFormatException(Exception exception, string whileDoing)
        {
            return new PstFormatException(
                string.Format("The PST file is damaged or not supported: {0}. {1}: {2}", whileDoing, exception.GetType().Name, exception.Message),
                exception);
        }

        /// <summary>
        ///     Runs a read that returns nothing and converts damage to a <see cref="PstFormatException"/>.
        /// </summary>
        internal static void Guard(Action read, string whileDoing)
        {
            try
            {
                read();
            }
            catch (Exception ex) when (IsCorruption(ex))
            {
                throw ToFormatException(ex, whileDoing);
            }
        }

        /// <summary>
        ///     Runs a read and converts damage to a <see cref="PstFormatException"/>.
        /// </summary>
        internal static T Guard<T>(Func<T> read, string whileDoing)
        {
            try
            {
                return read();
            }
            catch (Exception ex) when (IsCorruption(ex))
            {
                throw ToFormatException(ex, whileDoing);
            }
        }
    }
}
