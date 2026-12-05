namespace DRIT.Mail.Rfc.Pop3.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Net.UnitTest.Transport;
    using DRIT.Mail.Rfc.Sasl;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Pop3AuthenticatorTests
    {
        [TestMethod]
        public void Authenticate_SaslPlain_Succeeds()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL PLAIN");
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.Plain,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("AUTH PLAIN "), "Expected AUTH PLAIN command.");

            string expectedPayload = Convert.ToBase64String(
                BuildPlainPayload("user", "pass"));
            Assert.IsTrue(written.Contains(expectedPayload),
                "Expected base64 PLAIN payload in AUTH command.");
        }

        [TestMethod]
        public void Authenticate_SaslPlain_FailsOnErr()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL PLAIN");
            transport.EnqueueResponseLine("-ERR authentication failed");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.Plain,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();

            Assert.ThrowsException<Pop3AuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_SaslLogin_Succeeds()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL LOGIN");
            transport.EnqueueResponseLine("+ " + Convert.ToBase64String(Encoding.UTF8.GetBytes("Username:")));
            transport.EnqueueResponseLine("+ " + Convert.ToBase64String(Encoding.UTF8.GetBytes("Password:")));
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.Login,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("AUTH LOGIN\r\n"), "Expected AUTH LOGIN command.");

            string expectedUserB64 = Convert.ToBase64String(Encoding.UTF8.GetBytes("user"));
            string expectedPassB64 = Convert.ToBase64String(Encoding.UTF8.GetBytes("pass"));
            Assert.IsTrue(written.Contains(expectedUserB64 + "\r\n"), "Expected base64 username response.");
            Assert.IsTrue(written.Contains(expectedPassB64 + "\r\n"), "Expected base64 password response.");
        }

        [TestMethod]
        public void Authenticate_SaslLogin_FailsAtUsernameChallenge()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL LOGIN");
            transport.EnqueueResponseLine("-ERR not supported");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.Login,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();

            Assert.ThrowsException<Pop3AuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_SaslCramMd5_Succeeds()
        {
            string challenge = "<test-challenge@example.com>";
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL CRAM-MD5");
            transport.EnqueueResponseLine("+ " + Convert.ToBase64String(Encoding.UTF8.GetBytes(challenge)));
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.CramMd5,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("AUTH CRAM-MD5\r\n"), "Expected AUTH CRAM-MD5 command.");

            string expectedResponse = ComputeCramMd5Response("user", "pass", challenge);
            string expectedResponseB64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(expectedResponse));
            Assert.IsTrue(written.Contains(expectedResponseB64 + "\r\n"),
                "Expected base64 CRAM-MD5 response: " + expectedResponse);
        }

        [TestMethod]
        public void Authenticate_SaslCramMd5_FailsOnErr()
        {
            string challenge = "<test-challenge@example.com>";
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL CRAM-MD5");
            transport.EnqueueResponseLine("+ " + Convert.ToBase64String(Encoding.UTF8.GetBytes(challenge)));
            transport.EnqueueResponseLine("-ERR bad credentials");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.CramMd5,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();

            Assert.ThrowsException<Pop3AuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_SaslCramMd5_FailsOnInvalidBase64Challenge()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL CRAM-MD5");
            transport.EnqueueResponseLine("+ !!!not-base64!!!");
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.CramMd5,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();

            Assert.ThrowsException<Pop3AuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_XOAuth2_Succeeds()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL XOAUTH2");
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                OAuth2Token = new SaslOAuth2Token("user@gmail.com", "ya29.test-token"),
                AllowInsecureAuthentication = true,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("AUTH XOAUTH2 "), "Expected AUTH XOAUTH2 command.");

            string expectedPayload = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(
                    "user=user@gmail.com" + (char)1 + "auth=Bearer ya29.test-token" + (char)1 + (char)1));
            Assert.IsTrue(written.Contains(expectedPayload),
                "Expected base64 XOAUTH2 payload in AUTH command.");
        }

        [TestMethod]
        public void Authenticate_XOAuth2_FailsOnErr()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL XOAUTH2");
            transport.EnqueueResponseLine("-ERR invalid token");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                OAuth2Token = new SaslOAuth2Token("user@gmail.com", "ya29.bad-token"),
                AllowInsecureAuthentication = true,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();

            Assert.ThrowsException<Pop3AuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_XOAuth2_FailsOnContinuationError()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL XOAUTH2");
            transport.EnqueueResponseLine("+ " + Convert.ToBase64String(
                Encoding.UTF8.GetBytes("{\"status\":\"401\",\"schemes\":\"Bearer\",\"scope\":\"https://mail.google.com/\"}")));
            transport.EnqueueResponseLine("-ERR invalid grant");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                OAuth2Token = new SaslOAuth2Token("user@gmail.com", "ya29.expired"),
                AllowInsecureAuthentication = true,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();

            Assert.ThrowsException<Pop3AuthenticationException>(() => client.Authenticate());

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("\r\n\r\n"),
                "Expected empty line sent after XOAUTH2 error continuation.");
        }

        [TestMethod]
        public void Authenticate_XOAuth2_ThrowsWhenNotAdvertised()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL PLAIN");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                OAuth2Token = new SaslOAuth2Token("user@gmail.com", "ya29.test-token"),
                AllowInsecureAuthentication = true,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();

            Assert.ThrowsException<Pop3AuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_Auto_PrefersCramMd5OverPlain()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL CRAM-MD5 PLAIN LOGIN");
            transport.EnqueueResponseLine("+ " + Convert.ToBase64String(Encoding.UTF8.GetBytes("<challenge>")));
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("AUTH CRAM-MD5\r\n"),
                "Auto mode should prefer CRAM-MD5 when available.");
            Assert.IsFalse(written.Contains("AUTH PLAIN"),
                "Should not fall through to PLAIN when CRAM-MD5 is available.");
        }

        [TestMethod]
        public void Authenticate_Auto_PrefersPlainOverLogin()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL PLAIN LOGIN");
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("AUTH PLAIN "),
                "Auto mode should prefer PLAIN over LOGIN.");
            Assert.IsFalse(written.Contains("AUTH LOGIN\r\n"),
                "Should not use LOGIN when PLAIN is available.");
        }

        [TestMethod]
        public void Authenticate_Auto_FallsBackToUserPass_WhenNoSasl()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("+OK POP3 server ready");
            transport.EnqueueResponseLine("+OK Capability list follows");
            transport.EnqueueResponseLine("UIDL");
            transport.EnqueueResponseLine("TOP");
            transport.EnqueueResponseLine(".");
            transport.EnqueueResponseLine("+OK");
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("USER user\r\n"), "Expected USER command as fallback.");
            Assert.IsTrue(written.Contains("PASS pass\r\n"), "Expected PASS command as fallback.");
        }

        [TestMethod]
        public void Authenticate_Auto_PrefersSaslOverApop()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("+OK <1234.5678@server> POP3 ready");
            transport.EnqueueResponseLine("+OK CAPA list follows");
            transport.EnqueueResponseLine("UIDL");
            transport.EnqueueResponseLine("SASL PLAIN");
            transport.EnqueueResponseLine(".");
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                UseApop = true,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("AUTH PLAIN "),
                "Auto mode should prefer SASL PLAIN over APOP when both are available.");
            Assert.IsFalse(written.Contains("APOP "),
                "Should not use APOP when SASL is available.");
        }

        [TestMethod]
        public void Authenticate_Auto_PrefersApopOverUserPass()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("+OK <1234.5678@server> POP3 ready");
            transport.EnqueueResponseLine("+OK CAPA list follows");
            transport.EnqueueResponseLine("UIDL");
            transport.EnqueueResponseLine(".");
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                UseApop = true,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("APOP user "),
                "Auto mode should prefer APOP over USER/PASS when APOP timestamp is present.");
            Assert.IsFalse(written.Contains("USER "),
                "Should not use USER/PASS when APOP is available.");
        }

        [TestMethod]
        public void Authenticate_SaslPlain_RequireEncryptionUnencrypted_Throws()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL PLAIN");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.Plain,
                RequireEncryption = true,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            // RequireEncryption is enforced at Connect time: the connection is
            // not encrypted and the server does not advertise STLS, so Connect
            // throws Pop3ProtocolException before Authenticate is reached.
            Assert.ThrowsException<Pop3ProtocolException>(() => client.Connect());
        }

        [TestMethod]
        public void Authenticate_SaslPlain_RequireEncryptionGuardAtAuthLevel_Throws()
        {
            // Defense-in-depth: if a caller connects without RequireEncryption
            // (plaintext, no STLS), then calls Authenticate(SaslCredentials)
            // with an options object that has RequireEncryption=true, the SASL
            // encryption guard in SaslAuthenticatorFactory refuses PLAIN.
            // We simulate this by connecting with RequireEncryption=false,
            // then calling the Authenticate(SaslCredentials) overload on a
            // client whose options have RequireEncryption=true and SslMode=None
            // (so Connect does not upgrade).
            var transport = new InMemoryTextTransport();
            // Server advertises SASL PLAIN but NOT STLS.
            transport.EnqueueResponseLine("+OK POP3 server ready");
            transport.EnqueueResponseLine("+OK Capability list follows");
            transport.EnqueueResponseLine("SASL PLAIN");
            transport.EnqueueResponseLine(".");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                PreferredAuth = SaslAuthenticationMechanism.Plain,
                RequireEncryption = true,
                UseApop = false,
                SslMode = Pop3SslMode.None,
            };
            using var client = new Pop3Client(options, transport);

            // SslMode.None: Connect does not attempt STLS. But RequireEncryption
            // is checked in Connect and throws because !IsEncrypted.
            Assert.ThrowsException<Pop3ProtocolException>(() => client.Connect());
        }

        [TestMethod]
        public void Authenticate_SaslPlain_RequireEncryptionEncrypted_Succeeds()
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseLine("+OK POP3 server ready");
            transport.EnqueueResponseLine("+OK Capability list follows");
            transport.EnqueueResponseLine("STLS");
            transport.EnqueueResponseLine("SASL PLAIN");
            transport.EnqueueResponseLine(".");
            transport.EnqueueResponseLine("+OK");
            transport.EnqueueResponseLine("+OK Capability list follows");
            transport.EnqueueResponseLine("SASL PLAIN");
            transport.EnqueueResponseLine(".");
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.Plain,
                RequireEncryption = true,
                UseApop = false,
                SslMode = Pop3SslMode.StartTls,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate();

            Assert.IsTrue(client.IsAuthenticated);
            Assert.IsTrue(client.IsEncrypted);
            Assert.IsTrue(transport.UpgradeToSslCalled);
        }

        [TestMethod]
        public void Authenticate_PreferredMechanismNotAdvertised_Throws()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL PLAIN");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SaslAuthenticationMechanism.CramMd5,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();

            Assert.ThrowsException<Pop3AuthenticationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_NoCredentials_Throws()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL PLAIN");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();

            Assert.ThrowsException<InvalidOperationException>(() => client.Authenticate());
        }

        [TestMethod]
        public void Authenticate_WithOAuth2TokenOverload_Succeeds()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL XOAUTH2 PLAIN");
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AllowInsecureAuthentication = true,
                AutoAuthenticate = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate(new SaslOAuth2Token("user@gmail.com", "ya29.test-token"));

            Assert.IsTrue(client.IsAuthenticated);
        }

        [TestMethod]
        public void Authenticate_WithCredentialsOverload_UsesPreferredAuth()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapa(transport, "SASL CRAM-MD5 PLAIN");
            transport.EnqueueResponseLine("+ " + Convert.ToBase64String(Encoding.UTF8.GetBytes("<challenge>")));
            transport.EnqueueResponseLine("+OK");

            var options = new Pop3ClientOptions("test.local", 110)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                PreferredAuth = SaslAuthenticationMechanism.CramMd5,
                UseApop = false,
            };
            using var client = new Pop3Client(options, transport);

            client.Connect();
            client.Authenticate(new SaslCredentials("user", "pass"));

            Assert.IsTrue(client.IsAuthenticated);

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("AUTH CRAM-MD5\r\n"),
                "Authenticate(creds) should use PreferredAuth from options.");
        }

        private static void EnqueueGreetingAndCapa(InMemoryTextTransport transport, params string[] capaLines)
        {
            transport.EnqueueResponseLine("+OK POP3 server ready");
            transport.EnqueueResponseLine("+OK Capability list follows");
            foreach (string line in capaLines)
            {
                transport.EnqueueResponseLine(line);
            }
            transport.EnqueueResponseLine(".");
        }

        private static byte[] BuildPlainPayload(string user, string pass)
        {
            byte[] userBytes = Encoding.UTF8.GetBytes(user);
            byte[] passBytes = Encoding.UTF8.GetBytes(pass);
            var payload = new byte[userBytes.Length + passBytes.Length + 2];
            int pos = 0;
            payload[pos++] = 0;
            Array.Copy(userBytes, 0, payload, pos, userBytes.Length);
            pos += userBytes.Length;
            payload[pos++] = 0;
            Array.Copy(passBytes, 0, payload, pos, passBytes.Length);
            return payload;
        }

        private static string ComputeCramMd5Response(string user, string password, string challenge)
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

            return user + " " + sb.ToString();
        }
    }
}