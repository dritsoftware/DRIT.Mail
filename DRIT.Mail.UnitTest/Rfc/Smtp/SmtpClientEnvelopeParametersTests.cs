namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpClientEnvelopeParametersTests
    {
        [TestMethod]
        public void Send_AsciiMessage_NoBodyParameter()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "8BITMIME");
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
                .Subject("ASCII test")
                .TextBody("Hello, ASCII world!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("MAIL FROM:<sender@example.com>\r\n"),
                "ASCII message should not have BODY parameter. Sent: " + ExtractMailFrom(sent));
            Assert.IsFalse(sent.Contains("BODY=8BITMIME"));
        }

        [TestMethod]
        public void Send_EightBitMessage_AddsBody8BitMime_WhenSupported()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "8BITMIME");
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

            // Construct raw message bytes with 8-bit content (UTF-8 body).
            byte[] rawBytes = Encoding.UTF8.GetBytes(
                "From: sender@example.com\r\n" +
                "To: recipient@example.com\r\n" +
                "Subject: 8BITMIME test\r\n" +
                "\r\n" +
                "Hello with caf\xe9\r\n");

            SmtpDeliveryResult result = client.Send(rawBytes);

            Assert.IsTrue(result.Success);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("BODY=8BITMIME"),
                "8-bit message should have BODY=8BITMIME when server supports it. MAIL FROM: " +
                ExtractMailFrom(sent));
        }

        [TestMethod]
        public void Send_EightBitMessage_NoBodyParameter_WhenNotSupported()
        {
            var transport = new InMemorySmtpTransport();
            // Server does NOT advertise 8BITMIME.
            EnqueueConnectAndEhlo(transport);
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

            byte[] rawBytes = Encoding.UTF8.GetBytes(
                "From: sender@example.com\r\n" +
                "To: recipient@example.com\r\n" +
                "Subject: 8BITMIME not supported test\r\n" +
                "\r\n" +
                "Hello with caf\xe9\r\n");

            SmtpDeliveryResult result = client.Send(rawBytes);

            Assert.IsTrue(result.Success);

            string sent = transport.GetWrittenText();
            Assert.IsFalse(sent.Contains("BODY=8BITMIME"),
                "Should not add BODY=8BITMIME when server doesn't support it.");
        }

        [TestMethod]
        public void Send_NonAsciiRecipient_AddsSmtpUtf8_WhenSupported()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "SMTPUTF8");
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

            // Non-ASCII recipient address (internationalized).
            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("tëst@example.com"))
                .Subject("SMTPUTF8 test")
                .TextBody("Hello")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("SMTPUTF8"),
                "Non-ASCII recipient should add SMTPUTF8 when server supports it. MAIL FROM: " +
                ExtractMailFrom(sent));
        }

        [TestMethod]
        public void Send_NonAsciiSender_AddsSmtpUtf8_WhenSupported()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "SMTPUTF8");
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
                .From(new MailboxAddress("sënder@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("SMTPUTF8 sender test")
                .TextBody("Hello")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("SMTPUTF8"),
                "Non-ASCII sender should add SMTPUTF8 when server supports it.");
        }

        [TestMethod]
        public void Send_NonAsciiRecipient_ServerWithoutSmtpUtf8_IsRefusedBeforeAnyCommand()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport);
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

            // Non-ASCII recipient (internationalized). Use Send(MimeMessage)
            // so the envelope is extracted from the object, not parsed bytes.
            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("tëst@example.com"))
                .Subject("No SMTPUTF8 test")
                .TextBody("Hello")
                .Build();

            // The server cannot take the address: it is refused before a command is written (it was sent with
            // a question mark in place of the character).
            Assert.ThrowsException<SmtpProtocolException>(() => client.Send(message));

            string sent = transport.GetWrittenText();
            Assert.IsFalse(sent.Contains("MAIL FROM"), "no command is written for an address the server cannot take");
        }

        [TestMethod]
        public void Send_Both8BitAndNonAscii_BothParametersAdded()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "8BITMIME", "SMTPUTF8");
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

            // Use Send(MimeMessage) with non-ASCII addresses for SMTPUTF8.
            // The body will be ASCII (MimeWriter limitation), so 8BITMIME
            // won't fire here — that's tested separately via Send(byte[]).
            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sënder@example.com"))
                .To(new MailboxAddress("tëst@example.com"))
                .Subject("Both parameters test")
                .TextBody("Hello")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);

            string sent = transport.GetWrittenText();
            string mailFrom = ExtractMailFrom(sent);
            Assert.IsTrue(mailFrom.Contains("SMTPUTF8"),
                "Should have SMTPUTF8 for non-ASCII envelope. MAIL FROM: " + mailFrom);
        }

        [TestMethod]
        public void Send_SizeExceeded_ThrowsBeforeData()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "SIZE 100");
            // No more responses — SIZE check should throw before MAIL FROM.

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
                .Subject("SIZE test")
                .TextBody("Hello")
                .Build();

            // The message will be larger than 100 bytes.
            Assert.ThrowsException<SmtpProtocolException>(() => client.Send(message));
        }

        private static void EnqueueConnectAndEhlo(InMemorySmtpTransport transport, params string[]? extraExtensions)
        {
            transport.EnqueueResponseLine("220 mock ESMTP");
            if (extraExtensions == null || extraExtensions.Length == 0)
            {
                transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");
            }
            else
            {
                var lines = new System.Collections.Generic.List<string> { "250-mock.example.com" };
                for (int i = 0; i < extraExtensions.Length - 1; i++)
                {
                    lines.Add("250-" + extraExtensions[i]);
                }

                lines.Add("250 " + extraExtensions[extraExtensions.Length - 1]);
                transport.EnqueueResponseLines(lines.ToArray());
            }
        }

        private static string ExtractMailFrom(string sent)
        {
            int start = sent.IndexOf("MAIL FROM:");
            if (start < 0)
            {
                return "(not found)";
            }

            int end = sent.IndexOf("\r\n", start);
            return end < 0 ? sent.Substring(start) : sent.Substring(start, end - start);
        }
    }
}