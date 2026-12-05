namespace DRIT.Mail.Rfc.Mime.Parsing
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    using DRIT.Mail.Rfc.Mime.Encodings;

    /// <summary>
    ///     Parses RFC 5322 §3.4 address lists, including mailbox addresses, group addresses,
    ///     and display names with encoded words.
    /// </summary>
    public static class AddressParser
    {
        /// <summary>
        ///     Parses an address list string (e.g. the value of a To or Cc header) into an
        ///     <see cref="InternetAddressList"/>.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static InternetAddressList Parse(string text)
        {
            if (text == null)
            {
                return new InternetAddressList();
            }

            var addresses = new List<InternetAddress>();
            var tokens = Tokenize(text);

            foreach (string token in tokens)
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    continue;
                }

                InternetAddress? addr = ParseSingleAddress(token.Trim());
                if (addr != null)
                {
                    addresses.Add(addr);
                }
            }

            return new InternetAddressList(addresses);
        }

        private static InternetAddress? ParseSingleAddress(string text)
        {
            if (text.Length == 0)
            {
                return null;
            }

            // Check for group: "GroupName: addr1, addr2;"
            int colon = IndexOfColonOutsideAngleBrackets(text);
            if (colon > 0 && text.TrimEnd().EndsWith(";"))
            {
                string groupName = EncodedWordDecoder.Decode(text.Substring(0, colon).Trim());
                string memberSection = text.Substring(colon + 1, text.Length - colon - 2);
                var group = new GroupAddress(groupName);
                var memberTokens = Tokenize(memberSection);
                foreach (string member in memberTokens)
                {
                    var mailbox = ParseMailbox(member.Trim());
                    if (mailbox != null)
                    {
                        group.Add(mailbox);
                    }
                }

                return group;
            }

            return ParseMailbox(text);
        }

        private static MailboxAddress? ParseMailbox(string text)
        {
            if (text.Length == 0)
            {
                return null;
            }

            text = text.Trim();

            int lt = text.IndexOf('<');
            int gt = text.IndexOf('>');

            if (lt >= 0 && gt > lt)
            {
                string namePart = text.Substring(0, lt).Trim();
                string address = text.Substring(lt + 1, gt - lt - 1).Trim();

                string? name = namePart.Length > 0 ? Unquote(EncodedWordDecoder.Decode(namePart)) : null;
                return new MailboxAddress(name, address);
            }

            // Bare address without angle brackets
            string decoded = EncodedWordDecoder.Decode(text).Trim();
            if (decoded.Length > 0 && decoded[0] == '"' && decoded[decoded.Length - 1] == '"')
            {
                // Just a quoted string with no address — skip
                return null;
            }

            return new MailboxAddress(null, decoded);
        }

        private static string Unquote(string text)
        {
            if (text.Length >= 2 && text[0] == '"' && text[text.Length - 1] == '"')
            {
                return text.Substring(1, text.Length - 2).Replace("\\\"", "\"");
            }

            return text;
        }

        private static List<string> Tokenize(string text)
        {
            var tokens = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;
            bool inAngles = false;
            bool inGroup = false;
            int parenDepth = 0;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (c == '"' && !inAngles)
                {
                    inQuotes = !inQuotes;
                    sb.Append(c);
                }
                else if (c == '<' && !inQuotes)
                {
                    inAngles = true;
                    sb.Append(c);
                }
                else if (c == '>' && inAngles)
                {
                    inAngles = false;
                    sb.Append(c);
                }
                else if (c == '(' && !inQuotes && !inAngles)
                {
                    parenDepth++;
                    sb.Append(c);
                }
                else if (c == ')' && parenDepth > 0)
                {
                    parenDepth--;
                    sb.Append(c);
                }
                else if (c == ':' && !inQuotes && !inAngles && parenDepth == 0)
                {
                    inGroup = true;
                    sb.Append(c);
                }
                else if (c == ';' && inGroup && !inQuotes && !inAngles && parenDepth == 0)
                {
                    sb.Append(c);
                    tokens.Add(sb.ToString());
                    sb.Clear();
                    inGroup = false;
                }
                else if (c == ',' && !inQuotes && !inAngles && parenDepth == 0 && !inGroup)
                {
                    if (sb.Length > 0)
                    {
                        tokens.Add(sb.ToString());
                        sb.Clear();
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }

            if (sb.Length > 0)
            {
                tokens.Add(sb.ToString());
            }

            return tokens;
        }

        private static int IndexOfColonOutsideAngleBrackets(string text)
        {
            bool inAngles = false;
            bool inQuotes = false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == '<' && !inQuotes)
                {
                    inAngles = true;
                }
                else if (c == '>' && inAngles)
                {
                    inAngles = false;
                }
                else if (c == ':' && !inAngles && !inQuotes)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
