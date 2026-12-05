namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using DRIT.Mail.Rfc.Net.UnitTest.Transport;
    using DRIT.Mail.Rfc.Sasl;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ImapFolderTests
    {
        private static void EnqueueGreetingAndCapability(InMemoryTextTransport transport)
        {
            transport.EnqueueResponseLine("* OK IMAP mock ready");
            transport.EnqueueResponseLine("* CAPABILITY IMAP4rev1");
            transport.EnqueueResponseLine("A1 OK CAPABILITY completed");
        }

        [TestMethod]
        public void ListFolders_ParsesListResponses()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("* LIST (\\HasNoChildren) \".\" \"INBOX\"");
            transport.EnqueueResponseLine("* LIST (\\HasChildren) \".\" \"Projects\"");
            transport.EnqueueResponseLine("* LIST (\\Noselect \\HasChildren) \".\" \"Archive\"");
            transport.EnqueueResponseLine("A3 OK LIST completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            var folders = client.ListFolders();

            Assert.AreEqual(3, folders.Count);
            Assert.AreEqual("INBOX", folders[0].Name);
            Assert.AreEqual(".", folders[0].Delimiter);
            Assert.AreEqual(ImapFolderFlags.HasNoChildren | ImapFolderFlags.Inbox, folders[0].Flags);
            Assert.AreEqual("Projects", folders[1].Name);
            Assert.AreEqual(ImapFolderFlags.HasChildren, folders[1].Flags);
            Assert.AreEqual("Archive", folders[2].Name);
            Assert.AreEqual(ImapFolderFlags.Noselect | ImapFolderFlags.HasChildren, folders[2].Flags);
        }

        [TestMethod]
        public void ListFolders_WithReferenceAndPattern_SendsCorrectCommand()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("A3 OK LIST completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            client.ListFolders("", "%");

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("LIST \"\" \"%\""),
                "Expected LIST with reference and pattern, got: " + written);
        }

        [TestMethod]
        public void ListSubscribedFolders_ParsesLsubResponses()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("* LSUB (\\HasNoChildren) \".\" \"INBOX\"");
            transport.EnqueueResponseLine("* LSUB (\\HasChildren) \".\" \"Projects\"");
            transport.EnqueueResponseLine("A3 OK LSUB completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            var folders = client.ListSubscribedFolders();

            Assert.AreEqual(2, folders.Count);
            Assert.AreEqual("INBOX", folders[0].Name);
            Assert.AreEqual("Projects", folders[1].Name);
        }

        [TestMethod]
        public void ListFolders_EmptyResult_ReturnsEmptyList()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("A3 OK LIST completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            var folders = client.ListFolders();
            Assert.AreEqual(0, folders.Count);
        }

        [TestMethod]
        public void ListFolders_DecodesModifiedUtf7()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("* LIST (\\HasNoChildren) \".\" \"&AOk-\"");
            transport.EnqueueResponseLine("A3 OK LIST completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            var folders = client.ListFolders();
            Assert.AreEqual(1, folders.Count);
            Assert.AreEqual("\u00E9", folders[0].Name);
        }

        [TestMethod]
        public void CreateFolder_SendsCreateCommand()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("A3 OK CREATE completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            client.CreateFolder("NewFolder");

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("CREATE NewFolder"),
                "Expected CREATE command, got: " + written);
        }

        [TestMethod]
        public void DeleteFolder_SendsDeleteCommand()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("A3 OK DELETE completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            client.DeleteFolder("OldFolder");

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("DELETE OldFolder"),
                "Expected DELETE command, got: " + written);
        }

        [TestMethod]
        public void RenameFolder_SendsRenameCommand()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("A3 OK RENAME completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            client.RenameFolder("OldName", "NewName");

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("RENAME OldName NewName"),
                "Expected RENAME command, got: " + written);
        }

        [TestMethod]
        public void SubscribeFolder_SendsSubscribeCommand()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("A3 OK SUBSCRIBE completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            client.SubscribeFolder("INBOX");

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("SUBSCRIBE INBOX"),
                "Expected SUBSCRIBE command, got: " + written);
        }

        [TestMethod]
        public void UnsubscribeFolder_SendsUnsubscribeCommand()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("A3 OK UNSUBSCRIBE completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            client.UnsubscribeFolder("INBOX");

            string written = transport.GetWrittenText();
            Assert.IsTrue(written.Contains("UNSUBSCRIBE INBOX"),
                "Expected UNSUBSCRIBE command, got: " + written);
        }

        [TestMethod]
        public void GetFolderStatus_ParsesStatusResponse()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("* STATUS \"INBOX\" (MESSAGES 5 RECENT 2 UNSEEN 3 UIDNEXT 6 UIDVALIDITY 12345)");
            transport.EnqueueResponseLine("A3 OK STATUS completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            ImapMailboxStatus status = client.GetFolderStatus(
                "INBOX",
                ImapStatusItems.Messages | ImapStatusItems.Recent | ImapStatusItems.Unseen |
                ImapStatusItems.UidNext | ImapStatusItems.UidValidity);

            Assert.AreEqual(5, status.Messages);
            Assert.AreEqual(2, status.Recent);
            Assert.AreEqual(3, status.Unseen);
            Assert.AreEqual(6, status.UidNext);
            Assert.AreEqual(12345, status.UidValidity);
        }

        [TestMethod]
        public void GetFolderStatus_PartialItems_ReturnsOnlyRequested()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("* STATUS \"INBOX\" (MESSAGES 10 UNSEEN 4)");
            transport.EnqueueResponseLine("A3 OK STATUS completed");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            ImapMailboxStatus status = client.GetFolderStatus(
                "INBOX", ImapStatusItems.Messages | ImapStatusItems.Unseen);

            Assert.AreEqual(10, status.Messages);
            Assert.AreEqual(4, status.Unseen);
            Assert.IsNull(status.Recent);
            Assert.IsNull(status.UidNext);
            Assert.IsNull(status.UidValidity);
        }

        [TestMethod]
        public void CreateFolder_Failure_ThrowsProtocolException()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("A3 NO mailbox already exists");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            Assert.ThrowsException<ImapProtocolException>(() =>
                client.CreateFolder("INBOX"));
        }

        [TestMethod]
        public void DeleteFolder_Failure_ThrowsProtocolException()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("A3 NO mailbox has children");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            Assert.ThrowsException<ImapProtocolException>(() =>
                client.DeleteFolder("Projects"));
        }

        [TestMethod]
        public void RenameFolder_Failure_ThrowsProtocolException()
        {
            var transport = new InMemoryTextTransport();
            EnqueueGreetingAndCapability(transport);
            transport.EnqueueResponseLine("A2 OK LOGIN completed");
            transport.EnqueueResponseLine("A3 NO cannot rename INBOX");

            var options = new ImapClientOptions("test.local", 143)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
            };
            using var client = new ImapClient(options, transport);
            client.Connect();
            client.Authenticate();

            Assert.ThrowsException<ImapProtocolException>(() =>
                client.RenameFolder("INBOX", "Something"));
        }
    }
}