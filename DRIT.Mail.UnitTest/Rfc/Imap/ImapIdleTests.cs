namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using System;
    using System.Threading;

    using DRIT.Mail.Rfc.Sasl;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ImapIdleTests
    {
        [TestMethod]
        [Timeout(15000)]
        public void StartIdle_SendsIdleCommand()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1 IDLE");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                string idle = session.ReadCommand() ?? string.Empty;
                Assert.IsTrue(idle.EndsWith(" IDLE"), "Expected IDLE command, got: " + idle);
                session.SendLine("+ idling");

                string done = session.ReadCommand() ?? string.Empty;
                Assert.AreEqual("DONE", done, "Expected DONE, got: " + done);
                session.SendLine("A4 OK IDLE terminated");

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

            var idle = client.StartIdle();
            Assert.IsTrue(client.IsIdleActive);

            idle.Stop();
            Assert.IsFalse(client.IsIdleActive);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(15000)]
        public void Idle_MessageArrived_RaisesEvent()
        {
            int eventCount = -1;

            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1 IDLE");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("+ idling");
                Thread.Sleep(200);
                session.SendLine("* 6 EXISTS");
                Thread.Sleep(200);

                session.ReadCommand();
                session.SendLine("A4 OK IDLE terminated");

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

            var idle = client.StartIdle();
            idle.MessageArrived += (s, e) => { eventCount = e.Count; };

            Thread.Sleep(600);
            idle.Stop();

            Assert.AreEqual(6, eventCount, "MessageArrived event was not raised with correct count.");

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(15000)]
        public void Idle_MessageExpunged_RaisesEvent()
        {
            int expungedSeq = 0;

            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1 IDLE");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 3 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("+ idling");
                Thread.Sleep(200);
                session.SendLine("* 2 EXPUNGE");
                Thread.Sleep(200);

                session.ReadCommand();
                session.SendLine("A4 OK IDLE terminated");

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

            var idle = client.StartIdle();
            idle.MessageExpunged += (s, e) => { expungedSeq = e.SequenceNumber; };

            Thread.Sleep(600);
            idle.Stop();

            Assert.AreEqual(2, expungedSeq, "MessageExpunged event was not raised with correct sequence number.");

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(15000)]
        public void Idle_RecentChanged_RaisesEvent()
        {
            int recentCount = 0;

            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1 IDLE");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("+ idling");
                Thread.Sleep(200);
                session.SendLine("* 3 RECENT");
                Thread.Sleep(200);

                session.ReadCommand();
                session.SendLine("A4 OK IDLE terminated");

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

            var idle = client.StartIdle();
            idle.RecentChanged += (s, e) => { recentCount = e.Count; };

            Thread.Sleep(600);
            idle.Stop();

            Assert.AreEqual(3, recentCount, "RecentChanged event was not raised with correct count.");

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(15000)]
        public void Idle_FlagsChanged_RaisesEvent()
        {
            int changedSeq = 0;
            ImapMessageFlags changedFlags = ImapMessageFlags.None;

            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1 IDLE");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("+ idling");
                Thread.Sleep(200);
                session.SendLine("* 1 FETCH (FLAGS (\\Seen \\Flagged))");
                Thread.Sleep(200);

                session.ReadCommand();
                session.SendLine("A4 OK IDLE terminated");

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

            var idle = client.StartIdle();
            idle.FlagsChanged += (s, e) =>
            {
                changedSeq = e.SequenceNumber;
                changedFlags = e.Flags;
            };

            Thread.Sleep(600);
            idle.Stop();

            Assert.AreEqual(1, changedSeq, "FlagsChanged event was not raised with correct sequence number.");
            Assert.AreEqual(ImapMessageFlags.Seen | ImapMessageFlags.Flagged, changedFlags);

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(15000)]
        public void Idle_Stop_ReturnsToCommandMode()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1 IDLE");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("+ idling");
                Thread.Sleep(300);

                session.ReadCommand();
                session.SendLine("A4 OK IDLE terminated");

                session.ReadCommand();
                session.SendLine("A5 OK NOOP completed");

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

            var idle = client.StartIdle();
            Thread.Sleep(300);
            idle.Stop();
            Assert.IsFalse(client.IsIdleActive);

            client.Noop();

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(15000)]
        public void Idle_CommandDuringIdle_Throws()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1 IDLE");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("+ idling");
                Thread.Sleep(800);

                session.ReadCommand();
                session.SendLine("A4 OK IDLE terminated");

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

            var idle = client.StartIdle();
            Thread.Sleep(200);
            Assert.ThrowsException<ImapIdleActiveException>(() => client.Noop());

            Thread.Sleep(300);
            idle.Stop();

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(15000)]
        public void Idle_WithoutCapability_Throws()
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
            client.SelectFolder("INBOX");

            Assert.ThrowsException<ImapProtocolException>(() => client.StartIdle());

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(15000)]
        public void Idle_WithoutMailboxSelected_Throws()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1 IDLE");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("A3 OK LOGOUT completed");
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

            Assert.ThrowsException<ImapMailboxNotSelectedException>(() => client.StartIdle());

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(15000)]
        public void Idle_TransportError_RaisesErrorEvent()
        {
            Exception? errorEx = null;

            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1 IDLE");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("+ idling");
                Thread.Sleep(200);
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

            var idle = client.StartIdle();
            idle.Error += (s, e) => { errorEx = e.Error; };

            Thread.Sleep(1500);
            Assert.IsNotNull(errorEx, "Error event should have been raised.");
            Assert.IsFalse(client.IsIdleActive);

            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(15000)]
        public void Idle_MultipleEvents_AllRaised()
        {
            int existsCount = 0;
            int expungeCount = 0;

            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1 IDLE");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("+ idling");
                Thread.Sleep(200);
                session.SendLine("* 2 EXISTS");
                Thread.Sleep(100);
                session.SendLine("* 1 EXPUNGE");
                Thread.Sleep(200);

                session.ReadCommand();
                session.SendLine("A4 OK IDLE terminated");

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

            var idle = client.StartIdle();
            idle.MessageArrived += (s, e) => { existsCount = e.Count; };
            idle.MessageExpunged += (s, e) => { expungeCount = e.SequenceNumber; };

            Thread.Sleep(700);
            idle.Stop();

            Assert.AreEqual(2, existsCount, "MessageArrived event was not raised.");
            Assert.AreEqual(1, expungeCount, "MessageExpunged event was not raised.");

            client.Disconnect();
            server.WaitForCompletion();
        }

        [TestMethod]
        [Timeout(15000)]
        public void Idle_Dispose_StopsSession()
        {
            using var server = new MockImapServer(session =>
            {
                session.SendLine("* OK mock IMAP ready");

                session.ReadCommand();
                session.SendLine("* CAPABILITY IMAP4rev1 IDLE");
                session.SendLine("A1 OK done");

                session.ReadCommand();
                session.SendLine("A2 OK LOGIN completed");

                session.ReadCommand();
                session.SendLine("* 1 EXISTS");
                session.SendLine("A3 OK SELECT completed");

                session.ReadCommand();
                session.SendLine("+ idling");
                Thread.Sleep(300);

                session.ReadCommand();
                session.SendLine("A4 OK IDLE terminated");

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

            var idle = client.StartIdle();
            Thread.Sleep(200);
            idle.Dispose();
            Assert.IsFalse(client.IsIdleActive);

            client.Disconnect();
            server.WaitForCompletion();
        }
    }
}