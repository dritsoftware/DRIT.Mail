namespace DRIT.Mail.Pst.Shared.IO
{
    using System;
    using System.IO;

    /// <summary>
    ///     A read-only view of another stream that leaves the other stream open when it is disposed.
    /// </summary>
    /// <remarks>
    ///     The view shares the position of the underlying stream, so it must not be used at the same time as the
    ///     stream it views.
    /// </remarks>
    internal sealed class ReadOnlyViewStream : Stream
    {
        private readonly Stream _inner;

        public ReadOnlyViewStream(Stream inner)
        {
            if (inner == null)
            {
                throw new ArgumentNullException(nameof(inner));
            }

            _inner = inner;
        }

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
            get { return false; }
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
            throw new NotSupportedException();
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            throw new NotSupportedException();
        }
    }
}
