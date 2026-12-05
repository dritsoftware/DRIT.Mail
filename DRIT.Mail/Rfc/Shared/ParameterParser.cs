namespace DRIT.Mail.Rfc.Shared
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    ///     Parses parameter sections (e.g. <c>;PARAM=VALUE;PARAM="quoted"</c>) used by both
    ///     iCalendar (RFC 5545 §3.2) and vCard (RFC 6350 §3.4) property lines.
    /// </summary>
    public static class ParameterParser
    {
        /// <summary>
        ///     Parses a parameter section string (without leading property name or trailing value)
        ///     into a list of <see cref="RfcParameter"/> objects. Handles quoted values and
        ///     comma-separated multi-value parameters (each value becomes a separate entry).
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static IReadOnlyList<RfcParameter> Parse(string text)
        {
            if (text == null)
            {
                return Array.Empty<RfcParameter>();
            }

            var parameters = new List<RfcParameter>();
            if (string.IsNullOrEmpty(text))
            {
                return parameters;
            }

            var name = new StringBuilder();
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

                name.Clear();
                while (i < text.Length && text[i] != '=' && text[i] != ';')
                {
                    name.Append(text[i]);
                    i++;
                }

                string pname = name.ToString().Trim();

                string pvalue = string.Empty;
                if (i < text.Length && text[i] == '=')
                {
                    i++;
                    pvalue = ParseValue(text, ref i);
                }

                if (!string.IsNullOrEmpty(pname))
                {
                    string[] values = pvalue.Split(',');
                    foreach (string v in values)
                    {
                        parameters.Add(new RfcParameter(pname, v.Trim()));
                    }
                }
            }

            return parameters;
        }

        private static string ParseValue(string text, ref int i)
        {
            var value = new StringBuilder();

            if (i < text.Length && text[i] == '"')
            {
                i++;
                while (i < text.Length && text[i] != '"')
                {
                    if (text[i] == '\\' && i + 1 < text.Length)
                    {
                        value.Append(text[i + 1]);
                        i += 2;
                    }
                    else
                    {
                        value.Append(text[i]);
                        i++;
                    }
                }

                if (i < text.Length && text[i] == '"')
                {
                    i++;
                }
            }
            else
            {
                while (i < text.Length && text[i] != ';')
                {
                    value.Append(text[i]);
                    i++;
                }
            }

            return value.ToString();
        }
    }

    /// <summary>
    ///     A single name-value parameter parsed from a property parameter section.
    /// </summary>
    public sealed class RfcParameter
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="RfcParameter"/> class.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="value">The value to process.</param>
        public RfcParameter(string name, string value)
        {
            this.Name = name;
            this.Value = value;
        }

        /// <summary>
        ///     Gets the parameter name (e.g. <c>TYPE</c>).
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Gets the parameter value.
        /// </summary>
        public string Value { get; }
    }
}
