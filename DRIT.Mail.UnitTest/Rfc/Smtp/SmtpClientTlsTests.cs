namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Linq;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpClientTlsTests
    {
        [TestMethod]
        public void Connect_StartTls_SendsStartTlsAndUpgrades()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250-STARTTLS", "250 PIPELINING");
            transport.EnqueueResponseLine("220 2.0.0 Ready to start TLS");
            transport.EnqueueResponseLines("250-mock.example.com", "250-STARTTLS", "250-PIPELINING", "250 AUTH PLAIN LOGIN");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.StartTls,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsTrue(client.IsConnected);
            Assert.IsTrue(client.IsEncrypted);
            Assert.IsTrue(transport.UpgradeToSslCalled);
            Assert.AreEqual("mock.example.com", transport.UpgradeToSslHost);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("STARTTLS\r\n"), "Expected STARTTLS command.");
            // EHLO should appear twice: initial + re-EHLO after TLS.
            int ehloCount = CountOccurrences(sent, "EHLO client.test\r\n");
            Assert.AreEqual(2, ehloCount, "Expected EHLO to be sent twice (initial + re-EHLO).");
        }

        [TestMethod]
        public void Connect_Auto_WithStartTlsAdvertised_UpgradesToTls()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250-STARTTLS", "250 PIPELINING");
            transport.EnqueueResponseLine("220 2.0.0 Ready to start TLS");
            transport.EnqueueResponseLines("250-mock.example.com", "250-PIPELINING", "250 AUTH PLAIN LOGIN");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.Auto,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsTrue(client.IsEncrypted);
            Assert.IsTrue(transport.UpgradeToSslCalled);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("STARTTLS\r\n"), "Expected STARTTLS in Auto mode when advertised.");
        }

        [TestMethod]
        public void Connect_Auto_WithoutStartTlsAdvertised_StaysPlaintext()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.Auto,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsTrue(client.IsConnected);
            Assert.IsFalse(client.IsEncrypted);
            Assert.IsFalse(transport.UpgradeToSslCalled);

            string sent = transport.GetWrittenText();
            Assert.IsFalse(sent.Contains("STARTTLS"), "Should not send STARTTLS when not advertised.");
        }

        [TestMethod]
        public void Connect_None_NeverSendsStartTls()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250-STARTTLS", "250 PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.None,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsFalse(client.IsEncrypted);
            Assert.IsFalse(transport.UpgradeToSslCalled);

            string sent = transport.GetWrittenText();
            Assert.IsFalse(sent.Contains("STARTTLS"), "Should not send STARTTLS in None mode.");
        }

        [TestMethod]
        public void Connect_StartTls_Throws_WhenServerDoesNotAdvertiseStartTls()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.StartTls,
            };
            using var client = new SmtpClient(options, transport);

            Assert.ThrowsException<SmtpProtocolException>(() => client.Connect());
        }

        [TestMethod]
        public void Connect_StartTls_Throws_WhenServerRejectsStartTls()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250-STARTTLS", "250 PIPELINING");
            transport.EnqueueResponseLine("454 4.7.0 TLS not available");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.StartTls,
            };
            using var client = new SmtpClient(options, transport);

            Assert.ThrowsException<SmtpProtocolException>(() => client.Connect());
        }

        [TestMethod]
        public void Connect_ImplicitTls_ConnectsWithTlsFromStart()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250-PIPELINING", "250 AUTH PLAIN LOGIN");

            var options = new SmtpClientOptions("mock.example.com", 465)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.ImplicitTls,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsTrue(client.IsConnected);
            Assert.IsTrue(client.IsEncrypted);
            Assert.IsTrue(transport.ImplicitTlsRequested);
            Assert.IsFalse(transport.UpgradeToSslCalled, "Implicit TLS should not call UpgradeToSsl.");

            string sent = transport.GetWrittenText();
            Assert.IsFalse(sent.Contains("STARTTLS"), "Implicit TLS should not send STARTTLS.");
        }

        [TestMethod]
        public void Connect_RequireEncryption_Throws_WhenNotEncrypted()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.Auto,
                RequireEncryption = true,
            };
            using var client = new SmtpClient(options, transport);

            Assert.ThrowsException<SmtpProtocolException>(() => client.Connect());
        }

        [TestMethod]
        public void Connect_RequireEncryption_DoesNotThrow_WhenEncrypted()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250-STARTTLS", "250 PIPELINING");
            transport.EnqueueResponseLine("220 2.0.0 Ready to start TLS");
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.StartTls,
                RequireEncryption = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsTrue(client.IsEncrypted);
        }

        [TestMethod]
        public void Connect_StartTls_ReEhloUpdatesCapabilities()
        {
            var transport = new InMemorySmtpTransport();
            // Initial EHLO: no AUTH.
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250-STARTTLS", "250 PIPELINING");
            transport.EnqueueResponseLine("220 2.0.0 Ready to start TLS");
            // Re-EHLO: AUTH now advertised (capabilities changed after TLS).
            transport.EnqueueResponseLines("250-mock.example.com", "250-PIPELINING", "250 AUTH PLAIN LOGIN");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.StartTls,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            // After re-EHLO, AUTH should be in capabilities (it wasn't before TLS).
            Assert.IsTrue(client.Capabilities.AuthMechanisms.Contains("PLAIN"));
            Assert.IsTrue(client.Capabilities.AuthMechanisms.Contains("LOGIN"));
        }

        [TestMethod]
        public void Connect_Failure_ClosesTransport()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("421 Service not available");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);

            Assert.ThrowsException<SmtpProtocolException>(() => client.Connect());
            Assert.IsFalse(client.IsConnected);
            Assert.IsFalse(transport.IsConnected, "Transport should be closed after connect failure.");
        }

        [TestMethod]
        public void Connect_StartTlsFailure_ClosesTransport()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250-STARTTLS", "250 PIPELINING");
            transport.EnqueueResponseLine("454 4.7.0 TLS not available");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.StartTls,
            };
            using var client = new SmtpClient(options, transport);

            Assert.ThrowsException<SmtpProtocolException>(() => client.Connect());
            Assert.IsFalse(client.IsConnected);
            Assert.IsFalse(transport.IsConnected, "Transport should be closed after STARTTLS failure.");
        }

        [TestMethod]
        public void Send_OverTls_WorksAfterStartTls()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250-STARTTLS", "250 PIPELINING");
            transport.EnqueueResponseLine("220 2.0.0 Ready to start TLS");
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                SslMode = SmtpSslMode.StartTls,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("TLS test")
                .TextBody("Encrypted hello!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);
            Assert.IsTrue(client.IsEncrypted);
        }

        private static int CountOccurrences(string haystack, string needle)
        {
            int count = 0;
            int index = 0;
            while ((index = haystack.IndexOf(needle, index, StringComparison.Ordinal)) >= 0)
            {
                count++;
                index += needle.Length;
            }

            return count;
        }
    }
}