namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MailFileSendTests
    {
        [TestMethod]
        public void Send_MapiMessage_ConvertsAndSends()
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
                UsePipelining = false,
                Timeout = TimeSpan.FromSeconds(10),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            // Create a MapiMessage.
            var mapiMessage = new MapiEmailMessage();
            mapiMessage.Subject = "MapiMessage send test";
            mapiMessage.SenderName = "Sender";
            mapiMessage.SenderEmailAddress = "sender@example.com";
            mapiMessage.Body = "Hello from MapiMessage!";
            mapiMessage.Recipients.Add(new MapiRecipient
            {
                DisplayName = "Recipient",
                EmailAddress = "recipient@example.com",
                RecipientType = 1,
            });

            SmtpDeliveryResult result = MailFile.Send(client, mapiMessage);

            Assert.IsTrue(result.Success, "Send should succeed. Response: " + result.Response);

            client.Disconnect();
            server.WaitForCompletion();
            server.Dispose();

            Assert.IsNotNull(receivedData, "Server should have received message data.");

            // Verify the received data is valid MIME.
            using var ms = new MemoryStream(receivedData);
            var reader = new MimeReader(ms);
            MimeMessage receivedMessage = reader.ReadMessage();

            Assert.AreEqual("MapiMessage send test", receivedMessage.Subject);
        }

        [TestMethod]
        public void Send_MapiMessage_NullSmtp_Throws()
        {
            var message = new MapiEmailMessage();
            Assert.ThrowsException<ArgumentNullException>(() => MailFile.Send(null!, message));
        }

        [TestMethod]
        public void Send_MapiMessage_NullMessage_Throws()
        {
            var options = new SmtpClientOptions("mock.example.com", 25) { AutoConnect = false };
            using var client = new SmtpClient(options);
            Assert.ThrowsException<ArgumentNullException>(() => MailFile.Send(client, null!));
        }

        [TestMethod]
        public void Send_MapiMessage_WithDkimSigner_SendsSigned()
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

            using var rsa = System.Security.Cryptography.RSA.Create(2048);
            var signer = new DRIT.Mail.Rfc.Dkim.DkimSigner(
                new DRIT.Mail.Rfc.Dkim.DkimSignerOptions
                {
                    Domain = "example.com",
                    Selector = "selector1",
                    PrivateKey = rsa,
                    SignedHeaders = new[] { "From", "To", "Subject" },
                });

            var mapiMessage = new MapiEmailMessage();
            mapiMessage.Subject = "MapiMessage DKIM test";
            mapiMessage.SenderName = "Sender";
            mapiMessage.SenderEmailAddress = "sender@example.com";
            mapiMessage.Body = "Hello with DKIM from MapiMessage!";
            mapiMessage.Recipients.Add(new MapiRecipient
            {
                DisplayName = "Recipient",
                EmailAddress = "recipient@example.com",
                RecipientType = 1,
            });

            SmtpDeliveryResult result = MailFile.Send(client, mapiMessage, signer);

            Assert.IsTrue(result.Success);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("DKIM-Signature:"),
                "Sent data should contain DKIM-Signature header.");
        }
    }
}