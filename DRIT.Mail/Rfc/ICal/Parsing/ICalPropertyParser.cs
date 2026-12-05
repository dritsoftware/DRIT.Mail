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
        /// <param name="line">Specifies the line value.</param>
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
        /// <param name="value">The value to process.</param>
        /// <param name="delimiter">Specifies the delimiter value.</param>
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
        /// <param name="parameters">Specifies the parameters value.</param>
        /// <param name="name">Specifies the name value.</param>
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
        /// <param name="parameters">Specifies the parameters value.</param>
        /// <param name="name">Specifies the name value.</param>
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

                var values = new List<string>();
                bool hasValue = false;
                if (i < text.Length && text[i] == '=')
                {
                    i++;
                    hasValue = true;
                    ParseParameterValues(text, ref i, values);
                }

                if (!string.IsNullOrEmpty(pname))
                {
                    if (values.Count == 0)
                    {
                        // "NAME" or "NAME=" (vCard 2.1 bare types, an empty value)
                        parameters.Add(new ICalParameter(pname, string.Empty));
                    }
                    else
                    {
                        foreach (string v in values)
                        {
                            parameters.Add(new ICalParameter(pname, v));
                        }
                    }
                }

                if (!hasValue)
                {
                    continue;
                }
            }

            return parameters;
        }

        /// <summary>
        ///     Reads the value or the comma separated values of a parameter. A quoted value is one value, with
        ///     the commas, semicolons and colons in it (RFC 5545 §3.2: <c>CN="Doe, John"</c>); the commas of
        ///     unquoted values separate values (<c>TYPE=work,voice</c>).
        /// </summary>
        private static void ParseParameterValues(string text, ref int i, List<string> values)
        {
            while (true)
            {
                while (i < text.Length && char.IsWhiteSpace(text[i]))
                {
                    i++;
                }

                if (i < text.Length && text[i] == '"')
                {
                    values.Add(ParseParameterValue(text, ref i));
                    while (i < text.Length && text[i] != ',' && text[i] != ';')
                    {
                        i++;
                    }
                }
                else
                {
                    int start = i;
                    while (i < text.Length && text[i] != ';' && text[i] != ',')
                    {
                        i++;
                    }

                    string value = text.Substring(start, i - start).Trim();
                    if (value.Length > 0)
                    {
                        values.Add(value);
                    }
                }

                if (i < text.Length && text[i] == ',')
                {
                    i++;
                    continue;
                }

                break;
            }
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
                    sb.Append(text[i]);
                    i++;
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
                else if (text[i] == target && !inQuotes)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
