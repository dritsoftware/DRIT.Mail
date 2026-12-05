namespace DRIT.Mail.Rfc.Imap
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    /// <summary>
    ///     Represents a set of IMAP messages addressed by sequence number or
    ///     UID (RFC 9051 §9). Produces the compact command-string form with
    ///     range collapsing (e.g. <c>1,2,3</c> → <c>1:3</c>).
    /// </summary>
    public sealed class ImapMessageSet
    {
        private readonly bool isUid;
        private readonly long[]? numbers;
        private readonly string? commandString;

        private ImapMessageSet(bool isUid, long[]? numbers, string? commandString)
        {
            this.isUid = isUid;
            this.numbers = numbers;
            this.commandString = commandString;
        }

        /// <summary>
        ///     Gets a value indicating whether this set addresses messages by
        ///     UID (<c>true</c>) or by sequence number (<c>false</c>).
        /// </summary>
        public bool IsUid => this.isUid;

        /// <summary>
        ///     Creates a set matching all messages (<c>1:*</c>).
        /// </summary>
        public static ImapMessageSet All()
        {
            return new ImapMessageSet(false, null, "1:*");
        }

        /// <summary>
        ///     Creates a set containing a single message.
        /// </summary>
        /// <param name="number">The 1-based sequence number or UID.</param>
        public static ImapMessageSet Single(long number)
        {
            if (number < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(number), "Number must be 1 or greater.");
            }

            return new ImapMessageSet(false, new[] { number }, null);
        }

        /// <summary>
        ///     Creates a set containing a contiguous range of messages.
        /// </summary>
        /// <param name="from">The first number (inclusive). Use <c>0</c> for <c>*</c>.</param>
        /// <param name="to">The last number (inclusive). Use <c>0</c> for <c>*</c>.</param>
        public static ImapMessageSet Range(long from, long to)
        {
            if (from == 0 && to == 0)
            {
                return new ImapMessageSet(false, null, "1:*");
            }

            if (from == 0)
            {
                return new ImapMessageSet(false, null, "*:" + to);
            }

            if (to == 0)
            {
                return new ImapMessageSet(false, null, from + ":*");
            }

            if (from > to)
            {
                throw new ArgumentException("Range start must not exceed range end.");
            }

            if (from == to)
            {
                return new ImapMessageSet(false, new[] { from }, null);
            }

            return new ImapMessageSet(false, null, from + ":" + to);
        }

        /// <summary>
        ///     Creates a set from a collection of UIDs. Produces a
        ///     <c>UID FETCH</c> / <c>UID STORE</c> / <c>UID SEARCH</c> command.
        /// </summary>
        /// <param name="uids">Specifies the uids value.</param>
        public static ImapMessageSet FromUids(IEnumerable<long> uids)
        {
            if (uids == null)
            {
                throw new ArgumentNullException(nameof(uids));
            }

            long[] sorted = uids.Where(n => n >= 1).Distinct().OrderBy(n => n).ToArray();
            if (sorted.Length == 0)
            {
                throw new ArgumentException("At least one UID is required.", nameof(uids));
            }

            return new ImapMessageSet(true, sorted, null);
        }

        /// <summary>
        ///     Creates a set from a collection of sequence numbers.
        /// </summary>
        /// <param name="numbers">Specifies the numbers value.</param>
        public static ImapMessageSet FromSequenceNumbers(IEnumerable<long> numbers)
        {
            if (numbers == null)
            {
                throw new ArgumentNullException(nameof(numbers));
            }

            long[] sorted = numbers.Where(n => n >= 1).Distinct().OrderBy(n => n).ToArray();
            if (sorted.Length == 0)
            {
                throw new ArgumentException("At least one sequence number is required.", nameof(numbers));
            }

            return new ImapMessageSet(false, sorted, null);
        }

        /// <summary>
        ///     Returns the command-string form (e.g. <c>1</c>, <c>1:5</c>,
        ///     <c>2,4,6</c>, <c>1:*</c>).
        /// </summary>
        public string ToCommandString()
        {
            if (this.commandString != null)
            {
                return this.commandString;
            }

            if (this.numbers != null && this.numbers.Length > 0)
            {
                return CollapseRanges(this.numbers);
            }

            return "1:*";
        }

        private static string CollapseRanges(long[] sorted)
        {
            var sb = new StringBuilder();
            int i = 0;

            while (i < sorted.Length)
            {
                int j = i;
                while (j + 1 < sorted.Length && sorted[j + 1] == sorted[j] + 1)
                {
                    j++;
                }

                if (sb.Length > 0)
                {
                    sb.Append(',');
                }

                if (j > i)
                {
                    sb.Append(sorted[i]).Append(':').Append(sorted[j]);
                }
                else
                {
                    sb.Append(sorted[i]);
                }

                i = j + 1;
            }

            return sb.ToString();
        }
    }
}
