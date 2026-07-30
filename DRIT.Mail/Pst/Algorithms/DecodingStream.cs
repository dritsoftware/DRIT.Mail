namespace DRIT.Mail.Pst.Algorithms
{
    using System;
    using System.IO;

    internal class DecodingStream : Stream
    {
        private Stream _stream;

        public DecodingStream(Stream stream)
        {
            this._stream = stream;
        }

        public override void Flush()
        {
            this._stream.Flush();
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            return this._stream.Seek(offset, origin);
        }

        public override void SetLength(long value)
        {
            this._stream.SetLength(value);
        }

        public override int ReadByte()
        {
            return ReadCompressibleEncodedByte(this._stream);
        }

        public static byte ReadCompressibleEncodedByte(Stream stream)
        {
            var buffer = new byte[1];
            stream.Read(buffer, 0, 1);
            buffer = CompressibleEncoder.GetDecoded(buffer);
            return buffer[0];
        }

        public static byte[] ReadCompressibleEncodedBytes(Stream stream, int length)
        {
            var buffer = new byte[length];
            stream.Read(buffer, 0, length);
            buffer = CompressibleEncoder.GetDecoded(buffer);
            return buffer;
        }

        

        public override int Read(byte[] buffer, int offset, int count)
        {
            var result = this._stream.Read(buffer, offset, count);
            for (int i = offset; i < offset + result; i++)
            {
                buffer[i] = (byte)CompressibleEncoder.SubstitutionTable[buffer[i] & 0xFF];
            }
            return result;
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            var copy = new byte[count];
            Array.Copy(buffer, offset, copy, 0, count);
            CompressibleEncoder.Encode(copy);
            this._stream.Write(copy, 0, count);
        }

        public override bool CanRead
        {
            get
            {
                return this._stream.CanRead;
            }
        }

        public override bool CanSeek
        {
            get
            {
                return this._stream.CanSeek;
            }
        }

        public override bool CanWrite
        {
            get
            {
                return true;
            }
        }

        public override long Length
        {
            get
            {
                return this._stream.Length;
            }
        }

        public override long Position
        {
            get
            {
                return this._stream.Position;
            }
            set
            {
                this._stream.Position = value;
            }
        }
    }
}
