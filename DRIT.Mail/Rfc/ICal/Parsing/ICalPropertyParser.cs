namespace DRIT.Mail.Rfc.ICal.Parsing
{
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    ///     Parses a single unfolded iCalendar property line (RFC 5545 §3.3) into an
    ///     <see cref="ICalProperty"/>. A property line has the form
    ///     <c>NAME;PARAM=VALUE;PARAM=VALUE:VALUE</c>.
    /// </summary>
    public static class ICalPropertyParser
    {
        /// <summary>
        ///     Parses a single unfolded iCalendar property line into an <see cref="ICalProperty"/>.
        ///     The returned value is raw (escapes preserved); use
        ///     <see cref="ICalTextDecoder.Unescape"/> to decode text values.
        /// </summary>
        public static ICalProperty Parse(string line)
        {
            if (line == null)
            {
                return new ICalProperty(string.Empty, string.Empty);
            }

            int colonIndex = FindUnquoted(line, ':');

            string header;
            string value;
            if (colonIndex < 0)
            {
                header = line;
                value = string.Empty;
            }
            else
            {
                header = line.Substring(0, colonIndex);
                value = line.Substring(colonIndex + 1);
            }

            int semiIndex = FindUnquoted(header, ';');
            string name;
            string paramSection;
            if (semiIndex < 0)
            {
                name = header.Trim();
                paramSection = string.Empty;
            }
            else
            {
                name = header.Substring(0, semiIndex).Trim();
                paramSection = header.Substring(semiIndex + 1);
            }

            IReadOnlyList<ICalParameter> parameters = ParseParameters(paramSection);
            return new ICalProperty(name, value, parameters);
        }

        /// <summary>
        ///     Splits a raw (escaped) structured value on an unescaped delimiter. Escaped
        ///     delimiters (preceded by a backslash) are preserved in the current component.
        /// </summary>
        public static string[] SplitStructured(string value, char delimiter)
        {
            if (value == null)
            {
                return new[] { string.Empty };
            }

            var parts = new List<string>();
            var current = new StringBuilder();
            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] == '\\' && i + 1 < value.Length)
                {
                    current.Append(value[i]);
                    current.Append(value[i + 1]);
                    i++;
                }
                else if (value[i] == delimiter)
                {
                    parts.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(value[i]);
                }
            }

            parts.Add(current.ToString());
            return parts.ToArray();
        }

        /// <summary>
        ///     Gets the values of all parameters with the specified name (case-insensitive).
        /// </summary>
        public static IReadOnlyList<string> GetParameterValues(IReadOnlyList<ICalParameter> parameters, string name)
        {
            var values = new List<string>();
            foreach (var p in parameters)
            {
                if (string.Equals(p.Name, name, System.StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(p.Value))
                {
                    values.Add(p.Value);
                }
            }

            return values;
        }

        /// <summary>
        ///     Gets the first value of a parameter with the specified name (case-insensitive),
        ///     or null if not present.
        /// </summary>
        public static string? GetParameterValue(IReadOnlyList<ICalParameter> parameters, string name)
        {
            foreach (var p in parameters)
            {
                if (string.Equals(p.Name, name, System.StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(p.Value))
                {
                    return p.Value;
                }
            }

            return null;
        }

        private static IReadOnlyList<ICalParameter> ParseParameters(string text)
        {
            var parameters = new List<ICalParameter>();
            if (string.IsNullOrEmpty(text))
            {
                return parameters;
            }

            int i = 0;
            while (i < text.Length)
            {
                while (i < text.Length && (text[i] == ';' || char.IsWhiteSpace(text[i])))
                {
                    i++;
                }

                if (i >= text.Length)
                {
                    break;
                }

                int nameStart = i;
                bool inQuotes = false;
                while (i < text.Length)
                {
                    if (text[i] == '"')
                    {
                        inQuotes = !inQuotes;
                        i++;
                    }
                    else if ((text[i] == '=' || text[i] == ';') && !inQuotes)
                    {
                        break;
                    }
                    else
                    {
                        i++;
                    }
                }

                string pname = text.Substring(nameStart, i - nameStart).Trim();

                string pvalue = string.Empty;
                if (i < text.Length && text[i] == '=')
                {
                    i++;
                    pvalue = ParseParameterValue(text, ref i);
                }

                if (!string.IsNullOrEmpty(pname))
                {
                    if (pvalue.IndexOf(',') >= 0)
                    {
                        foreach (string v in pvalue.Split(','))
                        {
                            string trimmed = v.Trim();
                            if (trimmed.Length > 0)
                            {
                                parameters.Add(new ICalParameter(pname, trimmed));
                            }
                        }
                    }
                    else
                    {
                        parameters.Add(new ICalParameter(pname, pvalue));
                    }
                }
            }

            return parameters;
        }

        private static string ParseParameterValue(string text, ref int i)
        {
            while (i < text.Length && char.IsWhiteSpace(text[i]))
            {
                i++;
            }

            if (i < text.Length && text[i] == '"')
            {
                i++;
                var sb = new StringBuilder();
                while (i < text.Length && text[i] != '"')
                {
                    if (text[i] == '\\' && i + 1 < text.Length)
                    {
                        sb.Append(text[i]);
                        sb.Append(text[i + 1]);
                        i += 2;
                    }
                    else
                    {
                        sb.Append(text[i]);
                        i++;
                    }
                }

                if (i < text.Length && text[i] == '"')
                {
                    i++;
                }

                return sb.ToString();
            }

            int start = i;
            while (i < text.Length && text[i] != ';')
            {
                i++;
            }

            return text.Substring(start, i - start).Trim();
        }

        private static int FindUnquoted(string text, char target)
        {
            bool inQuotes = false;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (text[i] == '\\' && i + 1 < text.Length)
                {
                    i++;
                }
                else if (text[i] == target && !inQuotes)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}