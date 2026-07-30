namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpClientBatchTests
    {
        [TestMethod]
        public void SendBatch_SendsAllMessagesOverOneConnection()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = false, // Sequential for predictable response counts
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            // Enqueue responses for 3 messages (sequential mode: 4 responses each).
            for (int i = 0; i < 3; i++)
            {
                transport.EnqueueResponseLine("250 2.1.0 OK"); // MAIL FROM
                transport.EnqueueResponseLine("250 2.1.5 OK"); // RCPT TO
                transport.EnqueueResponseLine("354 Start mail input"); // DATA
                transport.EnqueueResponseLine("250 2.0.0 OK queued"); // Final
            }

            var messages = new List<MimeMessage>();
            for (int i = 0; i < 3; i++)
            {
                messages.Add(new MimeMessageBuilder()
                    .From(new MailboxAddress("sender@example.com"))
                    .To(new MailboxAddress($"recipient{i}@example.com"))
                    .Subject($"Batch test {i}")
                    .TextBody($"Message {i}")
                    .Build());
            }

            SmtpBatchResult result = client.Send(messages);

            Assert.AreEqual(3, result.Total);
            Assert.AreEqual(3, result.Succeeded);
            Assert.AreEqual(0, result.Failed);
            Assert.IsFalse(result.Aborted);

            // Verify each message was sent to the correct recipient.
            Assert.AreEqual("recipient0@example.com", result.Results[0].Recipients[0].Address);
            Assert.AreEqual("recipient1@example.com", result.Results[1].Recipients[0].Address);
            Assert.AreEqual("recipient2@example.com", result.Results[2].Recipients[0].Address);
        }

        [TestMethod]
        public void SendBatch_ContinuesAfterMessageFailure()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, null);

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = false,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            // Message 1: success
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            // Message 2: MAIL FROM rejected
            transport.EnqueueResponseLine("550 5.1.7 Sender rejected");

            // Message 3: success
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            var messages = new List<MimeMessage>
            {
                CreateMessage("msg1"),
                CreateMessage("msg2"),
                CreateMessage("msg3"),
            };

            SmtpBatchResult result = client.Send(messages);

            Assert.AreEqual(3, result.Total);
            Assert.AreEqual(2, result.Succeeded);
            Assert.AreEqual(1, result.Failed);
            Assert.IsFalse(result.Aborted);

            Assert.IsTrue(result.Results[0].Success);
            Assert.IsFalse(result.Results[1].Success);
            Assert.IsTrue(result.Results[2].Success);
        }

        [TestMethod]
        public void SendBatch_ContinuesAfterAllRecipientsRejected()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, null);

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = false,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            // Message 1: all recipients rejected
            transport.EnqueueResponseLine("250 2.1.0 OK"); // MAIL FROM
            transport.EnqueueResponseLine("550 5.1.1 No such user"); // RCPT TO
            transport.EnqueueResponseLine("250 2.0.0 OK"); // RSET

            // Message 2: success
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            var messages = new List<MimeMessage>
            {
                CreateMessage("msg1"),
                CreateMessage("msg2"),
            };

            SmtpBatchResult result = client.Send(messages);

            Assert.AreEqual(2, result.Total);
            Assert.AreEqual(1, result.Succeeded);
            Assert.AreEqual(1, result.Failed);
            Assert.IsFalse(result.Aborted);
        }

        [TestMethod]
        public void SendBatch_AbortsOn421Response()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, null);

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = false,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            // Message 1: success
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            // Message 2: 421 (service not available) on MAIL FROM
            transport.EnqueueResponseLine("421 4.7.0 Service not available");

            // Message 3 should never be attempted.
            var messages = new List<MimeMessage>
            {
                CreateMessage("msg1"),
                CreateMessage("msg2"),
                CreateMessage("msg3"),
            };

            SmtpBatchResult result = client.Send(messages);

            Assert.AreEqual(2, result.Total); // Only 2 messages processed
            Assert.AreEqual(1, result.Succeeded);
            Assert.AreEqual(1, result.Failed);
            Assert.IsTrue(result.Aborted);
            Assert.IsFalse(client.IsConnected, "Client should be disconnected after 421 abort.");
        }

        [TestMethod]
        public void SendBatch_AbortsOnTransportError()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, null);

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = false,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            // Message 1: success
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            // Message 2: no responses queued → ReadLine returns null →
            // SmtpProtocolException → transport.IsConnected becomes false → abort.

            var messages = new List<MimeMessage>
            {
                CreateMessage("msg1"),
                CreateMessage("msg2"),
                CreateMessage("msg3"),
            };

            SmtpBatchResult result = client.Send(messages);

            Assert.IsTrue(result.Aborted, "Batch should abort after transport error.");
            Assert.AreEqual(2, result.Total, "Only 2 messages should have been processed.");
            Assert.AreEqual(1, result.Succeeded);
            Assert.AreEqual(1, result.Failed);
            Assert.IsFalse(client.IsConnected, "Client should be disconnected after abort.");
        }

        [TestMethod]
        public void SendBatch_EmptyBatch_ReturnsEmpty()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, null);

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            SmtpBatchResult result = client.Send(new List<MimeMessage>());

            Assert.AreEqual(0, result.Total);
            Assert.AreEqual(0, result.Succeeded);
            Assert.AreEqual(0, result.Failed);
            Assert.IsFalse(result.Aborted);
        }

        [TestMethod]
        public void SendBatch_NullMessage_RecordsFailureAndContinues()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, null);

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = false,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            // Message 1: success
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            // Message 3: success
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            var messages = new List<MimeMessage>
            {
                CreateMessage("msg1"),
                null!,
                CreateMessage("msg3"),
            };

            SmtpBatchResult result = client.Send(messages);

            Assert.AreEqual(3, result.Total);
            Assert.AreEqual(2, result.Succeeded);
            Assert.AreEqual(1, result.Failed);
            Assert.IsFalse(result.Aborted);
            Assert.IsNull(result.Results[1].Response);
        }

        [TestMethod]
        public void SendBatch_PreCheckFailure_RecordsFailureAndContinues()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, null);

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = false,
                MaxRecipientsPerMessage = 1,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            // Message 2: success
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            // Message 1 has 2 recipients (exceeds MaxRecipientsPerMessage=1)
            var messages = new List<MimeMessage>
            {
                new MimeMessageBuilder()
                    .From(new MailboxAddress("sender@example.com"))
                    .To(
                        new MailboxAddress("r1@example.com"),
                        new MailboxAddress("r2@example.com"))
                    .Subject("Too many recipients")
                    .TextBody("Hello!")
                    .Build(),
                CreateMessage("msg2"),
            };

            SmtpBatchResult result = client.Send(messages);

            Assert.AreEqual(2, result.Total);
            Assert.AreEqual(1, result.Succeeded);
            Assert.AreEqual(1, result.Failed);
            Assert.IsFalse(result.Aborted, "Pre-check failure should not abort the batch.");
        }

        [TestMethod]
        public void SendBatch_Throws_WhenNotConnectedAndAutoConnectFalse()
        {
            var transport = new InMemorySmtpTransport();
            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
            };
            using var client = new SmtpClient(options, transport);

            Assert.ThrowsException<InvalidOperationException>(() =>
                client.Send(new[] { CreateMessage("msg1") }));
        }

        [TestMethod]
        public void SendBatch_Throws_WhenNullMessages()
        {
            var transport = new InMemorySmtpTransport();
            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
            };
            using var client = new SmtpClient(options, transport);

            Assert.ThrowsException<ArgumentNullException>(() =>
                client.Send((IEnumerable<MimeMessage>)null!));
        }

        [TestMethod]
        public void SendBatch_Throws_WhenDisposed()
        {
            var transport = new InMemorySmtpTransport();
            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
            };
            var client = new SmtpClient(options, transport);
            client.Dispose();

            Assert.ThrowsException<ObjectDisposedException>(() =>
                client.Send(new[] { CreateMessage("msg1") }));
        }

        private static MimeMessage CreateMessage(string subject)
        {
            return new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject(subject)
                .TextBody("Hello!")
                .Build();
        }

        private static void EnqueueConnectAndEhlo(InMemorySmtpTransport transport, string? extraExtension)
        {
            transport.EnqueueResponseLine("220 mock ESMTP");
            if (extraExtension != null)
            {
                transport.EnqueueResponseLines("250-mock.example.com", "250 " + extraExtension);
            }
            else
            {
                transport.EnqueueResponseLines("250-mock.example.com", "250 OK");
            }
        }
    }
}