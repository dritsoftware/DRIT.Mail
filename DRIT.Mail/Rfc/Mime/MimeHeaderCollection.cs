namespace DRIT.Mail.Rfc.Mime
{
    using System;
    using System.Collections;
    using System.Collections.Generic;

    /// <summary>
    ///     A collection of <see cref="MimeHeader"/> objects. Header names are case-insensitive.
    /// </summary>
    public sealed class MimeHeaderCollection : IEnumerable<MimeHeader>
    {
        private readonly List<MimeHeader> headers;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeHeaderCollection"/> class.
        /// </summary>
        public MimeHeaderCollection()
        {
            this.headers = new List<MimeHeader>();
        }

        /// <summary>
        ///     Gets the first header with the specified name, or null if not found.
        /// </summary>
        public MimeHeader? this[string name]
        {
            get
            {
                foreach (var h in this.headers)
                {
                    if (string.Equals(h.Name, name, StringComparison.OrdinalIgnoreCase))
                    {
                        return h;
                    }
                }

                return null;
            }
        }

        /// <summary>
        ///     Gets the primary value of the first header with the specified name, or null.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public string? GetValue(string name)
        {
            return this[name]?.Value;
        }

        /// <summary>
        ///     Gets all headers with the specified name.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public IReadOnlyList<MimeHeader> GetAll(string name)
        {
            var result = new List<MimeHeader>();
            foreach (var h in this.headers)
            {
                if (string.Equals(h.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(h);
                }
            }

            return result;
        }

        /// <summary>
        ///     Determines whether a header with the specified name exists.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public bool Contains(string name)
        {
            return this[name] != null;
        }

        /// <summary>
        ///     Adds a header to the collection.
        /// </summary>
        /// <param name="header">Specifies the header value.</param>
        public void Add(MimeHeader header)
        {
            if (header == null)
            {
                throw new ArgumentNullException(nameof(header));
            }

            this.headers.Add(header);
        }

        /// <summary>
        ///     Replaces all headers with the same name with the specified header.
        /// </summary>
        /// <param name="header">Specifies the header value.</param>
        public void Set(MimeHeader header)
        {
            if (header == null)
            {
                throw new ArgumentNullException(nameof(header));
            }

            this.Remove(header.Name);
            this.headers.Add(header);
        }

        /// <summary>
        ///     Removes all headers with the specified name.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public void Remove(string name)
        {
            this.headers.RemoveAll(h => string.Equals(h.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Gets the enumerator.
        /// </summary>
        public IEnumerator<MimeHeader> GetEnumerator()
        {
            return this.headers.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }
    }
}
