namespace DRIT.Mail.Rfc.Net
{
    using System;

    /// <summary>
    ///     Checks the text that goes into a command line of a text protocol. A line end in an argument ends the command
    ///     and starts another one (command injection), so control characters are refused.
    /// </summary>
    internal static class CommandArgument
    {
        /// <summary>
        ///     Returns <paramref name="value"/> when it has no control character (CR, LF, NUL, ...).
        /// </summary>
        /// <param name="value">The argument.</param>
        /// <param name="paramName">The name of the argument for the exception.</param>
        public static string Check(string? value, string paramName)
        {
            if (value == null)
            {
                throw new ArgumentNullException(paramName);
            }

            foreach (char c in value)
            {
                if (c < 0x20 || c == 0x7F)
                {
                    throw new ArgumentException(
                        "The value must not contain control characters (CR, LF, NUL, ...): they would end the command line.",
                        paramName);
                }
            }

            return value;
        }

        /// <summary>
        ///     Like <see cref="Check"/> for a mailbox in <c>&lt;...&gt;</c>: it must not have angle brackets either.
        /// </summary>
        /// <param name="value">The address.</param>
        /// <param name="paramName">The name of the argument for the exception.</param>
        public static string CheckAddress(string? value, string paramName)
        {
            Check(value, paramName);
            if (value!.IndexOf('<') >= 0 || value.IndexOf('>') >= 0)
            {
                throw new ArgumentException("The address must not contain '<' or '>'.", paramName);
            }

            return value;
        }
    }
}
