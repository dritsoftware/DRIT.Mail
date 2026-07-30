namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Rfc.Crypto.Asn1;
    using DRIT.Mail.Rfc.Dkim;
    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpClientDkimTests
    {
        [TestMethod]
        public void Send_WithDkimSigner_SendsSignedBytes()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "8BITMIME");
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            using RSA rsa = RSA.Create(2048);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "selector1",
                PrivateKey = rsa,
                SignedHeaders = new[] { "From", "To", "Subject", "Date" },
            });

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
                .Subject("DKIM test")
                .Date(new DateTimeOffset(2026, 7, 20, 12, 0, 0, TimeSpan.Zero))
                .TextBody("Hello with DKIM!")
                .Build();

            SmtpDeliveryResult result = client.Send(message, signer);

            Assert.IsTrue(result.Success);

            // Verify the sent data contains a DKIM-Signature header.
            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("DKIM-Signature:"), "Sent data should contain DKIM-Signature header.");
        }

        [TestMethod]
        public void Send_WithDkimSigner_SignatureVerifiesAtReceiver()
        {
            byte[]? receivedData = null;

            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");
                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250-8BITMIME");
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

            using RSA rsa = RSA.Create(2048);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "selector1",
                PrivateKey = rsa,
                SignedHeaders = new[] { "From", "To", "Subject", "Date" },
            });

            var resolver = new InMemoryKeyResolver(rsa);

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
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("DKIM verification test")
                .Date(new DateTimeOffset(2026, 7, 20, 12, 0, 0, TimeSpan.Zero))
                .TextBody("Hello with verifiable DKIM!")
                .Build();

            SmtpDeliveryResult result = client.Send(message, signer);

            Assert.IsTrue(result.Success, "Send should succeed. Response: " + result.Response);

            client.Disconnect();
            server.WaitForCompletion();
            server.Dispose();

            Assert.IsNotNull(receivedData, "Server should have received message data.");

            // Verify the DKIM signature on the received bytes.
            var verifier = new DkimVerifier(resolver);
            DkimVerificationResult verifyResult = verifier.Verify(receivedData);

            Assert.IsTrue(verifyResult.HasValidSignature, "DKIM signature should verify at the receiver.");
            Assert.AreEqual(1, verifyResult.Signatures.Count);
            Assert.AreEqual(DkimVerificationStatus.Passed, verifyResult.Signatures[0].Status);
        }

        [TestMethod]
        public void Send_WithoutDkimSigner_NoDkimHeader()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, null);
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
                .Subject("No DKIM test")
                .TextBody("Hello without DKIM!")
                .Build();

            SmtpDeliveryResult result = client.Send(message, null);

            Assert.IsTrue(result.Success);

            string sent = transport.GetWrittenText();
            Assert.IsFalse(sent.Contains("DKIM-Signature:"), "Should not have DKIM-Signature header when signer is null.");
        }

        [TestMethod]
        public void Send_RawBytes_SendsVerbatim()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, null);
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

            // Create a message, serialize it, then send the raw bytes.
            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Raw bytes test")
                .TextBody("Hello as raw bytes!")
                .Build();

            byte[] rawBytes;
            using (var ms = new MemoryStream())
            {
                message.Write(ms);
                rawBytes = ms.ToArray();
            }

            SmtpDeliveryResult result = client.Send(rawBytes);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Recipients.Count);
            Assert.AreEqual("recipient@example.com", result.Recipients[0].Address);

            // Verify the sent data contains the raw bytes verbatim.
            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("Subject: Raw bytes test"));
        }

        [TestMethod]
        public void Send_RawBytes_Null_Throws()
        {
            var transport = new InMemorySmtpTransport();
            var options = new SmtpClientOptions("mock.example.com", 25) { AutoConnect = false };
            using var client = new SmtpClient(options, transport);

            Assert.ThrowsException<ArgumentNullException>(() => client.Send((byte[])null!));
        }

        [TestMethod]
        public void SendBatch_WithDkimSigner_SignsAllMessages()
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

            // Enqueue responses for 3 messages.
            for (int i = 0; i < 3; i++)
            {
                transport.EnqueueResponseLine("250 2.1.0 OK");
                transport.EnqueueResponseLine("250 2.1.5 OK");
                transport.EnqueueResponseLine("354 Start mail input");
                transport.EnqueueResponseLine("250 2.0.0 OK queued");
            }

            using RSA rsa = RSA.Create(2048);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "selector1",
                PrivateKey = rsa,
                SignedHeaders = new[] { "From", "To", "Subject", "Date" },
            });

            var messages = new List<MimeMessage>();
            for (int i = 0; i < 3; i++)
            {
                messages.Add(new MimeMessageBuilder()
                    .From(new MailboxAddress("sender@example.com"))
                    .To(new MailboxAddress($"recipient{i}@example.com"))
                    .Subject($"DKIM batch test {i}")
                    .Date(new DateTimeOffset(2026, 7, 20, 12, 0, 0, TimeSpan.Zero))
                    .TextBody($"Message {i}")
                    .Build());
            }

            SmtpBatchResult result = client.Send(messages, signer);

            Assert.AreEqual(3, result.Total);
            Assert.AreEqual(3, result.Succeeded);

            // Verify each message has a DKIM-Signature header.
            string sent = transport.GetWrittenText();
            int dkimCount = CountOccurrences(sent, "DKIM-Signature:");
            Assert.AreEqual(3, dkimCount, "Each message should have a DKIM-Signature header.");
        }

        private static void EnqueueConnectAndEhlo(InMemorySmtpTransport transport, string? extraExtension)
        {
            transport.EnqueueResponseLine("220 mock ESMTP");
            if (extraExtension != null)
            {
                transport.EnqueueResponseLines("250-mock.example.com", "250-PIPELINING", "250 " + extraExtension);
            }
            else
            {
                transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");
            }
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

        private sealed class InMemoryKeyResolver : IDkimKeyResolver
        {
            private readonly RSA rsa;

            public InMemoryKeyResolver(RSA rsa)
            {
                this.rsa = rsa;
            }

            public DkimKeyRecord? Resolve(string selector, string domain)
            {
                RSAParameters p = this.rsa.ExportParameters(false);
                byte[] spki = WritePkcs1PublicKey(p);
                string base64 = Convert.ToBase64String(spki);
                string record = "v=DKIM1; k=rsa; p=" + base64;
                return DkimKeyRecord.Parse(record);
            }

            private static byte[] WritePkcs1PublicKey(RSAParameters p)
            {
                var writer = new AsnWriter();
                writer.WriteSequence(w =>
                {
                    w.WriteInteger(p.Modulus!);
                    w.WriteInteger(p.Exponent!);
                });
                return writer.ToArray();
            }
        }
    }
}