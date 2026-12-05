namespace DRIT.Mail.Pst.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    ///     A stream that only keeps the chunks that were written: it can be many gigabytes long (to test file positions
    ///     beyond 4 GB) and take little memory as long as most of it is never written.
    /// </summary>
    internal class SparseStream : Stream
    {
        private const int ChunkSize = 4096;

        private readonly Dictionary<long, byte[]> _chunks = new Dictionary<long, byte[]>();

        private long _length;

        private long _position;

        public override bool CanRead
        {
            get { return true; }
        }

        public override bool CanSeek
        {
            get { return true; }
        }

        public override bool CanWrite
        {
            get { return true; }
        }

        public override long Length
        {
            get { return this._length; }
        }

        public override long Position
        {
            get { return this._position; }
            set { this._position = value; }
        }

        /// <summary>Gets the number of bytes that are really kept.</summary>
        public long KeptBytes
        {
            get { return this._chunks.Count * (long)ChunkSize; }
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            int total = 0;
            while (count > 0 && this._position < this._length)
            {
                long chunkIndex = this._position / ChunkSize;
                int inChunk = (int)(this._position % ChunkSize);
                int take = (int)Math.Min(Math.Min(count, ChunkSize - inChunk), this._length - this._position);
                byte[] chunk;
                if (this._chunks.TryGetValue(chunkIndex, out chunk))
                {
                    Buffer.BlockCopy(chunk, inChunk, buffer, offset, take);
                }
                else
                {
                    Array.Clear(buffer, offset, take);
                }

                this._position += take;
                offset += take;
                count -= take;
                total += take;
            }

            return total;
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            while (count > 0)
            {
                long chunkIndex = this._position / ChunkSize;
                int inChunk = (int)(this._position % ChunkSize);
                int take = Math.Min(count, ChunkSize - inChunk);
                byte[] chunk;
                if (!this._chunks.TryGetValue(chunkIndex, out chunk))
                {
                    chunk = new byte[ChunkSize];
                    this._chunks[chunkIndex] = chunk;
                }

                Buffer.BlockCopy(buffer, offset, chunk, inChunk, take);
                this._position += take;
                offset += take;
                count -= take;
            }

            if (this._position > this._length)
            {
                this._length = this._position;
            }
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            switch (origin)
            {
                case SeekOrigin.Begin:
                    this._position = offset;
                    break;
                case SeekOrigin.Current:
                    this._position += offset;
                    break;
                default:
                    this._position = this._length + offset;
                    break;
            }

            return this._position;
        }

        public override void SetLength(long value)
        {
            if (value < this._length)
            {
                var remove = new List<long>();
                foreach (var key in this._chunks.Keys)
                {
                    if (key * ChunkSize >= value)
                    {
                        remove.Add(key);
                    }
                }

                foreach (var key in remove)
                {
                    this._chunks.Remove(key);
                }

                // Bytes of the last chunk beyond the new length read as zeros after the length is extended again.
                byte[] last;
                if (this._chunks.TryGetValue(value / ChunkSize, out last))
                {
                    Array.Clear(last, (int)(value % ChunkSize), ChunkSize - (int)(value % ChunkSize));
                }
            }

            this._length = value;
        }
    }
}
