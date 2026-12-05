namespace DRIT.Mail.Rfc.EmlZip
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    /// An in-memory collection of MIME messages loaded from or destined for an
    /// EML-in-ZIP archive. For large archives, use <see cref="EmlZipReader"/>
    /// and <see cref="EmlZipWriter"/> directly.
    /// </summary>
    public sealed class EmlZipMessageCollection : IEnumerable<MimeMessage>
    {
        private readonly List<MessageEntry> entries = new List<MessageEntry>();

        /// <summary>
        /// Gets the number of messages in the collection.
        /// </summary>
        public int Count => this.entries.Count;

        /// <summary>
        /// Gets the message at the specified index.
        /// </summary>
        public MimeMessage this[int index] => this.entries[index].Message;

        /// <summary>
        /// Loads all EML entries from a ZIP file.
        /// </summary>
        /// <param name="fileName">The ZIP file to read.</param>
        /// <returns>The loaded messages.</returns>
        public static EmlZipMessageCollection Load(string fileName)
        {
            if (fileName == null)
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            using var stream = File.OpenRead(fileName);
            return Load(stream);
        }

        /// <summary>
        /// Loads all EML entries from a ZIP stream.
        /// </summary>
        /// <param name="stream">The ZIP stream to read. This method closes the stream.</param>
        /// <returns>The loaded messages.</returns>
        public static EmlZipMessageCollection Load(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            var collection = new EmlZipMessageCollection();
            using var reader = new EmlZipReader(stream);
            MimeMessage? message;
            while ((message = reader.ReadMessage()) != null)
            {
                collection.entries.Add(new MessageEntry(message, reader.CurrentEntryName!));
            }

            return collection;
        }

        /// <summary>
        /// Saves all messages to a ZIP file. Entry names from a loaded archive
        /// are preserved; added messages receive sequential EML names.
        /// </summary>
        /// <param name="fileName">The ZIP file to create.</param>
        public void Save(string fileName)
        {
            if (fileName == null)
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            using var stream = File.Create(fileName);
            this.Save(stream);
        }

        /// <summary>
        /// Saves all messages to a ZIP stream without closing it.
        /// </summary>
        /// <param name="stream">The ZIP stream to write.</param>
        public void Save(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using var writer = new EmlZipWriter(stream, true);
            var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (MessageEntry entry in this.entries)
            {
                // a name that the archive does not allow (a name from an archive that was read can be a path with "..",
                // for example), or one that is used already, is replaced by the next free number
                if (entry.EntryName == null || !EmlZipWriter.IsValidEntryName(entry.EntryName) || !used.Add(entry.EntryName))
                {
                    used.Add(writer.WriteMessage(entry.Message));
                }
                else
                {
                    writer.WriteMessage(entry.Message, entry.EntryName);
                }
            }
        }

        /// <summary>
        /// Adds a message. A sequential EML entry name is assigned when saved.
        /// </summary>
        /// <param name="message">The message to add.</param>
        public void Add(MimeMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            this.entries.Add(new MessageEntry(message, null));
        }

        /// <summary>
        /// Adds a message with the specified EML entry name.
        /// </summary>
        /// <param name="message">The message to add.</param>
        /// <param name="entryName">The relative EML entry name.</param>
        public void Add(MimeMessage message, string entryName)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            if (entryName == null)
            {
                throw new ArgumentNullException(nameof(entryName));
            }

            this.entries.Add(new MessageEntry(message, entryName));
        }

        /// <inheritdoc/>
        public IEnumerator<MimeMessage> GetEnumerator()
        {
            foreach (MessageEntry entry in this.entries)
            {
                yield return entry.Message;
            }
        }

        /// <inheritdoc/>
        IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

        private readonly struct MessageEntry
        {
            internal MessageEntry(MimeMessage message, string? entryName)
            {
                this.Message = message;
                this.EntryName = entryName;
            }

            internal MimeMessage Message { get; }

            internal string? EntryName { get; }
        }
    }
}
