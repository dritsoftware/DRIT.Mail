namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Smtp.Auth;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     An AUTH exchange that fails is finished before the client goes on (RFC 4954 §4): the 334 with the JSON error of
    ///     a rejected XOAUTH2 token is answered, an unexpected 334 of the other mechanisms is cancelled with "*", and the
    ///     connection can be used afterwards. With password credentials XOAUTH2 is not chosen.
    /// </summary>
    [TestClass]
    public class SmtpSaslContinuationTests
    {
        private const string GmailError = "{\"status\":\"401\",\"schemes\":\"Bearer\",\"scope\":\"https://mail.google.com/\"}";

        private static string B64(string text) => Convert.ToBase64String(Encoding.UTF8.GetBytes(text));

        private static InMemorySmtpTransport Connected(string authLine)
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250-PIPELINING", "250 " + authLine);
            return transport;
        }

        private static SmtpClient Client(InMemorySmtpTransport transport, SmtpCredentials? credentials = null, SmtpAuthenticationMechanism preferred = SmtpAuthenticationMechanism.Auto)
        {
            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                ClientDomain = "client.test",
                Credentials = credentials,
                AllowInsecureAuthentication = true,
                PreferredAuth = preferred,
            };
            var client = new SmtpClient(options, transport);
            client.Connect();
            return client;
        }

        private static string AfterLastAuth(InMemorySmtpTransport transport)
        {
            string sent = transport.GetWrittenText();
            return sent.Substring(sent.LastIndexOf("AUTH ", StringComparison.Ordinal));
        }

        [TestMethod]
        public void XOAuth2_RejectedTokenWithJsonChallenge_IsAnsweredAndTheConnectionStaysUsable()
        {
            InMemorySmtpTransport transport = Connected("AUTH XOAUTH2 PLAIN");
            transport.EnqueueResponseLine("334 " + B64(GmailError));
            transport.EnqueueResponseLine("535-5.7.8 Username and Password not accepted.");
            transport.EnqueueResponseLine("535 5.7.8 https://support.google.com/mail/?p=BadCredentials");
            transport.EnqueueResponseLine("250 2.0.0 OK");

            using (SmtpClient client = Client(transport))
            {
                var ex = Assert.ThrowsException<SmtpAuthenticationException>(
                    () => client.Authenticate(new SmtpOAuth2Token("user@gmail.com", "expired")));

                StringAssert.Contains(ex.Message, "\"status\":\"401\"");
                Assert.AreEqual(535, ex.Response!.Code);
                Assert.IsFalse(client.IsAuthenticated);

                // the empty line answers the challenge; the next command is a command again
                StringAssert.EndsWith(transport.GetWrittenText(), "\r\n\r\n");
                client.Noop();
            }
        }

        [TestMethod]
        public void Plain_UnexpectedChallenge_IsCancelled()
        {
            InMemorySmtpTransport transport = Connected("AUTH PLAIN");
            transport.EnqueueResponseLine("334 ");
            transport.EnqueueResponseLine("501 5.7.0 Authentication cancelled");
            transport.EnqueueResponseLine("250 2.0.0 OK");

            using (SmtpClient client = Client(transport))
            {
                var ex = Assert.ThrowsException<SmtpAuthenticationException>(
                    () => client.Authenticate(new SmtpCredentials("user", "pass")));

                Assert.AreEqual(501, ex.Response!.Code);
                StringAssert.EndsWith(AfterLastAuth(transport), "\r\n*\r\n");
                client.Noop();
            }
        }

        [TestMethod]
        public void Login_ChallengeAfterThePassword_IsCancelled()
        {
            InMemorySmtpTransport transport = Connected("AUTH LOGIN");
            transport.EnqueueResponseLine("334 " + B64("Username:"));
            transport.EnqueueResponseLine("334 " + B64("Password:"));
            transport.EnqueueResponseLine("334 " + B64("Password:"));
            transport.EnqueueResponseLine("501 5.7.0 Authentication cancelled");
            transport.EnqueueResponseLine("250 2.0.0 OK");

            using (SmtpClient client = Client(transport))
            {
                Assert.ThrowsException<SmtpAuthenticationException>(
                    () => client.Authenticate(new SmtpCredentials("user", "pass")));

                StringAssert.EndsWith(AfterLastAuth(transport), B64("pass") + "\r\n*\r\n");
                client.Noop();
            }
        }

        [TestMethod]
        public void CramMd5_ChallengeThatIsNotBase64_IsCancelled()
        {
            InMemorySmtpTransport transport = Connected("AUTH CRAM-MD5");
            transport.EnqueueResponseLine("334 not base64 !!");
            transport.EnqueueResponseLine("501 5.7.0 Authentication cancelled");
            transport.EnqueueResponseLine("250 2.0.0 OK");

            using (SmtpClient client = Client(transport))
            {
                Assert.ThrowsException<SmtpAuthenticationException>(
                    () => client.Authenticate(new SmtpCredentials("user", "pass")));

                StringAssert.EndsWith(AfterLastAuth(transport), "AUTH CRAM-MD5\r\n*\r\n");
                client.Noop();
            }
        }

        [TestMethod]
        public void RejectionWith535_IsNotAnsweredAgain()
        {
            InMemorySmtpTransport transport = Connected("AUTH PLAIN");
            transport.EnqueueResponseLine("535 5.7.8 Authentication credentials invalid");
            transport.EnqueueResponseLine("250 2.0.0 OK");

            using (SmtpClient client = Client(transport))
            {
                var ex = Assert.ThrowsException<SmtpAuthenticationException>(
                    () => client.Authenticate(new SmtpCredentials("user", "pass")));

                Assert.AreEqual(535, ex.Response!.Code);
                Assert.IsFalse(AfterLastAuth(transport).Contains("*"));
                client.Noop();
            }
        }

        [TestMethod]
        public void PasswordCredentials_WithXOAuth2AndPlainAdvertised_UsePlain()
        {
            InMemorySmtpTransport transport = Connected("AUTH XOAUTH2 PLAIN");
            transport.EnqueueResponseLine("235 2.7.0 Accepted");

            using (SmtpClient client = Client(transport))
            {
                client.Authenticate(new SmtpCredentials("user", "pass"));

                Assert.IsTrue(client.IsAuthenticated);
                StringAssert.StartsWith(AfterLastAuth(transport), "AUTH PLAIN ");
            }
        }

        [TestMethod]
        public void PasswordCredentials_WhenOnlyXOAuth2IsAdvertised_SayWhy()
        {
            InMemorySmtpTransport transport = Connected("AUTH XOAUTH2");

            using (SmtpClient client = Client(transport))
            {
                var ex = Assert.ThrowsException<SmtpAuthenticationException>(
                    () => client.Authenticate(new SmtpCredentials("user", "pass")));

                StringAssert.Contains(ex.Message, "only XOAUTH2");
                Assert.IsFalse(transport.GetWrittenText().Contains("AUTH "));
            }
        }

        [TestMethod]
        public void PasswordCredentials_WithXOAuth2Preferred_AreRefusedBeforeAnythingIsSent()
        {
            InMemorySmtpTransport transport = Connected("AUTH XOAUTH2 PLAIN");

            using (SmtpClient client = Client(transport, preferred: SmtpAuthenticationMechanism.XOAuth2))
            {
                Assert.ThrowsException<SmtpAuthenticationException>(
                    () => client.Authenticate(new SmtpCredentials("user", "pass")));

                Assert.IsFalse(transport.GetWrittenText().Contains("AUTH "));
            }
        }
    }
}
