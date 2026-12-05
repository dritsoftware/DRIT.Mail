namespace DRIT.Mail.Rfc.EmlZip
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.IO.Compression;

    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    /// Writes MIME messages as EML files into a ZIP archive.
    /// </summary>
    /// <remarks>
    /// A message is serialized completely before its entry is created, so a message that cannot be written leaves no
    /// partial entry in the archive. The name of an entry has to be a relative path of the archive
    /// (see <see cref="IsValidEntryName"/>): a name with <c>..</c>, a root, a backslash or a control character is
    /// refused, because an archive with such names writes outside the folder that it is extracted into.
    /// </remarks>
    public sealed class EmlZipWriter : IDisposable
    {
        private readonly Stream stream;
        private readonly bool leaveOpen;
        private readonly ZipArchive archive;
        private readonly CompressionLevel compressionLevel;
        private readonly HashSet<string> entryNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private int nextEntryNumber = 1;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmlZipWriter"/> class.
        /// </summary>
        /// <param name="stream">The stream to write the ZIP archive to.</param>
        public EmlZipWriter(Stream stream)
            : this(stream, CompressionLevel.Optimal, false)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmlZipWriter"/> class.
        /// </summary>
        /// <param name="stream">The stream to write the ZIP archive to.</param>
        /// <param name="leaveOpen">Whether to leave <paramref name="stream"/> open when disposed.</param>
        public EmlZipWriter(Stream stream, bool leaveOpen)
            : this(stream, CompressionLevel.Optimal, leaveOpen)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmlZipWriter"/> class.
        /// </summary>
        /// <param name="stream">The stream to write the ZIP archive to.</param>
        /// <param name="compressionLevel">The compression of the entries.</param>
        /// <param name="leaveOpen">Whether to leave <paramref name="stream"/> open when disposed.</param>
        public EmlZipWriter(Stream stream, CompressionLevel compressionLevel, bool leaveOpen = false)
        {
            this.stream = stream ?? throw new ArgumentNullException(nameof(stream));
            this.leaveOpen = leaveOpen;
            this.compressionLevel = compressionLevel;
            this.archive = new ZipArchive(stream, ZipArchiveMode.Create, true);
        }

        /// <summary>
        /// Writes a message under the next free name (<c>000001.eml</c>, <c>000002.eml</c>, ...).
        /// </summary>
        /// <param name="message">The message to write.</param>
        /// <returns>The name of the entry.</returns>
        public string WriteMessage(MimeMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            string entryName;
            do
            {
                entryName = this.nextEntryNumber++.ToString("D6", CultureInfo.InvariantCulture) + ".eml";
            }
            while (this.entryNames.Contains(entryName));

            this.WriteMessage(message, entryName);
            return entryName;
        }

        /// <summary>
        /// Writes a message under the specified name.
        /// </summary>
        /// <param name="message">The message to write.</param>
        /// <param name="entryName">The name of the entry: a relative path with <c>/</c>, ending in <c>.eml</c>.</param>
        /// <exception cref="ArgumentException">The name is not valid, or an entry of that name (in any case) was written.</exception>
        public void WriteMessage(MimeMessage message, string entryName)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            ValidateEntryName(entryName);
            if (this.entryNames.Contains(entryName))
            {
                throw new ArgumentException("An entry with the same name has already been written.", nameof(entryName));
            }

            // serialized first: a message that fails to write does not leave half an entry behind
            byte[] bytes;
            using (var memory = new MemoryStream())
            {
                message.Write(memory);
                bytes = memory.ToArray();
            }

            ZipArchiveEntry entry = this.archive.CreateEntry(entryName, this.compressionLevel);
            using (Stream entryStream = entry.Open())
            {
                entryStream.Write(bytes, 0, bytes.Length);
            }

            this.entryNames.Add(entryName);
        }

        /// <summary>
        /// Finishes the archive and, unless it was asked to leave the stream open, closes the stream.
        /// </summary>
        public void Dispose()
        {
            this.archive.Dispose();
            if (!this.leaveOpen)
            {
                this.stream.Dispose();
            }
        }

        /// <summary>
        /// Whether a name can be the name of an entry: a relative path with <c>/</c> as the separator that ends in
        /// <c>.eml</c>, without <c>.</c> or <c>..</c> segments, empty segments, a drive, a backslash or control characters.
        /// </summary>
        /// <param name="entryName">The name to check.</param>
        /// <returns><c>true</c> when the name is valid.</returns>
        public static bool IsValidEntryName(string entryName)
        {
            if (string.IsNullOrEmpty(entryName) || entryName.Length > 1024 || !entryName.EndsWith(".eml", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (entryName[0] == '/' || entryName.IndexOf('\\') >= 0 || (entryName.Length > 1 && entryName[1] == ':'))
            {
                return false;
            }

            foreach (char c in entryName)
            {
                if (c < ' ' || c == 0x7F)
                {
                    return false;
                }
            }

            foreach (string segment in entryName.Split('/'))
            {
                if (segment.Length == 0 || segment.Length > 255 || segment == "." || segment == "..")
                {
                    return false;
                }
            }

            return true;
        }

        private static void ValidateEntryName(string entryName)
        {
            if (entryName == null)
            {
                throw new ArgumentNullException(nameof(entryName));
            }

            if (!IsValidEntryName(entryName))
            {
                throw new ArgumentException(
                    "The entry name must be a relative path with '/' that ends in .eml (no '..', root, backslash or control character).",
                    nameof(entryName));
            }
        }
    }
}
