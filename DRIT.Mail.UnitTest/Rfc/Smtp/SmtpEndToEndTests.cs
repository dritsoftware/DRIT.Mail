namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.IO;
    using System.Threading;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpEndToEndTests
    {
        [TestMethod]
        public void EndToEnd_SendMessage_ServerReceivesValidMime()
        {
            byte[]? receivedData = null;

            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                string? ehlo = session.ReadLine();
                Assert.IsTrue(ehlo!.StartsWith("EHLO "), "Expected EHLO, got: " + ehlo);
                session.SendLine("250-mock.example.com");
                session.SendLine("250-PIPELINING");
                session.SendLine("250 SIZE 10485760");

                string? mailFrom = session.ReadLine();
                Assert.IsTrue(mailFrom!.StartsWith("MAIL FROM:"), "Expected MAIL FROM, got: " + mailFrom);
                session.SendLine("250 2.1.0 OK");

                string? rcptTo = session.ReadLine();
                Assert.IsTrue(rcptTo!.StartsWith("RCPT TO:"), "Expected RCPT TO, got: " + rcptTo);
                session.SendLine("250 2.1.5 OK");

                string? data = session.ReadLine();
                Assert.AreEqual("DATA", data, "Expected DATA command.");
                session.SendLine("354 Start mail input; end with <CRLF>.<CRLF>");

                receivedData = session.ReadData();

                session.SendLine("250 2.0.0 OK: queued as ABC123");

                string? quit = session.ReadLine();
                Assert.AreEqual("QUIT", quit, "Expected QUIT command.");
                session.SendLine("221 Bye");
            });

            server.Start();

            var options = new SmtpClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                Timeout = TimeSpan.FromSeconds(10),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("End-to-End Test")
                .TextBody("Hello from the end-to-end test!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success, "Send should succeed. Response: " + result.Response);
            Assert.AreEqual(1, result.Recipients.Count);
            Assert.IsTrue(result.Recipients[0].Accepted);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();

            Assert.IsNotNull(receivedData, "Server should have received message data.");

            // Verify the received data is valid MIME by re-parsing it.
            using var ms = new MemoryStream(receivedData);
            var reader = new MimeReader(ms);
            MimeMessage receivedMessage = reader.ReadMessage();

            Assert.AreEqual("End-to-End Test", receivedMessage.Subject);
            Assert.AreEqual(
                "Hello from the end-to-end test!",
                receivedMessage.TextBody!.Trim());
        }

        [TestMethod]
        public void EndToEnd_MultipleRecipients_AllDelivered()
        {
            int rcptCount = 0;

            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");
                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250 PIPELINING");

                session.ReadLine(); // MAIL FROM
                session.SendLine("250 2.1.0 OK");

                // Read 3 RCPT TO commands.
                for (int i = 0; i < 3; i++)
                {
                    string? rcpt = session.ReadLine();
                    Assert.IsTrue(rcpt!.StartsWith("RCPT TO:"));
                    session.SendLine("250 2.1.5 OK");
                    rcptCount++;
                }

                session.ReadLine(); // DATA
                session.SendLine("354 Start mail input");
                session.ReadData();
                session.SendLine("250 2.0.0 OK queued");

                session.ReadLine(); // QUIT
                session.SendLine("221 Bye");
            });

            server.Start();

            var options = new SmtpClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                Timeout = TimeSpan.FromSeconds(10),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(
                    new MailboxAddress("r1@example.com"),
                    new MailboxAddress("r2@example.com"))
                .Cc(new MailboxAddress("r3@example.com"))
                .Subject("Multi-recipient test")
                .TextBody("Hello to all!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(3, result.Recipients.Count);
            Assert.IsTrue(result.Recipients[0].Accepted);
            Assert.IsTrue(result.Recipients[1].Accepted);
            Assert.IsTrue(result.Recipients[2].Accepted);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();

            Assert.AreEqual(3, rcptCount, "Server should have received 3 RCPT TO commands.");
        }

        [TestMethod]
        public void EndToEnd_DotStuffing_PreservedThroughWire()
        {
            byte[]? receivedData = null;

            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");
                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250 PIPELINING");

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

            var options = new SmtpClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                Timeout = TimeSpan.FromSeconds(10),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            // A message whose body contains a line starting with a dot.
            // The dot-stuffing should be applied on send and reversed by the server.
            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Dot-stuffing test")
                .TextBody(".dot line\r\nnormal line")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success, "Send should succeed. Response: " + result.Response);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();

            Assert.IsNotNull(receivedData, "Server should have received message data.");

            // Re-parse the received data and verify the body contains the dot line.
            using var ms = new MemoryStream(receivedData);
            var reader = new MimeReader(ms);
            MimeMessage receivedMessage = reader.ReadMessage();

            Assert.IsNotNull(receivedMessage.TextBody);
            Assert.IsTrue(
                receivedMessage.TextBody.Contains(".dot line"),
                "Dot-unstuffed body should contain '.dot line'. Got: " + receivedMessage.TextBody);
        }

        [TestMethod]
        public void EndToEnd_HeloFallback_WhenEhloNotSupported()
        {
            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                string? ehlo = session.ReadLine();
                Assert.IsTrue(ehlo!.StartsWith("EHLO "));

                // Server doesn't understand EHLO.
                session.SendLine("500 Command not recognized");

                string? helo = session.ReadLine();
                Assert.IsTrue(helo!.StartsWith("HELO "));

                session.SendLine("250 mock.example.com");

                session.ReadLine(); // MAIL FROM
                session.SendLine("250 2.1.0 OK");

                session.ReadLine(); // RCPT TO
                session.SendLine("250 2.1.5 OK");

                session.ReadLine(); // DATA
                session.SendLine("354 Start mail input");
                session.ReadData();
                session.SendLine("250 2.0.0 OK queued");

                session.ReadLine(); // QUIT
                session.SendLine("221 Bye");
            });

            server.Start();

            var options = new SmtpClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                Timeout = TimeSpan.FromSeconds(10),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            Assert.IsFalse(client.Capabilities.SupportsPipelining, "HELO fallback should yield no capabilities.");

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("HELO fallback test")
                .TextBody("Hello")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success, "Send should succeed after HELO fallback.");

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();
        }

        [TestMethod]
        public void EndToEnd_MailFromRejected_ReturnsFailure()
        {
            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");
                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250 PIPELINING");

                session.ReadLine(); // MAIL FROM
                session.SendLine("550 5.1.7 Sender address rejected");

                // Client should send RSET or just QUIT after failure.
                // Read remaining commands until QUIT.
                string? line;
                do
                {
                    line = session.ReadLine();
                }
                while (line != null && line != "QUIT");

                session.SendLine("221 Bye");
            });

            server.Start();

            var options = new SmtpClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                UsePipelining = false,
                Timeout = TimeSpan.FromSeconds(10),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("bad-sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Rejected test")
                .TextBody("Hello")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsFalse(result.Success);
            Assert.AreEqual(550, result.Response!.Code);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();
        }
    }
}