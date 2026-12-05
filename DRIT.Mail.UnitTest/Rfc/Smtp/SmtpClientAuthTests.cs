namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Smtp.Auth;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpClientAuthTests
    {
        [TestMethod]
        public void Connect_AutoAuthenticates_WithPlain_WhenCredentialsSet()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH PLAIN LOGIN");
            transport.EnqueueResponseLine("235 2.7.0 OK");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                Credentials = new SmtpCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsTrue(client.IsAuthenticated);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("AUTH PLAIN "), "Expected AUTH PLAIN.");
        }

        [TestMethod]
        public void Connect_AutoAuthenticates_WithLogin_WhenPreferred()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH PLAIN LOGIN");
            transport.EnqueueResponseLine("334 " + Convert.ToBase64String(Encoding.UTF8.GetBytes("Username:")));
            transport.EnqueueResponseLine("334 " + Convert.ToBase64String(Encoding.UTF8.GetBytes("Password:")));
            transport.EnqueueResponseLine("235 2.7.0 OK");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                Credentials = new SmtpCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SmtpAuthenticationMechanism.Login,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsTrue(client.IsAuthenticated);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("AUTH LOGIN\r\n"), "Expected AUTH LOGIN.");
        }

        [TestMethod]
        public void Connect_AutoAuthenticates_WithCramMd5_WhenOnlyCramAdvertised()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH CRAM-MD5");
            string challengeB64 = Convert.ToBase64String(Encoding.UTF8.GetBytes("<test>"));
            transport.EnqueueResponseLine("334 " + challengeB64);
            transport.EnqueueResponseLine("235 2.7.0 OK");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                Credentials = new SmtpCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsTrue(client.IsAuthenticated);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("AUTH CRAM-MD5\r\n"), "Expected AUTH CRAM-MD5.");
        }

        [TestMethod]
        public void Connect_AutoAuthenticates_WithXOAuth2_WhenTokenSet()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH XOAUTH2 PLAIN");
            transport.EnqueueResponseLine("235 2.7.0 OK");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                OAuth2Token = new SmtpOAuth2Token("user@gmail.com", "ya29.token"),
                AllowInsecureAuthentication = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsTrue(client.IsAuthenticated);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("AUTH XOAUTH2 "), "Expected AUTH XOAUTH2.");
        }

        [TestMethod]
        public void Connect_DoesNotAuthenticate_WhenAutoAuthenticateFalse()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH PLAIN");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                ClientDomain = "client.test",
                Credentials = new SmtpCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsFalse(client.IsAuthenticated);

            string sent = transport.GetWrittenText();
            Assert.IsFalse(sent.Contains("AUTH "), "Should not send AUTH when AutoAuthenticate is false.");
        }

        [TestMethod]
        public void Connect_DoesNotAuthenticate_WhenNoCredentials()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH PLAIN");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsFalse(client.IsAuthenticated);
        }

        [TestMethod]
        public void Connect_AuthFailure_ThrowsAndStaysConnected()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH PLAIN");
            transport.EnqueueResponseLine("535 5.7.8 Authentication failed");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                Credentials = new SmtpCredentials("user", "bad"),
                AllowInsecureAuthentication = true,
            };
            using var client = new SmtpClient(options, transport);

            Assert.ThrowsException<SmtpAuthenticationException>(() => client.Connect());
            Assert.IsTrue(client.IsConnected, "Should stay connected after auth failure.");
            Assert.IsFalse(client.IsAuthenticated);
        }

        [TestMethod]
        public void Authenticate_Manual_AfterConnect()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH PLAIN");
            transport.EnqueueResponseLine("235 2.7.0 OK");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                ClientDomain = "client.test",
                Credentials = new SmtpCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.IsFalse(client.IsAuthenticated);

            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);
        }

        [TestMethod]
        public void Authenticate_WithExplicitCredentials()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH PLAIN LOGIN");
            transport.EnqueueResponseLine("235 2.7.0 OK");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                AllowInsecureAuthentication = true,
                AutoAuthenticate = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            client.Authenticate(new SmtpCredentials("explicit-user", "explicit-pass"));

            Assert.IsTrue(client.IsAuthenticated);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("AUTH PLAIN "), "Expected AUTH PLAIN.");
        }

        [TestMethod]
        public void Authenticate_WithExplicitOAuth2Token()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH XOAUTH2");
            transport.EnqueueResponseLine("235 2.7.0 OK");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                AllowInsecureAuthentication = true,
                AutoAuthenticate = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            client.Authenticate(new SmtpOAuth2Token("user@gmail.com", "ya29.token"));

            Assert.IsTrue(client.IsAuthenticated);
        }

        [TestMethod]
        public void Authenticate_Throws_WhenNotConnected()
        {
            var transport = new InMemorySmtpTransport();
            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                Credentials = new SmtpCredentials("u", "p"),
                AllowInsecureAuthentication = true,
            };
            using var client = new SmtpClient(options, transport);

            Assert.ThrowsException<InvalidOperationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_Throws_WhenServerDoesNotAdvertiseAuth()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, null);

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                ClientDomain = "client.test",
                Credentials = new SmtpCredentials("u", "p"),
                AllowInsecureAuthentication = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.ThrowsException<SmtpAuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_Throws_WhenNoCommonMechanism()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH GSSAPI NTLM");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                ClientDomain = "client.test",
                Credentials = new SmtpCredentials("u", "p"),
                AllowInsecureAuthentication = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.ThrowsException<SmtpAuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_Throws_WhenPreferredMechanismNotAdvertised()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH PLAIN");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                ClientDomain = "client.test",
                Credentials = new SmtpCredentials("u", "p"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SmtpAuthenticationMechanism.CramMd5,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.ThrowsException<SmtpAuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_Throws_WhenPlaintextOverUnencryptedWithRequireEncryption()
        {
            // When RequireEncryption is set and the connection is plaintext,
            // Connect() itself throws before Authenticate() is reached.
            // This test verifies that the RequireEncryption guard prevents
            // using plaintext auth over an unencrypted connection.
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH PLAIN LOGIN");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                ClientDomain = "client.test",
                Credentials = new SmtpCredentials("u", "p"),
                AllowInsecureAuthentication = true,
                RequireEncryption = true,
            };
            using var client = new SmtpClient(options, transport);

            // Connect throws because RequireEncryption is set and no STARTTLS.
            Assert.ThrowsException<SmtpProtocolException>(() => client.Connect());
        }

        [TestMethod]
        public void Authenticate_XOAuth2_Throws_WhenNotAdvertised()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH PLAIN");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                ClientDomain = "client.test",
                OAuth2Token = new SmtpOAuth2Token("u@gmail.com", "token"),
                AllowInsecureAuthentication = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.ThrowsException<SmtpAuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Send_Works_AfterAuthentication()
        {
            var transport = new InMemorySmtpTransport();
            EnqueueConnectAndEhlo(transport, "AUTH PLAIN");
            transport.EnqueueResponseLine("235 2.7.0 OK");
            transport.EnqueueResponseLine("250 2.1.0 OK");
            transport.EnqueueResponseLine("250 2.1.5 OK");
            transport.EnqueueResponseLine("354 Start mail input");
            transport.EnqueueResponseLine("250 2.0.0 OK queued");

            var options = new SmtpClientOptions("mock.example.com", 587)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                Credentials = new SmtpCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Auth test")
                .TextBody("Hello after auth!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success);
            Assert.IsTrue(client.IsAuthenticated);
        }

        private static void EnqueueConnectAndEhlo(InMemorySmtpTransport transport, string? authLine)
        {
            transport.EnqueueResponseLine("220 mock ESMTP");
            if (authLine != null)
            {
                transport.EnqueueResponseLines("250-mock.example.com", "250-PIPELINING", "250 " + authLine);
            }
            else
            {
                transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");
            }
        }
    }
}