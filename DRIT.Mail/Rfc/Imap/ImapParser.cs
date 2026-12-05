namespace DRIT.Mail.Rfc.Imap
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Text;
    using SystemText = System.Text.Encoding;

    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     Parses IMAP response data into structured types: FETCH items, SELECT
    ///     metadata, flag lists, envelopes, and internal dates. Uses a simple
    ///     recursive-descent tokenizer that resolves literal <c>{N}</c> markers
    ///     from the response's literal list.
    /// </summary>
    internal static class ImapParser
    {
        /// <summary>
        ///     Parses a flag list from a FETCH or FLAGS response, e.g.
        ///     <c>(\Seen \Flagged $Junk)</c>. Returns the system flags and the
        ///     user-defined keywords separately.
        /// </summary>
        /// <param name="pos">Specifies the pos value.</param>
        /// <param name="text">Specifies the text value.</param>
        public static (ImapMessageFlags flags, List<string> keywords) ParseFlagList(string text, ref int pos)
        {
            var flags = ImapMessageFlags.None;
            var keywords = new List<string>();

            SkipSpaces(text, ref pos);
            if (pos >= text.Length || text[pos] != '(')
            {
                return (flags, keywords);
            }

            pos++;

            while (pos < text.Length && text[pos] != ')')
            {
                SkipSpaces(text, ref pos);
                if (pos >= text.Length || text[pos] == ')')
                {
                    break;
                }

                string token = ReadAtom(text, ref pos);
                if (token.Length == 0)
                {
                    break;
                }

                ImapMessageFlags? systemFlag = ParseSystemFlag(token);
                if (systemFlag.HasValue)
                {
                    flags |= systemFlag.Value;
                }
                else
                {
                    keywords.Add(token);
                }
            }

            if (pos < text.Length && text[pos] == ')')
            {
                pos++;
            }

            return (flags, keywords);
        }

        /// <summary>
        ///     Parses an ImapMessageFlags value from a flag list string (without
        ///     the surrounding parens).
        /// </summary>
        /// <param name="flagListText">The flag list text used by the operation.</param>
        public static ImapMessageFlags ParseFlags(string flagListText)
        {
            int pos = 0;
            var (flags, _) = ParseFlagList(flagListText, ref pos);
            return flags;
        }

        /// <summary>
        ///     Parses an IMAP INTERNALDATE string (e.g.
        ///     <c>"20-Jul-2026 10:00:00 +0000"</c>) into a
        ///     <see cref="DateTimeOffset"/>.
        /// </summary>
        /// <param name="dateText">The date text used by the operation.</param>
        public static DateTimeOffset? ParseInternalDate(string? dateText)
        {
            if (string.IsNullOrEmpty(dateText))
            {
                return null;
            }

            string s = dateText.Trim();
            if (s.Length >= 2 && s[0] == '"' && s[s.Length - 1] == '"')
            {
                s = s.Substring(1, s.Length - 2);
            }

            if (DateTimeOffset.TryParseExact(
                s,
                "dd-MMM-yyyy HH:mm:ss zzz",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal,
                out DateTimeOffset result))
            {
                return result;
            }

            return null;
        }

        /// <summary>
        ///     Parses a LIST or LSUB untagged response line into an
        ///     <see cref="ImapFolder"/>. The expected format (RFC 9051
        ///     §7.3.1) is <c>LIST (\Flags) "delim" "name"</c>.
        /// </summary>
        /// <param name="text">
        ///     The untagged response text (after <c>* </c>), e.g.
        ///     <c>LIST (\HasNoChildren) "." "INBOX"</c>.
        /// </param>
        /// <returns>The parsed folder, or null if the line is not a LIST/LSUB response.</returns>
        public static ImapFolder? ParseListResponse(string text)
        {
            if (text == null)
            {
                return null;
            }

            int pos = 0;
            SkipSpaces(text, ref pos);

            string command = ReadAtom(text, ref pos);
            if (!string.Equals(command, "LIST", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(command, "LSUB", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            SkipSpaces(text, ref pos);

            ImapFolderFlags flags = ImapFolderFlags.None;
            if (pos < text.Length && text[pos] == '(')
            {
                flags = ParseFolderFlagList(text, ref pos);
            }

            SkipSpaces(text, ref pos);

            string delimiter = ParseDelimiter(text, ref pos);

            SkipSpaces(text, ref pos);

            string mailboxText = ReadNString(text, ref pos);
            string name = Encoding.ModifiedUtf7.Decode(mailboxText);

            if (string.Equals(name, "INBOX", StringComparison.OrdinalIgnoreCase))
            {
                flags |= ImapFolderFlags.Inbox;
            }

            return new ImapFolder(name, delimiter, flags);
        }

        /// <summary>
        ///     Parses a STATUS untagged response line into an
        ///     <see cref="ImapMailboxStatus"/>. The expected format (RFC 9051
        ///     §7.5) is <c>STATUS "name" (MESSAGES 5 RECENT 0 …)</c>.
        /// </summary>
        /// <param name="text">
        ///     The untagged response text (after <c>* </c>), e.g.
        ///     <c>STATUS "INBOX" (MESSAGES 5 UNSEEN 2)</c>.
        /// </param>
        /// <returns>The parsed status, or null if the line is not a STATUS response.</returns>
        public static ImapMailboxStatus? ParseStatusResponse(string text)
        {
            if (text == null)
            {
                return null;
            }

            int pos = 0;
            SkipSpaces(text, ref pos);

            string command = ReadAtom(text, ref pos);
            if (!string.Equals(command, "STATUS", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            SkipSpaces(text, ref pos);

            ReadNString(text, ref pos);

            SkipSpaces(text, ref pos);

            if (pos >= text.Length || text[pos] != '(')
            {
                return null;
            }

            string body = ReadParenthesized(text, ref pos);

            return ParseStatusItems(body);
        }

        /// <summary>
        ///     Parses an untagged number response (EXISTS, RECENT, or EXPUNGE).
        ///     Returns the leading number and, via <paramref name="keyword"/>,
        ///     the trailing keyword. Returns false if the line does not match
        ///     the <c>&lt;n&gt; KEYWORD</c> form.
        /// </summary>
        /// <param name="text">The untagged response text (after <c>* </c>).</param>
        /// <param name="keyword">Receives the trailing keyword upper-cased, or null.</param>
        /// <returns>The leading number, or 0 if not parseable.</returns>
        public static long ParseNumberKeyword(string text, out string? keyword)
        {
            keyword = null;
            if (text == null)
            {
                return 0;
            }

            int pos = 0;
            SkipSpaces(text, ref pos);

            long n = ReadNumber(text, ref pos);
            if (n == 0 && (pos >= text.Length || text[pos] != '0'))
            {
                return 0;
            }

            SkipSpaces(text, ref pos);

            keyword = ReadAtom(text, ref pos).ToUpperInvariant();
            return n;
        }

        /// <summary>
        ///     Parses a SEARCH untagged response into a list of sequence numbers
        ///     or UIDs. The expected format (RFC 9051 §7.2.5) is
        ///     <c>SEARCH 1 3 5 7</c>.
        /// </summary>
        /// <param name="text">
        ///     The untagged response text (after <c>* </c>), e.g.
        ///     <c>SEARCH 1 3 5</c>.
        /// </param>
        /// <returns>The list of numbers, or an empty list if not a SEARCH response.</returns>
        public static IReadOnlyList<long> ParseSearchResponse(string text)
        {
            var results = new List<long>();
            if (text == null)
            {
                return results;
            }

            int pos = 0;
            SkipSpaces(text, ref pos);

            string command = ReadAtom(text, ref pos);
            if (!string.Equals(command, "SEARCH", StringComparison.OrdinalIgnoreCase))
            {
                return results;
            }

            while (pos < text.Length)
            {
                SkipSpaces(text, ref pos);
                if (pos >= text.Length)
                {
                    break;
                }

                long n = ReadNumber(text, ref pos);
                if (n == 0 && (pos >= text.Length || text[pos] != '0'))
                {
                    break;
                }

                results.Add(n);
            }

            return results;
        }

        private static ImapFolderFlags ParseFolderFlagList(string text, ref int pos)
        {
            var flags = ImapFolderFlags.None;

            SkipSpaces(text, ref pos);
            if (pos >= text.Length || text[pos] != '(')
            {
                return flags;
            }

            pos++;

            while (pos < text.Length && text[pos] != ')')
            {
                SkipSpaces(text, ref pos);
                if (pos >= text.Length || text[pos] == ')')
                {
                    break;
                }

                string token = ReadAtom(text, ref pos);
                if (token.Length == 0)
                {
                    break;
                }

                ImapFolderFlags? f = ParseFolderFlag(token);
                if (f.HasValue)
                {
                    flags |= f.Value;
                }
            }

            if (pos < text.Length && text[pos] == ')')
            {
                pos++;
            }

            return flags;
        }

        private static ImapFolderFlags? ParseFolderFlag(string token)
        {
            if (string.IsNullOrEmpty(token) || token[0] != '\\')
            {
                return null;
            }

            switch (token.ToUpperInvariant())
            {
                case "\\MARKED":
                    return ImapFolderFlags.Marked;
                case "\\UNMARKED":
                    return ImapFolderFlags.Unmarked;
                case "\\NOSELECT":
                    return ImapFolderFlags.Noselect;
                case "\\HASCHILDREN":
                    return ImapFolderFlags.HasChildren;
                case "\\HASNOCHILDREN":
                    return ImapFolderFlags.HasNoChildren;
                default:
                    return null;
            }
        }

        private static string ParseDelimiter(string text, ref int pos)
        {
            if (pos >= text.Length)
            {
                return string.Empty;
            }

            if (text[pos] == '"')
            {
                return ReadQuoted(text, ref pos);
            }

            string token = ReadAtom(text, ref pos);
            if (string.Equals(token, "NIL", StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return token;
        }

        private static ImapMailboxStatus ParseStatusItems(string body)
        {
            int? messages = null;
            int? recent = null;
            int? unseen = null;
            long? uidNext = null;
            long? uidValidity = null;

            int pos = 0;
            while (pos < body.Length)
            {
                SkipSpaces(body, ref pos);
                if (pos >= body.Length)
                {
                    break;
                }

                string name = ReadAtom(body, ref pos).ToUpperInvariant();
                if (name.Length == 0)
                {
                    break;
                }

                SkipSpaces(body, ref pos);
                long value = ReadNumber(body, ref pos);

                switch (name)
                {
                    case "MESSAGES":
                        messages = (int)value;
                        break;
                    case "RECENT":
                        recent = (int)value;
                        break;
                    case "UNSEEN":
                        unseen = (int)value;
                        break;
                    case "UIDNEXT":
                        uidNext = value;
                        break;
                    case "UIDVALIDITY":
                        uidValidity = value;
                        break;
                }
            }

            return new ImapMailboxStatus(messages, recent, unseen, uidNext, uidValidity);
        }

        /// <summary>
        ///     Parses a FETCH untagged response body into an
        ///     <see cref="ImapMessageInfo"/>.
        /// </summary>
        /// <param name="data">The data to process.</param>
        /// <param name="literals">Specifies the literals value.</param>
        public static ImapMessageInfo ParseFetchResponse(string data, IReadOnlyList<byte[]> literals)
        {
            int pos = 0;
            long seqNum = ReadNumber(data, ref pos);
            SkipSpaces(data, ref pos);

            string keyword = ReadAtom(data, ref pos);
            if (!string.Equals(keyword, "FETCH", StringComparison.OrdinalIgnoreCase))
            {
                throw new ImapProtocolException(
                    "Expected FETCH in response, got: " + keyword);
            }

            SkipSpaces(data, ref pos);

            if (pos >= data.Length || data[pos] != '(')
            {
                throw new ImapProtocolException("Expected '(' after FETCH.");
            }

            pos++;

            long uid = 0;
            var flags = ImapMessageFlags.None;
            DateTimeOffset? internalDate = null;
            long size = 0;
            MimeMessage? envelope = null;
            List<MimeHeader>? headers = null;
            byte[]? bodyBytes = null;

            int literalIndex = 0;

            while (pos < data.Length && data[pos] != ')')
            {
                SkipSpaces(data, ref pos);
                if (pos >= data.Length || data[pos] == ')')
                {
                    break;
                }

                string item = ReadFetchItemName(data, ref pos);
                SkipSpaces(data, ref pos);

                switch (item.ToUpperInvariant())
                {
                    case "UID":
                        uid = ReadNumber(data, ref pos);
                        break;
                    case "FLAGS":
                        var (parsedFlags, _) = ParseFlagList(data, ref pos);
                        flags = parsedFlags;
                        break;
                    case "RFC822.SIZE":
                        size = ReadNumber(data, ref pos);
                        break;
                    case "INTERNALDATE":
                        string dateStr = ReadNString(data, ref pos);
                        internalDate = ParseInternalDate(dateStr);
                        break;
                    case "ENVELOPE":
                        string envStr = ReadParenthesized(data, ref pos);

                        // a string of the envelope can be a literal (a quote, a backslash, 8-bit text): its value is put in
                        envelope = ParseEnvelope(InlineLiterals(envStr, literals, ref literalIndex));
                        break;
                    case "BODYSTRUCTURE":
                        // the literals of the structure belong to it, not to the BODY[] that follows
                        InlineLiterals(ReadParenthesized(data, ref pos), literals, ref literalIndex);
                        break;
                    default:
                        if (item.StartsWith("BODY", StringComparison.OrdinalIgnoreCase))
                        {
                            if (pos < data.Length && data[pos] == '{')
                            {
                                int n = ReadLiteralMarker(data, ref pos);
                                if (literalIndex < literals.Count)
                                {
                                    byte[] literal = literals[literalIndex++];
                                    if (item.EndsWith("HEADER]", StringComparison.OrdinalIgnoreCase))
                                    {
                                        headers = ParseHeaders(literal);
                                    }
                                    else
                                    {
                                        bodyBytes = literal;
                                    }
                                }
                            }
                            else
                            {
                                ReadNString(data, ref pos);
                            }
                        }
                        else
                        {
                            int skipStart = pos;
                            SkipValue(data, ref pos);
                            InlineLiterals(data.Substring(skipStart, pos - skipStart), literals, ref literalIndex);
                        }

                        break;
                }
            }

            if (bodyBytes != null && envelope == null)
            {
                try
                {
                    using var ms = new MemoryStream(bodyBytes);
                    envelope = MimeMessage.Load(ms);
                }
                catch
                {
                }
            }

            return new ImapMessageInfo(
                seqNum, uid, flags, internalDate, size, envelope, headers);
        }

        /// <summary>
        ///     Parses an ENVELOPE structure (RFC 9051 §7.4.2) into a
        ///     <see cref="MimeMessage"/>.
        /// </summary>
        /// <param name="envelopeText">The envelope text used by the operation.</param>
        public static MimeMessage ParseEnvelope(string envelopeText)
        {
            int pos = 0;
            SkipSpaces(envelopeText, ref pos);

            if (pos < envelopeText.Length && envelopeText[pos] == '(')
            {
                pos++;
            }

            string date = ReadNString(envelopeText, ref pos);
            string subject = ReadNString(envelopeText, ref pos);

            var fromList = ParseAddressList(envelopeText, ref pos);
            ParseAddressList(envelopeText, ref pos); // sender — ignored
            var replyToList = ParseAddressList(envelopeText, ref pos);
            var toList = ParseAddressList(envelopeText, ref pos);
            var ccList = ParseAddressList(envelopeText, ref pos);
            var bccList = ParseAddressList(envelopeText, ref pos);
            string inReplyTo = ReadNString(envelopeText, ref pos);
            string messageId = ReadNString(envelopeText, ref pos);

            var headers = new MimeHeaderCollection();

            DateTimeOffset? dateOffset = ParseInternalDate(date);
            if (dateOffset.HasValue)
            {
                headers.Add(new MimeHeader("Date", FormatRfc5322Date(dateOffset.Value)));
            }

            if (subject != null)
            {
                headers.Add(new MimeHeader("Subject", subject));
            }

            if (fromList.Count > 0)
            {
                headers.Add(new MimeHeader("From", FormatAddressList(fromList)));
            }

            if (toList.Count > 0)
            {
                headers.Add(new MimeHeader("To", FormatAddressList(toList)));
            }

            if (ccList.Count > 0)
            {
                headers.Add(new MimeHeader("Cc", FormatAddressList(ccList)));
            }

            if (bccList.Count > 0)
            {
                headers.Add(new MimeHeader("Bcc", FormatAddressList(bccList)));
            }

            if (replyToList.Count > 0)
            {
                headers.Add(new MimeHeader("Reply-To", FormatAddressList(replyToList)));
            }

            if (inReplyTo != null)
            {
                headers.Add(new MimeHeader("In-Reply-To", inReplyTo));
            }

            if (messageId != null)
            {
                headers.Add(new MimeHeader("Message-ID", messageId));
            }

            return new MimeMessage(
                headers,
                body: new TextPart(
                    headers,
                    new ContentType("text", "plain", new MimeHeaderParameterCollection()),
                    null,
                    null,
                    ContentTransferEncoding.SevenBit,
                    string.Empty,
                    SystemText.UTF8),
                subject,
                new InternetAddressList(fromList),
                new InternetAddressList(toList),
                new InternetAddressList(ccList),
                new InternetAddressList(bccList),
                new InternetAddressList(replyToList),
                messageId,
                dateOffset,
                inReplyTo,
                references: null,
                textBody: null,
                htmlBody: null,
                attachments: new List<MimeAttachment>());
        }

        private static List<MailboxAddress> ParseAddressList(string text, ref int pos)
        {
            var result = new List<MailboxAddress>();
            SkipSpaces(text, ref pos);

            if (pos >= text.Length)
            {
                return result;
            }

            if (text[pos] == '(')
            {
                pos++;

                while (pos < text.Length && text[pos] != ')')
                {
                    SkipSpaces(text, ref pos);
                    if (pos >= text.Length || text[pos] == ')')
                    {
                        break;
                    }

                    if (text[pos] != '(')
                    {
                        SkipValue(text, ref pos);
                        continue;
                    }

                    pos++;
                    string name = ReadNString(text, ref pos);
                    ReadNString(text, ref pos);
                    string mailbox = ReadNString(text, ref pos);
                    string host = ReadNString(text, ref pos);

                    if (pos < text.Length && text[pos] == ')')
                    {
                        pos++;
                    }

                    if (!string.IsNullOrEmpty(mailbox) && !string.IsNullOrEmpty(host))
                    {
                        string? displayName = !string.IsNullOrEmpty(name) ? name : null;
                        string address = mailbox + "@" + host;
                        result.Add(new MailboxAddress(displayName, address));
                    }
                }

                if (pos < text.Length && text[pos] == ')')
                {
                    pos++;
                }
            }
            else
            {
                ReadNString(text, ref pos);
            }

            return result;
        }

        private static string? DecodeEncodedWord(string s)
        {
            return s;
        }

        private static string FormatRfc5322Date(DateTimeOffset date)
        {
            return date.ToString("ddd, dd MMM yyyy HH:mm:ss zzz", CultureInfo.InvariantCulture);
        }

        private static string FormatAddressList(List<MailboxAddress> addresses)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < addresses.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(", ");
                }

                var addr = addresses[i];
                if (!string.IsNullOrEmpty(addr.Name))
                {
                    sb.Append(addr.Name).Append(" <").Append(addr.Address).Append('>');
                }
                else
                {
                    sb.Append(addr.Address);
                }
            }

            return sb.ToString();
        }

        private static List<MimeHeader> ParseHeaders(byte[] headerBytes)
        {
            string headerText = SystemText.UTF8.GetString(headerBytes);
            var result = new List<MimeHeader>();
            int pos = 0;

            while (pos < headerText.Length)
            {
                int lineEnd = headerText.IndexOf('\n', pos);
                if (lineEnd < 0)
                {
                    lineEnd = headerText.Length;
                }

                int actualEnd = lineEnd;
                if (actualEnd > pos && headerText[actualEnd - 1] == '\r')
                {
                    actualEnd--;
                }

                if (actualEnd == pos)
                {
                    pos = lineEnd + 1;
                    continue;
                }

                string line = headerText.Substring(pos, actualEnd - pos);

                while (lineEnd + 1 < headerText.Length &&
                       (headerText[lineEnd + 1] == ' ' || headerText[lineEnd + 1] == '\t'))
                {
                    int nextEnd = headerText.IndexOf('\n', lineEnd + 1);
                    if (nextEnd < 0)
                    {
                        nextEnd = headerText.Length;
                    }

                    int nextActualEnd = nextEnd;
                    if (nextActualEnd > lineEnd + 1 && headerText[nextActualEnd - 1] == '\r')
                    {
                        nextActualEnd--;
                    }

                    line += " " + headerText.Substring(lineEnd + 1, nextActualEnd - lineEnd - 1).TrimStart();
                    lineEnd = nextEnd;
                }

                int colon = line.IndexOf(':');
                if (colon > 0)
                {
                    string name = line.Substring(0, colon);
                    string value = line.Length > colon + 1 ? line.Substring(colon + 1).Trim() : string.Empty;
                    result.Add(new MimeHeader(name, value));
                }

                pos = lineEnd + 1;
            }

            return result;
        }

        private static ImapMessageFlags? ParseSystemFlag(string token)
        {
            if (string.IsNullOrEmpty(token) || token[0] != '\\')
            {
                return null;
            }

            switch (token.ToUpperInvariant())
            {
                case "\\SEEN":
                    return ImapMessageFlags.Seen;
                case "\\ANSWERED":
                    return ImapMessageFlags.Answered;
                case "\\FLAGGED":
                    return ImapMessageFlags.Flagged;
                case "\\DELETED":
                    return ImapMessageFlags.Deleted;
                case "\\DRAFT":
                    return ImapMessageFlags.Draft;
                case "\\RECENT":
                    return ImapMessageFlags.Recent;
                default:
                    return null;
            }
        }

        private static string ReadFetchItemName(string text, ref int pos)
        {
            int start = pos;
            while (pos < text.Length)
            {
                char c = text[pos];
                if (c == ' ' || c == '(' || c == ')')
                {
                    break;
                }

                if (c == '[')
                {
                    while (pos < text.Length && text[pos] != ']')
                    {
                        pos++;
                    }

                    if (pos < text.Length)
                    {
                        pos++;
                    }

                    continue;
                }

                pos++;
            }

            return text.Substring(start, pos - start);
        }

        private static long ReadNumber(string text, ref int pos)
        {
            SkipSpaces(text, ref pos);
            int start = pos;
            while (pos < text.Length && char.IsDigit(text[pos]))
            {
                pos++;
            }

            if (pos == start)
            {
                return 0;
            }

            long number;
            if (!long.TryParse(text.Substring(start, pos - start), NumberStyles.None, CultureInfo.InvariantCulture, out number))
            {
                throw new ImapProtocolException("The number " + text.Substring(start, Math.Min(pos - start, 30)) + " is too large.");
            }

            return number;
        }

        private static string ReadAtom(string text, ref int pos)
        {
            SkipSpaces(text, ref pos);
            int start = pos;
            while (pos < text.Length && IsAtomTextChar(text[pos]))
            {
                pos++;
            }

            return text.Substring(start, pos - start);
        }

        private static bool IsAtomTextChar(char c)
        {
            if (c == ' ' || c == '(' || c == ')' || c == '{' || c == '"' || c == ']')
            {
                return false;
            }

            return c > 0x1F && c < 0x7F;
        }

        private static string ReadNString(string text, ref int pos)
        {
            SkipSpaces(text, ref pos);

            if (pos >= text.Length)
            {
                return string.Empty;
            }

            if (text[pos] == '{')
            {
                throw new ImapProtocolException(
                    "Unexpected literal in nstring position (not supported here).");
            }

            if (text[pos] == '"')
            {
                return ReadQuoted(text, ref pos);
            }

            int start = pos;
            while (pos < text.Length && text[pos] != ' ' && text[pos] != '(' && text[pos] != ')')
            {
                pos++;
            }

            string token = text.Substring(start, pos - start);
            if (string.Equals(token, "NIL", StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return token;
        }

        private static string ReadQuoted(string text, ref int pos)
        {
            pos++;
            var sb = new StringBuilder();

            while (pos < text.Length && text[pos] != '"')
            {
                if (text[pos] == '\\' && pos + 1 < text.Length)
                {
                    pos++;
                    sb.Append(text[pos]);
                    pos++;
                }
                else
                {
                    sb.Append(text[pos]);
                    pos++;
                }
            }

            if (pos < text.Length)
            {
                pos++;
            }

            return sb.ToString();
        }

        private static string ReadParenthesized(string text, ref int pos)
        {
            SkipSpaces(text, ref pos);

            if (pos >= text.Length || text[pos] != '(')
            {
                return string.Empty;
            }

            int depth = 1;
            int start = pos + 1;
            pos++;

            var sb = new StringBuilder();

            while (pos < text.Length && depth > 0)
            {
                char c = text[pos];

                if (c == '"')
                {
                    sb.Append(c);
                    pos++;
                    while (pos < text.Length && text[pos] != '"')
                    {
                        if (text[pos] == '\\' && pos + 1 < text.Length)
                        {
                            sb.Append(text[pos]);
                            pos++;
                            sb.Append(text[pos]);
                            pos++;
                        }
                        else
                        {
                            sb.Append(text[pos]);
                            pos++;
                        }
                    }

                    if (pos < text.Length)
                    {
                        sb.Append(text[pos]);
                        pos++;
                    }

                    continue;
                }

                if (c == '(')
                {
                    depth++;
                }
                else if (c == ')')
                {
                    depth--;
                    if (depth == 0)
                    {
                        pos++;
                        break;
                    }
                }

                sb.Append(c);
                pos++;
            }

            return sb.ToString();
        }

        /// <summary>
        ///     Replaces every literal marker (<c>{n}</c> or <c>{n+}</c> outside a quoted string) of <paramref name="text"/>
        ///     by its literal, as a quoted string (UTF-8), and moves <paramref name="literalIndex"/> past the literals used.
        ///     The literals of a response are numbered in the order of their markers, so every item that contains markers
        ///     has to pass through here, also when its value is not used.
        /// </summary>
        internal static string InlineLiterals(string text, IReadOnlyList<byte[]> literals, ref int literalIndex)
        {
            if (text.IndexOf('{') < 0)
            {
                return text;
            }

            var sb = new StringBuilder(text.Length);
            int pos = 0;
            while (pos < text.Length)
            {
                char c = text[pos];
                if (c == '"')
                {
                    // copy the quoted string as it is: a brace inside it is text
                    int start = pos++;
                    while (pos < text.Length && text[pos] != '"')
                    {
                        pos += text[pos] == '\\' && pos + 1 < text.Length ? 2 : 1;
                    }

                    pos = Math.Min(pos + 1, text.Length);
                    sb.Append(text, start, pos - start);
                }
                else if (c == '{' && IsLiteralMarker(text, pos))
                {
                    ReadLiteralMarker(text, ref pos);
                    byte[] literal = literalIndex < literals.Count ? literals[literalIndex] : Array.Empty<byte>();
                    literalIndex++;
                    sb.Append('"');
                    foreach (char ch in System.Text.Encoding.UTF8.GetString(literal))
                    {
                        if (ch == '"' || ch == '\\')
                        {
                            sb.Append('\\');
                        }

                        sb.Append(ch);
                    }

                    sb.Append('"');
                }
                else
                {
                    sb.Append(c);
                    pos++;
                }
            }

            return sb.ToString();
        }

        private static bool IsLiteralMarker(string text, int pos)
        {
            int i = pos + 1;
            int digits = 0;
            while (i < text.Length && text[i] >= '0' && text[i] <= '9')
            {
                i++;
                digits++;
            }

            if (i < text.Length && text[i] == '+')
            {
                i++;
            }

            return digits > 0 && i < text.Length && text[i] == '}';
        }

        private static int ReadLiteralMarker(string text, ref int pos)
        {
            if (pos >= text.Length || text[pos] != '{')
            {
                return 0;
            }

            pos++;
            int start = pos;
            while (pos < text.Length && text[pos] != '}')
            {
                pos++;
            }

            string numStr = text.Substring(start, pos - start);
            if (pos < text.Length)
            {
                pos++;
            }

            if (numStr.Length > 0 && numStr[numStr.Length - 1] == '+')
            {
                numStr = numStr.Substring(0, numStr.Length - 1);
            }

            int n;
            if (!int.TryParse(numStr, out n))
            {
                return 0;
            }

            return n;
        }

        private static void SkipValue(string text, ref int pos)
        {
            SkipSpaces(text, ref pos);
            if (pos >= text.Length)
            {
                return;
            }

            int before = pos;
            SkipValueAt(text, ref pos);

            // a character that no kind of value starts with (a stray ']' or '}', a control character) is skipped by itself:
            // the callers loop until the end of the text, and a skip that moves nowhere would never end
            if (pos == before)
            {
                pos++;
            }
        }

        private static void SkipValueAt(string text, ref int pos)
        {
            if (text[pos] == '(')
            {
                ReadParenthesized(text, ref pos);
            }
            else if (text[pos] == '"')
            {
                ReadQuoted(text, ref pos);
            }
            else if (text[pos] == '{')
            {
                ReadLiteralMarker(text, ref pos);
            }
            else
            {
                ReadAtom(text, ref pos);
            }
        }

        private static void SkipSpaces(string text, ref int pos)
        {
            while (pos < text.Length && text[pos] == ' ')
            {
                pos++;
            }
        }
    }
}
