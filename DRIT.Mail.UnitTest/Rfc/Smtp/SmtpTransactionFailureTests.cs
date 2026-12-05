namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Linq;
    using System.Text.RegularExpressions;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A transaction that fails half-way: the recipient replies read until then are kept, the connection is closed
    ///     instead of being used with replies still owed, and a batch stops. A DATA that the server accepts without a
    ///     recipient is ended with an empty message, not with a RSET that would become message text.
    /// </summary>
    [TestClass]
    public class SmtpTransactionFailureTests
    {
        private static SmtpClient Connect(InMemorySmtpTransport transport, bool pipelining)
        {
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");
            var client = new SmtpClient(
                new SmtpClientOptions("mock.example.com", 25) { AutoConnect = false, ClientDomain = "client.test", UsePipelining = pipelining },
                transport);
            client.Connect();
            return client;
        }

        private static MimeMessage Message(params string[] to)
        {
            return new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.test"))
                .To(to.Select(a => new MailboxAddress(a)).ToArray())
                .Subject("Transaction test")
                .TextBody("hello")
                .Build();
        }

        private static int Count(string text, string what) => Regex.Matches(text, Regex.Escape(what)).Count;

        [TestMethod]
        public void Pipelined_RecipientRejectedThenDisconnect_KeepsTheRejection()
        {
            var transport = new InMemorySmtpTransport();
            using (SmtpClient client = Connect(transport, true))
            {
                transport.EnqueueResponseLines("250 sender ok", "250 first ok", "550 5.1.1 second unknown");

                SmtpDeliveryResult result = client.Send(Message("first@example.test", "second@example.test"));

                Assert.IsFalse(result.Success);
                Assert.IsNotNull(result.Error);
                Assert.AreEqual(2, result.Recipients.Count);
                Assert.IsTrue(result.Recipients[0].Accepted);
                Assert.AreEqual(550, result.Recipients[1].Response!.Code);
                Assert.IsFalse(client.IsConnected);
            }
        }

        [TestMethod]
        public void Sequential_DisconnectBeforeTheFinalReply_IsNotADelivery()
        {
            var transport = new InMemorySmtpTransport();
            using (SmtpClient client = Connect(transport, false))
            {
                transport.EnqueueResponseLines("250 sender ok", "250 rcpt ok", "354 go ahead");

                SmtpDeliveryResult result = client.Send(Message("first@example.test"));

                Assert.IsFalse(result.Success);
                Assert.IsInstanceOfType(result.Error, typeof(SmtpException));
                Assert.AreEqual(1, result.Recipients.Count);
                Assert.IsTrue(result.Recipients[0].Accepted);
                Assert.IsFalse(client.IsConnected);
            }
        }

        [TestMethod]
        public void Batch_MalformedReplyInTheSecondMessage_StopsBeforeTheThird()
        {
            var transport = new InMemorySmtpTransport();
            using (SmtpClient client = Connect(transport, true))
            {
                // the first message is delivered; the second gets a reply that is not SMTP
                transport.EnqueueResponseLines("250 sender ok", "250 rcpt ok", "354 go ahead", "250 queued");
                transport.EnqueueResponseLines("250 sender ok", "this is not a reply");
                transport.EnqueueResponseLines("250 sender ok", "250 rcpt ok", "354 go ahead", "250 queued");

                SmtpBatchResult batch = client.Send(new[] { Message("a@example.test"), Message("b@example.test"), Message("c@example.test") });

                Assert.IsTrue(batch.Aborted);
                Assert.AreEqual(2, batch.Results.Count);
                Assert.IsTrue(batch.Results[0].Success);
                Assert.IsFalse(batch.Results[1].Success);
                Assert.IsNotNull(batch.Results[1].Error);
                Assert.AreEqual(2, Count(transport.GetWrittenText(), "MAIL FROM:"), "the third message must not be sent on the broken connection");
                Assert.IsFalse(client.IsConnected);
            }
        }

        [TestMethod]
        public void Pipelined_DataAcceptedWithoutRecipients_IsEndedWithAnEmptyMessage()
        {
            var transport = new InMemorySmtpTransport();
            using (SmtpClient client = Connect(transport, true))
            {
                // a server that wrongly answers DATA with 354 although it refused the only recipient
                transport.EnqueueResponseLines("250 sender ok", "550 5.1.1 unknown", "354 go ahead", "554 5.5.1 no valid recipients", "250 reset");
                transport.EnqueueResponseLine("250 2.0.0 OK");

                SmtpDeliveryResult result = client.Send(Message("unknown@example.test"));

                Assert.IsFalse(result.Success);
                Assert.IsNull(result.Error);
                string sent = transport.GetWrittenText();
                StringAssert.Contains(sent, "DATA\r\n.\r\nRSET\r\n");
                Assert.IsFalse(sent.Contains("Transaction test"), "no message text is sent");
                Assert.IsTrue(client.IsConnected);
                client.Noop();
            }
        }

        [TestMethod]
        public void SendAfterABrokenConnection_RequiresANewConnection()
        {
            var transport = new InMemorySmtpTransport();
            using (SmtpClient client = Connect(transport, true))
            {
                transport.EnqueueResponseLines("250 sender ok");

                Assert.IsFalse(client.Send(Message("a@example.test")).Success);
                Assert.ThrowsException<InvalidOperationException>(() => client.Send(Message("b@example.test")));
            }
        }
    }
}
