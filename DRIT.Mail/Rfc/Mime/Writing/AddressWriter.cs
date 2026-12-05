namespace DRIT.Mail.Rfc.Mime.Writing
{
    using System.Text;

    using DRIT.Mail.Rfc.Mime.Encodings;

    /// <summary>
    ///     Writes Internet addresses in RFC 5322 format, applying RFC 2047 encoded-word
    ///     encoding to display names containing non-ASCII characters.
    /// </summary>
    public static class AddressWriter
    {
        /// <summary>
        ///     Writes an <see cref="InternetAddressList"/> as a comma-separated string.
        /// </summary>
        /// <param name="sb">Specifies the sb value.</param>
        /// <param name="addresses">Specifies the addresses value.</param>
        public static void Write(StringBuilder sb, InternetAddressList addresses)
        {
            if (sb == null)
            {
                throw new System.ArgumentNullException(nameof(sb));
            }

            if (addresses == null)
            {
                return;
            }

            bool first = true;
            foreach (var addr in addresses)
            {
                if (!first)
                {
                    sb.Append(", ");
                }

                first = false;
                Write(sb, addr);
            }
        }

        /// <summary>
        ///     Writes a single <see cref="InternetAddress"/>.
        /// </summary>
        /// <param name="sb">Specifies the sb value.</param>
        /// <param name="address">Specifies the address value.</param>
        public static void Write(StringBuilder sb, InternetAddress address)
        {
            if (address is MailboxAddress mailbox)
            {
                WriteMailbox(sb, mailbox);
            }
            else if (address is GroupAddress group)
            {
                WriteGroup(sb, group);
            }
        }

        private static void WriteMailbox(StringBuilder sb, MailboxAddress mailbox)
        {
            if (!string.IsNullOrEmpty(mailbox.Name))
            {
                string encodedName = EncodedWordEncoder.Encode(mailbox.Name!);
                if (NeedsQuoting(encodedName))
                {
                    sb.Append('"').Append(encodedName.Replace("\"", "\\\"")).Append('"');
                }
                else
                {
                    sb.Append(encodedName);
                }

                sb.Append(" <").Append(mailbox.Address).Append('>');
            }
            else
            {
                sb.Append(mailbox.Address);
            }
        }

        private static void WriteGroup(StringBuilder sb, GroupAddress group)
        {
            sb.Append(group.Name ?? string.Empty).Append(": ");
            bool first = true;
            foreach (var member in group.Members)
            {
                if (!first)
                {
                    sb.Append(", ");
                }

                first = false;
                WriteMailbox(sb, member);
            }

            sb.Append(';');
        }

        private static bool NeedsQuoting(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            foreach (char c in text)
            {
                if (c == '(' || c == ')' || c == '<' || c == '>' || c == '@' ||
                    c == ',' || c == ';' || c == ':' || c == '"' || c == '\\' ||
                    c == '.' || c == '[' || c == ']')
                {
                    return true;
                }
            }

            return false;
        }
    }
}
