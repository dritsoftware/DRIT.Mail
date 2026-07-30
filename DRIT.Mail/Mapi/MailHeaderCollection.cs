namespace DRIT.Mail.Mapi
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Shared;

    /// <summary>
    ///     A case-insensitive collection of <see cref="MailHeader"/> objects parsed from a
    ///     message's transport headers (<c>PidTagTransportMessageHeaders</c>). Header names
    ///     are matched using <see cref="StringComparison.OrdinalIgnoreCase"/>.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         When created through <see cref="MapiEmailMessage.Headers"/> the collection is a
    ///         live view: any mutation (<see cref="Add(String, String)"/>, <see cref="Remove"/>,
    ///         <see cref="MailHeader.Value"/> setter) writes the rebuilt header block back to
    ///         <see cref="MapiEmailMessage.TransportMessageHeaders"/>.
    ///     </para>
    ///     <para>
    ///         Header folding (RFC 5322 §2.2.3) is unfolded on parse; RFC 2047 encoded words
    ///         are preserved in <see cref="MailHeader.Value"/> and exposed decoded through
    ///         <see cref="MailHeader.DecodedValue"/> / <see cref="GetDecodedValue"/>.
    ///     </para>
    /// </remarks>
    public sealed class MailHeaderCollection : IEnumerable<MailHeader>
    {
        private readonly List<MailHeader> headers;
        private readonly Action<string> syncCallback;

        /// <summary>
        ///     Initializes a new empty instance of the <see cref="MailHeaderCollection"/> class.
        /// </summary>
        public MailHeaderCollection()
        {
            this.headers = new List<MailHeader>();
        }

        internal MailHeaderCollection(Action<string> syncCallback)
            : this()
        {
            this.syncCallback = syncCallback;
        }

        /// <summary>
        ///     Gets the first header with the specified name, or null if not found.
        ///     The lookup is case-insensitive.
        /// </summary>
        /// <param name="name">The header field name to locate.</param>
        public MailHeader? this[string name]
        {
            get
            {
                if (name == null)
                {
                    return null;
                }

                foreach (var header in this.headers)
                {
                    if (string.Equals(header.Name, name, StringComparison.OrdinalIgnoreCase))
                    {
                        return header;
                    }
                }

                return null;
            }
        }

        /// <summary>
        ///     Gets the value of the header at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the header.</param>
        public string? this[int index]
        {
            get
            {
                return this.headers[index].Value;
            }
        }

        /// <summary>
        ///     Gets the number of headers in the collection.
        /// </summary>
        public int Count
        {
            get
            {
                return this.headers.Count;
            }
        }

        /// <summary>
        ///     Adds a header to the collection.
        /// </summary>
        /// <param name="name">The header field name.</param>
        /// <param name="value">The header value.</param>
        public void Add(string name, string value)
        {
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            this.headers.Add(new MailHeader(name, value, this.Sync));
            this.Sync();
        }

        /// <summary>
        ///     Adds a copy of the specified header to the collection.
        /// </summary>
        /// <param name="header">The header to add.</param>
        public void Add(MailHeader header)
        {
            if (header == null)
            {
                throw new ArgumentNullException(nameof(header));
            }

            this.headers.Add(new MailHeader(header.Name, header.Value, this.Sync));
            this.Sync();
        }

        /// <summary>
        ///     Removes all headers with the specified name.
        /// </summary>
        /// <param name="name">The header field name to remove.</param>
        public void Remove(string name)
        {
            int removed = this.headers.RemoveAll(h => string.Equals(h.Name, name, StringComparison.OrdinalIgnoreCase));
            if (removed > 0)
            {
                this.Sync();
            }
        }

        /// <summary>
        ///     Removes all headers from the collection.
        /// </summary>
        public void Clear()
        {
            if (this.headers.Count > 0)
            {
                this.headers.Clear();
                this.Sync();
            }
        }

        /// <summary>
        ///     Replaces all headers with the specified name with a single header.
        /// </summary>
        /// <param name="name">The header field name.</param>
        /// <param name="value">The header value.</param>
        public void Set(string name, string value)
        {
            this.Remove(name);
            this.Add(name, value);
        }

        /// <summary>
        ///     Determines whether a header with the specified name exists.
        /// </summary>
        /// <param name="name">The header field name to locate.</param>
        public bool Contains(string name)
        {
            return this[name] != null;
        }

        /// <summary>
        ///     Gets the raw value of the first header with the specified name, or null.
        /// </summary>
        /// <param name="name">The header field name to locate.</param>
        public string? GetValue(string name)
        {
            return this[name]?.Value;
        }

        /// <summary>
        ///     Gets the RFC 2047 decoded value of the first header with the specified name, or null.
        /// </summary>
        /// <param name="name">The header field name to locate.</param>
        public string? GetDecodedValue(string name)
        {
            return this[name]?.DecodedValue;
        }

        /// <summary>
        ///     Gets all headers with the specified name.
        /// </summary>
        /// <param name="name">The header field name to locate.</param>
        public IReadOnlyList<MailHeader> GetAll(string name)
        {
            var result = new List<MailHeader>();
            foreach (var header in this.headers)
            {
                if (string.Equals(header.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(header);
                }
            }

            return result;
        }

        /// <summary>
        ///     Returns an enumerator that iterates through the collection.
        /// </summary>
        public IEnumerator<MailHeader> GetEnumerator()
        {
            return this.headers.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        internal static MailHeaderCollection Parse(string headerBlock, Action<string> syncCallback = null)
        {
            var collection = new MailHeaderCollection(syncCallback);
            if (string.IsNullOrEmpty(headerBlock))
            {
                return collection;
            }

            var bytes = Encoding.UTF8.GetBytes(headerBlock);
            using var stream = new MemoryStream(bytes);
            using var reader = new LineReader(stream, Encoding.UTF8, LineFoldingMode.Mime, true);

            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (line.Length == 0)
                {
                    break;
                }

                int colon = line.IndexOf(':');
                if (colon < 0)
                {
                    continue;
                }

                string name = line.Substring(0, colon).Trim();
                string value = colon + 1 < line.Length ? line.Substring(colon + 1).Trim() : string.Empty;
                collection.headers.Add(new MailHeader(name, value, collection.Sync));
            }

            return collection;
        }

        internal string ToHeaderString()
        {
            var sb = new StringBuilder();
            foreach (var header in this.headers)
            {
                sb.Append(header.Name).Append(": ").Append(header.Value).Append("\r\n");
            }

            return sb.ToString();
        }

        private void Sync()
        {
            this.syncCallback?.Invoke(this.ToHeaderString());
        }
    }
}