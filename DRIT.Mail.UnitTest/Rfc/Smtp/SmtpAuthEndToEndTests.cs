namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Smtp.Auth;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpAuthEndToEndTests
    {
        [TestMethod]
        public void EndToEnd_PlainAuth_RealServer()
        {
            byte[]? receivedData = null;

            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250-PIPELINING");
                session.SendLine("250 AUTH PLAIN LOGIN");

                string? auth = session.ReadLine();
                Assert.IsTrue(auth!.StartsWith("AUTH PLAIN "), "Expected AUTH PLAIN. Got: " + auth);
                session.SendLine("235 2.7.0 OK");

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
                Credentials = new SmtpCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                Timeout = TimeSpan.FromSeconds(10),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            Assert.IsTrue(client.IsAuthenticated);

            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Subject("Auth E2E test")
                .TextBody("Hello after auth!")
                .Build();

            SmtpDeliveryResult result = client.Send(message);

            Assert.IsTrue(result.Success, "Send should succeed after auth. Response: " + result.Response);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();

            Assert.IsNotNull(receivedData, "Server should have received message data.");

            using var ms = new MemoryStream(receivedData);
            var reader = new MimeReader(ms);
            MimeMessage receivedMessage = reader.ReadMessage();

            Assert.AreEqual("Auth E2E test", receivedMessage.Subject);
        }

        [TestMethod]
        public void EndToEnd_LoginAuth_RealServer()
        {
            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250-PIPELINING");
                session.SendLine("250 AUTH PLAIN LOGIN");

                string? auth = session.ReadLine();
                Assert.AreEqual("AUTH LOGIN", auth);

                session.SendLine("334 " + Convert.ToBase64String(Encoding.UTF8.GetBytes("Username:")));

                string? userB64 = session.ReadLine();
                string user = Encoding.UTF8.GetString(Convert.FromBase64String(userB64!));
                Assert.AreEqual("user", user);

                session.SendLine("334 " + Convert.ToBase64String(Encoding.UTF8.GetBytes("Password:")));

                string? passB64 = session.ReadLine();
                string pass = Encoding.UTF8.GetString(Convert.FromBase64String(passB64!));
                Assert.AreEqual("pass", pass);

                session.SendLine("235 2.7.0 OK");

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
                Credentials = new SmtpCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                PreferredAuth = SmtpAuthenticationMechanism.Login,
                Timeout = TimeSpan.FromSeconds(10),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            Assert.IsTrue(client.IsAuthenticated);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();
        }

        [TestMethod]
        public void EndToEnd_CramMd5Auth_RealServer()
        {
            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250-PIPELINING");
                session.SendLine("250 AUTH CRAM-MD5");

                string? auth = session.ReadLine();
                Assert.AreEqual("AUTH CRAM-MD5", auth);

                string challenge = "<test-challenge@example.com>";
                session.SendLine("334 " + Convert.ToBase64String(Encoding.UTF8.GetBytes(challenge)));

                string? responseB64 = session.ReadLine();
                string response = Encoding.UTF8.GetString(Convert.FromBase64String(responseB64!));

                // Response should be "user <hex-hmac>"
                Assert.IsTrue(response.StartsWith("user "), "Response should start with 'user '. Got: " + response);

                session.SendLine("235 2.7.0 OK");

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
                Credentials = new SmtpCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                Timeout = TimeSpan.FromSeconds(10),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            Assert.IsTrue(client.IsAuthenticated);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();
        }

        [TestMethod]
        public void EndToEnd_AuthFailure_ThrowsAndStaysConnected()
        {
            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250-PIPELINING");
                session.SendLine("250 AUTH PLAIN");

                session.ReadLine(); // AUTH PLAIN
                session.SendLine("535 5.7.8 Authentication failed");

                // After auth failure, client should send QUIT.
                session.ReadLine(); // QUIT
                session.SendLine("221 Bye");
            });

            server.Start();

            var options = new SmtpClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
                Credentials = new SmtpCredentials("user", "bad"),
                AllowInsecureAuthentication = true,
                Timeout = TimeSpan.FromSeconds(10),
            };
            using var client = new SmtpClient(options);

            Assert.ThrowsException<SmtpAuthenticationException>(() => client.Connect());

            server.WaitForCompletion();
            server.Dispose();
        }

        [TestMethod]
        public void EndToEnd_XOAuth2Auth_RealServer()
        {
            using var server = new MockSmtpServer(session =>
            {
                session.SendLine("220 mock ESMTP");

                session.ReadLine(); // EHLO
                session.SendLine("250-mock.example.com");
                session.SendLine("250-PIPELINING");
                session.SendLine("250 AUTH XOAUTH2 PLAIN");

                string? auth = session.ReadLine();
                Assert.IsTrue(auth!.StartsWith("AUTH XOAUTH2 "), "Expected AUTH XOAUTH2. Got: " + auth);
                session.SendLine("235 2.7.0 OK");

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
                OAuth2Token = new SmtpOAuth2Token("user@gmail.com", "ya29.test-token"),
                AllowInsecureAuthentication = true,
                Timeout = TimeSpan.FromSeconds(10),
            };
            using var client = new SmtpClient(options);
            client.Connect();

            Assert.IsTrue(client.IsAuthenticated);

            client.Disconnect();

            server.WaitForCompletion();
            server.Dispose();
        }
    }
}