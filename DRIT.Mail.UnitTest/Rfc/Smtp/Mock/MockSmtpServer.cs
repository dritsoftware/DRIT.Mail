namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Net.Security;
    using System.Net.Sockets;
    using System.Security.Authentication;
    using System.Security.Cryptography.X509Certificates;
    using System.Text;
    using System.Threading;

    /// <summary>
    ///     A scripted mock SMTP server for end-to-end testing. Listens on a
    ///     local TCP port, accepts one connection, and runs a handler callback
    ///     that drives the session. Mirrors the <c>MockDnsServer</c> pattern
    ///     from <c>DnsClientTests</c>.
    /// </summary>
    internal sealed class MockSmtpServer : IDisposable
    {
        private readonly TcpListener listener;
        private readonly Action<MockSmtpSession> handler;
        private readonly X509Certificate2? implicitTlsCert;
        private Thread? serverThread;
        private CancellationTokenSource? cts;
        private bool disposed;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MockSmtpServer"/> class
        ///     for plaintext or STARTTLS sessions.
        /// </summary>
        /// <param name="handler">
        ///     A callback that drives the SMTP session. The callback receives a
        ///     <see cref="MockSmtpSession"/> and interacts with the client by
        ///     reading commands and sending responses.
        /// </param>
        public MockSmtpServer(Action<MockSmtpSession> handler)
            : this(handler, null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MockSmtpServer"/> class.
        /// </summary>
        /// <param name="handler">
        ///     A callback that drives the SMTP session.
        /// </param>
        /// <param name="implicitTlsCert">
        ///     If non-null, the server wraps the connection in TLS immediately
        ///     after TCP accept (implicit TLS / SMTPS). If null, the connection
        ///     is plaintext and the handler may call
        ///     <see cref="MockSmtpSession.UpgradeToSsl"/> for STARTTLS.
        /// </param>
        public MockSmtpServer(Action<MockSmtpSession> handler, X509Certificate2? implicitTlsCert)
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            this.handler = handler;
            this.implicitTlsCert = implicitTlsCert;
            this.listener = new TcpListener(IPAddress.Loopback, 0);
            this.listener.Start();
            this.Port = ((IPEndPoint)this.listener.LocalEndpoint).Port;
        }

        /// <summary>
        ///     Gets the port the server is listening on.
        /// </summary>
        public int Port { get; }

        /// <summary>
        ///     Starts the server thread. The server will accept one connection
        ///     and run the handler.
        /// </summary>
        public void Start()
        {
            this.cts = new CancellationTokenSource();
            this.serverThread = new Thread(() => this.ServerLoop(this.cts.Token))
            {
                IsBackground = true,
            };
            this.serverThread.Start();
        }

        /// <summary>
        ///     Waits for the server thread to finish (up to 5 seconds).
        /// </summary>
        public void WaitForCompletion()
        {
            if (this.serverThread != null && this.serverThread.IsAlive)
            {
                this.serverThread.Join(TimeSpan.FromSeconds(5));
            }
        }

        private void ServerLoop(CancellationToken ct)
        {
            try
            {
                TcpClient? client = this.listener.AcceptTcpClient();
                if (ct.IsCancellationRequested)
                {
                    client.Close();
                    return;
                }

                using var session = new MockSmtpSession(client);
                if (this.implicitTlsCert != null)
                {
                    session.UpgradeToSsl(this.implicitTlsCert);
                }

                this.handler(session);
            }
            catch (SocketException)
            {
                // Listener was stopped.
            }
            catch (IOException)
            {
                // Client disconnected abruptly.
            }
            catch (AuthenticationException)
            {
                // TLS handshake failed (e.g. cert rejected by client).
            }
        }

        /// <summary>
        ///     Disposes the server, stopping the listener and waiting for the
        ///     server thread to finish.
        /// </summary>
        public void Dispose()
        {
            if (this.disposed)
            {
                return;
            }

            this.disposed = true;
            this.cts?.Cancel();
            this.listener.Stop();

            if (this.serverThread != null && this.serverThread.IsAlive)
            {
                this.serverThread.Join(TimeSpan.FromSeconds(5));
            }

            this.cts?.Dispose();
        }
    }

    /// <summary>
    ///     A single SMTP session on a <see cref="MockSmtpServer"/>. Provides
    ///     line-based reading and writing, plus data reading with dot-unstuffing.
    ///     Supports TLS upgrade via <see cref="UpgradeToSsl"/>.
    /// </summary>
    internal sealed class MockSmtpSession : IDisposable
    {
        private const int ReadBufferSize = 4096;

        private readonly TcpClient client;
        private Stream stream;
        private readonly byte[] readBuffer = new byte[ReadBufferSize];
        private readonly MemoryStream lineBuffer = new MemoryStream();
        private readonly List<byte[]> receivedMessages = new List<byte[]>();

        private int readBufferPos;
        private int readBufferCount;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MockSmtpSession"/> class.
        /// </summary>
        public MockSmtpSession(TcpClient client)
        {
            this.client = client;
            this.stream = client.GetStream();
            this.stream.ReadTimeout = 10000;
            this.stream.WriteTimeout = 10000;
        }

        /// <summary>
        ///     Gets a value indicating whether the session is encrypted (TLS).
        /// </summary>
        public bool IsEncrypted { get; private set; }

        /// <summary>
        ///     Gets the raw message data payloads received via DATA commands.
        /// </summary>
        public IReadOnlyList<byte[]> ReceivedMessages => this.receivedMessages;

        /// <summary>
        ///     Upgrades the current connection to TLS, authenticating as the
        ///     server with the specified certificate. Called after sending the
        ///     "220 Ready to start TLS" response (STARTTLS) or immediately
        ///     after accept (implicit TLS).
        /// </summary>
        public void UpgradeToSsl(X509Certificate2 certificate)
        {
            if (certificate == null)
            {
                throw new ArgumentNullException(nameof(certificate));
            }

            var sslStream = new SslStream(this.stream, false);
            sslStream.AuthenticateAsServer(certificate, false, SslProtocols.Tls12, false);
            this.stream = sslStream;
            this.IsEncrypted = true;

            // Discard any buffered plaintext bytes.
            this.readBufferPos = 0;
            this.readBufferCount = 0;
        }

        /// <summary>
        ///     Sends a response line (CRLF-terminated) to the client.
        /// </summary>
        public void SendLine(string line)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(line + "\r\n");
            this.stream.Write(bytes, 0, bytes.Length);
        }

        /// <summary>
        ///     Reads one command line from the client (without the trailing CRLF).
        /// </summary>
        /// <returns>The line, or null if the connection was closed.</returns>
        public string? ReadLine()
        {
            this.lineBuffer.SetLength(0);

            while (true)
            {
                if (this.readBufferPos >= this.readBufferCount)
                {
                    int read = this.stream.Read(this.readBuffer, 0, this.readBuffer.Length);
                    if (read == 0)
                    {
                        if (this.lineBuffer.Length > 0)
                        {
                            return Encoding.ASCII.GetString(this.lineBuffer.ToArray());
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
                            return Encoding.ASCII.GetString(data, 0, data.Length - 1);
                        }

                        return Encoding.ASCII.GetString(data);
                    }

                    this.lineBuffer.WriteByte(b);
                }
            }
        }

        /// <summary>
        ///     Reads message data until the CRLF.CRLF terminator, applying
        ///     dot-unstuffing. The received data is recorded in
        ///     <see cref="ReceivedMessages"/>.
        /// </summary>
        /// <returns>The raw message bytes (after dot-unstuffing).</returns>
        public byte[] ReadData()
        {
            using var ms = new MemoryStream();

            while (true)
            {
                string? line = this.ReadLine();
                if (line == null)
                {
                    break;
                }

                if (line == ".")
                {
                    break;
                }

                // Dot-unstuffing: remove the first dot from lines starting with '.'.
                string content = line;
                if (content.Length > 0 && content[0] == '.')
                {
                    content = content.Substring(1);
                }

                byte[] lineBytes = Encoding.ASCII.GetBytes(content + "\r\n");
                ms.Write(lineBytes, 0, lineBytes.Length);
            }

            byte[] data = ms.ToArray();
            this.receivedMessages.Add(data);
            return data;
        }

        /// <summary>
        ///     Disposes the session.
        /// </summary>
        public void Dispose()
        {
            this.lineBuffer.Dispose();
            this.stream.Dispose();
            this.client.Close();
        }
    }
}