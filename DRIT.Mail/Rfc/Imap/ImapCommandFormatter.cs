namespace DRIT.Mail.Rfc.Imap
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;
    using SystemText = System.Text.Encoding;

    /// <summary>
    ///     A formatted IMAP command. The <see cref="Text"/> contains the
    ///     command string (without tag or trailing CRLF) with <c>{N}</c>
    ///     markers where literal data goes. The <see cref="Literals"/> list
    ///     holds the literal byte arrays in the order their markers appear.
    /// </summary>
    internal sealed class ImapCommand
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapCommand"/> class.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        /// <param name="literals">Specifies the literals value.</param>
        public ImapCommand(string text, params byte[][] literals)
        {
            this.Text = text ?? string.Empty;
            this.Literals = literals ?? System.Array.Empty<byte[]>();
        }

        /// <summary>
        ///     Gets the command text with <c>{N}</c> literal markers.
        /// </summary>
        public string Text { get; }

        /// <summary>
        ///     Gets the literal byte arrays, in the order their markers appear.
        /// </summary>
        public IReadOnlyList<byte[]> Literals { get; }
    }

    /// <summary>
    ///     Builds an <see cref="ImapCommand"/> incrementally, handling astring
    ///     quoting and literal encoding per RFC 9051 §9.
    /// </summary>
    internal sealed class ImapCommandBuilder
    {
        private readonly StringBuilder text = new StringBuilder();
        private readonly List<byte[]> literals = new List<byte[]>();

        /// <summary>
        ///     Appends literal text to the command.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public ImapCommandBuilder Append(string text)
        {
            this.text.Append(text);
            return this;
        }

        /// <summary>
        ///     Appends a space separator.
        /// </summary>
        public ImapCommandBuilder AppendSpace()
        {
            this.text.Append(' ');
            return this;
        }

        /// <summary>
        ///     Appends an astring (atom, quoted string, or literal) per
        ///     RFC 9051 §9. Atoms are used when possible; quoted strings when
        ///     the value contains special characters but no NUL/CR/LF; literals
        ///     when the value contains NUL, CR, or LF.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public ImapCommandBuilder AppendAstring(string value)
        {
            if (CanUseAtom(value))
            {
                this.text.Append(value);
            }
            else if (CanQuote(value))
            {
                this.text.Append('"').Append(EscapeQuoted(value)).Append('"');
            }
            else
            {
                byte[] bytes = SystemText.UTF8.GetBytes(value);
                this.text.Append('{').Append(bytes.Length).Append('}');
                this.literals.Add(bytes);
            }

            return this;
        }

        /// <summary>
        ///     Appends text that is already formatted (it may have <c>{N}</c> markers) with the literals of its markers.
        /// </summary>
        /// <param name="formatted">The command text.</param>
        /// <param name="formattedLiterals">The literals, in the order of their markers.</param>
        internal ImapCommandBuilder AppendFormatted(string formatted, System.Collections.Generic.IEnumerable<byte[]> formattedLiterals)
        {
            this.text.Append(formatted);
            this.literals.AddRange(formattedLiterals);
            return this;
        }

        /// <summary>
        ///     Appends a mailbox name. The name is modified UTF-7 encoded
        ///     before being formatted as an astring.
        /// </summary>
        /// <param name="mailbox">Specifies the mailbox value.</param>
        public ImapCommandBuilder AppendMailbox(string mailbox)
        {
            string encoded = Encoding.ModifiedUtf7.Encode(mailbox);
            return this.AppendAstring(encoded);
        }

        /// <summary>
        ///     Builds the <see cref="ImapCommand"/>.
        /// </summary>
        public ImapCommand Build()
        {
            return new ImapCommand(this.text.ToString(), this.literals.ToArray());
        }

        private static bool CanUseAtom(string value)
        {
            if (value.Length == 0)
            {
                return false;
            }

            foreach (char c in value)
            {
                if (!IsAtomChar(c))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsAtomChar(char c)
        {
            if (c <= 0x1F || c >= 0x7F)
            {
                return false;
            }

            switch (c)
            {
                case '(':
                case ')':
                case '{':
                case ' ':
                case '%':
                case '*':
                case '"':
                case '\\':
                case ']':
                    return false;
                default:
                    return true;
            }
        }

        internal static bool IsKeyword(string value)
        {
            foreach (char c in value)
            {
                if (!IsAtomChar(c))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool CanQuote(string value)
        {
            // A quoted string is printable ASCII: text with other characters (accents, CR, LF, NUL, tab) is sent
            // as a UTF-8 literal. It was written as ASCII with a question mark for each of them.
            foreach (char c in value)
            {
                if (c < 0x20 || c > 0x7E)
                {
                    return false;
                }
            }

            return true;
        }

        private static string EscapeQuoted(string value)
        {
            var sb = new StringBuilder(value.Length);
            foreach (char c in value)
            {
                if (c == '"' || c == '\\')
                {
                    sb.Append('\\');
                }

                sb.Append(c);
            }

            return sb.ToString();
        }
    }

    /// <summary>
    ///     Builds IMAP command strings per RFC 9051. Each method returns an
    ///     <see cref="ImapCommand"/> ready to be sent by
    ///     <see cref="ImapCommandSender"/>.
    /// </summary>
    internal static class ImapCommandFormatter
    {
        /// <summary>
        ///     Formats a CAPABILITY command.
        /// </summary>
        public static ImapCommand Capability()
        {
            return new ImapCommand("CAPABILITY");
        }

        /// <summary>
        ///     Formats a NOOP command.
        /// </summary>
        public static ImapCommand Noop()
        {
            return new ImapCommand("NOOP");
        }

        /// <summary>
        ///     Formats a STARTTLS command.
        /// </summary>
        public static ImapCommand StartTls()
        {
            return new ImapCommand("STARTTLS");
        }

        /// <summary>
        ///     Formats a LOGOUT command.
        /// </summary>
        public static ImapCommand Logout()
        {
            return new ImapCommand("LOGOUT");
        }

        /// <summary>
        ///     Formats a CLOSE command.
        /// </summary>
        public static ImapCommand Close()
        {
            return new ImapCommand("CLOSE");
        }

        /// <summary>
        ///     Formats a LOGIN command (RFC 9051 §6.1.2).
        /// </summary>
        /// <param name="userName">A value indicating whether user name.</param>
        /// <param name="password">Specifies the password value.</param>
        public static ImapCommand Login(string userName, string password)
        {
            var b = new ImapCommandBuilder();
            b.Append("LOGIN").AppendSpace().AppendAstring(userName).AppendSpace().AppendAstring(password);
            return b.Build();
        }

        /// <summary>
        ///     Formats an AUTHENTICATE command (RFC 4959).
        /// </summary>
        /// <param name="mechanism">The SASL mechanism name.</param>
        /// <param name="initialResponse">
        ///     The base64-encoded initial response, or null.
        /// </param>
        public static ImapCommand Authenticate(string mechanism, string? initialResponse)
        {
            var b = new ImapCommandBuilder();
            b.Append("AUTHENTICATE").AppendSpace().Append(mechanism);

            if (initialResponse != null)
            {
                b.AppendSpace().Append(initialResponse);
            }

            return b.Build();
        }

        /// <summary>
        ///     Formats a SELECT command (RFC 9051 §6.3.1).
        /// </summary>
        /// <param name="mailbox">Specifies the mailbox value.</param>
        public static ImapCommand Select(string mailbox)
        {
            var b = new ImapCommandBuilder();
            b.Append("SELECT").AppendSpace().AppendMailbox(mailbox);
            return b.Build();
        }

        /// <summary>
        ///     Formats an EXAMINE command (RFC 9051 §6.3.2).
        /// </summary>
        /// <param name="mailbox">Specifies the mailbox value.</param>
        public static ImapCommand Examine(string mailbox)
        {
            var b = new ImapCommandBuilder();
            b.Append("EXAMINE").AppendSpace().AppendMailbox(mailbox);
            return b.Build();
        }

        /// <summary>
        ///     Formats a FETCH command (RFC 9051 §6.4.5).
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="options">The fetch options.</param>
        public static ImapCommand Fetch(ImapMessageSet messages, ImapFetchOptions options)
        {
            var b = new ImapCommandBuilder();
            string prefix = messages.IsUid ? "UID FETCH" : "FETCH";
            b.Append(prefix).AppendSpace().Append(messages.ToCommandString()).AppendSpace();
            b.Append(BuildFetchItems(options));
            return b.Build();
        }

        /// <summary>
        ///     Builds the FETCH item list string from the options.
        /// </summary>
        /// <param name="options">The options controlling the operation.</param>
        public static string BuildFetchItems(ImapFetchOptions options)
        {
            var items = new List<string>();

            if ((options & ImapFetchOptions.Envelope) != 0)
            {
                items.Add("ENVELOPE");
            }

            if ((options & ImapFetchOptions.Flags) != 0)
            {
                items.Add("FLAGS");
            }

            if ((options & ImapFetchOptions.InternalDate) != 0)
            {
                items.Add("INTERNALDATE");
            }

            if ((options & ImapFetchOptions.Uid) != 0)
            {
                items.Add("UID");
            }

            if ((options & ImapFetchOptions.Size) != 0)
            {
                items.Add("RFC822.SIZE");
            }

            if ((options & ImapFetchOptions.Headers) != 0)
            {
                items.Add("BODY.PEEK[HEADER]");
            }

            if ((options & ImapFetchOptions.Body) != 0)
            {
                items.Add("BODY.PEEK[]");
            }

            if ((options & ImapFetchOptions.Structure) != 0)
            {
                items.Add("BODYSTRUCTURE");
            }

            if (items.Count == 0)
            {
                return "UID";
            }

            string itemList = string.Join(" ", items);
            return items.Count == 1 ? itemList : "(" + itemList + ")";
        }

        /// <summary>
        ///     Formats a LIST command (RFC 9051 §6.3.8). The reference is the
        ///     base context (often empty) and the pattern uses IMAP wildcards
        ///     (<c>*</c> = any depth, <c>%</c> = one level).
        /// </summary>
        /// <param name="reference">The reference mailbox name (often empty).</param>
        /// <param name="pattern">The mailbox name pattern.</param>
        public static ImapCommand List(string reference, string pattern)
        {
            var b = new ImapCommandBuilder();
            b.Append("LIST").AppendSpace().AppendAstring(reference ?? string.Empty);
            b.AppendSpace().AppendAstring(pattern ?? string.Empty);
            return b.Build();
        }

        /// <summary>
        ///     Formats an LSUB command (RFC 9051 §6.3.9) for subscribed folders.
        /// </summary>
        /// <param name="reference">The reference mailbox name (often empty).</param>
        /// <param name="pattern">The mailbox name pattern.</param>
        public static ImapCommand Lsub(string reference, string pattern)
        {
            var b = new ImapCommandBuilder();
            b.Append("LSUB").AppendSpace().AppendAstring(reference ?? string.Empty);
            b.AppendSpace().AppendAstring(pattern ?? string.Empty);
            return b.Build();
        }

        /// <summary>
        ///     Formats a CREATE command (RFC 9051 §6.3.3).
        /// </summary>
        /// <param name="mailboxName">The mailbox name to create.</param>
        public static ImapCommand Create(string mailboxName)
        {
            var b = new ImapCommandBuilder();
            b.Append("CREATE").AppendSpace().AppendMailbox(mailboxName);
            return b.Build();
        }

        /// <summary>
        ///     Formats a DELETE command (RFC 9051 §6.3.4).
        /// </summary>
        /// <param name="mailboxName">The mailbox name to delete.</param>
        public static ImapCommand Delete(string mailboxName)
        {
            var b = new ImapCommandBuilder();
            b.Append("DELETE").AppendSpace().AppendMailbox(mailboxName);
            return b.Build();
        }

        /// <summary>
        ///     Formats a RENAME command (RFC 9051 §6.3.5).
        /// </summary>
        /// <param name="oldName">The current mailbox name.</param>
        /// <param name="newName">The new mailbox name.</param>
        public static ImapCommand Rename(string oldName, string newName)
        {
            var b = new ImapCommandBuilder();
            b.Append("RENAME").AppendSpace().AppendMailbox(oldName);
            b.AppendSpace().AppendMailbox(newName);
            return b.Build();
        }

        /// <summary>
        ///     Formats a SUBSCRIBE command (RFC 9051 §6.3.6).
        /// </summary>
        /// <param name="mailboxName">The mailbox name to subscribe to.</param>
        public static ImapCommand Subscribe(string mailboxName)
        {
            var b = new ImapCommandBuilder();
            b.Append("SUBSCRIBE").AppendSpace().AppendMailbox(mailboxName);
            return b.Build();
        }

        /// <summary>
        ///     Formats an UNSUBSCRIBE command (RFC 9051 §6.3.7).
        /// </summary>
        /// <param name="mailboxName">The mailbox name to unsubscribe from.</param>
        public static ImapCommand Unsubscribe(string mailboxName)
        {
            var b = new ImapCommandBuilder();
            b.Append("UNSUBSCRIBE").AppendSpace().AppendMailbox(mailboxName);
            return b.Build();
        }

        /// <summary>
        ///     Formats a STORE command (RFC 9051 §6.4.6) for system flags.
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="op">The flag operation (set/add/remove).</param>
        /// <param name="flags">The system flags to store.</param>
        /// <param name="silent">If true, appends <c>.SILENT</c> to suppress the FETCH echo.</param>
        public static ImapCommand Store(ImapMessageSet messages, ImapFlagOperation op, ImapMessageFlags flags, bool silent)
        {
            return StoreInternal(messages, op, FormatSystemFlags(flags), null, silent);
        }

        /// <summary>
        ///     Formats a STORE command (RFC 9051 §6.4.6) for user-defined keywords.
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="op">The flag operation (set/add/remove).</param>
        /// <param name="keywords">The user-defined keywords (e.g. <c>$Junk</c>).</param>
        /// <param name="silent">If true, appends <c>.SILENT</c> to suppress the FETCH echo.</param>
        public static ImapCommand Store(ImapMessageSet messages, ImapFlagOperation op, string[] keywords, bool silent)
        {
            return StoreInternal(messages, op, null, keywords, silent);
        }

        /// <summary>
        ///     Formats a STORE command (RFC 9051 §6.4.6) combining system flags
        ///     and user-defined keywords.
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="op">The flag operation (set/add/remove).</param>
        /// <param name="flags">The system flags to store.</param>
        /// <param name="keywords">The user-defined keywords, or null.</param>
        /// <param name="silent">If true, appends <c>.SILENT</c> to suppress the FETCH echo.</param>
        public static ImapCommand Store(ImapMessageSet messages, ImapFlagOperation op, ImapMessageFlags flags, string[]? keywords, bool silent)
        {
            return StoreInternal(messages, op, FormatSystemFlags(flags), keywords, silent);
        }

        /// <summary>
        ///     Formats a COPY command (RFC 9051 §6.4.7).
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="destinationMailbox">The destination mailbox name.</param>
        public static ImapCommand Copy(ImapMessageSet messages, string destinationMailbox)
        {
            var b = new ImapCommandBuilder();
            string prefix = messages.IsUid ? "UID COPY" : "COPY";
            b.Append(prefix).AppendSpace().Append(messages.ToCommandString());
            b.AppendSpace().AppendMailbox(destinationMailbox);
            return b.Build();
        }

        /// <summary>
        ///     Formats a MOVE command (RFC 6851).
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="destinationMailbox">The destination mailbox name.</param>
        public static ImapCommand Move(ImapMessageSet messages, string destinationMailbox)
        {
            var b = new ImapCommandBuilder();
            string prefix = messages.IsUid ? "UID MOVE" : "MOVE";
            b.Append(prefix).AppendSpace().Append(messages.ToCommandString());
            b.AppendSpace().AppendMailbox(destinationMailbox);
            return b.Build();
        }

        /// <summary>
        ///     Formats an EXPUNGE command (RFC 9051 §6.4.3).
        /// </summary>
        public static ImapCommand Expunge()
        {
            return new ImapCommand("EXPUNGE");
        }

        /// <summary>
        ///     Formats a STATUS command (RFC 9051 §6.3.10).
        /// </summary>
        /// <param name="mailboxName">The mailbox name to query.</param>
        /// <param name="items">The status items to request.</param>
        public static ImapCommand Status(string mailboxName, ImapStatusItems items)
        {
            var b = new ImapCommandBuilder();
            b.Append("STATUS").AppendSpace().AppendMailbox(mailboxName);
            b.AppendSpace().Append("(").Append(BuildStatusItems(items)).Append(")");
            return b.Build();
        }

        private static ImapCommand StoreInternal(
            ImapMessageSet messages,
            ImapFlagOperation op,
            string? systemFlagString,
            string[]? keywords,
            bool silent)
        {
            var b = new ImapCommandBuilder();
            string prefix = messages.IsUid ? "UID STORE" : "STORE";
            b.Append(prefix).AppendSpace().Append(messages.ToCommandString()).AppendSpace();

            switch (op)
            {
                case ImapFlagOperation.Set:
                    b.Append("FLAGS");
                    break;
                case ImapFlagOperation.Add:
                    b.Append("+FLAGS");
                    break;
                case ImapFlagOperation.Remove:
                    b.Append("-FLAGS");
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(op));
            }

            if (silent)
            {
                b.Append(".SILENT");
            }

            b.AppendSpace().Append("(");

            bool needSpace = false;
            if (systemFlagString != null && systemFlagString.Length > 0)
            {
                b.Append(systemFlagString);
                needSpace = true;
            }

            if (keywords != null)
            {
                foreach (string kw in keywords)
                {
                    if (string.IsNullOrEmpty(kw))
                    {
                        continue;
                    }

                    // a keyword is an atom: a space, a line end or a parenthesis would end the list or the command
                    if (!ImapCommandBuilder.IsKeyword(kw))
                    {
                        throw new System.ArgumentException(
                            "A keyword is a word without spaces, control characters, quotes, parentheses, braces, % * or backslash.",
                            nameof(keywords));
                    }

                    if (needSpace)
                    {
                        b.AppendSpace();
                    }

                    b.Append(kw);
                    needSpace = true;
                }
            }

            b.Append(")");
            return b.Build();
        }

        private static string FormatSystemFlags(ImapMessageFlags flags)
        {
            if (flags == ImapMessageFlags.None)
            {
                return string.Empty;
            }

            var parts = new List<string>();

            if ((flags & ImapMessageFlags.Seen) != 0)
            {
                parts.Add("\\Seen");
            }

            if ((flags & ImapMessageFlags.Answered) != 0)
            {
                parts.Add("\\Answered");
            }

            if ((flags & ImapMessageFlags.Flagged) != 0)
            {
                parts.Add("\\Flagged");
            }

            if ((flags & ImapMessageFlags.Deleted) != 0)
            {
                parts.Add("\\Deleted");
            }

            if ((flags & ImapMessageFlags.Draft) != 0)
            {
                parts.Add("\\Draft");
            }

            if ((flags & ImapMessageFlags.Recent) != 0)
            {
                parts.Add("\\Recent");
            }

            return string.Join(" ", parts);
        }

        private static string BuildStatusItems(ImapStatusItems items)
        {
            if (items == ImapStatusItems.None)
            {
                return "MESSAGES";
            }

            var parts = new List<string>();

            if ((items & ImapStatusItems.Messages) != 0)
            {
                parts.Add("MESSAGES");
            }

            if ((items & ImapStatusItems.Recent) != 0)
            {
                parts.Add("RECENT");
            }

            if ((items & ImapStatusItems.Unseen) != 0)
            {
                parts.Add("UNSEEN");
            }

            if ((items & ImapStatusItems.UidNext) != 0)
            {
                parts.Add("UIDNEXT");
            }

            if ((items & ImapStatusItems.UidValidity) != 0)
            {
                parts.Add("UIDVALIDITY");
            }

            return parts.Count > 0 ? string.Join(" ", parts) : "MESSAGES";
        }

        /// <summary>
        ///     Formats a SEARCH command (RFC 9051 §6.4.4).
        /// </summary>
        /// <param name="criteria">The search criteria.</param>
        public static ImapCommand Search(ImapSearchCriteria criteria)
        {
            if (criteria == null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            var b = new ImapCommandBuilder();
            b.Append("SEARCH").AppendSpace();
            if (criteria.NeedsUtf8Charset)
            {
                b.Append("CHARSET UTF-8").AppendSpace();
            }

            b.AppendFormatted(criteria.ToCommandString(), criteria.Literals);
            return b.Build();
        }

        /// <summary>
        ///     Formats a UID SEARCH command (RFC 9051 §6.4.4).
        /// </summary>
        /// <param name="criteria">The search criteria.</param>
        public static ImapCommand UidSearch(ImapSearchCriteria criteria)
        {
            if (criteria == null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            var b = new ImapCommandBuilder();
            b.Append("UID SEARCH").AppendSpace();
            if (criteria.NeedsUtf8Charset)
            {
                b.Append("CHARSET UTF-8").AppendSpace();
            }

            b.AppendFormatted(criteria.ToCommandString(), criteria.Literals);
            return b.Build();
        }

        /// <summary>
        ///     Formats a FETCH command for a partial body part
        ///     (<c>BODY.PEEK[section]&lt;offset.length&gt;</c>, RFC 9051 §6.4.5).
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="section">The MIME section (e.g. <c>"1"</c>, <c>"2.1"</c>, <c>"HEADER"</c>).</param>
        /// <param name="offset">The byte offset within the section.</param>
        /// <param name="length">The number of bytes to fetch.</param>
        public static ImapCommand FetchBodyPart(ImapMessageSet messages, string section, long offset, int length)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            if (section == null)
            {
                throw new ArgumentNullException(nameof(section));
            }

            var b = new ImapCommandBuilder();
            string prefix = messages.IsUid ? "UID FETCH" : "FETCH";
            b.Append(prefix).AppendSpace().Append(messages.ToCommandString()).AppendSpace();
            b.Append("BODY.PEEK[").Append(section).Append("]<");
            b.Append(offset.ToString(CultureInfo.InvariantCulture));
            b.Append(".");
            b.Append(length.ToString(CultureInfo.InvariantCulture));
            b.Append(">");
            return b.Build();
        }

        /// <summary>
        ///     Formats an IDLE command (RFC 2177). The server responds with a
        ///     <c>+</c> continuation, then pushes untagged notifications until
        ///     the client sends <c>DONE</c>.
        /// </summary>
        public static ImapCommand Idle()
        {
            return new ImapCommand("IDLE");
        }
    }
}
