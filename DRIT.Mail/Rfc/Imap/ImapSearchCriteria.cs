namespace DRIT.Mail.Rfc.Imap
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;

    /// <summary>
    ///     A fluent builder for IMAP SEARCH criteria (RFC 9051 §6.4.4).
    ///     Produces the SEARCH argument string (e.g.
    ///     <c>FROM "alice" SINCE 1-Jan-2026 UNSEEN</c>). Multiple criteria
    ///     chained on the same instance are implicitly ANDed (the IMAP default).
    ///     Use <see cref="Or"/> / <see cref="Not"/> for explicit boolean logic.
    /// </summary>
    public sealed class ImapSearchCriteria
    {
        private readonly List<string> terms = new List<string>();
        private readonly List<byte[]> literals = new List<byte[]>();
        private bool needsUtf8Charset;

        private ImapSearchCriteria()
        {
        }

        private ImapSearchCriteria(string term)
        {
            this.terms.Add(term);
        }

        /// <summary>
        ///     Creates a new empty search criteria builder.
        /// </summary>
        /// <returns>A new <see cref="ImapSearchCriteria"/> instance.</returns>
        public static ImapSearchCriteria Create()
        {
            return new ImapSearchCriteria();
        }

        /// <summary>
        ///     Matches all messages (<c>ALL</c>).
        /// </summary>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria All()
        {
            this.terms.Add("ALL");
            return this;
        }

        /// <summary>
        ///     Matches messages from the specified address (<c>FROM</c>).
        /// </summary>
        /// <param name="address">The address to match (substring match server-side).</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria From(string address)
        {
            this.terms.Add("FROM " + this.Quote(address));
            return this;
        }

        /// <summary>
        ///     Matches messages addressed to the specified address (<c>TO</c>).
        /// </summary>
        /// <param name="address">The address to match.</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria To(string address)
        {
            this.terms.Add("TO " + this.Quote(address));
            return this;
        }

        /// <summary>
        ///     Matches messages cc'd to the specified address (<c>CC</c>).
        /// </summary>
        /// <param name="address">The address to match.</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Cc(string address)
        {
            this.terms.Add("CC " + this.Quote(address));
            return this;
        }

        /// <summary>
        ///     Matches messages bcc'd to the specified address (<c>BCC</c>).
        /// </summary>
        /// <param name="address">The address to match.</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Bcc(string address)
        {
            this.terms.Add("BCC " + this.Quote(address));
            return this;
        }

        /// <summary>
        ///     Matches messages with the specified subject text (<c>SUBJECT</c>).
        /// </summary>
        /// <param name="text">The subject text to match (substring match server-side).</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Subject(string text)
        {
            this.terms.Add("SUBJECT " + this.Quote(text));
            return this;
        }

        /// <summary>
        ///     Matches messages whose body contains the specified text (<c>BODY</c>).
        /// </summary>
        /// <param name="text">The text to match in the body.</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Body(string text)
        {
            this.terms.Add("BODY " + this.Quote(text));
            return this;
        }

        /// <summary>
        ///     Matches messages whose header or body contains the specified text (<c>TEXT</c>).
        /// </summary>
        /// <param name="text">The text to match.</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Text(string text)
        {
            this.terms.Add("TEXT " + this.Quote(text));
            return this;
        }

        /// <summary>
        ///     Matches messages with the specified header value (<c>HEADER</c>).
        /// </summary>
        /// <param name="name">The header name (e.g. <c>Message-ID</c>).</param>
        /// <param name="value">The header value to match.</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Header(string name, string value)
        {
            this.terms.Add("HEADER " + this.Quote(name) + " " + this.Quote(value));
            return this;
        }

        /// <summary>
        ///     Matches messages whose internal date is on or after the specified
        ///     date (<c>SINCE</c>).
        /// </summary>
        /// <param name="date">The date threshold (inclusive).</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Since(DateTimeOffset date)
        {
            this.terms.Add("SINCE " + FormatDate(date));
            return this;
        }

        /// <summary>
        ///     Matches messages whose internal date is before the specified date
        ///     (<c>BEFORE</c>).
        /// </summary>
        /// <param name="date">The date threshold (exclusive).</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Before(DateTimeOffset date)
        {
            this.terms.Add("BEFORE " + FormatDate(date));
            return this;
        }

        /// <summary>
        ///     Matches messages whose internal date is the specified date (<c>ON</c>).
        /// </summary>
        /// <param name="date">The date to match.</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria On(DateTimeOffset date)
        {
            this.terms.Add("ON " + FormatDate(date));
            return this;
        }

        /// <summary>
        ///     Matches messages whose Date header is on or after the specified
        ///     date (<c>SENTSINCE</c>).
        /// </summary>
        /// <param name="date">The date threshold (inclusive).</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria SentSince(DateTimeOffset date)
        {
            this.terms.Add("SENTSINCE " + FormatDate(date));
            return this;
        }

        /// <summary>
        ///     Matches messages whose Date header is before the specified date
        ///     (<c>SENTBEFORE</c>).
        /// </summary>
        /// <param name="date">The date threshold (exclusive).</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria SentBefore(DateTimeOffset date)
        {
            this.terms.Add("SENTBEFORE " + FormatDate(date));
            return this;
        }

        /// <summary>
        ///     Matches messages whose Date header is the specified date (<c>SENTON</c>).
        /// </summary>
        /// <param name="date">The date to match.</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria SentOn(DateTimeOffset date)
        {
            this.terms.Add("SENTON " + FormatDate(date));
            return this;
        }

        /// <summary>
        ///     Matches messages with the <c>\Seen</c> flag set.
        /// </summary>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Seen()
        {
            this.terms.Add("SEEN");
            return this;
        }

        /// <summary>
        ///     Matches messages without the <c>\Seen</c> flag set.
        /// </summary>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Unseen()
        {
            this.terms.Add("UNSEEN");
            return this;
        }

        /// <summary>
        ///     Matches messages with the <c>\Answered</c> flag set.
        /// </summary>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Answered()
        {
            this.terms.Add("ANSWERED");
            return this;
        }

        /// <summary>
        ///     Matches messages without the <c>\Answered</c> flag set.
        /// </summary>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Unanswered()
        {
            this.terms.Add("UNANSWERED");
            return this;
        }

        /// <summary>
        ///     Matches messages with the <c>\Flagged</c> flag set.
        /// </summary>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Flagged()
        {
            this.terms.Add("FLAGGED");
            return this;
        }

        /// <summary>
        ///     Matches messages without the <c>\Flagged</c> flag set.
        /// </summary>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Unflagged()
        {
            this.terms.Add("UNFLAGGED");
            return this;
        }

        /// <summary>
        ///     Matches messages with the <c>\Deleted</c> flag set.
        /// </summary>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Deleted()
        {
            this.terms.Add("DELETED");
            return this;
        }

        /// <summary>
        ///     Matches messages without the <c>\Deleted</c> flag set.
        /// </summary>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Undeleted()
        {
            this.terms.Add("UNDELETED");
            return this;
        }

        /// <summary>
        ///     Matches messages with the <c>\Draft</c> flag set.
        /// </summary>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Draft()
        {
            this.terms.Add("DRAFT");
            return this;
        }

        /// <summary>
        ///     Matches messages that are new (recent and unseen) — <c>NEW</c>.
        /// </summary>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria New()
        {
            this.terms.Add("NEW");
            return this;
        }

        /// <summary>
        ///     Matches messages that are old (not recent) — <c>OLD</c>.
        /// </summary>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Old()
        {
            this.terms.Add("OLD");
            return this;
        }

        /// <summary>
        ///     Matches messages with the <c>\Recent</c> flag set.
        /// </summary>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Recent()
        {
            this.terms.Add("RECENT");
            return this;
        }

        /// <summary>
        ///     Matches messages with the specified user-defined keyword set (<c>KEYWORD</c>).
        /// </summary>
        /// <param name="keyword">The keyword (e.g. <c>$Junk</c>).</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Keyword(string keyword)
        {
            this.terms.Add("KEYWORD " + keyword);
            return this;
        }

        /// <summary>
        ///     Matches messages without the specified user-defined keyword (<c>UNKEYWORD</c>).
        /// </summary>
        /// <param name="keyword">Specifies the keyword value.</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Unkeyword(string keyword)
        {
            this.terms.Add("UNKEYWORD " + keyword);
            return this;
        }

        /// <summary>
        ///     Matches messages larger than the specified size in bytes (<c>LARGER</c>).
        /// </summary>
        /// <param name="size">The size threshold in bytes (exclusive).</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Larger(long size)
        {
            this.terms.Add("LARGER " + size.ToString(CultureInfo.InvariantCulture));
            return this;
        }

        /// <summary>
        ///     Matches messages smaller than the specified size in bytes (<c>SMALLER</c>).
        /// </summary>
        /// <param name="size">The size threshold in bytes (exclusive).</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Smaller(long size)
        {
            this.terms.Add("SMALLER " + size.ToString(CultureInfo.InvariantCulture));
            return this;
        }

        /// <summary>
        ///     Matches messages in the specified UID set (<c>UID</c>).
        /// </summary>
        /// <param name="set">The UID set to match.</param>
        /// <returns>This criteria instance for chaining.</returns>
        public ImapSearchCriteria Uid(ImapMessageSet set)
        {
            if (set == null)
            {
                throw new ArgumentNullException(nameof(set));
            }

            this.terms.Add("UID " + set.ToCommandString());
            return this;
        }

        /// <summary>
        ///     Combines two criteria with a logical AND. In IMAP, AND is implicit
        ///     when multiple keys are listed, so this concatenates the two
        ///     criteria's terms.
        /// </summary>
        /// <param name="a">The first criteria.</param>
        /// <param name="b">The second criteria.</param>
        /// <returns>A new criteria representing <c>a AND b</c>.</returns>
        public static ImapSearchCriteria And(ImapSearchCriteria a, ImapSearchCriteria b)
        {
            if (a == null)
            {
                throw new ArgumentNullException(nameof(a));
            }

            if (b == null)
            {
                throw new ArgumentNullException(nameof(b));
            }

            var result = new ImapSearchCriteria();
            result.terms.AddRange(a.terms);
            result.terms.AddRange(b.terms);
            result.Absorb(a);
            result.Absorb(b);
            return result;
        }

        /// <summary>
        ///     Combines two criteria with a logical OR (<c>OR</c>). Each operand
        ///     is parenthesized if it contains multiple terms (implicit AND).
        /// </summary>
        /// <param name="a">The first criteria.</param>
        /// <param name="b">The second criteria.</param>
        /// <returns>A new criteria representing <c>a OR b</c>.</returns>
        public static ImapSearchCriteria Or(ImapSearchCriteria a, ImapSearchCriteria b)
        {
            if (a == null)
            {
                throw new ArgumentNullException(nameof(a));
            }

            if (b == null)
            {
                throw new ArgumentNullException(nameof(b));
            }

            var or = new ImapSearchCriteria("OR " + WrapIfNeeded(a) + " " + WrapIfNeeded(b));
            or.Absorb(a);
            or.Absorb(b);
            return or;
        }

        /// <summary>
        ///     Negates a criteria (<c>NOT</c>). The operand is parenthesized if
        ///     it contains multiple terms (implicit AND).
        /// </summary>
        /// <param name="a">The criteria to negate.</param>
        /// <returns>A new criteria representing <c>NOT a</c>.</returns>
        public static ImapSearchCriteria Not(ImapSearchCriteria a)
        {
            if (a == null)
            {
                throw new ArgumentNullException(nameof(a));
            }

            var not = new ImapSearchCriteria("NOT " + WrapIfNeeded(a));
            not.Absorb(a);
            return not;
        }

        /// <summary>
        ///     Returns the SEARCH argument string (e.g.
        ///     <c>FROM "alice" SINCE 1-Jan-2026 UNSEEN</c>).
        /// </summary>
        /// <returns>The command string for this criteria.</returns>
        public string ToCommandString()
        {
            if (this.terms.Count == 0)
            {
                return "ALL";
            }

            if (this.terms.Count == 1)
            {
                return this.terms[0];
            }

            return string.Join(" ", this.terms);
        }

        private void Absorb(ImapSearchCriteria other)
        {
            this.literals.AddRange(other.literals);
            this.needsUtf8Charset |= other.needsUtf8Charset;
        }

        private static string FormatDate(DateTimeOffset date)
        {
            return date.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
        }

        private static string WrapIfNeeded(ImapSearchCriteria criteria)
        {
            string s = criteria.ToCommandString();
            if (criteria.terms.Count > 1)
            {
                return "(" + s + ")";
            }

            return s;
        }

        /// <summary>
        ///     The literals of the markers in the command string, in order.
        /// </summary>
        internal IReadOnlyList<byte[]> Literals => this.literals;

        /// <summary>
        ///     True when a text has characters that are not ASCII: the SEARCH command then names the character set
        ///     (<c>SEARCH CHARSET UTF-8 ...</c>).
        /// </summary>
        internal bool NeedsUtf8Charset => this.needsUtf8Charset;

        /// <summary>
        ///     Formats a string of the search: quoted when it is printable ASCII, else a literal marker (<c>{N}</c>)
        ///     with the UTF-8 bytes in <see cref="Literals"/> (a CR or LF in a quoted string would end the command).
        /// </summary>
        private string Quote(string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            bool quotable = true;
            foreach (char c in value)
            {
                if (c > 0x7E)
                {
                    this.needsUtf8Charset = true;
                }

                if (c < 0x20 || c > 0x7E)
                {
                    quotable = false;
                }
            }

            if (!quotable)
            {
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(value);
                this.literals.Add(bytes);
                return "{" + bytes.Length + "}";
            }

            var sb = new StringBuilder(value.Length + 2);
            sb.Append('"');
            foreach (char c in value)
            {
                if (c == '"' || c == '\\')
                {
                    sb.Append('\\');
                }

                sb.Append(c);
            }

            sb.Append('"');
            return sb.ToString();
        }
    }
}
