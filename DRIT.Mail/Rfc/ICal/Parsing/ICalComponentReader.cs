namespace DRIT.Mail.Rfc.ICal.Parsing
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    /// <summary>
    ///     An intermediate representation of an iCalendar component (RFC 5545 §3.6) used
    ///     during parsing. A component has a name (e.g. <c>VCALENDAR</c>, <c>VEVENT</c>),
    ///     a list of properties, and a list of sub-components.
    /// </summary>
    public sealed class ICalComponent
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ICalComponent"/> class.
        /// </summary>
        /// <param name="name">The component name (e.g. <c>VCALENDAR</c>, <c>VEVENT</c>).</param>
        public ICalComponent(string name)
        {
            this.Name = name;
        }

        /// <summary>
        ///     Gets the component name (e.g. <c>VCALENDAR</c>, <c>VEVENT</c>, <c>VTODO</c>).
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Gets the properties of this component, in source order.
        /// </summary>
        public List<ICalProperty> Properties { get; } = new List<ICalProperty>();

        /// <summary>
        ///     Gets the sub-components of this component, in source order.
        /// </summary>
        public List<ICalComponent> Components { get; } = new List<ICalComponent>();

        /// <summary>
        ///     Gets the first property with the specified name (case-insensitive), or null.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public ICalProperty? GetProperty(string name)
        {
            foreach (var p in this.Properties)
            {
                if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return p;
                }
            }

            return null;
        }

        /// <summary>
        ///     Gets all properties with the specified name (case-insensitive).
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public IReadOnlyList<ICalProperty> GetProperties(string name)
        {
            var result = new List<ICalProperty>();
            foreach (var p in this.Properties)
            {
                if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(p);
                }
            }

            return result;
        }

        /// <summary>
        ///     Gets all sub-components with the specified name (case-insensitive).
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public IReadOnlyList<ICalComponent> GetComponents(string name)
        {
            var result = new List<ICalComponent>();
            foreach (var c in this.Components)
            {
                if (string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(c);
                }
            }

            return result;
        }
    }

    /// <summary>
    ///     Reads iCalendar data from a stream and builds a tree of <see cref="ICalComponent"/>
    ///     objects by processing <c>BEGIN</c>/<c>END</c> component nesting (RFC 5545 §3.4).
    /// </summary>
    public sealed class ICalComponentReader : IDisposable
    {
        private readonly ICalLineReader lineReader;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ICalComponentReader"/> class.
        /// </summary>
        /// <param name="stream">The stream to read from.</param>
        /// <param name="encoding">The encoding used to decode bytes to strings. Defaults to UTF-8.</param>
        /// <param name="leaveOpen">If true, the underlying stream is left open when this reader is disposed.</param>
        public ICalComponentReader(Stream stream, Encoding? encoding = null, bool leaveOpen = false)
        {
            this.lineReader = new ICalLineReader(stream, encoding, leaveOpen);
        }

        /// <summary>
        ///     Reads all top-level components from the stream. Returns an empty list if the
        ///     stream contains no components.
        /// </summary>
        public IReadOnlyList<ICalComponent> ReadAll()
        {
            var components = new List<ICalComponent>();
            string? line;
            while ((line = this.lineReader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var prop = ICalPropertyParser.Parse(line);
                if (string.Equals(prop.Name, "BEGIN", StringComparison.OrdinalIgnoreCase))
                {
                    var component = ReadComponent(prop.Value.Trim());
                    if (component != null)
                    {
                        components.Add(component);
                    }
                }
            }

            return components;
        }

        private ICalComponent? ReadComponent(string name)
        {
            var component = new ICalComponent(name);
            string? line;
            while ((line = this.lineReader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var prop = ICalPropertyParser.Parse(line);
                if (string.Equals(prop.Name, "END", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.Equals(prop.Value.Trim(), name, StringComparison.OrdinalIgnoreCase))
                    {
                        return component;
                    }

                    continue;
                }

                if (string.Equals(prop.Name, "BEGIN", StringComparison.OrdinalIgnoreCase))
                {
                    var sub = ReadComponent(prop.Value.Trim());
                    if (sub != null)
                    {
                        component.Components.Add(sub);
                    }
                }
                else
                {
                    component.Properties.Add(prop);
                }
            }

            return component;
        }

        /// <summary>
        /// Processes the dispose data.
        /// </summary>
        public void Dispose()
        {
            this.lineReader.Dispose();
        }
    }
}
