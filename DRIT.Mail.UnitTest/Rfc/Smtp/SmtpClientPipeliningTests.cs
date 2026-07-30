namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Linq;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpClientPipeliningTests
    {
        [TestMethod]
        public void Send_Pipelined_BatchesCommandsInOneWrite()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            // Enqueue responses for: MAIL FROM, RCPT TO, DATA, final
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Pipelined test")
                .TextBody("Hello!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);

            // In pipelined mode, MAIL FROM + RCPT TO + DATA are written
            // consecutively before any response is read (3 writes before
            // the first read). The message data is a 4th write.
            Assert.IsTrue(transport.MaxWritesBeforeRead >= 3,
                "Pipelined mode should batch MAIL FROM + RCPT TO + DATA (3+ consecutive writes). " +
                "MaxWritesBeforeRead was: " + transport.MaxWritesBeforeRead);
        }

        [TestMethod]
        public void Send_NonPipelined_SendsCommandsSequentially()
        {
            var transport = new InMemorySmtpTransport();
            // Server does NOT advertise PIPELINING.
            EnqueueConnectAndEhlo(transport, null);

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Sequential test")
                .TextBody("Hello!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);

            // In sequential mode, each command is followed by a read,
            // so MaxWritesBeforeRead should be 1.
            Assert.AreEqual(1, transport.MaxWritesBeforeRead,
                "Non-pipelined mode should write one command at a time.");
        }

        [TestMethod]
        public void Send_Pipelined_DisabledByOption_FallsBackToSequential()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = false, // Disabled by client option
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Test")
                .TextBody("Hello!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);

            // Should be sequential (one write per read).
            Assert.AreEqual(1, transport.MaxWritesBeforeRead,
                "Pipelining disabled by option should fall back to sequential.");
        }

        [TestMethod]
        public void Send_Pipelined_MailFromRejected_DrainsPipeline()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            // MAIL FROM rejected, then RCPT TO and DATA responses (all errors).
            transport.EnqueueResponseLine("550 5.1.7 Sender rejected");
            transport.EnqueueResponseLine("550 5.1.7 Sender rejected"); // RCPT TO
            transport.EnqueueResponseLine("503 5.5.1 Bad sequence"); // DATA

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("bad@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Test")
                .TextBody("Hello!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsFalse(result.Success);
            Assert.AreEqual(550, result.Response!.Code);
            Assert.AreEqual(0, result.Recipients.Count);
        }

        [TestMethod]
        public void Send_Pipelined_AllRecipientsRejected_RsetsAndReturnsFailure()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            transport.EnqueueResponseLine("250 2.1.0 OK"); // MAIL FROM
            transport.EnqueueResponseLine("550 5.1.1 No such user"); // RCPT TO
            transport.EnqueueResponseLine("503 5.5.1 Bad sequence"); // DATA
            transport.EnqueueResponseLine("250 2.0.0 OK"); // RSET

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("bad@example.com"))
                .Subject("Test")
                .TextBody("Hello!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsFalse(result.Success);
            Assert.AreEqual(1, result.Recipients.Count);
            Assert.IsFalse(result.Recipients[0].Accepted);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("RSET"), "Expected RSET after all recipients rejected.");
        }

        [TestMethod]
        public void Send_Pipelined_SomeRecipientsRejected_SendsToAccepted()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            transport.EnqueueResponseLine("250 2.1.0 OK"); // MAIL FROM
            transport.EnqueueResponseLine("250 2.1.5 OK"); // RCPT TO 1 (good)
            transport.EnqueueResponseLine("550 5.1.1 No such user"); // RCPT TO 2 (bad)
            transport.EnqueueResponseLine("354 Start mail input"); // DATA
            transport.EnqueueResponseLine("250 2.0.0 OK queued"); // Final

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("good@example.com"))
                .Cc(new MailboxAddress("bad@example.com"))
                .Subject("Test")
                .TextBody("Hello!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(2, result.Recipients.Count);
            Assert.IsTrue(result.Recipients[0].Accepted);
            Assert.IsFalse(result.Recipients[1].Accepted);
        }

        [TestMethod]
        public void Send_Pipelined_MultipleRecipients_AllAccepted()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            transport.EnqueueResponseLine("250 2.1.0 OK"); // MAIL FROM
            transport.EnqueueResponseLine("250 2.1.5 OK"); // RCPT TO 1
            transport.EnqueueResponseLine("250 2.1.5 OK"); // RCPT TO 2
            transport.EnqueueResponseLine("250 2.1.5 OK"); // RCPT TO 3
            transport.EnqueueResponseLine("354 Start mail input"); // DATA
            transport.EnqueueResponseLine("250 2.0.0 OK queued"); // Final

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(
                    new MailboxAddress("r1@example.com"),
                    new MailboxAddress("r2@example.com"),
                    new MailboxAddress("r3@example.com"))
                .Subject("Test")
                .TextBody("Hello!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(3, result.Recipients.Count);
            Assert.IsTrue(result.Recipients.All(r => r.Accepted));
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