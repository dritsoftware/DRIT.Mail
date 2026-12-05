namespace DRIT.Mail.Rfc.Net.Transport
{
    using System;
    using System.Diagnostics;
    using System.IO;
    using System.Net;
    using System.Net.Security;
    using System.Net.Sockets;
    using System.Security.Authentication;
    using System.Security.Cryptography.X509Certificates;
    using System.Threading;

    /// <summary>
    ///     The production text protocol transport. Uses <see cref="TcpClient"/>
    ///     and <see cref="NetworkStream"/>, wrapping in <see cref="SslStream"/>
    ///     on <see cref="UpgradeToSsl"/>. <see cref="ReadLine"/> buffers bytes
    ///     and returns one CRLF-terminated line at a time.
    /// </summary>
    internal sealed class TextProtocolTransport : ITextProtocolTransport
    {
        private const int ReadBufferSize = 4096;

        private readonly byte[] readBuffer = new byte[ReadBufferSize];
        private readonly MemoryStream lineBuffer = new MemoryStream();

        private TcpClient? tcpClient;
        private Stream? stream;
        private int readBufferPos;
        private int readBufferCount;
        private int timeoutMs = -1;
        private bool disposed;

        /// <summary>
        ///     Gets or sets the longest line that <see cref="ReadLine"/> accepts, in bytes. A server that sends more
        ///     without a line end would otherwise make the client use memory without a limit.
        /// </summary>
        internal int MaxLineLength { get; set; } = 16 * 1024 * 1024;

        internal void SetMaxLineLength(int maxLineLength)
        {
            this.MaxLineLength = maxLineLength > 0 ? maxLineLength : 16 * 1024 * 1024;
        }

        /// <summary>Gets the TLS protocol versions that the handshake may use; <see cref="SslProtocols.None"/> lets the operating system choose.</summary>
        internal SslProtocols TlsProtocols { get; private set; } = SslProtocols.None;

        /// <summary>Gets a value indicating whether the handshake checks the revocation of the certificate of the server.</summary>
        internal bool CheckCertificateRevocation { get; private set; }

        /// <summary>Gets the client certificates that the handshake may present, or null.</summary>
        internal X509CertificateCollection? ClientCertificates { get; private set; }

        /// <summary>
        ///     Sets how the TLS handshake (implicit TLS and STARTTLS) is made. Takes effect at the next handshake.
        /// </summary>
        internal void SetTlsOptions(SslProtocols protocols, bool checkCertificateRevocation, X509CertificateCollection? clientCertificates)
        {
            this.TlsProtocols = protocols;
            this.CheckCertificateRevocation = checkCertificateRevocation;
            this.ClientCertificates = clientCertificates;
        }

        /// <summary>
        ///     Sets the time that a read waits for the server (the connection is lost when a read times out). A session
        ///     that waits for the server to speak (IMAP IDLE) needs a longer time than a command that waits for its reply.
        /// </summary>
        /// <param name="timeout">The timeout, or <see cref="Timeout.InfiniteTimeSpan"/> for none.</param>
        internal void SetReadTimeout(TimeSpan timeout)
        {
            int milliseconds = GetTimeoutMs(timeout);
            this.timeoutMs = milliseconds;
            if (this.stream != null)
            {
                this.stream.ReadTimeout = milliseconds;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether the transport is connected.
        /// </summary>
        public bool IsConnected { get; private set; }

        /// <summary>
        ///     Gets a value indicating whether the transport is encrypted (TLS).
        /// </summary>
        public bool IsEncrypted { get; private set; }

        /// <summary>
        ///     Connects to the specified host and port.
        /// </summary>
        /// <param name="host">Specifies the host value.</param>
        /// <param name="port">Specifies the port value.</param>
        /// <param name="timeout">Specifies the timeout value.</param>
        public void Connect(string host, int port, TimeSpan timeout)
        {
            this.Connect(host, port, timeout, false, null);
        }

        /// <summary>
        ///     Connects to the specified host and port, optionally using
        ///     implicit TLS from the moment of TCP connect.
        /// </summary>
        public void Connect(
            string host,
            int port,
            TimeSpan timeout,
            bool useImplicitTls,
            RemoteCertificateValidationCallback? validationCallback)
        {
            if (this.IsConnected)
            {
                throw new InvalidOperationException("Transport is already connected.");
            }

            if (string.IsNullOrEmpty(host))
            {
                throw new ArgumentNullException(nameof(host));
            }

            if (port < 1 || port > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(port), "Port must be between 1 and 65535.");
            }

            int timeoutMs = GetTimeoutMs(timeout);
            this.timeoutMs = timeoutMs;
            this.tcpClient = new TcpClient();

            IAsyncResult connectResult = this.tcpClient.BeginConnect(host, port, null, null);
            if (!connectResult.AsyncWaitHandle.WaitOne(timeoutMs))
            {
                this.tcpClient.Close();
                this.tcpClient = null;
                throw new TextProtocolTimeoutException($"Connection to {host}:{port} timed out.");
            }

            try
            {
                this.tcpClient.EndConnect(connectResult);
            }
            catch (SocketException ex)
            {
                this.tcpClient.Close();
                this.tcpClient = null;
                throw new TextProtocolException($"Connection to {host}:{port} failed.", ex);
            }

            this.stream = this.tcpClient.GetStream();
            this.stream.ReadTimeout = timeoutMs;
            this.stream.WriteTimeout = timeoutMs;
            this.IsConnected = true;

            if (useImplicitTls)
            {
                this.UpgradeToSsl(host, validationCallback);
            }
        }

        /// <summary>
        ///     Upgrades the current connection to TLS. Wraps the existing
        ///     <see cref="NetworkStream"/> in an <see cref="SslStream"/> and
        ///     authenticates as a client.
        /// </summary>
        /// <param name="host">Specifies the host value.</param>
        /// <param name="validationCallback">The validation callback used by the operation.</param>
        public void UpgradeToSsl(string host, RemoteCertificateValidationCallback? validationCallback)
        {
            if (!this.IsConnected || this.stream == null)
            {
                throw new InvalidOperationException("Transport is not connected.");
            }

            if (this.IsEncrypted)
            {
                throw new InvalidOperationException("Transport is already encrypted.");
            }

            var sslStream = new SslStream(
                this.stream,
                leaveInnerStreamOpen: false,
                validationCallback,
                null);

            try
            {
                if (this.TlsProtocols == SslProtocols.None && !this.CheckCertificateRevocation && this.ClientCertificates == null)
                {
                    sslStream.AuthenticateAsClient(host);
                }
                else
                {
                    sslStream.AuthenticateAsClient(
                        host,
                        this.ClientCertificates ?? new X509CertificateCollection(),
                        this.TlsProtocols,
                        this.CheckCertificateRevocation);
                }
            }
            catch (Exception ex)
            {
                sslStream.Dispose();
                this.stream = null;
                this.IsConnected = false;
                throw new TextProtocolException(
                    "TLS handshake failed: " + ex.Message, ex);
            }

            this.stream = sslStream;
            this.IsEncrypted = true;

            this.readBufferPos = 0;
            this.readBufferCount = 0;
        }

        /// <summary>
        ///     Writes a range of bytes to the transport.
        /// </summary>
        /// <param name="buffer">The byte data to process.</param>
        /// <param name="offset">The offset within the data.</param>
        /// <param name="count">The count value.</param>
        public void Write(byte[] buffer, int offset, int count)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }

            if (!this.IsConnected || this.stream == null)
            {
                throw new InvalidOperationException("Transport is not connected.");
            }

            try
            {
                this.stream.Write(buffer, offset, count);
            }
            catch (IOException ex)
            {
                this.IsConnected = false;
                if (IsTimeoutException(ex))
                {
                    throw new TextProtocolTimeoutException(
                        "A write operation timed out before completing.", ex);
                }

                throw new TextProtocolException("Failed to write to the server.", ex);
            }
        }

        /// <summary>
        ///     Writes all bytes in the buffer to the transport.
        /// </summary>
        /// <param name="buffer">The byte data to process.</param>
        public void Write(byte[] buffer)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }

            this.Write(buffer, 0, buffer.Length);
        }

        /// <summary>
        ///     Reads one CRLF-terminated line from the transport.
        /// </summary>
        /// <returns>
        ///     The line content (without the trailing CRLF) as bytes, or null
        ///     if the connection was closed and no data remains.
        /// </returns>
        public byte[]? ReadLine()
        {
            if (!this.IsConnected || this.stream == null)
            {
                throw new InvalidOperationException("Transport is not connected.");
            }

            this.lineBuffer.SetLength(0);
            long started = Stopwatch.GetTimestamp();
            long received = 0;

            while (true)
            {
                if (this.readBufferPos >= this.readBufferCount)
                {
                    int read;
                    try
                    {
                        read = this.stream.Read(this.readBuffer, 0, this.readBuffer.Length);
                        received += read;
                        this.CheckProgress(started, received);
                    }
                    catch (IOException ex)
                    {
                        this.IsConnected = false;
                        if (IsTimeoutException(ex))
                        {
                            throw new TextProtocolTimeoutException(
                                "A read operation timed out before the server responded.", ex);
                        }

                        throw new TextProtocolException("Failed to read from the server.", ex);
                    }

                    if (read == 0)
                    {
                        this.IsConnected = false;

                        if (this.lineBuffer.Length > 0)
                        {
                            return this.lineBuffer.ToArray();
                        }

                        return null;
                    }

                    this.readBufferPos = 0;
                    this.readBufferCount = read;
                }

                while (this.readBufferPos < this.readBufferCount)
                {
                    byte b = this.readBuffer[this.readBufferPos++];

                    if (b == '\n')
                    {
                        byte[] data = this.lineBuffer.ToArray();
                        if (data.Length > 0 && data[data.Length - 1] == '\r')
                        {
                            byte[] stripped = new byte[data.Length - 1];
                            Array.Copy(data, 0, stripped, 0, stripped.Length);
                            return stripped;
                        }

                        return data;
                    }

                    if (this.lineBuffer.Length >= this.MaxLineLength)
                    {
                        this.IsConnected = false;
                        throw new TextProtocolException(
                            "The server sent a line of more than " + this.MaxLineLength + " bytes.");
                    }

                    this.lineBuffer.WriteByte(b);
                }
            }
        }

        /// <summary>
        ///     Reads exactly <paramref name="count"/> bytes from the transport.
        ///     Consumes bytes already buffered by <see cref="ReadLine"/> first,
        ///     then reads from the underlying stream.
        /// </summary>
        /// <param name="count">The number of bytes to read.</param>
        /// <returns>The bytes read.</returns>
        public byte[] ReadBytes(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), "Count must not be negative.");
            }

            if (count == 0)
            {
                return Array.Empty<byte>();
            }

            if (!this.IsConnected || this.stream == null)
            {
                throw new InvalidOperationException("Transport is not connected.");
            }

            // The array grows with what arrives: a server that announces a literal of 2 GB does not make the client
            // allocate 2 GB before it has sent one byte.
            var result = new byte[Math.Min(count, 1 << 20)];
            int written = 0;
            long started = Stopwatch.GetTimestamp();

            while (written < count)
            {
                if (written == result.Length)
                {
                    Array.Resize(ref result, (int)Math.Min((long)count, (long)result.Length * 2));
                }

                if (this.readBufferPos < this.readBufferCount)
                {
                    int available = this.readBufferCount - this.readBufferPos;
                    int toCopy = Math.Min(Math.Min(available, count - written), result.Length - written);
                    Array.Copy(this.readBuffer, this.readBufferPos, result, written, toCopy);
                    this.readBufferPos += toCopy;
                    written += toCopy;
                    continue;
                }

                this.readBufferPos = 0;
                this.readBufferCount = 0;

                int read;
                try
                {
                    read = this.stream.Read(this.readBuffer, 0, this.readBuffer.Length);
                    this.CheckProgress(started, written + (long)read);
                }
                catch (IOException ex)
                {
                    this.IsConnected = false;
                    if (IsTimeoutException(ex))
                    {
                        throw new TextProtocolTimeoutException(
                            "A read operation timed out before the server responded.", ex);
                    }

                    throw new TextProtocolException("Failed to read from the server.", ex);
                }

                if (read == 0)
                {
                    this.IsConnected = false;
                    throw new TextProtocolException(
                        "Connection closed by server before all literal bytes were received.");
                }

                this.readBufferCount = read;
            }

            return result;
        }

        /// <summary>
        ///     Flushes any buffered write data.
        /// </summary>
        public void Flush()
        {
            if (this.stream != null)
            {
                this.stream.Flush();
            }
        }

        /// <summary>
        ///     Closes the transport. Safe to call multiple times.
        /// </summary>
        public void Close()
        {
            if (this.stream != null)
            {
                try
                {
                    this.stream.Dispose();
                }
                catch
                {
                }

                this.stream = null;
            }

            if (this.tcpClient != null)
            {
                this.tcpClient.Close();
                this.tcpClient = null;
            }

            this.IsConnected = false;
            this.IsEncrypted = false;
        }

        /// <summary>
        ///     Disposes the transport, closing any open connection.
        /// </summary>
        public void Dispose()
        {
            if (this.disposed)
            {
                return;
            }

            this.disposed = true;
            this.Close();
            this.lineBuffer.Dispose();
        }

        /// <summary>
        ///     The timeout is for each read; a server that sends a byte now and then keeps every read alive. A line or a
        ///     literal has to arrive at 1 KiB per second at least (and the time of one timeout to begin with).
        /// </summary>
        private void CheckProgress(long startedTimestamp, long bytes)
        {
            if (this.timeoutMs <= 0)
            {
                return;
            }

            double elapsedMs = (Stopwatch.GetTimestamp() - startedTimestamp) * 1000.0 / Stopwatch.Frequency;
            if (elapsedMs > this.timeoutMs + (bytes / 1024.0 * 1000.0))
            {
                this.IsConnected = false;
                throw new TextProtocolTimeoutException(
                    "The server sends too slowly (less than 1 KiB per second).");
            }
        }

        private static int GetTimeoutMs(TimeSpan timeout)
        {
            return timeout == Timeout.InfiniteTimeSpan ? -1 : (int)timeout.TotalMilliseconds;
        }

        private static bool IsTimeoutException(IOException ex)
        {
            if (ex.InnerException is SocketException socketEx)
            {
                return socketEx.SocketErrorCode == SocketError.TimedOut;
            }

            return false;
        }
    }
}
