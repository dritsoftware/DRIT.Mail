namespace DRIT.Mail.Rfc.Net.Transport
{
    using System;
    using System.IO;
    using System.Net;
    using System.Net.Security;
    using System.Net.Sockets;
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
        private bool disposed;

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
                sslStream.AuthenticateAsClient(host);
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

            while (true)
            {
                if (this.readBufferPos >= this.readBufferCount)
                {
                    int read;
                    try
                    {
                        read = this.stream.Read(this.readBuffer, 0, this.readBuffer.Length);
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

            var result = new byte[count];
            int written = 0;

            while (written < count)
            {
                if (this.readBufferPos < this.readBufferCount)
                {
                    int available = this.readBufferCount - this.readBufferPos;
                    int toCopy = available < (count - written) ? available : (count - written);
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