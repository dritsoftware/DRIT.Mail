namespace DRIT.Mail.Rfc.Net.UnitTest.Transport
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net.Security;
    using System.Text;

    using DRIT.Mail.Rfc.Net.Transport;

    /// <summary>
    ///     An in-process text protocol transport for unit testing. Pre-queue
    ///     response lines (or raw bytes for IMAP literals), then inspect the
    ///     bytes written by the client. No socket is used. Generalized from
    ///     <c>InMemorySmtpTransport</c> so that SMTP, POP3, and IMAP tests can
    ///     all use the same mock transport.
    /// </summary>
    public class InMemoryTextTransport : ITextProtocolTransport
    {
        private readonly MemoryStream responseBuffer = new MemoryStream();
        private readonly List<byte[]> writtenChunks = new List<byte[]>();
        private long readPosition;
        private int writesSinceLastRead;
        private bool connected;
        private bool disposed;

        /// <summary>
        ///     Gets a value indicating whether the transport is connected.
        /// </summary>
        public bool IsConnected => this.connected;

        /// <summary>
        ///     Gets the maximum number of consecutive <see cref="Write"/> calls
        ///     that occurred before a <see cref="ReadLine"/> call. In pipelined
        ///     mode, this is &gt;1 because multiple commands are written before
        ///     any response is read. In sequential mode, this is 1.
        /// </summary>
        public int MaxWritesBeforeRead { get; private set; }

        /// <summary>
        ///     Gets a value indicating whether the transport is encrypted (TLS).
        ///     Set to <c>true</c> after <see cref="UpgradeToSsl"/> or implicit
        ///     TLS connect is called.
        /// </summary>
        public bool IsEncrypted { get; private set; }

        /// <summary>
        ///     Gets a value indicating whether <see cref="UpgradeToSsl"/> was
        ///     called.
        /// </summary>
        public bool UpgradeToSslCalled { get; private set; }

        /// <summary>
        ///     Gets the host name passed to <see cref="UpgradeToSsl"/>, if any.
        /// </summary>
        public string? UpgradeToSslHost { get; private set; }

        /// <summary>
        ///     Gets a value indicating whether the last
        ///     <see cref="Connect(string, int, TimeSpan, bool, RemoteCertificateValidationCallback?)"/>
        ///     call requested implicit TLS.
        /// </summary>
        public bool ImplicitTlsRequested { get; private set; }

        /// <summary>
        ///     Gets the individual byte chunks written by the client.
        /// </summary>
        public IReadOnlyList<byte[]> WrittenChunks => this.writtenChunks;

        /// <summary>
        ///     Enqueues a single response line (without CRLF). The CRLF
        ///     terminator is appended automatically.
        /// </summary>
        public void EnqueueResponseLine(string line)
        {
            if (line == null)
            {
                throw new ArgumentNullException(nameof(line));
            }

            byte[] bytes = Encoding.ASCII.GetBytes(line + "\r\n");
            this.responseBuffer.Write(bytes, 0, bytes.Length);
        }

        /// <summary>
        ///     Enqueues multiple response lines (without CRLF), in order.
        /// </summary>
        public void EnqueueResponseLines(params string[] lines)
        {
            if (lines == null)
            {
                throw new ArgumentNullException(nameof(lines));
            }

            foreach (string line in lines)
            {
                this.EnqueueResponseLine(line);
            }
        }

        /// <summary>
        ///     Enqueues raw response bytes (no CRLF added). Used for IMAP
        ///     literal <c>{N}</c> data blocks that may contain CRLF or binary.
        /// </summary>
        public void EnqueueResponseBytes(byte[] bytes)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(nameof(bytes));
            }

            this.responseBuffer.Write(bytes, 0, bytes.Length);
        }

        /// <summary>
        ///     Returns all bytes written by the client, concatenated.
        /// </summary>
        public byte[] GetWrittenBytes()
        {
            using var ms = new MemoryStream();
            foreach (byte[] chunk in this.writtenChunks)
            {
                ms.Write(chunk, 0, chunk.Length);
            }

            return ms.ToArray();
        }

        /// <summary>
        ///     Returns all bytes written by the client as an ASCII string.
        /// </summary>
        public string GetWrittenText()
        {
            return Encoding.ASCII.GetString(this.GetWrittenBytes());
        }

        /// <summary>
        ///     Marks the transport as connected.
        /// </summary>
        public void Connect(string host, int port, TimeSpan timeout)
        {
            this.Connect(host, port, timeout, false, null);
        }

        /// <summary>
        ///     Marks the transport as connected, optionally with implicit TLS.
        /// </summary>
        public void Connect(
            string host,
            int port,
            TimeSpan timeout,
            bool useImplicitTls,
            RemoteCertificateValidationCallback? validationCallback)
        {
            this.connected = true;
            this.ImplicitTlsRequested = useImplicitTls;
            if (useImplicitTls)
            {
                this.IsEncrypted = true;
            }
        }

        /// <summary>
        ///     Tracks the TLS upgrade request. No real TLS is performed.
        /// </summary>
        public void UpgradeToSsl(string host, RemoteCertificateValidationCallback? validationCallback)
        {
            this.UpgradeToSslCalled = true;
            this.UpgradeToSslHost = host;
            this.IsEncrypted = true;
        }

        /// <summary>
        ///     Simulates a connection drop: marks the transport as disconnected
        ///     so that subsequent <see cref="ReadLine"/> calls return null and
        /// <see cref="IsConnected"/> is false.
        /// </summary>
        public void SimulateDisconnect()
        {
            this.connected = false;
        }

        /// <summary>
        ///     Records the written bytes.
        /// </summary>
        public void Write(byte[] buffer, int offset, int count)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }

            var copy = new byte[count];
            Array.Copy(buffer, offset, copy, 0, count);
            this.writtenChunks.Add(copy);

            this.writesSinceLastRead++;
            if (this.writesSinceLastRead > this.MaxWritesBeforeRead)
            {
                this.MaxWritesBeforeRead = this.writesSinceLastRead;
            }
        }

        /// <summary>
        ///     Records the written bytes.
        /// </summary>
        public void Write(byte[] buffer)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }

            this.Write(buffer, 0, buffer.Length);
        }

        /// <summary>
        ///     Scans the response buffer for the next CRLF-terminated line and
        ///     returns it (without CRLF). Returns null (and marks the transport
        ///     as disconnected) when no more data remains.
        /// </summary>
        public byte[]? ReadLine()
        {
            this.writesSinceLastRead = 0;

            byte[] buffer = this.responseBuffer.ToArray();

            if (this.readPosition >= buffer.Length)
            {
                this.connected = false;
                return null;
            }

            int start = (int)this.readPosition;
            int pos = start;

            while (pos < buffer.Length)
            {
                if (buffer[pos] == '\n')
                {
                    int end = pos;
                    if (end > start && buffer[end - 1] == '\r')
                    {
                        end--;
                    }

                    this.readPosition = pos + 1;

                    byte[] line = new byte[end - start];
                    Array.Copy(buffer, start, line, 0, line.Length);
                    return line;
                }

                pos++;
            }

            this.readPosition = buffer.Length;

            byte[] remaining = new byte[buffer.Length - start];
            Array.Copy(buffer, start, remaining, 0, remaining.Length);
            return remaining;
        }

        /// <summary>
        ///     Reads exactly <paramref name="count"/> bytes from the response
        ///     buffer. Throws if not enough data is queued.
        /// </summary>
        public byte[] ReadBytes(int count)
        {
            this.writesSinceLastRead = 0;

            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), "Count must not be negative.");
            }

            if (count == 0)
            {
                return Array.Empty<byte>();
            }

            byte[] buffer = this.responseBuffer.ToArray();

            if (this.readPosition + count > buffer.Length)
            {
                this.connected = false;
                throw new InvalidOperationException(
                    "Not enough response bytes queued for ReadBytes(" + count + ").");
            }

            byte[] result = new byte[count];
            Array.Copy(buffer, (int)this.readPosition, result, 0, count);
            this.readPosition += count;
            return result;
        }

        /// <summary>
        ///     No-op.
        /// </summary>
        public void Flush()
        {
        }

        /// <summary>
        ///     Marks the transport as disconnected.
        /// </summary>
        public void Close()
        {
            this.connected = false;
            this.IsEncrypted = false;
        }

        /// <summary>
        ///     Disposes the transport.
        /// </summary>
        public void Dispose()
        {
            if (this.disposed)
            {
                return;
            }

            this.disposed = true;
            this.connected = false;
            this.IsEncrypted = false;
            this.responseBuffer.Dispose();
        }
    }
}