namespace DRIT.Mail.Rfc.Pop3.UnitTest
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
    ///     A scripted mock POP3 server for end-to-end testing. Listens on a
    ///     local TCP port, accepts one connection, and runs a handler callback
    ///     that drives the session. Mirrors the <c>MockSmtpServer</c> pattern.
    /// </summary>
    internal sealed class MockPop3Server : IDisposable
    {
        private readonly TcpListener listener;
        private readonly Action<MockPop3Session> handler;
        private readonly X509Certificate2? implicitTlsCert;
        private Thread? serverThread;
        private CancellationTokenSource? cts;
        private bool disposed;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MockPop3Server"/> class
        ///     for plaintext or STLS sessions.
        /// </summary>
        /// <param name="handler">
        ///     A callback that drives the POP3 session.
        /// </param>
        public MockPop3Server(Action<MockPop3Session> handler)
            : this(handler, null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MockPop3Server"/> class.
        /// </summary>
        /// <param name="handler">The session handler.</param>
        /// <param name="implicitTlsCert">
        ///     If non-null, wrap the connection in TLS immediately after accept.
        /// </param>
        public MockPop3Server(Action<MockPop3Session> handler, X509Certificate2? implicitTlsCert)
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
        ///     Starts the server thread.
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

                using var session = new MockPop3Session(client);
                if (this.implicitTlsCert != null)
                {
                    session.UpgradeToSsl(this.implicitTlsCert);
                }

                this.handler(session);
            }
            catch (SocketException)
            {
            }
            catch (IOException)
            {
            }
            catch (AuthenticationException)
            {
            }
        }

        /// <summary>
        ///     Disposes the server.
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
    ///     A single POP3 session on a <see cref="MockPop3Server"/>. Provides
    ///     line-based reading and writing, plus data writing with dot-stuffing.
    /// </summary>
    internal sealed class MockPop3Session : IDisposable
    {
        private const int ReadBufferSize = 4096;

        private readonly TcpClient client;
        private Stream stream;
        private readonly byte[] readBuffer = new byte[ReadBufferSize];
        private readonly MemoryStream lineBuffer = new MemoryStream();
        private readonly List<string> receivedCommands = new List<string>();

        private int readBufferPos;
        private int readBufferCount;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MockPop3Session"/> class.
        /// </summary>
        public MockPop3Session(TcpClient client)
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
        ///     Gets the commands received from the client.
        /// </summary>
        public IReadOnlyList<string> ReceivedCommands => this.receivedCommands;

        /// <summary>
        ///     Upgrades the current connection to TLS.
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
        ///     Sends a multi-line data response with dot-stuffing.
        ///     The data is terminated with CRLF.CRLF.
        /// </summary>
        /// <param name="data">The data bytes to send (raw RFC 5322 message).</param>
        public void SendData(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            using var ms = new MemoryStream();
            bool atLineStart = true;

            for (int i = 0; i < data.Length; i++)
            {
                byte b = data[i];

                if (atLineStart && b == '.')
                {
                    ms.WriteByte((byte)'.');
                }

                ms.WriteByte(b);
                atLineStart = b == '\n';
            }

            if (data.Length == 0 || data[data.Length - 1] != '\n')
            {
                ms.WriteByte((byte)'\r');
                ms.WriteByte((byte)'\n');
            }

            byte[] terminator = { (byte)'.', (byte)'\r', (byte)'\n' };
            ms.Write(terminator, 0, 3);

            byte[] result = ms.ToArray();
            this.stream.Write(result, 0, result.Length);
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
                            string cmd = Encoding.ASCII.GetString(data, 0, data.Length - 1);
                            this.receivedCommands.Add(cmd);
                            return cmd;
                        }

                        string line = Encoding.ASCII.GetString(data);
                        this.receivedCommands.Add(line);
                        return line;
                    }

                    this.lineBuffer.WriteByte(b);
                }
            }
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