namespace DRIT.Mail.Rfc.Mbox
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     An in-memory collection of MIME messages loaded from or destined for
    ///     an MBOX file. Convenience wrapper around <see cref="MboxReader"/> and
    ///     <see cref="MboxWriter"/>. For large archives, prefer the streaming
    ///     reader/writer directly.
    /// </summary>
    public sealed class MboxMessageCollection : IEnumerable<MimeMessage>
    {
        private readonly List<MessageEntry> entries;

        /// <summary>
        ///     Initializes a new, empty instance of the
        ///     <see cref="MboxMessageCollection"/> class.
        /// </summary>
        public MboxMessageCollection()
        {
            this.entries = new List<MessageEntry>();
        }

        /// <summary>
        ///     Gets the number of messages in the collection.
        /// </summary>
        public int Count => this.entries.Count;

        /// <summary>
        ///     Gets the message at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the message to get.</param>
        /// <returns>The message at the specified index.</returns>
        public MimeMessage this[int index]
        {
            get
            {
                if (index < 0 || index >= this.entries.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index), "Index was out of range. Must be non-negative and less than the size of the collection.");
                }

                return this.entries[index].Message;
            }
        }

        /// <summary>
        ///     Loads all messages from an MBOX file.
        /// </summary>
        /// <param name="fileName">The path to the MBOX file.</param>
        /// <returns>A collection containing all messages in the file.</returns>
        public static MboxMessageCollection Load(string fileName)
        {
            if (fileName == null)
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            using var stream = File.OpenRead(fileName);
            return Load(stream);
        }

        /// <summary>
        ///     Loads all messages from an MBOX stream.
        /// </summary>
        /// <param name="stream">The stream to read from. The stream is closed by this method.</param>
        /// <returns>A collection containing all messages in the stream.</returns>
        public static MboxMessageCollection Load(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            var collection = new MboxMessageCollection();
            using var reader = new MboxReader(stream);
            MimeMessage? message;
            while ((message = reader.ReadMessage()) != null)
            {
                collection.entries.Add(new MessageEntry(message, reader.CurrentFromLine));
            }

            return collection;
        }

        /// <summary>
        ///     Saves all messages in this collection to an MBOX file.
        /// </summary>
        /// <param name="fileName">The path to the MBOX file to write.</param>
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
        ///     Saves all messages in this collection to an MBOX stream.
        /// </summary>
        /// <param name="stream">The stream to write to. The stream is flushed but not closed.</param>
        public void Save(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using var writer = new MboxWriter(stream, true);
            foreach (MessageEntry entry in this.entries)
            {
                writer.WriteMessage(entry.Message, entry.FromLine);
            }
        }

        /// <summary>
        ///     Adds a message to the collection. The From line is derived from
        ///     the message when the collection is saved.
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
        ///     Adds a message to the collection with an explicit From line.
        /// </summary>
        /// <param name="message">The message to add.</param>
        /// <param name="fromLine">The From line to use when writing this message.</param>
        public void Add(MimeMessage message, MboxFromLine fromLine)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            if (fromLine == null)
            {
                throw new ArgumentNullException(nameof(fromLine));
            }

            this.entries.Add(new MessageEntry(message, fromLine));
        }

        /// <summary>
        ///     Adds a range of messages to the collection.
        /// </summary>
        /// <param name="messages">The messages to add.</param>
        public void AddRange(IEnumerable<MimeMessage> messages)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            foreach (MimeMessage message in messages)
            {
                if (message == null)
                {
                    throw new ArgumentException("The sequence contains a null message.", nameof(messages));
                }

                this.entries.Add(new MessageEntry(message, null));
            }
        }

        /// <summary>
        ///     Returns an enumerator that iterates through the collection.
        /// </summary>
        public IEnumerator<MimeMessage> GetEnumerator()
        {
            for (int i = 0; i < this.entries.Count; i++)
            {
                yield return this.entries[i].Message;
            }
        }

        /// <summary>
        ///     Returns an enumerator that iterates through the collection.
        /// </summary>
        IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

        private readonly struct MessageEntry
        {
            internal MessageEntry(MimeMessage message, MboxFromLine? fromLine)
            {
                this.Message = message;
                this.FromLine = fromLine;
            }

            internal MimeMessage Message { get; }

            internal MboxFromLine? FromLine { get; }
        }
    }
}