namespace DRIT.Mail.Rfc.VCard.Parsing
{
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    ///     Parses a single unfolded vCard property line (RFC 6350 §3.3, RFC 2425 §4) into a
    ///     <see cref="VCardProperty"/>. A property line has the form
    ///     <c>NAME;PARAM=VALUE;PARAM=VALUE:VALUE</c>.
    /// </summary>
    public static class VCardPropertyParser
    {
        /// <summary>
        ///     Parses a single unfolded vCard property line into a <see cref="VCardProperty"/>.
        ///     The returned value is raw (escapes preserved); use
        ///     <see cref="VCardTextDecoder.Unescape"/> or
        ///     <see cref="SplitStructured"/> to decode it.
        /// </summary>
        /// <param name="line">Specifies the line value.</param>
        public static VCardProperty Parse(string line)
        {
            if (line == null)
            {
                return new VCardProperty(string.Empty, string.Empty);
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

            IReadOnlyList<VCardParameter> parameters = ParseParameters(paramSection);
            return new VCardProperty(name, value, parameters);
        }

        /// <summary>
        ///     Splits a raw (escaped) structured value on an unescaped delimiter. Escaped
        ///     delimiters (preceded by a backslash) are preserved in the current component.
        ///     Each returned part retains its escape sequences; call
        ///     <see cref="VCardTextDecoder.Unescape"/> on each part to decode it.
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
        ///     Also matches vCard 2.1 bare-type parameters (a parameter with an empty value
        ///     whose name matches the requested type).
        /// </summary>
        /// <param name="parameters">Specifies the parameters value.</param>
        /// <param name="name">Specifies the name value.</param>
        public static IReadOnlyList<string> GetParameterValues(IReadOnlyList<VCardParameter> parameters, string name)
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
        ///     Gets the values of all TYPE parameters, including vCard 2.1 bare-type
        ///     parameters (parameters with an empty value, whose name is treated as a type).
        /// </summary>
        /// <param name="parameters">Specifies the parameters value.</param>
        public static IReadOnlyList<string> GetTypeValues(IReadOnlyList<VCardParameter> parameters)
        {
            var values = new List<string>();
            foreach (var p in parameters)
            {
                if (string.Equals(p.Name, "TYPE", System.StringComparison.OrdinalIgnoreCase))
                {
                    if (!string.IsNullOrEmpty(p.Value))
                    {
                        values.Add(p.Value);
                    }
                }
                else if (string.IsNullOrEmpty(p.Value))
                {
                    // vCard 2.1 bare type (e.g. ";WORK;VOICE")
                    values.Add(p.Name);
                }
            }

            return values;
        }

        private static IReadOnlyList<VCardParameter> ParseParameters(string text)
        {
            var parameters = new List<VCardParameter>();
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
                        parameters.Add(new VCardParameter(pname, string.Empty));
                    }
                    else
                    {
                        foreach (string v in values)
                        {
                            parameters.Add(new VCardParameter(pname, v));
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
                    // Preserve backslash escape sequences verbatim so that downstream text
                    // unescaping (e.g. for the LABEL parameter) can process them.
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
                else if (text[i] == target && !inQuotes)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
