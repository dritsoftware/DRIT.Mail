namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpClientTests
    {
        [TestMethod]
        public void Connect_ReadsGreetingAndSendsEhlo()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250-PIPELINING", "250 SIZE 10485760");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsTrue(client.IsConnected);
            Assert.IsTrue(client.Capabilities.SupportsPipelining);
            Assert.AreEqual(10485760L, client.Capabilities.MaxMessageSize);
            Assert.AreEqual("mock.example.com", client.Capabilities.ServerName);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("EHLO client.test\r\n"), "Expected EHLO command, got: " + sent);
        }

        [TestMethod]
        public void Connect_FallsBackToHelo_WhenEhloFails()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLine("500 Command not recognized");
            transport.EnqueueResponseLine("250 mock.example.com");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsTrue(client.IsConnected);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("EHLO client.test\r\n"), "Expected EHLO attempt.");
            Assert.IsTrue(sent.Contains("HELO client.test\r\n"), "Expected HELO fallback.");
        }

        [TestMethod]
        public void Connect_Throws_WhenGreetingIsNot220()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("421 Service not available");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
            };
            using var client = new SmtpClient(options, transport);

            Assert.ThrowsException<SmtpProtocolException>(() => client.Connect());
        }

        [TestMethod]
        public void Connect_Throws_WhenAlreadyConnected()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock", "250 PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25) { AutoConnect = false };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.ThrowsException<InvalidOperationException>(() => client.Connect());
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
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 465)
            {
                AutoConnect = false,
                SslMode = SmtpSslMode.ImplicitTls,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsTrue(client.IsConnected);
            Assert.IsTrue(client.IsEncrypted);
            Assert.IsTrue(transport.ImplicitTlsRequested);
        }

        [TestMethod]
        public void Send_SendsMessageAndReturnsSuccess()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock", "250 PIPELINING");
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Test")
                .TextBody("Hello, world!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(250, result.Response!.Code);
            Assert.AreEqual(1, result.Recipients.Count);
            Assert.IsTrue(result.Recipients[0].Accepted);
            Assert.AreEqual("recipient@example.com", result.Recipients[0].Address);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("MAIL FROM:<sender@example.com>"), "Expected MAIL FROM.");
            Assert.IsTrue(sent.Contains("RCPT TO:<recipient@example.com>"), "Expected RCPT TO.");
            Assert.IsTrue(sent.Contains("DATA\r\n"), "Expected DATA command.");
        }

        [TestMethod]
        public void Send_ReturnsFailure_WhenMailFromRejected()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock", "250 PIPELINING");
            transport.EnqueueResponseLine("550 5.1.7 Sender address rejected");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = false,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Test")
                .TextBody("Hello")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsFalse(result.Success);
            Assert.AreEqual(550, result.Response!.Code);
            Assert.AreEqual(0, result.Recipients.Count);

            // Should not have sent RCPT TO or DATA.
            string sent = transport.GetWrittenText();
            Assert.IsFalse(sent.Contains("RCPT TO"));
            Assert.IsFalse(sent.Contains("DATA"));
        }

        [TestMethod]
        public void Send_ContinuesWithAcceptedRecipients_WhenSomeRcptToFail()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock", "250 PIPELINING");
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("550 5.1.1 No such user");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("good@example.com"))
                .Cc(new MailboxAddress("bad@example.com"))
                .Subject("Test")
                .TextBody("Hello")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(2, result.Recipients.Count);
            Assert.IsTrue(result.Recipients[0].Accepted);
            Assert.IsFalse(result.Recipients[1].Accepted);
        }

        [TestMethod]
        public void Send_RsetsAndReturnsFailure_WhenAllRecipientsRejected()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock", "250 PIPELINING");
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("550 5.1.1 No such user");
            transport.EnqueueResponseLine("250 2.0.0 OK");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = false,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("bad@example.com"))
                .Subject("Test")
                .TextBody("Hello")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsFalse(result.Success);
            Assert.AreEqual(1, result.Recipients.Count);
            Assert.IsFalse(result.Recipients[0].Accepted);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("RSET"), "Expected RSET after all recipients rejected.");
            Assert.IsFalse(sent.Contains("DATA"), "Should not send DATA when all recipients rejected.");
        }

        [TestMethod]
        public void Send_RsetsAndReturnsFailure_WhenDataRejected()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock", "250 PIPELINING");
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("451 Requested action aborted");
            transport.EnqueueResponseLine("250 2.0.0 OK");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Test")
                .TextBody("Hello")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsFalse(result.Success);
            Assert.AreEqual(451, result.Response!.Code);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("RSET"), "Expected RSET after DATA rejection.");
        }

        [TestMethod]
        public void Send_Throws_WhenNoRecipients()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock", "250 PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .Subject("Test")
                .TextBody("Hello")
                .Build();

            Assert.ThrowsException<ArgumentException>(() => client.Send(message));
        }

        [TestMethod]
        public void Send_Throws_WhenTooManyRecipients()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock", "250 PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                MaxRecipientsPerMessage = 2,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(
                    new MailboxAddress("r1@example.com"),
                    new MailboxAddress("r2@example.com"),
                    new MailboxAddress("r3@example.com"))
                .Subject("Test")
                .TextBody("Hello")
                .Build();

            Assert.ThrowsException<SmtpProtocolException>(() => client.Send(message));
        }

        [TestMethod]
        public void Send_AutoConnects_WhenAutoConnectIsTrue()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock", "250 PIPELINING");
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = true,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);

            Assert.IsFalse(client.IsConnected);

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Test")
                .TextBody("Hello")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(client.IsConnected);
            Assert.IsTrue(result.Success);
        }

        [TestMethod]
        public void Send_Throws_WhenNotConnectedAndAutoConnectIsFalse()
        {
            var transport = new InMemorySmtpTransport();
            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
            };
            using var client = new SmtpClient(options, transport);

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Test")
                .TextBody("Hello")
                .Build();

            Assert.ThrowsException<InvalidOperationException>(() => client.Send(message));
        }

        [TestMethod]
        public void Disconnect_SendsQuit()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock", "250 PIPELINING");
            transport.EnqueueResponseLine("221 Bye");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();
            client.Disconnect();

            Assert.IsFalse(client.IsConnected);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("QUIT\r\n"), "Expected QUIT command.");
        }

        [TestMethod]
        public void Disconnect_WhenNotConnected_IsNoOp()
        {
            var transport = new InMemorySmtpTransport();
            var options = new SmtpClientOptions("mock.example.com", 25) { AutoConnect = false };
            using var client = new SmtpClient(options, transport);

            client.Disconnect();

            Assert.IsFalse(client.IsConnected);
            Assert.AreEqual(0, transport.WrittenChunks.Count);
        }

        [TestMethod]
        public void Noop_SendsNoop()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock", "250 PIPELINING");
            transport.EnqueueResponseLine("250 OK");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();
            client.Noop();

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("NOOP\r\n"), "Expected NOOP command.");
        }

        [TestMethod]
        public void Reset_SendsRset()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock", "250 PIPELINING");
            transport.EnqueueResponseLine("250 OK");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();
            client.Reset();

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("RSET\r\n"), "Expected RSET command.");
        }

        [TestMethod]
        public void Send_UsesBccRecipients_InEnvelope()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock", "250 PIPELINING");
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("to@example.com"))
                .Bcc(new MailboxAddress("bcc@example.com"))
                .Subject("Test")
                .TextBody("Hello")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(2, result.Recipients.Count);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("RCPT TO:<to@example.com>"));
            Assert.IsTrue(sent.Contains("RCPT TO:<bcc@example.com>"));
        }

        [TestMethod]
        public void Send_Throws_WhenMessageIsNull()
        {
            var transport = new InMemorySmtpTransport();
            var options = new SmtpClientOptions("mock.example.com", 25) { AutoConnect = false };
            using var client = new SmtpClient(options, transport);

            Assert.ThrowsException<ArgumentNullException>(() => client.Send((MimeMessage)null!));
        }

        [TestMethod]
        public void Send_Throws_WhenClientDisposed()
        {
            var transport = new InMemorySmtpTransport();
            var options = new SmtpClientOptions("mock.example.com", 25) { AutoConnect = false };
            var client = new SmtpClient(options, transport);
            client.Dispose();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Test")
                .TextBody("Hello")
                .Build();

            Assert.ThrowsException<ObjectDisposedException>(() => client.Send(message));
        }
    }
}