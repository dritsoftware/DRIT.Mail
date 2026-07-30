namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using System;

    using DRIT.Mail.Rfc.Sasl;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Live IMAP tests against a real server. These are disabled by default
    ///     and only run when the <c>IMAP_LIVE_TEST=1</c> environment variable is
    ///     set and <c>IMAP_HOST</c>, <c>IMAP_USER</c>, <c>IMAP_PASS</c> are
    ///     configured. Never run in CI.
    /// </summary>
    [TestClass]
    public class ImapLiveTests
    {
        private static bool IsEnabled =>
            Environment.GetEnvironmentVariable("IMAP_LIVE_TEST") == "1" &&
            !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("IMAP_HOST")) &&
            !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("IMAP_USER")) &&
            !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("IMAP_PASS"));

        private static int GetPort()
        {
            string? port = Environment.GetEnvironmentVariable("IMAP_PORT");
            return string.IsNullOrEmpty(port) ? 993 : int.Parse(port);
        }

        private static ImapClientOptions CreateOptions()
        {
            return new ImapClientOptions(
                Environment.GetEnvironmentVariable("IMAP_HOST")!,
                GetPort())
            {
                Credentials = new SaslCredentials(
                    Environment.GetEnvironmentVariable("IMAP_USER")!,
                    Environment.GetEnvironmentVariable("IMAP_PASS")!),
                SslMode = ImapSslMode.Auto,
                RequireEncryption = true,
            };
        }

        [TestMethod]
        public void Live_ConnectAuthenticateListSelectFetch()
        {
            if (!IsEnabled)
            {
                Assert.Inconclusive("Set IMAP_LIVE_TEST=1 and IMAP_HOST/IMAP_USER/IMAP_PASS to run live IMAP tests.");
            }

            var options = CreateOptions();
            using var client = new ImapClient(options);

            client.Connect();
            Assert.IsTrue(client.IsConnected);
            Assert.IsTrue(client.IsEncrypted);

            client.Authenticate();
            Assert.IsTrue(client.IsAuthenticated);

            var folders = client.ListFolders();
            Assert.IsTrue(folders.Count > 0, "Expected at least one folder.");

            ImapMailbox mailbox = client.SelectFolder("INBOX");
            Assert.AreEqual("INBOX", mailbox.Name, ignoreCase: true);
            Assert.IsTrue(mailbox.Exists >= 0);
            Assert.IsTrue(mailbox.UidValidity > 0);

            if (mailbox.Exists > 0)
            {
                var infos = client.FetchMessageInfos(
                    ImapMessageSet.Range(1, 0),
                    ImapFetchOptions.Uid | ImapFetchOptions.Envelope | ImapFetchOptions.Size);

                Assert.IsTrue(infos.Count > 0);

                DRIT.Mail.Mapi.MapiMessage mapi = DRIT.Mail.MailFile.Receive(
                    client, ImapMessageSet.Single(1));
                Assert.IsNotNull(mapi);
            }

            client.Disconnect();
        }
    }
}