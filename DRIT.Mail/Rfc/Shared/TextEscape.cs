namespace DRIT.Mail.Rfc.Shared
{
    using System.Text;

    /// <summary>
    ///     Provides text escaping and unescaping for iCalendar (RFC 5545 §3.3.11) and
    ///     vCard (RFC 6350 §3.4) text values. The escaped characters are:
    ///     backslash, comma, semicolon, and newline.
    /// </summary>
    public static class TextEscape
    {
        /// <summary>
        ///     Escapes special characters in text for iCal/vCard serialization.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static string Escape(string text)
        {
            if (text == null)
            {
                return string.Empty;
            }

            var sb = new StringBuilder(text.Length * 2);
            foreach (char c in text)
            {
                switch (c)
                {
                    case '\\':
                        sb.Append("\\\\");
                        break;
                    case ',':
                        sb.Append("\\,");
                        break;
                    case ';':
                        sb.Append("\\;");
                        break;
                    case '\r':
                        break;
                    case '\n':
                        sb.Append("\\n");
                        break;
                    default:
                        sb.Append(c);
                        break;
                }
            }

            return sb.ToString();
        }

        /// <summary>
        ///     Unescapes special characters in iCal/vCard text values.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static string Unescape(string text)
        {
            if (text == null)
            {
                return string.Empty;
            }

            var sb = new StringBuilder(text.Length);
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '\\' && i + 1 < text.Length)
                {
                    char next = text[i + 1];
                    switch (next)
                    {
                        case '\\':
                            sb.Append('\\');
                            break;
                        case ',':
                            sb.Append(',');
                            break;
                        case ';':
                            sb.Append(';');
                            break;
                        case 'n':
                        case 'N':
                            sb.Append('\n');
                            break;
                        default:
                            sb.Append(next);
                            break;
                    }

                    i++;
                }
                else
                {
                    sb.Append(text[i]);
                }
            }

            return sb.ToString();
        }
    }
}
