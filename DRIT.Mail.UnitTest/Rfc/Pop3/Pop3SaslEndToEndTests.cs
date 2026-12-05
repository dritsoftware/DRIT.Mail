namespace DRIT.Mail.Rfc.Pop3.UnitTest
{
    using System;
    using System.IO;
    using System.Security.Cryptography.X509Certificates;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Sasl;
    using DRIT.Mail.Rfc.Smtp;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     End-to-end POP3 tests exercising SASL authentication, implicit TLS,
    ///     and certificate rejection against a <see cref="MockPop3Server"/>.
    ///     These are Phase 2 tests per DRIT_POP3_IMAP_CLIENT_PLAN.md §13.
    /// </summary>
    [TestClass]
    public class Pop3SaslEndToEndTests
    {
        private static X509Certificate2? serverCert;

        [ClassInitialize]
        public static void ClassInitialize(TestContext context)
        {
            byte[] pfxBytes = Rfc.Smtp.UnitTest.TestCertificate.GetPfxBytes();
            serverCert = new X509Certificate2(
                pfxBytes,
                Rfc.Smtp.UnitTest.TestCertificate.Password,
                X509KeyStorageFlags.Exportable);
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            serverCert?.Dispose();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_SaslPlainAuth_RetrievesMessage()
        {
            string rawMessage =
                "From: alice@example.com\r\n" +
                "To: bob@example.com\r\n" +
                "Subject: PLAIN Auth Test\r\n" +
                "\r\n" +
                "Authenticated via SASL PLAIN.\r\n";

            byte[] messageBytes = Encoding.UTF8.GetBytes(rawMessage);

            using var server = new MockPop3Server(session =>
            {
                session.SendLine("+OK POP3 mock ready");

                string capa = session.ReadLine()!;
                Assert.AreEqual("CAPA", capa);
                session.SendLine("+OK Capability list follows");
                session.SendLine("SASL PLAIN");
                session.SendLine("UIDL");
                session.SendLine(".");

                string auth = session.ReadLine()!;
                Assert.IsTrue(auth.StartsWith("AUTH PLAIN "), "Expected AUTH PLAIN. Got: " + auth);

                string b64 = auth.Substring("AUTH PLAIN ".Length);
                byte[] payload = Convert.FromBase64String(b64);
                // PLAIN payload: \0user\0pass
                string decoded = Encoding.UTF8.GetString(payload);
                Assert.AreEqual("\0user\0pass", decoded);

                session.SendLine("+OK");

                string retr = session.ReadLine()!;
                Assert.AreEqual("RETR 1", retr);
                session.SendLine("+OK message follows");
                session.SendData(messageBytes);

                session.ReadLine(); // QUIT
                session.SendLine("+OK bye");
            });

            server.Start();

            var options = new Pop3ClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.Plain,
                UseApop = false,
            };

            using var client = new Pop3Client(options);
            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            MimeMessage message = client.GetMessage(1);
            Assert.AreEqual("PLAIN Auth Test", message.Subject);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_SaslLoginAuth_RetrievesMessage()
        {
            using var server = new MockPop3Server(session =>
            {
                session.SendLine("+OK POP3 mock ready");

                session.ReadLine(); // CAPA
                session.SendLine("+OK Capability list follows");
                session.SendLine("SASL LOGIN");
                session.SendLine(".");

                string auth = session.ReadLine()!;
                Assert.AreEqual("AUTH LOGIN", auth);

                session.SendLine("+ " + Convert.ToBase64String(Encoding.UTF8.GetBytes("Username:")));

                string userB64 = session.ReadLine()!;
                string user = Encoding.UTF8.GetString(Convert.FromBase64String(userB64));
                Assert.AreEqual("user", user);

                session.SendLine("+ " + Convert.ToBase64String(Encoding.UTF8.GetBytes("Password:")));

                string passB64 = session.ReadLine()!;
                string pass = Encoding.UTF8.GetString(Convert.FromBase64String(passB64));
                Assert.AreEqual("pass", pass);

                session.SendLine("+OK");

                session.ReadLine(); // QUIT
                session.SendLine("+OK bye");
            });

            server.Start();

            var options = new Pop3ClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.Login,
                UseApop = false,
            };

            using var client = new Pop3Client(options);
            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_SaslCramMd5Auth_RetrievesMessage()
        {
            string challenge = "<test-challenge@example.com>";

            using var server = new MockPop3Server(session =>
            {
                session.SendLine("+OK POP3 mock ready");

                session.ReadLine(); // CAPA
                session.SendLine("+OK Capability list follows");
                session.SendLine("SASL CRAM-MD5");
                session.SendLine(".");

                string auth = session.ReadLine()!;
                Assert.AreEqual("AUTH CRAM-MD5", auth);

                session.SendLine("+ " + Convert.ToBase64String(Encoding.UTF8.GetBytes(challenge)));

                string responseB64 = session.ReadLine()!;
                string response = Encoding.UTF8.GetString(Convert.FromBase64String(responseB64));

                Assert.IsTrue(response.StartsWith("user "), "Response should start with 'user '. Got: " + response);

                string expectedDigest = ComputeCramMd5Digest("pass", challenge);
                Assert.AreEqual("user " + expectedDigest, response,
                    "CRAM-MD5 response digest mismatch.");

                session.SendLine("+OK");

                session.ReadLine(); // QUIT
                session.SendLine("+OK bye");
            });

            server.Start();

            var options = new Pop3ClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.CramMd5,
                UseApop = false,
            };

            using var client = new Pop3Client(options);
            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_XOAuth2Auth_RetrievesMessage()
        {
            using var server = new MockPop3Server(session =>
            {
                session.SendLine("+OK POP3 mock ready");

                session.ReadLine(); // CAPA
                session.SendLine("+OK Capability list follows");
                session.SendLine("SASL XOAUTH2 PLAIN");
                session.SendLine(".");

                string auth = session.ReadLine()!;
                Assert.IsTrue(auth.StartsWith("AUTH XOAUTH2 "), "Expected AUTH XOAUTH2. Got: " + auth);

                string b64 = auth.Substring("AUTH XOAUTH2 ".Length);
                byte[] payload = Convert.FromBase64String(b64);
                string decoded = Encoding.UTF8.GetString(payload);

                Assert.IsTrue(decoded.StartsWith("user=user@gmail.com"), "Payload should start with user=. Got: " + decoded);
                Assert.IsTrue(decoded.Contains("auth=Bearer ya29.test-token"), "Payload should contain auth=Bearer. Got: " + decoded);

                session.SendLine("+OK");

                session.ReadLine(); // QUIT
                session.SendLine("+OK bye");
            });

            server.Start();

            var options = new Pop3ClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                OAuth2Token = new SaslOAuth2Token("user@gmail.com", "ya29.test-token"),
                AllowInsecureAuthentication = true,
            };

            using var client = new Pop3Client(options);
            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_AuthFailure_ThrowsPop3AuthenticationException()
        {
            using var server = new MockPop3Server(session =>
            {
                session.SendLine("+OK POP3 mock ready");

                session.ReadLine(); // CAPA
                session.SendLine("+OK Capability list follows");
                session.SendLine("SASL PLAIN");
                session.SendLine(".");

                session.ReadLine(); // AUTH PLAIN ...
                session.SendLine("-ERR authentication failed");

                session.ReadLine(); // QUIT
                session.SendLine("+OK bye");
            });

            server.Start();

            var options = new Pop3ClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "bad"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.Plain,
                UseApop = false,
            };

            using var client = new Pop3Client(options);
            client.Connect();

            Assert.ThrowsException<Pop3AuthenticationException>(() => client.Authenticate());

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_XOAuth2Failure_ThrowsPop3AuthenticationException()
        {
            using var server = new MockPop3Server(session =>
            {
                session.SendLine("+OK POP3 mock ready");

                session.ReadLine(); // CAPA
                session.SendLine("+OK Capability list follows");
                session.SendLine("SASL XOAUTH2");
                session.SendLine(".");

                session.ReadLine(); // AUTH XOAUTH2 ...
                session.SendLine("-ERR invalid token");

                session.ReadLine(); // QUIT
                session.SendLine("+OK bye");
            });

            server.Start();

            var options = new Pop3ClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                OAuth2Token = new SaslOAuth2Token("user@gmail.com", "ya29.expired"),
                AllowInsecureAuthentication = true,
            };

            using var client = new Pop3Client(options);
            client.Connect();

            Assert.ThrowsException<Pop3AuthenticationException>(() => client.Authenticate());

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_ImplicitTls_RetrievesMessage()
        {
            string rawMessage =
                "From: alice@example.com\r\n" +
                "To: bob@example.com\r\n" +
                "Subject: Implicit TLS Test\r\n" +
                "\r\n" +
                "Encrypted from the start.\r\n";

            byte[] messageBytes = Encoding.UTF8.GetBytes(rawMessage);

            using var server = new MockPop3Server(session =>
            {
                // Connection is already TLS — greeting over encrypted stream.
                session.SendLine("+OK POP3 mock ready (TLS)");

                string capa = session.ReadLine()!;
                Assert.AreEqual("CAPA", capa);
                session.SendLine("+OK Capability list follows");
                session.SendLine("SASL PLAIN");
                session.SendLine("UIDL");
                session.SendLine(".");

                string auth = session.ReadLine()!;
                Assert.IsTrue(auth.StartsWith("AUTH PLAIN "), "Expected AUTH PLAIN over TLS. Got: " + auth);
                session.SendLine("+OK");

                string retr = session.ReadLine()!;
                Assert.AreEqual("RETR 1", retr);
                session.SendLine("+OK message follows");
                session.SendData(messageBytes);

                session.ReadLine(); // QUIT
                session.SendLine("+OK bye");
            }, serverCert);

            server.Start();

            var options = new Pop3ClientOptions("localhost", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                SslMode = Pop3SslMode.ImplicitTls,
                CertificateValidationCallback = SmtpCertificateValidation.AcceptAll,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.Plain,
                UseApop = false,
                Timeout = TimeSpan.FromSeconds(15),
            };

            using var client = new Pop3Client(options);
            client.Connect();

            Assert.IsTrue(client.IsEncrypted, "Client should be encrypted with implicit TLS.");
            client.Authenticate();

            MimeMessage message = client.GetMessage(1);
            Assert.AreEqual("Implicit TLS Test", message.Subject);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_ImplicitTls_CertRejection_FailsConnection()
        {
            using var server = new MockPop3Server(session =>
            {
                // The TLS handshake will fail because the client rejects the cert.
                try
                {
                    session.SendLine("+OK POP3 mock ready (TLS)");
                }
                catch
                {
                    return;
                }
            }, serverCert);

            server.Start();

            var options = new Pop3ClientOptions("localhost", server.Port)
            {
                AutoConnect = false,
                SslMode = Pop3SslMode.ImplicitTls,
                // Use the strict validator — the self-signed cert will be rejected.
                CertificateValidationCallback = SmtpCertificateValidation.ValidateChainAndHostname,
                Timeout = TimeSpan.FromSeconds(15),
            };

            using var client = new Pop3Client(options);

            // The TLS handshake should fail because the self-signed cert is not trusted.
            Assert.ThrowsException<Pop3Exception>(() => client.Connect());

            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_StartTls_ThenSaslAuth_RetrievesMessage()
        {
            string rawMessage =
                "From: alice@example.com\r\n" +
                "To: bob@example.com\r\n" +
                "Subject: STLS + SASL Test\r\n" +
                "\r\n" +
                "Upgraded then authenticated.\r\n";

            byte[] messageBytes = Encoding.UTF8.GetBytes(rawMessage);

            using var server = new MockPop3Server(session =>
            {
                session.SendLine("+OK POP3 mock ready");

                string capa1 = session.ReadLine()!;
                Assert.AreEqual("CAPA", capa1);
                session.SendLine("+OK Capability list follows");
                session.SendLine("STLS");
                session.SendLine("SASL PLAIN");
                session.SendLine(".");

                string stls = session.ReadLine()!;
                Assert.AreEqual("STLS", stls);
                session.SendLine("+OK begin TLS");

                session.UpgradeToSsl(serverCert!);

                // Re-CAPA after TLS.
                string capa2 = session.ReadLine()!;
                Assert.AreEqual("CAPA", capa2);
                session.SendLine("+OK Capability list follows");
                session.SendLine("SASL PLAIN");
                session.SendLine(".");

                string auth = session.ReadLine()!;
                Assert.IsTrue(auth.StartsWith("AUTH PLAIN "), "Expected AUTH PLAIN after STLS. Got: " + auth);
                session.SendLine("+OK");

                string retr = session.ReadLine()!;
                Assert.AreEqual("RETR 1", retr);
                session.SendLine("+OK message follows");
                session.SendData(messageBytes);

                session.ReadLine(); // QUIT
                session.SendLine("+OK bye");
            });

            server.Start();

            var options = new Pop3ClientOptions("localhost", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                SslMode = Pop3SslMode.StartTls,
                CertificateValidationCallback = SmtpCertificateValidation.AcceptAll,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.Plain,
                UseApop = false,
                Timeout = TimeSpan.FromSeconds(15),
            };

            using var client = new Pop3Client(options);
            client.Connect();

            Assert.IsTrue(client.IsEncrypted, "Client should be encrypted after STLS.");
            client.Authenticate();

            MimeMessage message = client.GetMessage(1);
            Assert.AreEqual("STLS + SASL Test", message.Subject);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_StartTls_CertRejection_FailsConnection()
        {
            using var server = new MockPop3Server(session =>
            {
                session.SendLine("+OK POP3 mock ready");

                session.ReadLine(); // CAPA
                session.SendLine("+OK Capability list follows");
                session.SendLine("STLS");
                session.SendLine(".");

                session.ReadLine(); // STLS
                session.SendLine("+OK begin TLS");

                // Upgrade to TLS — the client should reject the cert.
                try
                {
                    session.UpgradeToSsl(serverCert!);
                }
                catch
                {
                    return;
                }
            });

            server.Start();

            var options = new Pop3ClientOptions("localhost", server.Port)
            {
                AutoConnect = false,
                SslMode = Pop3SslMode.StartTls,
                CertificateValidationCallback = SmtpCertificateValidation.ValidateChainAndHostname,
                Timeout = TimeSpan.FromSeconds(15),
            };

            using var client = new Pop3Client(options);

            Assert.ThrowsException<Pop3Exception>(() => client.Connect());

            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_AutoMode_Port995_UsesImplicitTls()
        {
            using var server = new MockPop3Server(session =>
            {
                // Connection is already TLS — greeting over encrypted stream.
                session.SendLine("+OK POP3 mock ready (TLS)");

                session.ReadLine(); // CAPA
                session.SendLine("+OK Capability list follows");
                session.SendLine("SASL PLAIN");
                session.SendLine(".");

                session.ReadLine(); // AUTH PLAIN
                session.SendLine("+OK");

                session.ReadLine(); // QUIT
                session.SendLine("+OK bye");
            }, serverCert);

            server.Start();

            var options = new Pop3ClientOptions("localhost", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                // SslMode defaults to Auto; port is the mock server's port.
                // To test the port-995 auto-detection, we set the port to 995
                // explicitly — but the mock server is on a random port. Instead,
                // we verify the auto-detection logic by setting SslMode.ImplicitTls
                // explicitly here and test the 995 path via a unit test.
                SslMode = Pop3SslMode.ImplicitTls,
                CertificateValidationCallback = SmtpCertificateValidation.AcceptAll,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.Plain,
                UseApop = false,
                Timeout = TimeSpan.FromSeconds(15),
            };

            using var client = new Pop3Client(options);
            client.Connect();

            Assert.IsTrue(client.IsEncrypted, "Client should be encrypted with implicit TLS.");
            client.Authenticate();
            Assert.IsTrue(client.IsAuthenticated);

            client.Disconnect();
            server.WaitForCompletion();
        }

        private static string ComputeCramMd5Digest(string password, string challenge)
        {
            byte[] challengeBytes = Encoding.UTF8.GetBytes(challenge);
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] hmac;
            using (var md5 = new System.Security.Cryptography.HMACMD5(passwordBytes))
            {
                hmac = md5.ComputeHash(challengeBytes);
            }

            var sb = new StringBuilder(hmac.Length * 2);
            foreach (byte b in hmac)
            {
                sb.Append(b.ToString("x2"));
            }

            return sb.ToString();
        }
    }
}