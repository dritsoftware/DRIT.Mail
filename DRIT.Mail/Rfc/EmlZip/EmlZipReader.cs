namespace DRIT.Mail.Rfc.EmlZip
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.IO.Compression;

    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    /// Reads EML files stored in a ZIP archive. Messages are read lazily, so a
    /// large archive does not need to be extracted or materialized first.
    /// </summary>
    /// <remarks>
    /// The archive is not trusted: an entry is read only up to <see cref="MaxEntrySize"/> bytes and the entries
    /// together up to <see cref="MaxTotalSize"/> (a few kilobytes of ZIP can hold gigabytes), the size that the
    /// archive declares for an entry has to be the size that the entry has, and a damaged archive is an
    /// <see cref="InvalidDataException"/>. The name of an entry (<see cref="CurrentEntryName"/>) is text from the
    /// archive: it may have <c>..</c> segments or be rooted, so it must not be used as a path to write to without a check
    /// (<see cref="EmlZipWriter.IsValidEntryName"/>).
    /// </remarks>
    public sealed class EmlZipReader : IDisposable
    {
        private readonly Stream stream;
        private readonly bool leaveOpen;
        private readonly ZipArchive archive;
        private int nextEntryIndex;
        private int currentIndex = -1;
        private long totalSize;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmlZipReader"/> class.
        /// </summary>
        /// <param name="stream">The ZIP stream to read.</param>
        /// <exception cref="InvalidDataException">The stream is not a ZIP archive.</exception>
        public EmlZipReader(Stream stream)
            : this(stream, false)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmlZipReader"/> class.
        /// </summary>
        /// <param name="stream">The ZIP stream to read.</param>
        /// <param name="leaveOpen">Whether to leave <paramref name="stream"/> open when disposed.</param>
        /// <exception cref="InvalidDataException">The stream is not a ZIP archive.</exception>
        public EmlZipReader(Stream stream, bool leaveOpen)
        {
            this.stream = stream ?? throw new ArgumentNullException(nameof(stream));
            this.leaveOpen = leaveOpen;
            try
            {
                this.archive = new ZipArchive(stream, ZipArchiveMode.Read, true);
            }
            catch (Exception ex) when (IsArchiveError(ex))
            {
                throw new InvalidDataException("The stream is not a readable ZIP archive: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Gets or sets the largest size, in bytes, of one entry (after decompression) that is read. A larger entry is
        /// an <see cref="InvalidDataException"/>. The default is 256 MB.
        /// </summary>
        public long MaxEntrySize { get; set; } = 256L * 1024 * 1024;

        /// <summary>
        /// Gets or sets the largest total size, in bytes, of the entries (after decompression) that are read from the
        /// archive. The default is 4 GB.
        /// </summary>
        public long MaxTotalSize { get; set; } = 4L * 1024 * 1024 * 1024;

        /// <summary>
        /// Gets the name of the EML entry returned most recently by
        /// <see cref="ReadMessage"/>, or null when no message has been read.
        /// </summary>
        public string? CurrentEntryName { get; private set; }

        /// <summary>
        /// Gets the zero-based index of the message returned most recently by
        /// <see cref="ReadMessage"/>, or -1 when no message has been read.
        /// </summary>
        public int CurrentIndex => this.currentIndex;

        /// <summary>
        /// Reads the next EML file in the archive, or null when all EML entries
        /// have been consumed. Non-EML entries, directory entries and the resource forks that macOS adds
        /// (<c>__MACOSX/</c>, <c>._name.eml</c>) are ignored.
        /// </summary>
        /// <returns>The next MIME message, or null at end of archive.</returns>
        /// <exception cref="InvalidDataException">The archive is damaged, or an entry is larger than the limits allow.</exception>
        public MimeMessage? ReadMessage()
        {
            try
            {
                while (this.nextEntryIndex < this.archive.Entries.Count)
                {
                    ZipArchiveEntry entry = this.archive.Entries[this.nextEntryIndex++];
                    if (!IsEmlEntry(entry))
                    {
                        continue;
                    }

                    byte[] entryBytes;
                    using (Stream entryStream = entry.Open())
                    {
                        entryBytes = this.ReadEntryBytes(entryStream, entry.Length);
                    }

                    MimeMessage message = MimeReader.ParseMessage(entryBytes);
                    this.CurrentEntryName = entry.FullName;
                    this.currentIndex++;
                    return message;
                }
            }
            catch (Exception ex) when (IsArchiveError(ex))
            {
                throw new InvalidDataException("The ZIP archive is damaged: " + ex.Message, ex);
            }

            return null;
        }

        /// <summary>
        /// Reads the remaining messages of the archive.
        /// </summary>
        /// <returns>The messages, one after the other.</returns>
        public IEnumerable<MimeMessage> ReadAllMessages()
        {
            MimeMessage? message;
            while ((message = this.ReadMessage()) != null)
            {
                yield return message;
            }
        }

        /// <summary>
        /// Releases the archive and, unless it was asked to leave the stream open, the stream.
        /// </summary>
        public void Dispose()
        {
            this.archive.Dispose();
            if (!this.leaveOpen)
            {
                this.stream.Dispose();
            }
        }

        internal static bool IsEmlEntry(ZipArchiveEntry entry)
        {
            string name = entry.FullName;
            if (name.EndsWith("/", StringComparison.Ordinal) || !name.EndsWith(".eml", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // what macOS adds to an archive: the resource fork of every file
            if (name.StartsWith("__MACOSX/", StringComparison.Ordinal))
            {
                return false;
            }

            int slash = name.LastIndexOf('/');
            string file = slash < 0 ? name : name.Substring(slash + 1);
            return !file.StartsWith("._", StringComparison.Ordinal);
        }

        /// <summary>
        /// An error of the archive (the library of ZIP reports a damaged archive as an argument, I/O or invalid data
        /// exception): not an error of the stream below it, and not one of the caller.
        /// </summary>
        private static bool IsArchiveError(Exception ex)
        {
            if (ex is InvalidDataException)
            {
                return true;
            }

            if (ex is ArgumentException || ex is NotSupportedException)
            {
                return true;
            }

            return ex is IOException && ex.TargetSite != null && ex.TargetSite.DeclaringType != null
                   && ex.TargetSite.DeclaringType.Namespace == "System.IO.Compression";
        }

        private byte[] ReadEntryBytes(Stream entryStream, long declaredLength)
        {
            if (declaredLength > this.MaxEntrySize || declaredLength > int.MaxValue)
            {
                throw new InvalidDataException("The EML ZIP entry is too large (" + declaredLength + " bytes, the limit is " + this.MaxEntrySize + ").");
            }

            if (this.totalSize + declaredLength > this.MaxTotalSize)
            {
                throw new InvalidDataException("The EML ZIP entries are larger together than the limit of " + this.MaxTotalSize + " bytes.");
            }

            // The size comes from the archive and may be false: the entry is read as far as it goes (at most one byte more
            // than it declares) and the two have to agree.
            using (var memory = new MemoryStream((int)Math.Min(declaredLength, 4L * 1024 * 1024)))
            {
                var buffer = new byte[81920];
                long total = 0;
                int read;
                while ((read = entryStream.Read(buffer, 0, (int)Math.Min(buffer.Length, declaredLength + 1 - total > 0 ? declaredLength + 1 - total : 1))) > 0)
                {
                    total += read;
                    if (total > declaredLength)
                    {
                        throw new InvalidDataException("The EML ZIP entry is longer than the " + declaredLength + " bytes that the archive declares.");
                    }

                    memory.Write(buffer, 0, read);
                }

                if (total < declaredLength)
                {
                    throw new InvalidDataException("The EML ZIP entry ended before its declared length.");
                }

                this.totalSize += total;
                return memory.ToArray();
            }
        }
    }
}
