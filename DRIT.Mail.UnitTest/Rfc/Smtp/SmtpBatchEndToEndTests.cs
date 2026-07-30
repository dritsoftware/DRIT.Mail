namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpBatchEndToEndTests
    {
        [TestMethod]
        public void EndToEnd_BatchSend_MultipleMessagesOneConnection()
        {
            int messageCount = 0;

            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250 PIPELINING");

                for (int i = 0; i < 3; i++)
                {
                    string? mailFrom = session.ReadLine();
                    Assert.IsTrue(mailFrom!.StartsWith("MAIL FROM:"));
                    session.SendLine("250 2.1.0 OK");

                    string? rcptTo = session.ReadLine();
                    Assert.IsTrue(rcptTo!.StartsWith("RCPT TO:"));
                    session.SendLine("250 2.1.5 OK");

                    string? data = session.ReadLine();
                    Assert.AreEqual("DATA", data);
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
                UsePipelining = false, // Sequential for simpler server script
                Timeout = TimeSpan.FromSeconds(10),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            var messages = new List<MimeMessage>();
            for (int i = 0; i < 3; i++)
            {
                messages.Add(new MimeMessageBuilder()
                    .From(new MailboxAddress("sender@example.com"))
                    .To(new MailboxAddress($"recipient{i}@example.com"))
                    .Subject($"Batch message {i}")
                    .TextBody($"Hello {i}!")
                    .Build());
            }

            SmtpBatchResult result = client.Send(messages);

            Assert.AreEqual(3, result.Total);
            Assert.AreEqual(3, result.Succeeded);
            Assert.AreEqual(0, result.Failed);
            Assert.IsFalse(result.Aborted);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();

            Assert.AreEqual(3, messageCount, "Server should have received 3 messages.");
        }

        [TestMethod]
        public void EndToEnd_BatchSend_100Messages()
        {
            int messageCount = 0;

            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                for (int i = 0; i < 100; i++)
                {
                    if (i == 0)
                    {
                        session.ReadLine(); // EHLO
                        session.SendLine("250-mock.example.com");
                        session.SendLine("250 PIPELINING");
                    }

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
                Timeout = TimeSpan.FromSeconds(30),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            var messages = new List<MimeMessage>();
            for (int i = 0; i < 100; i++)
            {
                messages.Add(new MimeMessageBuilder()
                    .From(new MailboxAddress("sender@example.com"))
                    .To(new MailboxAddress($"recipient{i}@example.com"))
                    .Subject($"Message {i}")
                    .TextBody($"Hello {i}!")
                    .Build());
            }

            SmtpBatchResult result = client.Send(messages);

            Assert.AreEqual(100, result.Total);
            Assert.AreEqual(100, result.Succeeded);
            Assert.AreEqual(0, result.Failed);
            Assert.IsFalse(result.Aborted);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();

            Assert.AreEqual(100, messageCount, "Server should have received 100 messages.");
        }

        [TestMethod]
        public void EndToEnd_BatchSend_MidBatchFailure_Continues()
        {
            int messageCount = 0;

            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                // Message 1: success
                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250 PIPELINING");

                session.ReadLine(); // MAIL FROM
                session.SendLine("250 2.1.0 OK");
                session.ReadLine(); // RCPT TO
                session.SendLine("250 2.1.5 OK");
                session.ReadLine(); // DATA
                session.SendLine("354 Start mail input");
                session.ReadData();
                session.SendLine("250 2.0.0 OK queued");
                messageCount++;

                // Message 2: MAIL FROM rejected
                session.ReadLine(); // MAIL FROM
                session.SendLine("550 5.1.7 Sender rejected");

                // Message 3: success
                session.ReadLine(); // MAIL FROM
                session.SendLine("250 2.1.0 OK");
                session.ReadLine(); // RCPT TO
                session.SendLine("250 2.1.5 OK");
                session.ReadLine(); // DATA
                session.SendLine("354 Start mail input");
                session.ReadData();
                session.SendLine("250 2.0.0 OK queued");
                messageCount++;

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

            var messages = new List<MimeMessage>
            {
                new MimeMessageBuilder()
                    .From(new MailboxAddress("sender@example.com"))
                    .To(new MailboxAddress("r1@example.com"))
                    .Subject("Msg 1")
                    .TextBody("Hello 1")
                    .Build(),
                new MimeMessageBuilder()
                    .From(new MailboxAddress("bad@example.com"))
                    .To(new MailboxAddress("r2@example.com"))
                    .Subject("Msg 2")
                    .TextBody("Hello 2")
                    .Build(),
                new MimeMessageBuilder()
                    .From(new MailboxAddress("sender@example.com"))
                    .To(new MailboxAddress("r3@example.com"))
                    .Subject("Msg 3")
                    .TextBody("Hello 3")
                    .Build(),
            };

            SmtpBatchResult result = client.Send(messages);

            Assert.AreEqual(3, result.Total);
            Assert.AreEqual(2, result.Succeeded);
            Assert.AreEqual(1, result.Failed);
            Assert.IsFalse(result.Aborted);

            Assert.IsTrue(result.Results[0].Success);
            Assert.IsFalse(result.Results[1].Success);
            Assert.IsTrue(result.Results[2].Success);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();

            Assert.AreEqual(2, messageCount, "Server should have received 2 messages (msg 2 was rejected).");
        }

        [TestMethod]
        public void EndToEnd_BatchSend_AbortsOnConnectionDrop()
        {
            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                // Message 1: success
                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250 PIPELINING");

                session.ReadLine(); // MAIL FROM
                session.SendLine("250 2.1.0 OK");
                session.ReadLine(); // RCPT TO
                session.SendLine("250 2.1.5 OK");
                session.ReadLine(); // DATA
                session.SendLine("354 Start mail input");
                session.ReadData();
                session.SendLine("250 2.0.0 OK queued");

                // Message 2: server closes the connection abruptly.
                // Don't send a response — just close.
                session.ReadLine(); // MAIL FROM
                // Connection closes here (session ends, stream disposes).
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

            var messages = new List<MimeMessage>
            {
                new MimeMessageBuilder()
                    .From(new MailboxAddress("sender@example.com"))
                    .To(new MailboxAddress("r1@example.com"))
                    .Subject("Msg 1")
                    .TextBody("Hello 1")
                    .Build(),
                new MimeMessageBuilder()
                    .From(new MailboxAddress("sender@example.com"))
                    .To(new MailboxAddress("r2@example.com"))
                    .Subject("Msg 2")
                    .TextBody("Hello 2")
                    .Build(),
                new MimeMessageBuilder()
                    .From(new MailboxAddress("sender@example.com"))
                    .To(new MailboxAddress("r3@example.com"))
                    .Subject("Msg 3")
                    .TextBody("Hello 3")
                    .Build(),
            };

            SmtpBatchResult result = client.Send(messages);

            Assert.IsTrue(result.Aborted, "Batch should be aborted after connection drop.");
            Assert.AreEqual(2, result.Total, "Only 2 messages should have been processed.");
            Assert.AreEqual(1, result.Succeeded);
            Assert.AreEqual(1, result.Failed);
            Assert.IsFalse(client.IsConnected, "Client should be disconnected after abort.");

            server.WaitForCompletion();
            server.Dispose();
        }

        [TestMethod]
        public void EndToEnd_BatchSend_PipelinedMode()
        {
            int messageCount = 0;

            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                for (int i = 0; i < 3; i++)
                {
                    if (i == 0)
                    {
                        session.ReadLine(); // EHLO
                        session.SendLine("250-mock.example.com");
                        session.SendLine("250 PIPELINING");
                    }

                    // In pipelined mode, the client sends MAIL FROM + RCPT TO + DATA
                    // in one batch. The server reads them in order.
                    session.ReadLine(); // MAIL FROM
                    session.ReadLine(); // RCPT TO
                    session.ReadLine(); // DATA

                    // Send responses in order.
                    session.SendLine("250 2.1.0 OK");
                    session.SendLine("250 2.1.5 OK");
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
                Timeout = TimeSpan.FromSeconds(10),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            var messages = new List<MimeMessage>();
            for (int i = 0; i < 3; i++)
            {
                messages.Add(new MimeMessageBuilder()
                    .From(new MailboxAddress("sender@example.com"))
                    .To(new MailboxAddress($"r{i}@example.com"))
                    .Subject($"Msg {i}")
                    .TextBody($"Hello {i}")
                    .Build());
            }

            SmtpBatchResult result = client.Send(messages);

            Assert.AreEqual(3, result.Total);
            Assert.AreEqual(3, result.Succeeded);
            Assert.IsFalse(result.Aborted);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();

            Assert.AreEqual(3, messageCount);
        }
    }
}