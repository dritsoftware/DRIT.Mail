using System;
using System.IO;

namespace DRIT.Mail.Pst.Shared.IO
{ 
    /// <summary>
    ///     A bounded stream, confined to reading and writing data to a limited subset of the overall source stream.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Wraps an arbitrary stream, limiting I/O operations to a subset of the source stream.
    ///         If the <see cref="EndBoundary" /> is <c>-1</c>, then the end of the stream is unbound.
    ///     </para>
    /// </remarks>
    internal class BoundStream : Stream
    {
        private long _position;

        private bool disposed;

        private bool eos;

        /// <summary>
        ///     Initializes a new instance of the <see cref="BoundStream" /> class.
        /// </summary>
        /// <remarks>
        ///     If the <paramref name="baseStream" /> is less than <c>0</c>, then the end of the stream
        ///     is unbounded.
        /// </remarks>
        /// <param name="startBoundary">The underlying stream.</param>
        /// <param name="endBoundary">The offset in the base stream that will mark the start of this substream.</param>
        /// <param name="leaveOpen">The offset in the base stream that will mark the end of this substream.</param>
        /// <param name="leaveOpen">
        ///     <c>true</c> to leave the baseStream open after the
        ///     <see cref="ArgumentNullException" /> is disposed; otherwise, <c>false</c>.
        /// </param>
        /// <exception cref="System">
        ///     <paramref name="baseStream" /> is <c>null</c>.
        /// </exception>
        /// <exception cref="System">
        ///     <para><paramref name="endBoundary" /> is less than zero.</para>
        ///     <para>-or-</para>
        ///     <para>
        ///         <paramref name="startBoundary" /> is greater than or equal to zero
        ///         -and- is less than <paramref name="startBoundary" />.
        ///     </para>
        /// </exception>
        public BoundStream(Stream baseStream, long startBoundary, long endBoundary, bool leaveOpen)
        {
            if (baseStream == null) throw new ArgumentNullException(nameof(baseStream));
            if (startBoundary < 0) throw new ArgumentOutOfRangeException(nameof(startBoundary));

            this.BaseStream = baseStream;
            this.StartBoundary = startBoundary;
            if (endBoundary >= 0 && endBoundary < startBoundary)
            {
                throw new ArgumentOutOfRangeException("endBoundary");
            }

            this.EndBoundary = endBoundary < 0 ? -1 : endBoundary;

            this.LeaveOpen = leaveOpen;
            this._position = 0;
            this.eos = false;
        }

        /// <summary>
        ///     Gets the underlying stream.
        /// </summary>
        /// <remarks>
        ///     All I/O is performed on the base stream.
        /// </remarks>
        /// <value>The underlying stream.</value>
        public Stream BaseStream { get; private set; }

        /// <summary>
        ///     Gets the start boundary offset of the underlying stream.
        /// </summary>
        /// <remarks>
        ///     The start boundary is the byte offset into the <see cref="BaseStream" />
        ///     that marks the beginning of the substream.
        /// </remarks>
        /// <value>The start boundary offset of the underlying stream.</value>
        public long StartBoundary { get; private set; }

        /// <summary>
        ///     Gets the end boundary offset of the underlying stream.
        /// </summary>
        /// <remarks>
        ///     The end boundary is the byte offset into the <see cref="BaseStream" />
        ///     that marks the end of the substream. If the value is less than 0,
        ///     then the end of the stream is treated as unbound.
        /// </remarks>
        /// <value>The end boundary offset of the underlying stream.</value>
        public long EndBoundary { get; private set; }

        /// <summary>
        ///     Checks whether or not the underlying stream will remain open after
        ///     the <see cref="BoundStream" /> is disposed.
        /// </summary>
        /// <value>
        ///     <c>true</c> if the underlying stream should remain open after the
        ///     <see cref="BoundStream" /> is disposed; otherwise, <c>false</c>.
        /// </value>
        private bool LeaveOpen { get; set; }

        private void CheckDisposed()
        {
            if (this.disposed)
            {
                throw new ObjectDisposedException("Substream");
            }
        }

        private void CheckCanSeek()
        {
            if (!this.BaseStream.CanSeek)
            {
                throw new NotSupportedException("The stream does not support seeking");
            }
        }

        private void CheckCanRead()
        {
            if (!this.BaseStream.CanRead)
            {
                throw new NotSupportedException("The stream does not support reading");
            }
        }

        private void CheckCanWrite()
        {
            if (!this.BaseStream.CanWrite)
            {
                throw new NotSupportedException("The stream does not support writing");
            }
        }

        #region Stream implementation

        /// <summary>
        ///     Checks whether or not the stream supports reading.
        /// </summary>
        /// <remarks>
        ///     The <see cref="BoundStream" /> will only support reading if the
        ///     <see cref="BaseStream" /> supports it.
        /// </remarks>
        /// <value><c>true</c> if the stream supports reading; otherwise, <c>false</c>.</value>
        public override bool CanRead
        {
            get
            {
                return this.BaseStream.CanRead;
            }
        }

        /// <summary>
        ///     Checks whether or not the stream supports writing.
        /// </summary>
        /// <remarks>
        ///     The <see cref="BoundStream" /> will only support writing if the
        ///     <see cref="BaseStream" /> supports it.
        /// </remarks>
        /// <value><c>true</c> if the stream supports writing; otherwise, <c>false</c>.</value>
        public override bool CanWrite
        {
            get
            {
                return this.BaseStream.CanWrite;
            }
        }

        /// <summary>
        ///     Checks whether or not the stream supports seeking.
        /// </summary>
        /// <remarks>
        ///     The <see cref="BoundStream" /> will only support seeking if the
        ///     <see cref="BaseStream" /> supports it.
        /// </remarks>
        /// <value><c>true</c> if the stream supports seeking; otherwise, <c>false</c>.</value>
        public override bool CanSeek
        {
            get
            {
                return this.BaseStream.CanSeek;
            }
        }

        /// <summary>
        ///     Checks whether or not I/O operations can timeout.
        /// </summary>
        /// <remarks>
        ///     The <see cref="BoundStream" /> will only support timing out if the
        ///     <see cref="BaseStream" /> supports it.
        /// </remarks>
        /// <value><c>true</c> if I/O operations can timeout; otherwise, <c>false</c>.</value>
        public override bool CanTimeout
        {
            get
            {
                return this.BaseStream.CanTimeout;
            }
        }

        /// <summary>
        ///     Gets the length of the stream, in bytes.
        /// </summary>
        /// <remarks>
        ///     If the <see cref="EndBoundary" /> property is greater than or equal to <c>0</c>,
        ///     then the length will be calculated by subtracting the <see cref="StartBoundary" />
        ///     from the <see cref="EndBoundary" />. If the end of the stream is unbound, then the
        ///     <see cref="StartBoundary" /> will be subtracted from the length of the
        ///     <see cref="BaseStream" />.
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
                this.CheckDisposed();

                if (this.EndBoundary != -1)
                {
                    return this.EndBoundary - this.StartBoundary;
                }

                if (this.eos)
                {
                    return this._position;
                }

                return this.BaseStream.Length - this.StartBoundary;
            }
        }

        /// <summary>
        ///     Gets or sets the current position within the stream.
        /// </summary>
        /// <remarks>
        ///     The <see cref="Position" /> is relative to the <see cref="StartBoundary" />.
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
                return this._position;
            }
            set
            {
                this.Seek(value, SeekOrigin.Begin);
            }
        }

        /// <summary>
        ///     Gets or sets a value, in miliseconds, that determines how long the stream will attempt to read before timing out.
        /// </summary>
        /// <remarks>
        ///     Gets or sets the <see cref="BaseStream" />'s read timeout.
        /// </remarks>
        /// <value>A value, in miliseconds, that determines how long the stream will attempt to read before timing out.</value>
        public override int ReadTimeout
        {
            get
            {
                return this.BaseStream.ReadTimeout;
            }
            set
            {
                this.BaseStream.ReadTimeout = value;
            }
        }

        /// <summary>
        ///     Gets or sets a value, in miliseconds, that determines how long the stream will attempt to write before timing out.
        /// </summary>
        /// <remarks>
        ///     Gets or sets the <see cref="BaseStream" />'s write timeout.
        /// </remarks>
        /// <value>A value, in miliseconds, that determines how long the stream will attempt to write before timing out.</value>
        public override int WriteTimeout
        {
            get
            {
                return this.BaseStream.WriteTimeout;
            }
            set
            {
                this.BaseStream.WriteTimeout = value;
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
        ///     Reads data from the <see cref="BaseStream" />, not allowing it to
        ///     read beyond the <see cref="EndBoundary" />.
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

            // if we are at the end of the stream, we cannot read anymore data
            if (this.EndBoundary != -1 && this.StartBoundary + this._position >= this.EndBoundary)
            {
                this.eos = true;
                return 0;
            }

            // make sure that the source stream is in the expected position
            if (this.BaseStream.Position != this.StartBoundary + this._position)
            {
                this.BaseStream.Seek(this.StartBoundary + this._position, SeekOrigin.Begin);
            }

            int n = this.EndBoundary != -1
                ? (int)Math.Min(this.EndBoundary - (this.StartBoundary + this._position), count)
                : count;
            int nread = this.BaseStream.Read(buffer, offset, n);

            if (nread > 0)
            {
                this._position += nread;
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
        ///     Writes data to the <see cref="BaseStream" />, not allowing it to
        ///     write beyond the <see cref="EndBoundary" />.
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

            // if we are at the end of the stream, we cannot write anymore data
            if (this.EndBoundary != -1 && this.StartBoundary + this._position + count > this.EndBoundary)
            {
                this.eos = this.StartBoundary + this._position >= this.EndBoundary;
                throw new IOException();
            }

            // make sure that the source stream is in the expected position
            if (this.BaseStream.Position != this.StartBoundary + this._position)
            {
                this.BaseStream.Seek(this.StartBoundary + this._position, SeekOrigin.Begin);
            }

            this.BaseStream.Write(buffer, offset, count);
            this._position += count;

            if (this.EndBoundary != -1 && this.StartBoundary + this._position >= this.EndBoundary)
            {
                this.eos = true;
            }
        }

        /// <summary>
        ///     Sets the position within the current stream.
        /// </summary>
        /// <remarks>
        ///     Seeks within the confines of the <see cref="StartBoundary" /> and the <see cref="EndBoundary" />.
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

            long real;

            switch (origin)
            {
                case SeekOrigin.Begin:
                    real = this.StartBoundary + offset;
                    break;
                case SeekOrigin.Current:
                    real = this.StartBoundary + this._position + offset;
                    break;
                case SeekOrigin.End:
                    if (offset >= 0 || (this.EndBoundary == -1 && !this.eos))
                    {
                        // We don't know if the underlying stream can seek past the end or not...
                        if ((real = this.BaseStream.Seek(offset, origin)) == -1)
                        {
                            return -1;
                        }
                    }
                    else if (this.EndBoundary == -1)
                    {
                        // seeking backwards from eos (which happens to be our current position)
                        real = this._position + offset;
                    }
                    else
                    {
                        // seeking backwards from a known position
                        real = this.EndBoundary + offset;
                    }

                    break;
                default:
                    throw new ArgumentOutOfRangeException("origin", "Invalid SeekOrigin specified");
            }

            // sanity check the resultant offset
            if (real < this.StartBoundary)
            {
                throw new IOException("Cannot seek to a position before the beginning of the stream");
            }

            // short-cut if we are seeking to our current position
            if (real == this.StartBoundary + this._position)
            {
                return this._position;
            }

            if (this.EndBoundary != -1 && real > this.EndBoundary)
            {
                throw new IOException("Cannot seek beyond the end of the stream");
            }

            if ((real = this.BaseStream.Seek(real, SeekOrigin.Begin)) == -1)
            {
                return -1;
            }

            // reset eos if appropriate
            if ((this.EndBoundary != -1 && real < this.EndBoundary)
                || (this.eos && real < this.StartBoundary + this._position))
            {
                this.eos = false;
            }

            this._position = real - this.StartBoundary;

            return this._position;
        }

        /// <summary>
        ///     Clears all buffers for this stream and causes any buffered data to be written
        ///     to the underlying device.
        /// </summary>
        /// <remarks>
        ///     Flushes the <see cref="BaseStream" />.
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

            this.BaseStream.Flush();
        }

        /// <summary>
        ///     Sets the length of the stream.
        /// </summary>
        /// <remarks>
        ///     Updates the <see cref="EndBoundary" /> to be <see cref="StartBoundary" /> plus
        ///     the specified new length. If the <see cref="BaseStream" /> needs to be grown
        ///     to allow this, then the length of the <see cref="BaseStream" /> will also be
        ///     updated.
        /// </remarks>
        /// <param name="value">The desired length of the stream in bytes.</param>
        /// <exception cref="System.ObjectDisposedException">
        ///     The stream has been disposed.
        /// </exception>
        /// <exception cref="System.NotSupportedException">
        ///     The stream does not support setting the length.
        /// </exception>
        /// <exception cref="System.IO.IOException">
        ///     An I/O error occurred.
        /// </exception>
        public override void SetLength(long value)
        {
            this.CheckDisposed();

            if (this.EndBoundary == -1 || this.StartBoundary + value > this.EndBoundary)
            {
                long end = this.BaseStream.Length;

                if (this.StartBoundary + value > end)
                {
                    this.BaseStream.SetLength(this.StartBoundary + value);
                }

                this.EndBoundary = this.StartBoundary + value;
            }
            else
            {
                this.EndBoundary = this.StartBoundary + value;
            }
        }

        /// <summary>
        ///     Releases the unmanaged resources used by the <see cref="BoundStream" /> and
        ///     optionally releases the managed resources.
        /// </summary>
        /// <remarks>
        ///     If the <see cref="LeaveOpen" /> property is <c>false</c>, then
        ///     the <see cref="BaseStream" /> is also disposed.
        /// </remarks>
        /// <param name="disposing">
        ///     <c>true</c> to release both managed and unmanaged resources;
        ///     <c>false</c> to release only the unmanaged resources.
        /// </param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && !this.LeaveOpen)
            {
                this.BaseStream.Dispose();
            }

            base.Dispose(disposing);
            this.disposed = true;
        }

        #endregion
    }
}
