namespace DRIT.Mail.Conversion
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;
    using System.Text.RegularExpressions;

    /// <summary>
    ///     Reads the text of an RTF document: the text without the formatting, fonts, colours, pictures and other
    ///     destinations that are not text, or the HTML that the document encapsulates.
    /// </summary>
    internal static class RtfText
    {
        private static readonly HashSet<string> SkippedDestinations = new HashSet<string>(StringComparer.Ordinal)
        {
            "fonttbl", "colortbl", "stylesheet", "info", "pict", "header", "footer", "headerl", "headerr", "footerl",
            "footerr", "object", "themedata", "datastore", "colorschememapping", "latentstyles", "listtable",
            "listoverridetable", "rsidtbl", "generator", "xmlnstbl", "fldinst", "bkmkstart", "bkmkend", "htmltag",
            "mhtmltag",
        };

        internal static string ToPlainText(byte[] rtf)
        {
            return Convert(rtf, false);
        }

        /// <summary>
        ///     The HTML that an RTF document encapsulates (<c>\fromhtml</c>, [MS-OXRTFEX]): the text of the
        ///     <c>\htmltag</c> groups and the text outside the <c>\htmlrtf</c> runs. Null when the document does not
        ///     encapsulate HTML.
        /// </summary>
        internal static string ToHtml(byte[] rtf)
        {
            string head = Encoding.GetEncoding(28591).GetString(rtf, 0, Math.Min(rtf.Length, 4096));
            if (head.IndexOf("\\fromhtml", StringComparison.Ordinal) < 0)
            {
                return null;
            }

            return Convert(rtf, true);
        }

        private static Encoding AnsiEncoding(string rtf)
        {
            var match = Regex.Match(rtf.Length > 2048 ? rtf.Substring(0, 2048) : rtf, @"\\ansicpg(\d+)");
            if (match.Success)
            {
                try
                {
                    return TextEncodings.Get(int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture));
                }
                catch (Exception)
                {
                    // a code page that this runtime does not have
                }
            }

            return Encoding.GetEncoding(1252);
        }

        private static string Convert(byte[] rtf, bool html)
        {
            // the bytes of an RTF document are ASCII, the other characters are escaped
            string text = Encoding.GetEncoding(28591).GetString(rtf);
            Encoding ansi = AnsiEncoding(text);
            var result = new StringBuilder();
            var skipping = new Stack<bool>();
            var unicodeSkip = new Stack<int>();
            var htmlTags = new Stack<bool>();
            bool skip = false;
            bool htmlRtf = false;
            bool htmlTag = false;
            int uc = 1;
            int pendingSkip = 0;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (pendingSkip > 0 && c != '\\' && c != '{' && c != '}')
                {
                    pendingSkip--;
                    continue;
                }

                switch (c)
                {
                    case '{':
                        skipping.Push(skip);
                        unicodeSkip.Push(uc);
                        htmlTags.Push(htmlTag);
                        break;
                    case '}':
                        if (skipping.Count > 0)
                        {
                            skip = skipping.Pop();
                            uc = unicodeSkip.Pop();
                            htmlTag = htmlTags.Pop();
                        }

                        break;
                    case '\r':
                    case '\n':
                        break;
                    case '\\':
                        i++;
                        if (i >= text.Length)
                        {
                            break;
                        }

                        char next = text[i];
                        if (next == '\\' || next == '{' || next == '}')
                        {
                            if (!skip && (!htmlRtf || htmlTag)) result.Append(next);
                        }
                        else if (next == '~')
                        {
                            if (!skip && (!htmlRtf || htmlTag)) result.Append('\u00A0');
                        }
                        else if (next == '*')
                        {
                            // a destination that a reader may ignore; the tags of encapsulated HTML are kept in HTML mode
                            if (html && string.CompareOrdinal(text, i + 1, "\\htmltag", 0, 8) == 0)
                            {
                                htmlTag = true;
                            }
                            else
                            {
                                skip = true;
                            }
                        }
                        else if (next == '\'')
                        {
                            if (i + 2 < text.Length)
                            {
                                int value;
                                if (int.TryParse(text.Substring(i + 1, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value) && !skip && (!htmlRtf || htmlTag))
                                {
                                    result.Append(ansi.GetString(new[] { (byte)value }));
                                }

                                i += 2;
                            }
                        }
                        else if (char.IsLetter(next))
                        {
                            int start = i;
                            while (i + 1 < text.Length && char.IsLetter(text[i + 1]))
                            {
                                i++;
                            }

                            string word = text.Substring(start, i - start + 1);
                            int? parameter = null;
                            int paramStart = i + 1;
                            if (paramStart < text.Length && (text[paramStart] == '-' || char.IsDigit(text[paramStart])))
                            {
                                int p = paramStart;
                                if (text[p] == '-') p++;
                                while (p < text.Length && char.IsDigit(text[p])) p++;
                                int parsed;
                                if (int.TryParse(text.Substring(paramStart, p - paramStart), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out parsed))
                                {
                                    parameter = parsed;
                                }

                                i = p - 1;
                            }

                            // a space ends a control word and is not text
                            if (i + 1 < text.Length && text[i + 1] == ' ')
                            {
                                i++;
                            }

                            if (html && word == "mhtmltag")
                            {
                                skip = true;
                                break;
                            }

                            if (SkippedDestinations.Contains(word) && !(html && word == "htmltag"))
                            {
                                skip = true;
                                break;
                            }

                            if (word == "htmlrtf")
                            {
                                // text between \htmlrtf and \htmlrtf0 is only there for readers that do not know the HTML
                                htmlRtf = !parameter.HasValue || parameter.Value != 0;
                                break;
                            }

                            if (skip || (htmlRtf && !htmlTag))
                            {
                                break;
                            }

                            switch (word)
                            {
                                case "par":
                                case "line":
                                    if (!htmlTag)
                                    {
                                        result.Append('\n');
                                    }

                                    break;
                                case "tab":
                                    if (!htmlTag)
                                    {
                                        result.Append('\t');
                                    }

                                    break;
                                case "emdash":
                                    result.Append('\u2014');
                                    break;
                                case "endash":
                                    result.Append('\u2013');
                                    break;
                                case "bullet":
                                    result.Append('\u2022');
                                    break;
                                case "lquote":
                                    result.Append('\u2018');
                                    break;
                                case "rquote":
                                    result.Append('\u2019');
                                    break;
                                case "ldblquote":
                                    result.Append('\u201C');
                                    break;
                                case "rdblquote":
                                    result.Append('\u201D');
                                    break;
                                case "uc":
                                    if (parameter.HasValue) uc = Math.Max(0, parameter.Value);
                                    break;
                                case "u":
                                    if (parameter.HasValue)
                                    {
                                        result.Append((char)(short)parameter.Value);
                                        pendingSkip = uc;
                                    }

                                    break;
                            }
                        }

                        break;
                    default:
                        if (!skip && (!htmlRtf || htmlTag)) result.Append(c);
                        break;
                }
            }

            return html ? result.ToString() : result.ToString().Trim('\n', ' ', '\t');
        }
    }
}
