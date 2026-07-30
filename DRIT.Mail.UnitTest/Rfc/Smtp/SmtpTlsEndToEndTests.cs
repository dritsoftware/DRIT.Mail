namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Security.Cryptography.X509Certificates;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpTlsEndToEndTests
    {
        private static X509Certificate2? serverCert;

        [ClassInitialize]
        public static void ClassInitialize(TestContext context)
        {
            byte[] pfxBytes = TestCertificate.GetPfxBytes();
            serverCert = new X509Certificate2(
                pfxBytes,
                TestCertificate.Password,
                X509KeyStorageFlags.Exportable);
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            serverCert?.Dispose();
        }

        [TestMethod]
        public void EndToEnd_StartTls_RealHandshake()
        {
            byte[]? receivedData = null;

            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                string? ehlo = session.ReadLine();
                Assert.IsTrue(ehlo!.StartsWith("EHLO "));
                session.SendLine("250-mock.example.com");
                session.SendLine("250-STARTTLS");
                session.SendLine("250 PIPELINING");

                string? startTls = session.ReadLine();
                Assert.AreEqual("STARTTLS", startTls);
                session.SendLine("220 2.0.0 Ready to start TLS");

                // Upgrade to TLS.
                session.UpgradeToSsl(serverCert!);

                // Re-EHLO over TLS.
                string? reEhlo = session.ReadLine();
                Assert.IsTrue(reEhlo!.StartsWith("EHLO "));
                session.SendLine("250-mock.example.com");
                session.SendLine("250-PIPELINING");
                session.SendLine("250 AUTH PLAIN LOGIN");

                string? mailFrom = session.ReadLine();
                Assert.IsTrue(mailFrom!.StartsWith("MAIL FROM:"));
                session.SendLine("250 2.1.0 OK");

                string? rcptTo = session.ReadLine();
                Assert.IsTrue(rcptTo!.StartsWith("RCPT TO:"));
                session.SendLine("250 2.1.5 OK");

                string? data = session.ReadLine();
                Assert.AreEqual("DATA", data);
                session.SendLine("354 Start mail input");

                receivedData = session.ReadData();

                session.SendLine("250 2.0.0 OK queued");

                string? quit = session.ReadLine();
                Assert.AreEqual("QUIT", quit);
                session.SendLine("221 Bye");
            });

            server.Start();

            var options = new SmtpClientOptions("localhost", server.Port)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.StartTls,
                CertificateValidationCallback = SmtpCertificateValidation.AcceptAll,
                Timeout = TimeSpan.FromSeconds(15),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            Assert.IsTrue(client.IsEncrypted, "Client should be encrypted after STARTTLS.");

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("TLS test")
                .TextBody("Encrypted hello!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success, "Send should succeed over TLS. Response: " + result.Response);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();

            Assert.IsNotNull(receivedData, "Server should have received message data.");

            // Verify the received data is valid MIME.
            using var ms = new MemoryStream(receivedData);
            var reader = new MimeReader(ms);
            MimeMessage receivedMessage = reader.ReadMessage();

            Assert.AreEqual("TLS test", receivedMessage.Subject);
        }

        [TestMethod]
        public void EndToEnd_ImplicitTls_RealHandshake()
        {
            byte[]? receivedData = null;

            using var server = new MockSmtpServer(session =>
            {
                // Connection is already TLS — send greeting over encrypted stream.
                session.SendLine("220 mock ESMTP");

                string? ehlo = session.ReadLine();
                Assert.IsTrue(ehlo!.StartsWith("EHLO "));
                session.SendLine("250-mock.example.com");
                session.SendLine("250-PIPELINING");
                session.SendLine("250 AUTH PLAIN LOGIN");

                string? mailFrom = session.ReadLine();
                Assert.IsTrue(mailFrom!.StartsWith("MAIL FROM:"));
                session.SendLine("250 2.1.0 OK");

                string? rcptTo = session.ReadLine();
                Assert.IsTrue(rcptTo!.StartsWith("RCPT TO:"));
                session.SendLine("250 2.1.5 OK");

                string? data = session.ReadLine();
                Assert.AreEqual("DATA", data);
                session.SendLine("354 Start mail input");

                receivedData = session.ReadData();

                session.SendLine("250 2.0.0 OK queued");

                string? quit = session.ReadLine();
                Assert.AreEqual("QUIT", quit);
                session.SendLine("221 Bye");
            }, serverCert);

            server.Start();

            var options = new SmtpClientOptions("localhost", server.Port)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.ImplicitTls,
                CertificateValidationCallback = SmtpCertificateValidation.AcceptAll,
                Timeout = TimeSpan.FromSeconds(15),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            Assert.IsTrue(client.IsEncrypted, "Client should be encrypted with implicit TLS.");

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Implicit TLS test")
                .TextBody("Encrypted from the start!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success, "Send should succeed over implicit TLS. Response: " + result.Response);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();

            Assert.IsNotNull(receivedData, "Server should have received message data.");

            using var ms = new MemoryStream(receivedData);
            var reader = new MimeReader(ms);
            MimeMessage receivedMessage = reader.ReadMessage();

            Assert.AreEqual("Implicit TLS test", receivedMessage.Subject);
        }

        [TestMethod]
        public void EndToEnd_StartTls_CertRejection_FailsConnection()
        {
            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250-STARTTLS");
                session.SendLine("250 PIPELINING");

                session.ReadLine(); // STARTTLS
                session.SendLine("220 2.0.0 Ready to start TLS");

                // Upgrade to TLS — the client should reject the cert.
                try
                {
                    session.UpgradeToSsl(serverCert!);
                }
                catch
                {
                    // The TLS handshake will fail because the client rejects the cert.
                    return;
                }
            });

            server.Start();

            var options = new SmtpClientOptions("localhost", server.Port)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.StartTls,
                // Use the strict validator — the self-signed cert will be rejected.
                CertificateValidationCallback = SmtpCertificateValidation.ValidateChainAndHostname,
                Timeout = TimeSpan.FromSeconds(15),
            };
            using var client = new SmtpClient(options);

            // The TLS handshake should fail because the self-signed cert is not trusted.
            Assert.ThrowsException<SmtpException>(() => client.Connect());

            server.WaitForCompletion();
            server.Dispose();
        }

        [TestMethod]
        public void EndToEnd_StartTls_CapabilitiesChangeAfterTls()
        {
            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                session.ReadLine(); // EHLO (initial)
                // Before TLS: no AUTH advertised.
                session.SendLine("250-mock.example.com");
                session.SendLine("250-STARTTLS");
                session.SendLine("250 PIPELINING");

                session.ReadLine(); // STARTTLS
                session.SendLine("220 2.0.0 Ready to start TLS");

                session.UpgradeToSsl(serverCert!);

                session.ReadLine(); // Re-EHLO
                // After TLS: AUTH is now advertised.
                session.SendLine("250-mock.example.com");
                session.SendLine("250-PIPELINING");
                session.SendLine("250 AUTH PLAIN LOGIN");

                session.ReadLine(); // QUIT
                session.SendLine("221 Bye");
            });

            server.Start();

            var options = new SmtpClientOptions("localhost", server.Port)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.StartTls,
                CertificateValidationCallback = SmtpCertificateValidation.AcceptAll,
                Timeout = TimeSpan.FromSeconds(15),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            // After re-EHLO, AUTH should be in capabilities.
            Assert.IsTrue(client.Capabilities.AuthMechanisms.Contains("PLAIN"), "AUTH PLAIN should be advertised after TLS.");
            Assert.IsTrue(client.Capabilities.AuthMechanisms.Contains("LOGIN"), "AUTH LOGIN should be advertised after TLS.");
            Assert.IsFalse(client.Capabilities.SupportsStartTls, "STARTTLS should not be re-advertised after TLS (per RFC 3207 §4.2).");

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();
        }
    }
}