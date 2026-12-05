namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using System;
    using System.Text;
    using SystemText = System.Text.Encoding;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Sasl;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ImapEndToEndTests
    {
        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_ConnectLoginSelectFetch_RoundTripsViaMimeReader()
        {
            string rawMessage =
                "From: alice@example.com\r\n" +
                "To: bob@example.com\r\n" +
                "Subject: End-to-End IMAP Test\r\n" +
                "Date: Mon, 20 Jul 2026 10:00:00 +0000\r\n" +
                "Message-ID: <test@example.com>\r\n" +
                "MIME-Version: 1.0\r\n" +
                "Content-Type: text/plain; charset=utf-8\r\n" +
                "\r\n" +
                "Hello from the mock IMAP server!\r\n";

            byte[] messageBytes = SystemText.UTF8.GetBytes(rawMessage);

            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                string capa = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(capa.StartsWith("A1 CAPABILITY"), "Expected CAPABILITY, got: " + capa);
                session.SendLine("* CAPABILITY IMAP4rev1 STARTTLS");
                session.SendLine("A1 OK CAPABILITY completed");

                string login = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(login.StartsWith("A2 LOGIN"), "Expected LOGIN, got: " + login);
                session.SendLine("A2 OK LOGIN completed");

                string select = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(select.StartsWith("A3 SELECT"), "Expected SELECT, got: " + select);
                session.SendLine("* 1 EXISTS");
                session.SendLine("* 0 RECENT");
                session.SendLine("* OK [UIDVALIDITY 12345]");
                session.SendLine("* OK [UIDNEXT 2]");
                session.SendLine("* FLAGS (\\Seen \\Answered \\Flagged \\Deleted \\Draft)");
                session.SendLine("* OK [PERMANENTFLAGS (\\Seen \\Answered \\Flagged \\Deleted \\Draft \\*)]");
                session.SendLine("A3 OK [READ-WRITE] SELECT completed");

                string fetch = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(fetch.StartsWith("A4 "), "Expected FETCH, got: " + fetch);
                session.SendLiteralResponse("* 1 FETCH (BODY[] {" + messageBytes.Length + "}", messageBytes, ")");
                session.SendLine("A4 OK FETCH completed");

                string logout = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(logout.StartsWith("A5 LOGOUT"), "Expected LOGOUT, got: " + logout);
                session.SendLine("A5 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();

            ImapMailbox mailbox = client.SelectFolder("INBOX");
            Assert.AreEqual(1, mailbox.Exists);
            Assert.AreEqual(12345, mailbox.UidValidity);

            MimeMessage message = client.FetchMessage(
                ImapMessageSet.Single(1), ImapFetchOptions.Body);

            Assert.AreEqual("End-to-End IMAP Test", message.Subject);
            Assert.AreEqual("alice@example.com", message.From.Mailboxes[0].Address);
            Assert.AreEqual("bob@example.com", message.To.Mailboxes[0].Address);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_FetchMessageInfos_ParsesFlagsAndUid()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 3 EXISTS");
                session.SendLine("* OK [UIDVALIDITY 100]");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("* 1 FETCH (UID 101 FLAGS (\\Seen \\Flagged) RFC822.SIZE 1024)");
                session.SendLine("* 2 FETCH (UID 102 FLAGS (\\Answered) RFC822.SIZE 2048)");
                session.SendLine("* 3 FETCH (UID 103 FLAGS () RFC822.SIZE 512)");
                session.SendLine("A4 OK FETCH completed");

                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            var infos = client.FetchMessageInfos(
                ImapMessageSet.All(),
                ImapFetchOptions.Uid | ImapFetchOptions.Flags | ImapFetchOptions.Size);

            Assert.AreEqual(3, infos.Count);
            Assert.AreEqual(101, infos[0].Uid);
            Assert.AreEqual(ImapMessageFlags.Seen | ImapMessageFlags.Flagged, infos[0].Flags);
            Assert.AreEqual(1024, infos[0].Size);
            Assert.AreEqual(102, infos[1].Uid);
            Assert.AreEqual(ImapMessageFlags.Answered, infos[1].Flags);
            Assert.AreEqual(103, infos[2].Uid);
            Assert.AreEqual(ImapMessageFlags.None, infos[2].Flags);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_Noop_KeepsConnectionAlive()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("A3 OK NOOP completed");

                session.ReadCommand();
                session.SendLine("A4 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.Noop();
            client.Disconnect();

            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_ExamineFolder_ReadOnly()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 5 EXISTS");
                session.SendLine("* OK [UIDVALIDITY 200]");
                session.SendLine("A3 OK [READ-ONLY] EXAMINE completed");

                session.ReadCommand();
                session.SendLine("A4 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();

            ImapMailbox mailbox = client.ExamineFolder("INBOX");
            Assert.IsTrue(mailbox.IsReadOnly);
            Assert.AreEqual(5, mailbox.Exists);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_QuotedMailboxName_RoundTrips()
        {
            string folderName = "Sent Items";

            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                string select = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(select.Contains("\"Sent Items\""),
                    "Expected quoted folder name in SELECT: " + select);
                session.SendLine("* 0 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("A4 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder(folderName);
            client.Disconnect();

            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_FetchEnvelope_ParsesSubject()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("* 1 FETCH (ENVELOPE (\"Mon, 20 Jul 2026 10:00:00 +0000\" \"Envelope Test\" ((\"Alice\" NIL \"alice\" \"example.com\")) NIL NIL ((\"Bob\" NIL \"bob\" \"example.com\")) NIL NIL NIL \"<msg123>\"))");
                session.SendLine("A4 OK FETCH completed");

                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            var infos = client.FetchMessageInfos(
                ImapMessageSet.Single(1), ImapFetchOptions.Envelope);

            Assert.AreEqual(1, infos.Count);
            Assert.IsNotNull(infos[0].Envelope);
            Assert.AreEqual("Envelope Test", infos[0].Envelope.Subject);
            Assert.AreEqual("alice@example.com", infos[0].Envelope.From.Mailboxes[0].Address);
            Assert.AreEqual("bob@example.com", infos[0].Envelope.To.Mailboxes[0].Address);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_CloseFolder_ClearsSelection()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("A4 OK CLOSE completed");

                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");
            Assert.IsNotNull(client.SelectedMailbox);

            client.CloseFolder();
            Assert.IsNull(client.SelectedMailbox);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_BadResponse_ThrowsProtocolException()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("A3 BAD malformed command");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();

            Assert.ThrowsException<ImapProtocolException>(() =>
                client.SelectFolder("INBOX"));

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_ListFolders_ParsesHierarchy()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                string list = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(list.StartsWith("A3 LIST"), "Expected LIST, got: " + list);
                session.SendLine("* LIST (\\HasNoChildren) \".\" \"INBOX\"");
                session.SendLine("* LIST (\\HasChildren) \".\" \"Projects\"");
                session.SendLine("* LIST (\\Noselect) \".\" \"Archive\"");
                session.SendLine("A3 OK LIST completed");

                session.ReadCommand();
                session.SendLine("A4 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();

            var folders = client.ListFolders();

            Assert.AreEqual(3, folders.Count);
            Assert.AreEqual("INBOX", folders[0].Name);
            Assert.AreEqual(ImapFolderFlags.HasNoChildren | ImapFolderFlags.Inbox, folders[0].Flags);
            Assert.AreEqual("Projects", folders[1].Name);
            Assert.AreEqual(ImapFolderFlags.HasChildren, folders[1].Flags);
            Assert.AreEqual("Archive", folders[2].Name);
            Assert.AreEqual(ImapFolderFlags.Noselect, folders[2].Flags);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_CreateDeleteRename_FolderLifecycle()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                string create = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(create.StartsWith("A3 CREATE"), "Expected CREATE, got: " + create);
                session.SendLine("A3 OK CREATE completed");

                string rename = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(rename.StartsWith("A4 RENAME"), "Expected RENAME, got: " + rename);
                session.SendLine("A4 OK RENAME completed");

                string delete = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(delete.StartsWith("A5 DELETE"), "Expected DELETE, got: " + delete);
                session.SendLine("A5 OK DELETE completed");

                session.ReadCommand();
                session.SendLine("A6 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();

            client.CreateFolder("TempFolder");
            client.RenameFolder("TempFolder", "RenamedFolder");
            client.DeleteFolder("RenamedFolder");

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_StoreFlags_AddAndRemove()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                string store1 = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(store1.Contains("+FLAGS"), "Expected +FLAGS, got: " + store1);
                session.SendLine("* 1 FETCH (FLAGS (\\Seen \\Flagged))");
                session.SendLine("A4 OK STORE completed");

                string store2 = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(store2.Contains("-FLAGS"), "Expected -FLAGS, got: " + store2);
                session.SendLine("* 1 FETCH (FLAGS (\\Seen))");
                session.SendLine("A5 OK STORE completed");

                session.ReadCommand();
                session.SendLine("A6 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            client.AddFlags(ImapMessageSet.Single(1), ImapMessageFlags.Seen | ImapMessageFlags.Flagged);
            client.RemoveFlags(ImapMessageSet.Single(1), ImapMessageFlags.Flagged);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_CopyMessages_ToArchive()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                string copy = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(copy.StartsWith("A4 COPY"), "Expected COPY, got: " + copy);
                session.SendLine("A4 OK COPY completed");

                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            client.CopyMessages(ImapMessageSet.Single(1), "Archive");

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_MoveMessages_WithCapability()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1 MOVE");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                string move = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(move.StartsWith("A4 MOVE"), "Expected MOVE, got: " + move);
                session.SendLine("* 1 EXPUNGE");
                session.SendLine("A4 OK MOVE completed");

                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            client.MoveMessages(ImapMessageSet.Single(1), "Trash");

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_Expunge_ReturnsExpungedNumbers()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 3 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("* 2 EXPUNGE");
                session.SendLine("A4 OK EXPUNGE completed");

                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            var expunged = client.Expunge();
            Assert.AreEqual(1, expunged.Count);
            Assert.AreEqual(2, expunged[0]);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_GetFolderStatus_ParsesCounts()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* STATUS \"INBOX\" (MESSAGES 5 RECENT 1 UNSEEN 2 UIDNEXT 6 UIDVALIDITY 12345)");
                session.SendLine("A3 OK STATUS completed");

                session.ReadCommand();
                session.SendLine("A4 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();

            ImapMailboxStatus status = client.GetFolderStatus(
                "INBOX",
                ImapStatusItems.Messages | ImapStatusItems.Recent | ImapStatusItems.Unseen |
                ImapStatusItems.UidNext | ImapStatusItems.UidValidity);

            Assert.AreEqual(5, status.Messages);
            Assert.AreEqual(1, status.Recent);
            Assert.AreEqual(2, status.Unseen);
            Assert.AreEqual(6, status.UidNext);
            Assert.AreEqual(12345, status.UidValidity);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_FullFolderLifecycle_CreateSelectFlagMoveDeleteExpunge()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1 MOVE");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("A3 OK CREATE completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("* OK [UIDVALIDITY 100]");
                session.SendLine("A4 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("* 1 FETCH (FLAGS (\\Seen))");
                session.SendLine("A5 OK STORE completed");

                session.ReadCommand();
                session.SendLine("* 1 EXPUNGE");
                session.SendLine("A6 OK MOVE completed");

                session.ReadCommand();
                session.SendLine("A7 OK EXPUNGE completed");

                session.ReadCommand();
                session.SendLine("A8 OK DELETE completed");

                session.ReadCommand();
                session.SendLine("A9 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();

            client.CreateFolder("TempBox");
            client.SelectFolder("TempBox");
            client.AddFlags(ImapMessageSet.Single(1), ImapMessageFlags.Seen);
            client.MoveMessages(ImapMessageSet.Single(1), "Trash");
            client.Expunge();
            client.DeleteFolder("TempBox");

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_SubscribeUnsubscribe_FolderSubscription()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                string sub = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(sub.StartsWith("A3 SUBSCRIBE"), "Expected SUBSCRIBE, got: " + sub);
                session.SendLine("A3 OK SUBSCRIBE completed");

                string lsub = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(lsub.StartsWith("A4 LSUB"), "Expected LSUB, got: " + lsub);
                session.SendLine("* LSUB (\\HasNoChildren) \".\" \"INBOX\"");
                session.SendLine("A4 OK LSUB completed");

                string unsub = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(unsub.StartsWith("A5 UNSUBSCRIBE"), "Expected UNSUBSCRIBE, got: " + unsub);
                session.SendLine("A5 OK UNSUBSCRIBE completed");

                session.ReadCommand();
                session.SendLine("A6 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();

            client.SubscribeFolder("INBOX");
            var subscribed = client.ListSubscribedFolders();
            Assert.AreEqual(1, subscribed.Count);
            Assert.AreEqual("INBOX", subscribed[0].Name);
            client.UnsubscribeFolder("INBOX");

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_Search_ReturnsSequenceNumbers()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 5 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                string search = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(search.StartsWith("A4 SEARCH"), "Expected SEARCH, got: " + search);
                Assert.IsTrue(search.Contains("FROM \"alice\""), "Expected FROM alice, got: " + search);
                Assert.IsTrue(search.Contains("UNSEEN"), "Expected UNSEEN, got: " + search);
                session.SendLine("* SEARCH 1 3 5");
                session.SendLine("A4 OK SEARCH completed");

                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            var results = client.Search(
                ImapSearchCriteria.Create().From("alice").Unseen());

            Assert.AreEqual(3, results.Count);
            Assert.AreEqual(1L, results[0]);
            Assert.AreEqual(3L, results[1]);
            Assert.AreEqual(5L, results[2]);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_SearchUids_ReturnsUids()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 3 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                string search = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(search.StartsWith("A4 UID SEARCH"), "Expected UID SEARCH, got: " + search);
                session.SendLine("* SEARCH 101 103");
                session.SendLine("A4 OK SEARCH completed");

                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            var results = client.SearchUids(ImapSearchCriteria.Create().Unseen());

            Assert.AreEqual(2, results.Count);
            Assert.AreEqual(101L, results[0]);
            Assert.AreEqual(103L, results[1]);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_SearchAndFetch_SearchesThenFetches()
        {
            string rawMessage =
                "From: alice@example.com\r\n" +
                "To: bob@example.com\r\n" +
                "Subject: Search Result\r\n" +
                "\r\n" +
                "Body\r\n";

            byte[] messageBytes = SystemText.UTF8.GetBytes(rawMessage);

            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 5 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("* SEARCH 2 4");
                session.SendLine("A4 OK SEARCH completed");

                session.ReadCommand();
                session.SendLiteralResponse("* 2 FETCH (BODY[] {" + messageBytes.Length + "}", messageBytes, ")");
                session.SendLiteralResponse("* 4 FETCH (BODY[] {" + messageBytes.Length + "}", messageBytes, ")");
                session.SendLine("A5 OK FETCH completed");

                session.ReadCommand();
                session.SendLine("A6 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            var messages = client.SearchAndFetch(
                ImapSearchCriteria.Create().From("alice"),
                ImapFetchOptions.Body);

            Assert.AreEqual(2, messages.Count);
            Assert.AreEqual("Search Result", messages[0].Subject);
            Assert.AreEqual("Search Result", messages[1].Subject);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_SearchWithDateCriteria_ReturnsResults()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 10 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                string search = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(search.Contains("SINCE 20-Jul-2026"),
                    "Expected SINCE date format, got: " + search);
                session.SendLine("* SEARCH 1 2 3");
                session.SendLine("A4 OK SEARCH completed");

                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            var results = client.Search(ImapSearchCriteria.Create().Since(
                new System.DateTimeOffset(2026, 7, 20, 0, 0, 0, TimeSpan.Zero)));

            Assert.AreEqual(3, results.Count);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_SearchWithOrCriteria_ReturnsResults()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 5 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                string search = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(search.Contains("OR"),
                    "Expected OR in search, got: " + search);
                session.SendLine("* SEARCH 1 2 3 4 5");
                session.SendLine("A4 OK SEARCH completed");

                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            var criteria = ImapSearchCriteria.Or(
                ImapSearchCriteria.Create().From("alice"),
                ImapSearchCriteria.Create().From("bob"));
            var results = client.Search(criteria);

            Assert.AreEqual(5, results.Count);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_FetchBodyPart_ReturnsPartialBytes()
        {
            byte[] partialData = SystemText.UTF8.GetBytes("partial body");

            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                string fetch = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(fetch.Contains("BODY.PEEK[1]<0.11>"),
                    "Expected partial FETCH, got: " + fetch);
                session.SendLiteralResponse("* 1 FETCH (BODY[1]<0.11> {" + partialData.Length + "}", partialData, ")");
                session.SendLine("A4 OK FETCH completed");

                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            byte[] result = client.FetchBodyPart(ImapMessageSet.Single(1), "1", 0, 11);

            CollectionAssert.AreEqual(partialData, result);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(30000)]
        public void EndToEnd_SearchEmptyResult_SearchAndFetchReturnsEmpty()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 3 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("* SEARCH");
                session.SendLine("A4 OK SEARCH completed");

                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            });

            server.Start();

            var options = new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
            };

            using var client = new ImapClient(options);
            client.Connect();
            client.Authenticate();
            client.SelectFolder("INBOX");

            var messages = client.SearchAndFetch(
                ImapSearchCriteria.Create().From("nobody"),
                ImapFetchOptions.Body);

            Assert.AreEqual(0, messages.Count);

            client.Disconnect();
            server.WaitForCompletion();
        }
    }
}