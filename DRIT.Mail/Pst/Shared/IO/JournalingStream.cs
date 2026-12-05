namespace DRIT.Mail.Pst.Shared.IO
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    ///     A stream that can undo everything written to it since a transaction began.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Writing a PST changes a file in many places: data blocks, pages, allocation maps, the header. A failure
    ///         half way through leaves a file that is neither the old version nor the new one. While a transaction is
    ///         open, this stream keeps the original content of every 4 KB chunk of the existing part of the file before
    ///         the chunk is first changed, so that <see cref="Rollback"/> can put the file back exactly as it was,
    ///         including its length. Space beyond the original end of the file needs no copy: rolling back truncates it.
    ///     </para>
    ///     <para>
    ///         A transaction starts with the first write after the stream was created or after the previous
    ///         <see cref="Commit"/>, because the data blocks of an item are written when the item is added, not when the
    ///         file is saved. It ends with <see cref="Commit"/> or <see cref="Rollback"/>.
    ///     </para>
    ///     <para>
    ///         The copies are kept in memory, so the cost is proportional to the amount of existing data that a write
    ///         changes. This protects against a write that fails with an exception or is found to be wrong. It does not
    ///         protect against the process or the machine dying in the middle of a write.
    ///     </para>
    /// </remarks>
    internal sealed class JournalingStream : Stream
    {
        private const int ChunkSize = 4096;

        private readonly Stream _inner;

        // The original content by chunk index, or null when no transaction is open.
        private Dictionary<long, byte[]> _originalChunks;

        private long _originalLength;

        public JournalingStream(Stream inner)
        {
            if (inner == null)
            {
                throw new ArgumentNullException(nameof(inner));
            }

            if (!inner.CanSeek || !inner.CanRead || !inner.CanWrite)
            {
                throw new ArgumentException("The stream has to support reading, writing and seeking.", nameof(inner));
            }

            _inner = inner;
        }

        /// <summary>
        ///     Gets whether a transaction is open.
        /// </summary>
        public bool InTransaction
        {
            get { return _originalChunks != null; }
        }

        /// <summary>
        ///     Gets the length the stream had when the transaction began.
        /// </summary>
        public long OriginalLength
        {
            get { return _originalLength; }
        }

        /// <summary>
        ///     Starts recording the original content, unless a transaction is already open.
        /// </summary>
        public void BeginTransaction()
        {
            if (InTransaction)
            {
                return;
            }

            _originalChunks = new Dictionary<long, byte[]>();
            _originalLength = _inner.Length;
        }

        /// <summary>
        ///     Keeps the changes and discards the saved content.
        /// </summary>
        public void Commit()
        {
            _originalChunks = null;
        }

        /// <summary>
        ///     Restores the content and the length the stream had when the transaction began.
        /// </summary>
        public void Rollback()
        {
            if (!InTransaction)
            {
                throw new InvalidOperationException("No transaction is open.");
            }

            var chunks = _originalChunks;
            _originalChunks = null;

            foreach (var chunk in chunks)
            {
                _inner.Position = chunk.Key * ChunkSize;
                _inner.Write(chunk.Value, 0, chunk.Value.Length);
            }

            _inner.SetLength(_originalLength);
            _inner.Flush();
            _inner.Position = 0;
        }

        private void SaveOriginalContent(long start, long count)
        {
            BeginTransaction();

            if (count <= 0)
            {
                return;
            }

            long end = Math.Min(start + count, _originalLength);
            if (start >= end)
            {
                return;
            }

            long position = _inner.Position;
            for (long chunk = start / ChunkSize; chunk * ChunkSize < end; chunk++)
            {
                if (_originalChunks.ContainsKey(chunk))
                {
                    continue;
                }

                long chunkStart = chunk * ChunkSize;
                var content = new byte[(int)Math.Min(ChunkSize, _originalLength - chunkStart)];
                _inner.Position = chunkStart;
                int read = 0;
                while (read < content.Length)
                {
                    int n = _inner.Read(content, read, content.Length - read);
                    if (n <= 0)
                    {
                        throw new EndOfStreamException("The file ended while its content was being saved.");
                    }

                    read += n;
                }

                _originalChunks.Add(chunk, content);
            }

            _inner.Position = position;
        }

        public override bool CanRead
        {
            get { return _inner.CanRead; }
        }

        public override bool CanSeek
        {
            get { return _inner.CanSeek; }
        }

        public override bool CanWrite
        {
            get { return _inner.CanWrite; }
        }

        public override long Length
        {
            get { return _inner.Length; }
        }

        public override long Position
        {
            get { return _inner.Position; }
            set { _inner.Position = value; }
        }

        public override void Flush()
        {
            _inner.Flush();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            return _inner.Read(buffer, offset, count);
        }

        public override int ReadByte()
        {
            return _inner.ReadByte();
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            return _inner.Seek(offset, origin);
        }

        public override void SetLength(long value)
        {
            long current = _inner.Length;
            BeginTransaction();
            if (value < current)
            {
                SaveOriginalContent(value, current - value);
            }

            _inner.SetLength(value);
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            SaveOriginalContent(_inner.Position, count);
            _inner.Write(buffer, offset, count);
        }

        public override void WriteByte(byte value)
        {
            SaveOriginalContent(_inner.Position, 1);
            _inner.WriteByte(value);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _inner.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
