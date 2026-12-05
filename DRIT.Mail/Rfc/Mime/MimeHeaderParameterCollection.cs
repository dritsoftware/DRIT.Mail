namespace DRIT.Mail.Rfc.Mime
{
    using System;
    using System.Collections;
    using System.Collections.Generic;

    /// <summary>
    ///     A collection of <see cref="MimeHeaderParameter"/> objects, keyed by parameter name
    ///     (case-insensitive).
    /// </summary>
    public sealed class MimeHeaderParameterCollection : IEnumerable<MimeHeaderParameter>
    {
        private readonly List<MimeHeaderParameter> parameters;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeHeaderParameterCollection"/> class.
        /// </summary>
        public MimeHeaderParameterCollection()
        {
            this.parameters = new List<MimeHeaderParameter>();
        }

        /// <summary>
        ///     Gets the value of the first parameter with the specified name, or null if not found.
        /// </summary>
        public string? this[string name]
        {
            get
            {
                foreach (var p in this.parameters)
                {
                    if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))
                    {
                        return p.Value;
                    }
                }

                return null;
            }
        }

        /// <summary>
        ///     Adds a parameter to the collection.
        /// </summary>
        /// <param name="parameter">Specifies the parameter value.</param>
        public void Add(MimeHeaderParameter parameter)
        {
            if (parameter == null)
            {
                throw new ArgumentNullException(nameof(parameter));
            }

            this.parameters.Add(parameter);
        }

        /// <summary>
        ///     Adds a parameter with the specified name and value.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="value">The value to process.</param>
        public void Add(string name, string value)
        {
            this.parameters.Add(new MimeHeaderParameter(name, value));
        }

        /// <summary>
        ///     Determines whether a parameter with the specified name exists.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public bool Contains(string name)
        {
            foreach (var p in this.parameters)
            {
                if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Gets the enumerator.
        /// </summary>
        public IEnumerator<MimeHeaderParameter> GetEnumerator()
        {
            return this.parameters.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }
    }
}
