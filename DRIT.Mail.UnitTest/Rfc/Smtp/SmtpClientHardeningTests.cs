namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpClientHardeningTests
    {
        [TestMethod]
        [Timeout(30000)]
        public void Timeout_ReadTimeout_ThrowsSmtpTimeoutException()
        {
            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                // Read EHLO but never respond — the client will time out
                // waiting for the EHLO response.
                session.ReadLine(); // EHLO
                Thread.Sleep(15000); // Hold the connection open without responding
            });

            server.Start();

            var options = new SmtpClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                Timeout = TimeSpan.FromSeconds(3),
            };
            using var client = new SmtpClient(options);

            Assert.ThrowsException<SmtpTimeoutException>(() => client.Connect());

            server.WaitForCompletion();
            server.Dispose();
        }

        [TestMethod]
        [Timeout(30000)]
        public void Timeout_ConnectTimeout_ThrowsSmtpTimeoutException()
        {
            // Use a non-routable address to force a connect timeout.
            // 192.0.2.1 is TEST-NET-1 (RFC 5737), guaranteed to be unreachable.
            var options = new SmtpClientOptions("192.0.2.1", 25)
            {
                AutoConnect = false,
                Timeout = TimeSpan.FromSeconds(2),
            };
            using var client = new SmtpClient(options);

            Assert.ThrowsException<SmtpTimeoutException>(() => client.Connect());
        }

        [TestMethod]
        public void EnhancedStatusCode_SurfacedInDeliveryResult()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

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
                .Subject("Enhanced status code test")
                .TextBody("Hello")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);
            Assert.AreEqual("2.0.0", result.EnhancedStatusCode);
        }

        [TestMethod]
        public void EnhancedStatusCode_Null_WhenServerDoesNotProvideOne()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");
            transport.EnqueueResponseLine("250 OK");
            transport.EnqueueResponseLine("250 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 OK queued");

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
                .Subject("No enhanced status code test")
                .TextBody("Hello")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);
            Assert.IsNull(result.EnhancedStatusCode);
        }

        [TestMethod]
        [Timeout(120000)]
        public void Stress_1000MessageBatch()
        {
            int messageCount = 0;

            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250 PIPELINING");

                for (int i = 0; i < 1000; i++)
                {
                    session.ReadLine(); // MAIL FROM
                    session.SendLine("250 2.1.0 OK");
                    session.ReadLine(); // RCPT TO
                    session.SendLine("250 2.1.5 OK");
                    session.ReadLine(); // DATA
                    session.SendLine("354 Start mail input");
                    session.ReadData();
                    session.SendLine("250 2.0.0 OK queued");
                    messageCount++;
                }

                session.ReadLine(); // QUIT
                session.SendLine("221 Bye");
            });

            server.Start();

            var options = new SmtpClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = true,
                Timeout = TimeSpan.FromSeconds(60),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            var messages = new List<MimeMessage>(1000);
            for (int i = 0; i < 1000; i++)
            {
                messages.Add(new MimeMessageBuilder()
                    .From(new MailboxAddress("sender@example.com"))
                    .To(new MailboxAddress($"recipient{i}@example.com"))
                    .Subject($"Stress message {i}")
                    .TextBody($"Hello {i}")
                    .Build());
            }

            SmtpBatchResult result = client.Send(messages);

            Assert.AreEqual(1000, result.Total);
            Assert.AreEqual(1000, result.Succeeded);
            Assert.AreEqual(0, result.Failed);
            Assert.IsFalse(result.Aborted);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();

            Assert.AreEqual(1000, messageCount, "Server should have received 1000 messages.");
        }

        [TestMethod]
        [Timeout(60000)]
        public void Stress_LargeAttachment_10MB()
        {
            byte[]? receivedData = null;

            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250-PIPELINING");
                session.SendLine("250 SIZE 20971520"); // 20 MB limit

                session.ReadLine(); // MAIL FROM
                session.SendLine("250 2.1.0 OK");
                session.ReadLine(); // RCPT TO
                session.SendLine("250 2.1.5 OK");
                session.ReadLine(); // DATA
                session.SendLine("354 Start mail input");
                receivedData = session.ReadData();
                session.SendLine("250 2.0.0 OK queued");

                session.ReadLine(); // QUIT
                session.SendLine("221 Bye");
            });

            server.Start();

            // Create a 10 MB attachment.
            byte[] attachmentData = new byte[10 * 1024 * 1024];
            for (int i = 0; i < attachmentData.Length; i++)
            {
                attachmentData[i] = (byte)(i % 256);
            }

            var options = new SmtpClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = false,
                Timeout = TimeSpan.FromSeconds(30),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("10MB attachment test")
                .TextBody("See attached")
                .Attachment("large.bin", attachmentData, null)
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success, "Send should succeed. Response: " + result.Response);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();

            Assert.IsNotNull(receivedData, "Server should have received message data.");
            Assert.IsTrue(receivedData.Length > 10 * 1024 * 1024,
                "Received data should be at least 10 MB (attachment + headers). Got: " + receivedData.Length);
        }

        [TestMethod]
        public void Stress_SizeExceeded_ThrowsBeforeData()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250-PIPELINING", "250 SIZE 100");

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
                .Subject("SIZE exceeded test")
                .TextBody("This message is larger than 100 bytes when serialized.")
                .Build();

            SmtpProtocolException ex = Assert.ThrowsException<SmtpProtocolException>(() => client.Send(message));
            Assert.IsTrue(ex.Message.Contains("exceeds server maximum"),
                "Exception message should mention SIZE. Got: " + ex.Message);
        }
    }
}