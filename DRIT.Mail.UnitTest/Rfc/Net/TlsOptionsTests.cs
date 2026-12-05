namespace DRIT.Mail.Rfc.Net.UnitTest
{
    using System;
    using System.Net;
    using System.Net.Security;
    using System.Net.Sockets;
    using System.Security.Authentication;
    using System.Security.Cryptography.X509Certificates;
    using System.Threading;

    using DRIT.Mail.Rfc.Imap;
    using DRIT.Mail.Rfc.Pop3;
    using DRIT.Mail.Rfc.Smtp;
    using DRIT.Mail.Rfc.Smtp.UnitTest;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The TLS options of the clients (SslProtocols, CheckCertificateRevocation) reach the real handshake, for implicit
    ///     TLS of SMTP, IMAP and POP3 and for STARTTLS of SMTP. The servers here accept TLS 1.2 only.
    /// </summary>
    [TestClass]
    public class TlsOptionsTests
    {
        private static X509Certificate2? certificate;

        [ClassInitialize]
        public static void ClassInitialize(TestContext context)
        {
            certificate = new X509Certificate2(TestCertificate.GetPfxBytes(), TestCertificate.Password, X509KeyStorageFlags.Exportable);
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            certificate?.Dispose();
        }

        /// <summary>Accepts one connection, makes the TLS 1.2 handshake, records the outcome and closes.</summary>
        private sealed class TlsServer : IDisposable
        {
            private readonly TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
            private readonly Thread thread;

            public TlsServer()
            {
                this.listener.Start();
                this.thread = new Thread(this.Run) { IsBackground = true };
                this.thread.Start();
            }

            public int Port => ((IPEndPoint)this.listener.LocalEndpoint).Port;

            public bool? HandshakeSucceeded { get; private set; }

            public SslProtocols Negotiated { get; private set; }

            public void Wait()
            {
                this.thread.Join(TimeSpan.FromSeconds(15));
            }

            public void Dispose()
            {
                this.listener.Stop();
            }

            private void Run()
            {
                try
                {
                    using (TcpClient client = this.listener.AcceptTcpClient())
                    using (var ssl = new SslStream(client.GetStream(), false))
                    {
                        try
                        {
                            ssl.AuthenticateAsServer(certificate!, false, SslProtocols.Tls12, false);
                            this.Negotiated = ssl.SslProtocol;
                            this.HandshakeSucceeded = true;
                        }
                        catch (Exception)
                        {
                            // refused protocol, or the client gave up before or during the handshake
                            this.HandshakeSucceeded = false;
                        }
                    }
                }
                catch (SocketException)
                {
                    // stopped
                }
            }
        }

        private static void Connect(string protocol, int port, SslProtocols protocols)
        {
            RemoteCertificateValidationCallback accept = (s, c, ch, e) => true;
            var timeout = TimeSpan.FromSeconds(10);
            try
            {
                switch (protocol)
                {
                    case "smtp":
                        using (var smtp = new SmtpClient(new SmtpClientOptions("localhost", port)
                        {
                            AutoConnect = false, SslMode = SmtpSslMode.ImplicitTls, SslProtocols = protocols,
                            CertificateValidationCallback = accept, Timeout = timeout,
                        }))
                        {
                            smtp.Connect();
                        }

                        break;
                    case "imap":
                        using (var imap = new ImapClient(new ImapClientOptions("localhost", port)
                        {
                            AutoConnect = false, AutoAuthenticate = false, SslMode = ImapSslMode.ImplicitTls, SslProtocols = protocols,
                            CertificateValidationCallback = accept, Timeout = timeout,
                        }))
                        {
                            imap.Connect();
                        }

                        break;
                    default:
                        using (var pop3 = new Pop3Client(new Pop3ClientOptions("localhost", port)
                        {
                            AutoConnect = false, AutoAuthenticate = false, SslMode = Pop3SslMode.ImplicitTls, SslProtocols = protocols,
                            CertificateValidationCallback = accept, Timeout = timeout,
                        }))
                        {
                            pop3.Connect();
                        }

                        break;
                }
            }
            catch (Exception)
            {
                // the server closes after the handshake: what counts is what the server saw
            }
        }

        [DataTestMethod]
        [DataRow("smtp")]
        [DataRow("imap")]
        [DataRow("pop3")]
        public void ImplicitTls_ProtocolTheServerSupports_IsNegotiated(string protocol)
        {
            using (var server = new TlsServer())
            {
                Connect(protocol, server.Port, SslProtocols.Tls12);
                server.Wait();

                Assert.AreEqual(true, server.HandshakeSucceeded);
                Assert.AreEqual(SslProtocols.Tls12, server.Negotiated);
            }
        }

        [DataTestMethod]
        [DataRow("smtp")]
        [DataRow("imap")]
        [DataRow("pop3")]
        public void ImplicitTls_OnlyAProtocolTheServerRefuses_HasNoHandshake(string protocol)
        {
            using (var server = new TlsServer())
            {
                Connect(protocol, server.Port, SslProtocols.Tls11);
                server.Wait();

                Assert.AreNotEqual(true, server.HandshakeSucceeded);
            }
        }

        [DataTestMethod]
        [DataRow("smtp")]
        [DataRow("imap")]
        [DataRow("pop3")]
        public void ImplicitTls_Default_LetsTheSystemChoose(string protocol)
        {
            using (var server = new TlsServer())
            {
                Connect(protocol, server.Port, SslProtocols.None);
                server.Wait();

                Assert.AreEqual(true, server.HandshakeSucceeded);
            }
        }

        [TestMethod]
        public void StartTls_OnlyAProtocolTheServerRefuses_FailsTheConnect()
        {
            using (var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");
                session.ReadLine();
                session.SendLine("250-mock.example.com");
                session.SendLine("250 STARTTLS");
                session.ReadLine();
                session.SendLine("220 2.0.0 Ready to start TLS");
                session.UpgradeToSsl(certificate!);
            }))
            {
                server.Start();
                using (var client = new SmtpClient(new SmtpClientOptions("localhost", server.Port)
                {
                    AutoConnect = false, ClientDomain = "client.test", SslMode = SmtpSslMode.StartTls,
                    SslProtocols = SslProtocols.Tls11, CertificateValidationCallback = (s, c, ch, e) => true,
                    Timeout = TimeSpan.FromSeconds(10),
                }))
                {
                    Assert.ThrowsException<SmtpException>(() => client.Connect());
                    Assert.IsFalse(client.IsEncrypted);
                }
            }
        }

        [DataTestMethod]
        [DataRow(false, X509RevocationMode.NoCheck)]
        [DataRow(true, X509RevocationMode.Online)]
        public void CheckCertificateRevocation_IsTheRevocationModeOfTheHandshake(bool check, X509RevocationMode expected)
        {
            X509RevocationMode? seen = null;
            using (var server = new MockSmtpServer(session => session.SendLine("220 mock ESMTP"), certificate))
            {
                server.Start();
                using (var client = new SmtpClient(new SmtpClientOptions("localhost", server.Port)
                {
                    AutoConnect = false, ClientDomain = "client.test", SslMode = SmtpSslMode.ImplicitTls,
                    CheckCertificateRevocation = check, Timeout = TimeSpan.FromSeconds(10),
                    CertificateValidationCallback = (s, c, chain, e) =>
                    {
                        seen = chain?.ChainPolicy.RevocationMode;
                        return true;
                    },
                }))
                {
                    try
                    {
                        client.Connect();
                    }
                    catch (SmtpException)
                    {
                        // the server only greets
                    }
                }
            }

            Assert.AreEqual(expected, seen);
        }
    }
}
