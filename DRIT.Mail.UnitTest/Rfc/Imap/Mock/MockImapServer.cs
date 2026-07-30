namespace DRIT.Mail.Rfc.Imap.UnitTest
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
    using SystemText = System.Text.Encoding;
    using System.Threading;

    /// <summary>
    ///     A scripted mock IMAP server for end-to-end testing. Listens on a
    ///     local TCP port, accepts one connection, and runs a handler callback
    ///     that drives the session. Mirrors the <c>MockPop3Server</c> pattern.
    /// </summary>
    internal sealed class MockImapServer : IDisposable
    {
        private readonly TcpListener listener;
        private readonly Action<MockImapSession> handler;
        private readonly X509Certificate2? implicitTlsCert;
        private Thread? serverThread;
        private CancellationTokenSource? cts;
        private bool disposed;

        public MockImapServer(Action<MockImapSession> handler)
            : this(handler, null)
        {
        }

        public MockImapServer(Action<MockImapSession> handler, X509Certificate2? implicitTlsCert)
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

        public int Port { get; }

        public void Start()
        {
            this.cts = new CancellationTokenSource();
            this.serverThread = new Thread(() => this.ServerLoop(this.cts.Token))
            {
                IsBackground = true,
            };
            this.serverThread.Start();
        }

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

                using var session = new MockImapSession(client);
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
    ///     A single IMAP session on a <see cref="MockImapServer"/>. Provides
    ///     line-based reading and writing, plus literal data handling for
    ///     commands and responses.
    /// </summary>
    internal sealed class MockImapSession : IDisposable
    {
        private const int ReadBufferSize = 4096;

        private readonly TcpClient client;
        private Stream stream;
        private readonly byte[] readBuffer = new byte[ReadBufferSize];
        private readonly MemoryStream lineBuffer = new MemoryStream();
        private readonly List<string> receivedCommands = new List<string>();

        private int readBufferPos;
        private int readBufferCount;

        public MockImapSession(TcpClient client)
        {
            this.client = client;
            this.stream = client.GetStream();
            this.stream.ReadTimeout = 10000;
            this.stream.WriteTimeout = 10000;
        }

        public bool IsEncrypted { get; private set; }

        public IReadOnlyList<string> ReceivedCommands => this.receivedCommands;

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

        public void SendLine(string line)
        {
            byte[] bytes = SystemText.ASCII.GetBytes(line + "\r\n");
            this.stream.Write(bytes, 0, bytes.Length);
        }

        public void SendLines(params string[] lines)
        {
            foreach (string line in lines)
            {
                this.SendLine(line);
            }
        }

        public void SendLiteralResponse(string prefix, byte[] data, string suffix)
        {
            byte[] prefixBytes = SystemText.ASCII.GetBytes(prefix + "{" + data.Length + "}\r\n");
            this.stream.Write(prefixBytes, 0, prefixBytes.Length);
            this.stream.Write(data, 0, data.Length);
            byte[] suffixBytes = SystemText.ASCII.GetBytes(suffix + "\r\n");
            this.stream.Write(suffixBytes, 0, suffixBytes.Length);
        }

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
                            string cmd = SystemText.ASCII.GetString(this.lineBuffer.ToArray());
                            this.receivedCommands.Add(cmd);
                            return cmd;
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
                        string line;
                        if (data.Length > 0 && data[data.Length - 1] == '\r')
                        {
                            line = SystemText.ASCII.GetString(data, 0, data.Length - 1);
                        }
                        else
                        {
                            line = SystemText.ASCII.GetString(data);
                        }

                        this.receivedCommands.Add(line);
                        return line;
                    }

                    this.lineBuffer.WriteByte(b);
                }
            }
        }

        public string? ReadCommand()
        {
            string? line = this.ReadLine();
            if (line == null)
            {
                return null;
            }

            int braceIdx = line.LastIndexOf('{');
            if (braceIdx < 0)
            {
                return line;
            }

            int closeIdx = line.IndexOf('}', braceIdx);
            if (closeIdx < 0)
            {
                return line;
            }

            string numStr = line.Substring(braceIdx + 1, closeIdx - braceIdx - 1);
            if (numStr.Length > 0 && numStr[numStr.Length - 1] == '+')
            {
                numStr = numStr.Substring(0, numStr.Length - 1);
            }

            if (!int.TryParse(numStr, out int n))
            {
                return line;
            }

            this.SendLine("+ Ready for literal data");

            byte[] literalData = this.ReadExact(n);
            string continuation = this.ReadLine() ?? string.Empty;

            string literalText = SystemText.UTF8.GetString(literalData);
            return line.Substring(0, braceIdx) + literalText + continuation;
        }

        public byte[] ReadExact(int count)
        {
            var result = new byte[count];
            int offset = 0;

            while (offset < count)
            {
                if (this.readBufferPos < this.readBufferCount)
                {
                    int available = this.readBufferCount - this.readBufferPos;
                    int toCopy = available < (count - offset) ? available : (count - offset);
                    Array.Copy(this.readBuffer, this.readBufferPos, result, offset, toCopy);
                    this.readBufferPos += toCopy;
                    offset += toCopy;
                    continue;
                }

                this.readBufferPos = 0;
                this.readBufferCount = 0;

                int read = this.stream.Read(this.readBuffer, 0, this.readBuffer.Length);
                if (read == 0)
                {
                    break;
                }

                this.readBufferCount = read;
            }

            return result;
        }

        public void Dispose()
        {
            this.lineBuffer.Dispose();
            this.stream.Dispose();
            this.client.Close();
        }
    }
}