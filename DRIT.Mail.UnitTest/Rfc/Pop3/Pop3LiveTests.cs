namespace DRIT.Mail.Rfc.Pop3.UnitTest
{
    using System;

    using DRIT.Mail.Rfc.Sasl;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Live POP3 tests against a real server. These are disabled by default
    ///     and only run when the <c>POP3_LIVE_TEST=1</c> environment variable is
    ///     set and <c>POP3_HOST</c>, <c>POP3_USER</c>, <c>POP3_PASS</c> are
    ///     configured. Never run in CI.
    /// </summary>
    [TestClass]
    public class Pop3LiveTests
    {
        private static bool IsEnabled =>
            Environment.GetEnvironmentVariable("POP3_LIVE_TEST") == "1" &&
            !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("POP3_HOST")) &&
            !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("POP3_USER")) &&
            !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("POP3_PASS"));

        private static int GetPort()
        {
            string? port = Environment.GetEnvironmentVariable("POP3_PORT");
            return string.IsNullOrEmpty(port) ? 995 : int.Parse(port);
        }

        private static Pop3ClientOptions CreateOptions()
        {
            return new Pop3ClientOptions(
                Environment.GetEnvironmentVariable("POP3_HOST")!,
                GetPort())
            {
                Credentials = new SaslCredentials(
                    Environment.GetEnvironmentVariable("POP3_USER")!,
                    Environment.GetEnvironmentVariable("POP3_PASS")!),
                SslMode = Pop3SslMode.Auto,
                RequireEncryption = true,
            };
        }

        [TestMethod]
        public void Live_ConnectAuthenticateListRetrieve()
        {
            if (!IsEnabled)
            {
                Assert.Inconclusive("Set POP3_LIVE_TEST=1 and POP3_HOST/POP3_USER/POP3_PASS to run live POP3 tests.");
            }

            var options = CreateOptions();
            using var client = new Pop3Client(options);

            client.Connect();
            Assert.IsTrue(client.IsConnected);
            Assert.IsTrue(client.IsEncrypted);

            client.Authenticate();
            Assert.IsTrue(client.IsAuthenticated);

            Pop3MailboxStatus status = client.GetMailboxStatus();
            Assert.IsTrue(status.MessageCount >= 0);

            if (status.MessageCount > 0)
            {
                var infos = client.ListMessagesWithUids();
                Assert.AreEqual(status.MessageCount, infos.Count);

                DRIT.Mail.Mapi.MapiMessage mapi = DRIT.Mail.MailFile.Receive(client, 1);
                Assert.IsNotNull(mapi);
            }

            client.Disconnect();
        }
    }
}