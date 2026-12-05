using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.IO
{
    /// <summary>
    ///     A chained stream.
    /// </summary>
    /// <remarks>
    ///     Chains multiple streams together such that reading or writing beyond the end
    ///     of one stream spills over into the next stream in the chain. The idea is to
    ///     make it appear is if the chain of streams is all one continuous stream.
    /// </remarks>
    internal class ChainedStream : Stream
    {
        private readonly List<Stream> streams;

        private long position;

        private bool disposed;

        private int current;

        private bool eos;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ChainedStream" /> class.
        /// </summary>
        /// <remarks>
        ///     Creates a new <see cref="ChainedStream" />.
        /// </remarks>
        public ChainedStream()
        {
            this.streams = new List<Stream>();
        }

        /// <summary>
        ///     Add the specified stream to the chained stream.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <remarks>
        ///     Adds the stream to the end of the chain.
        /// </remarks>
        /// <exception cref="System.ArgumentNullException">
        ///     <paramref name="stream" /> is <c>null</c>.
        /// </exception>
        public void Add(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }

            this.streams.Add(stream);
            this.eos = false;
        }

        private void CheckDisposed()
        {
            if (this.disposed)
            {
                throw new ObjectDisposedException("stream");
            }
        }

        private void CheckCanSeek()
        {
            if (!this.CanSeek)
            {
                throw new NotSupportedException("The stream does not support seeking");
            }
        }

        private void CheckCanRead()
        {
            if (!this.CanRead)
            {
                throw new NotSupportedException("The stream does not support reading");
            }
        }

        private void CheckCanWrite()
        {
            if (!this.CanWrite)
            {
                throw new NotSupportedException("The stream does not support writing");
            }
        }

        /// <summary>
        ///     Checks whether or not the stream supports reading.
        /// </summary>
        /// <remarks>
        ///     The <see cref="ChainedStream" /> only supports reading if all of its
        ///     streams support it.
        /// </remarks>
        /// <value><c>true</c> if the stream supports reading; otherwise, <c>false</c>.</value>
        public override bool CanRead
        {
            get
            {
                foreach (Stream stream in this.streams)
                {
                    if (!stream.CanRead)
                    {
                        return false;
                    }
                }

                return this.streams.Count > 0;
            }
        }

        /// <summary>
        ///     Checks whether or not the stream supports writing.
        /// </summary>
        /// <remarks>
        ///     The <see cref="ChainedStream" /> only supports writing if all of its
        ///     streams support it.
        /// </remarks>
        /// <value><c>true</c> if the stream supports writing; otherwise, <c>false</c>.</value>
        public override bool CanWrite
        {
            get
            {
                foreach (Stream stream in this.streams)
                {
                    if (!stream.CanWrite)
                    {
                        return false;
                    }
                }

                return this.streams.Count > 0;
            }
        }

        /// <summary>
        ///     Checks whether or not the stream supports seeking.
        /// </summary>
        /// <remarks>
        ///     The <see cref="ChainedStream" /> only supports seeking if all of its
        ///     streams support it.
        /// </remarks>
        /// <value><c>true</c> if the stream supports seeking; otherwise, <c>false</c>.</value>
        public override bool CanSeek
        {
            get
            {
                foreach (Stream stream in this.streams)
                {
                    if (!stream.CanSeek)
                    {
                        return false;
                    }
                }

                return this.streams.Count > 0;
            }
        }

        /// <summary>
        ///     Checks whether or not I/O operations can timeout.
        /// </summary>
        /// <remarks>
        ///     The <see cref="ChainedStream" /> only supports timeouts if all of its
        ///     streams support them.
        /// </remarks>
        /// <value><c>true</c> if I/O operations can timeout; otherwise, <c>false</c>.</value>
        public override bool CanTimeout
        {
            get
            {
                return false;
            }
        }

        /// <summary>
        ///     Gets the length of the stream, in bytes.
        /// </summary>
        /// <remarks>
        ///     The length of a <see cref="ChainedStream" /> is the combined lenths of all
        ///     of its chained streams.
        /// </remarks>
        /// <value>The length of the stream in bytes.</value>
        /// <exception cref="System.NotSupportedException">
        ///     The stream does not support seeking.
        /// </exception>
        /// <exception cref="System.ObjectDisposedException">
        ///     The stream has been disposed.
        /// </exception>
        public override long Length
        {
            get
            {
                long length = 0;

                this.CheckDisposed();

                foreach (Stream stream in this.streams)
                {
                    length += stream.Length;
                }

                return length;
            }
        }

        /// <summary>
        ///     Gets or sets the current position within the stream.
        /// </summary>
        /// <remarks>
        ///     It is always possible to get the position of a <see cref="ChainedStream" />,
        ///     but setting the position is only possible if all of its streams are seekable.
        /// </remarks>
        /// <value>The position of the stream.</value>
        /// <exception cref="System.IO.IOException">
        ///     An I/O error occurred.
        /// </exception>
        /// <exception cref="System.NotSupportedException">
        ///     The stream does not support seeking.
        /// </exception>
        /// <exception cref="System.ObjectDisposedException">
        ///     The stream has been disposed.
        /// </exception>
        public override long Position
        {
            get
            {
                return this.position;
            }
            set
            {
                this.Seek(value, SeekOrigin.Begin);
            }
        }

        private static void ValidateArguments(byte[] buffer, int offset, int count)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException("buffer");
            }

            if (offset < 0 || offset > buffer.Length)
            {
                throw new ArgumentOutOfRangeException("offset");
            }

            if (count < 0 || offset + count > buffer.Length)
            {
                throw new ArgumentOutOfRangeException("count");
            }
        }

        /// <summary>
        ///     Reads a sequence of bytes from the stream and advances the position
        ///     within the stream by the number of bytes read.
        /// </summary>
        /// <remarks>
        ///     Reads up to the requested number of bytes if reading is supported. If the
        ///     current child stream does not have enough remaining data to complete the
        ///     read, the read will progress into the next stream in the chain in order
        ///     to complete the read.
        /// </remarks>
        /// <returns>
        ///     The total number of bytes read into the buffer. This can be less than the number of bytes requested if that many
        ///     bytes are not currently available, or zero (0) if the end of the stream has been reached.
        /// </returns>
        /// <param name="buffer">The buffer to read data into.</param>
        /// <param name="offset">The offset into the buffer to start reading data.</param>
        /// <param name="count">The number of bytes to read.</param>
        /// <exception cref="System.ArgumentNullException">
        ///     <paramref name="buffer" /> is <c>null</c>.
        /// </exception>
        /// <exception cref="System.ArgumentOutOfRangeException">
        ///     <para><paramref name="offset" /> is less than zero or greater than the length of <paramref name="buffer" />.</para>
        ///     <para>-or-</para>
        ///     <para>
        ///         The <paramref name="buffer" /> is not large enough to contain <paramref name="count" /> bytes strting
        ///         at the specified <paramref name="offset" />.
        ///     </para>
        /// </exception>
        /// <exception cref="System.ObjectDisposedException">
        ///     The stream has been disposed.
        /// </exception>
        /// <exception cref="System.NotSupportedException">
        ///     The stream does not support reading.
        /// </exception>
        /// <exception cref="System.IO.IOException">
        ///     An I/O error occurred.
        /// </exception>
        public override int Read(byte[] buffer, int offset, int count)
        {
            this.CheckDisposed();
            this.CheckCanRead();

            ValidateArguments(buffer, offset, count);

            if (count == 0 || this.eos)
            {
                return 0;
            }

            int n, nread = 0;

            while (this.current < this.streams.Count && nread < count)
            {
                if ((n = this.streams[this.current].Read(buffer, offset + nread, count - nread)) > 0)
                {
                    nread += n;
                }
                else
                {
                    this.current++;
                }
            }

            if (nread > 0)
            {
                this.position += nread;
            }
            else if (nread == 0)
            {
                this.eos = true;
            }

            return nread;
        }

        /// <summary>
        ///     Writes a sequence of bytes to the stream and advances the current
        ///     position within this stream by the number of bytes written.
        /// </summary>
        /// <remarks>
        ///     Writes the requested number of bytes if writing is supported. If the
        ///     current child stream does not have enough remaining space to fit the
        ///     complete buffer, the data will spill over into the next stream in the
        ///     chain in order to complete the write.
        /// </remarks>
        /// <param name="buffer">The buffer to write.</param>
        /// <param name="offset">The offset of the first byte to write.</param>
        /// <param name="count">The number of bytes to write.</param>
        /// <exception cref="System.ArgumentNullException">
        ///     <paramref name="buffer" /> is <c>null</c>.
        /// </exception>
        /// <exception cref="System.ArgumentOutOfRangeException">
        ///     <para><paramref name="offset" /> is less than zero or greater than the length of <paramref name="buffer" />.</para>
        ///     <para>-or-</para>
        ///     <para>
        ///         The <paramref name="buffer" /> is not large enough to contain <paramref name="count" /> bytes strting
        ///         at the specified <paramref name="offset" />.
        ///     </para>
        /// </exception>
        /// <exception cref="System.ObjectDisposedException">
        ///     The stream has been disposed.
        /// </exception>
        /// <exception cref="System.NotSupportedException">
        ///     The stream does not support writing.
        /// </exception>
        /// <exception cref="System.IO.IOException">
        ///     An I/O error occurred.
        /// </exception>
        public override void Write(byte[] buffer, int offset, int count)
        {
            this.CheckDisposed();
            this.CheckCanWrite();

            ValidateArguments(buffer, offset, count);

            if (this.current >= this.streams.Count)
            {
                this.current = this.streams.Count - 1;
            }

            int nwritten = 0;

            while (this.current < this.streams.Count && nwritten < count)
            {
                int n = count - nwritten;

                if (this.current + 1 < this.streams.Count)
                {
                    long left = this.streams[this.current].Length - this.streams[this.current].Position;

                    if (left < n)
                    {
                        n = (int)left;
                    }
                }

                this.streams[this.current].Write(buffer, offset + nwritten, n);
                this.position += n;
                nwritten += n;

                if (nwritten < count)
                {
                    this.streams[this.current].Flush();
                    this.current++;
                }
            }
        }

        /// <summary>
        ///     Sets the position within the current stream.
        /// </summary>
        /// <remarks>
        ///     Seeks to the specified position within the stream if all child streams
        ///     support seeking.
        /// </remarks>
        /// <returns>The new position within the stream.</returns>
        /// <param name="offset">The offset into the stream relative to the <paramref name="origin" />.</param>
        /// <param name="origin">The origin to seek from.</param>
        /// <exception cref="System.ArgumentOutOfRangeException">
        ///     <paramref name="origin" /> is not a valid <see cref="System.IO.SeekOrigin" />.
        /// </exception>
        /// <exception cref="System.ObjectDisposedException">
        ///     The stream has been disposed.
        /// </exception>
        /// <exception cref="System.NotSupportedException">
        ///     The stream does not support seeking.
        /// </exception>
        /// <exception cref="System.IO.IOException">
        ///     An I/O error occurred.
        /// </exception>
        public override long Seek(long offset, SeekOrigin origin)
        {
            this.CheckDisposed();
            this.CheckCanSeek();

            long length = -1;
            long real;

            switch (origin)
            {
                case SeekOrigin.Begin:
                    real = offset;
                    break;
                case SeekOrigin.Current:
                    real = this.position + offset;
                    break;
                case SeekOrigin.End:
                    length = this.Length;
                    real = length + offset;
                    break;
                default:
                    throw new ArgumentOutOfRangeException("origin", "Invalid SeekOrigin specified");
            }

            // sanity check the resultant offset
            if (real < 0)
            {
                throw new IOException("Cannot seek to a position before the beginning of the stream");
            }

            // short-cut if we are seeking to our current position
            if (real == this.position)
            {
                return this.position;
            }

            if (real > (length < 0 ? this.Length : length))
            {
                throw new IOException("Cannot seek beyond the end of the stream");
            }

            if (real > this.position)
            {
                while (this.current < this.streams.Count && this.position < real)
                {
                    long left = this.streams[this.current].Length - this.streams[this.current].Position;
                    long n = Math.Min(left, real - this.position);

                    this.streams[this.current].Seek(n, SeekOrigin.Current);
                    this.position += n;

                    if (this.position < real)
                    {
                        this.current++;
                    }
                }
            }
            else
            {
                int max = Math.Min(this.streams.Count - 1, this.current);
                int cur = 0;

                this.position = 0;
                while (cur <= max)
                {
                    length = this.streams[cur].Length;

                    if (real < this.position + length)
                    {
                        // this is the stream which encompasses our seek offset
                        this.streams[cur].Seek(real - this.position, SeekOrigin.Begin);
                        this.position = real;
                        break;
                    }

                    this.position += length;
                    cur++;
                }

                this.current = cur++;

                // reset any streams between our new current stream and our old current stream
                while (cur <= max)
                {
                    this.streams[cur++].Seek(0, SeekOrigin.Begin);
                }
            }

            return this.position;
        }

        /// <summary>
        ///     Clears all buffers for this stream and causes any buffered data to be written
        ///     to the underlying device.
        /// </summary>
        /// <remarks>
        ///     If all of the child streams support writing, then the current child stream
        ///     will be flushed.
        /// </remarks>
        /// <exception cref="System.ObjectDisposedException">
        ///     The stream has been disposed.
        /// </exception>
        /// <exception cref="System.NotSupportedException">
        ///     The stream does not support writing.
        /// </exception>
        /// <exception cref="System.IO.IOException">
        ///     An I/O error occurred.
        /// </exception>
        public override void Flush()
        {
            this.CheckDisposed();
            this.CheckCanWrite();

            if (this.current < this.streams.Count)
            {
                this.streams[this.current].Flush();
            }
        }

        /// <summary>
        ///     Sets the length of the stream.
        /// </summary>
        /// <remarks>
        ///     Setting the length of a <see cref="ChainedStream" /> is not supported.
        /// </remarks>
        /// <param name="value">The desired length of the stream in bytes.</param>
        /// <exception cref="System.ObjectDisposedException">
        ///     The stream has been disposed.
        /// </exception>
        /// <exception cref="System.NotSupportedException">
        ///     The stream does not support setting the length.
        /// </exception>
        public override void SetLength(long value)
        {
            this.CheckDisposed();

            throw new NotSupportedException("Cannot set a length on the stream");
        }

        /// <summary>
        ///     Releases the unmanaged resources used by the <see cref="ChainedStream" /> and
        ///     optionally releases the managed resources.
        /// </summary>
        /// <param name="disposing">
        ///     <c>true</c> to release both managed and unmanaged resources;
        ///     <c>false</c> to release only the unmanaged resources.
        /// </param>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            this.disposed = true;
        }
    }
}
