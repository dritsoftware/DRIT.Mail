namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.Threading;

    using DRIT.Mail.Rfc.Sasl;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     An IDLE session lasts for hours: a quiet mailbox must not time out, the keepalive must not use up the
    ///     reissue limit, and a stop at any moment (also while IDLE is being issued again) must end the session.
    /// </summary>
    [TestClass]
    public class ImapIdleDurationTests
    {
        private static ImapClientOptions Options(MockImapServer server, TimeSpan timeout, TimeSpan keepalive, int reissueLimit = 10)
        {
            return new ImapClientOptions("127.0.0.1", server.Port)
            {
                AutoConnect = false,
                AutoAuthenticate = false,
                Credentials = new SaslCredentials("user", "pass"),
                AllowInsecureAuthentication = true,
                SslMode = ImapSslMode.None,
                Timeout = timeout,
                IdleKeepaliveInterval = keepalive,
                IdleReissueLimit = reissueLimit,
            };
        }

        private static void Prepare(MockImapSession session)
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
        }

        private static string Tag(string command)
        {
            return command.Split(' ')[0];
        }

        [TestMethod]
        [Timeout(30000)]
        public void QuietMailbox_DoesNotTimeOutBeforeTheKeepalive()
        {
            int arrived = -1;
            Exception error = null;
            using (var server = new MockImapServer(session =>
            {
                Prepare(session);
                string idle = session.ReadCommand();
                session.SendLine("+ idling");

                // nothing for longer than the timeout of a command (1 s), then a message
                Thread.Sleep(2500);
                session.SendLine("* 5 EXISTS");

                Assert.AreEqual("DONE", session.ReadCommand());
                session.SendLine(Tag(idle) + " OK IDLE terminated");
                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            }))
            {
                server.Start();
                using (var client = new ImapClient(Options(server, TimeSpan.FromSeconds(1), TimeSpan.FromMinutes(3))))
                {
                    client.Connect();
                    client.Authenticate();
                    client.SelectFolder("INBOX");

                    var idle = client.StartIdle();
                    idle.MessageArrived += (s, e) => arrived = e.Count;
                    idle.Error += (s, e) => error = e.Error;

                    Thread.Sleep(3200);
                    Assert.IsNull(error, "the session of a quiet mailbox must not end: " + error);
                    Assert.AreEqual(5, arrived);
                    Assert.IsTrue(idle.IsActive);

                    idle.Stop();
                    client.Disconnect();
                    server.WaitForCompletion();
                }
            }
        }

        [TestMethod]
        [Timeout(30000)]
        public void Keepalive_DoesNotUseUpTheReissueLimit()
        {
            Exception error = null;
            int reissues = 0;
            using (var server = new MockImapServer(session =>
            {
                Prepare(session);
                string idle = session.ReadCommand();
                session.SendLine("+ idling");
                while (true)
                {
                    string command = session.ReadCommand();
                    if (command == null)
                    {
                        return;
                    }

                    if (command != "DONE")
                    {
                        session.SendLine(Tag(command) + " OK LOGOUT completed");
                        return;
                    }

                    // the client ends IDLE by itself (the keepalive) and issues it again
                    session.SendLine(Tag(idle) + " OK IDLE terminated");
                    string next = session.ReadCommand();
                    if (next == null || !next.EndsWith(" IDLE"))
                    {
                        session.SendLine((next == null ? "A99" : Tag(next)) + " OK LOGOUT completed");
                        return;
                    }

                    idle = next;
                    Interlocked.Increment(ref reissues);
                    session.SendLine("+ idling");
                }
            }))
            {
                server.Start();

                // a reissue limit of 2 and a keepalive every 150 ms: more than 2 reissues must not end the session
                using (var client = new ImapClient(Options(server, TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(150), 2)))
                {
                    client.Connect();
                    client.Authenticate();
                    client.SelectFolder("INBOX");

                    var idle = client.StartIdle();
                    idle.Error += (s, e) => error = e.Error;

                    Thread.Sleep(1200);
                    Assert.IsNull(error, "keepalives are not unexpected endings of IDLE: " + error);
                    Assert.IsTrue(Volatile.Read(ref reissues) > 3, "IDLE was issued again " + reissues + " times");
                    Assert.IsTrue(idle.IsActive);

                    idle.Stop();
                    client.Disconnect();
                }
            }
        }

        [TestMethod]
        [Timeout(30000)]
        public void ServerThatEndsIdleAgainAndAgain_EndsTheSessionWithAnError()
        {
            Exception error = null;
            var ended = new ManualResetEventSlim();
            using (var server = new MockImapServer(session =>
            {
                Prepare(session);
                string idle = session.ReadCommand();
                session.SendLine("+ idling");
                for (int i = 0; i < 6; i++)
                {
                    // the server ends IDLE with no DONE from the client
                    session.SendLine(Tag(idle) + " OK IDLE terminated");
                    string next = session.ReadCommand();
                    if (next == null || !next.EndsWith(" IDLE"))
                    {
                        return;
                    }

                    idle = next;
                    session.SendLine("+ idling");
                }

                session.ReadCommand();
            }))
            {
                server.Start();
                using (var client = new ImapClient(Options(server, TimeSpan.FromSeconds(5), TimeSpan.FromMinutes(3), 3)))
                {
                    client.Connect();
                    client.Authenticate();
                    client.SelectFolder("INBOX");

                    var idle = client.StartIdle();
                    idle.Error += (s, e) => { error = e.Error; ended.Set(); };

                    Assert.IsTrue(ended.Wait(10000), "the limit has to end a server that does not let IDLE rest");
                    StringAssert.Contains(error.Message, "reissue limit");
                    Assert.IsFalse(client.IsIdleActive);
                }
            }
        }

        [TestMethod]
        [Timeout(30000)]
        public void HandlerThatThrows_DoesNotEndTheSession()
        {
            var seen = new List<int>();
            Exception error = null;
            using (var server = new MockImapServer(session =>
            {
                Prepare(session);
                string idle = session.ReadCommand();
                session.SendLine("+ idling");
                Thread.Sleep(100);
                session.SendLine("* 2 EXISTS");
                Thread.Sleep(100);
                session.SendLine("* 3 EXISTS");
                Assert.AreEqual("DONE", session.ReadCommand());
                session.SendLine(Tag(idle) + " OK IDLE terminated");
                session.ReadCommand();
                session.SendLine("A5 OK LOGOUT completed");
            }))
            {
                server.Start();
                using (var client = new ImapClient(Options(server, TimeSpan.FromSeconds(5), TimeSpan.FromMinutes(3))))
                {
                    client.Connect();
                    client.Authenticate();
                    client.SelectFolder("INBOX");

                    var idle = client.StartIdle();
                    idle.MessageArrived += (s, e) =>
                    {
                        seen.Add(e.Count);
                        throw new InvalidOperationException("the handler of the caller fails");
                    };
                    idle.Error += (s, e) => error = e.Error;

                    Thread.Sleep(700);
                    Assert.AreEqual(2, seen.Count, "the second message is seen although the handler failed for the first");
                    Assert.IsTrue(idle.IsActive);
                    Assert.IsNotNull(error, "the failure of the handler is reported");

                    idle.Stop();
                    client.Disconnect();
                    server.WaitForCompletion();
                }
            }
        }

        [TestMethod]
        [Timeout(30000)]
        public void StopWhileTheKeepaliveReissuesIdle_EndsTheSession()
        {
            using (var server = new MockImapServer(session =>
            {
                Prepare(session);
                string idle = session.ReadCommand();
                session.SendLine("+ idling");
                while (true)
                {
                    string command = session.ReadCommand();
                    if (command == null)
                    {
                        return;
                    }

                    if (command == "DONE")
                    {
                        session.SendLine(Tag(idle) + " OK IDLE terminated");
                        // the next command is a new IDLE, or the logout after the stop
                        string next = session.ReadCommand();
                        if (next == null || !next.EndsWith(" IDLE"))
                        {
                            session.SendLine((next == null ? "A99" : Tag(next)) + " OK LOGOUT completed");
                            return;
                        }

                        idle = next;
                        session.SendLine("+ idling");
                    }
                }
            }))
            {
                server.Start();
                using (var client = new ImapClient(Options(server, TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(20), 1000)))
                {
                    client.Connect();
                    client.Authenticate();
                    client.SelectFolder("INBOX");

                    // a keepalive every 20 ms: the Stop comes at all kinds of moments of the cycle
                    for (int i = 0; i < 5; i++)
                    {
                        var idle = client.StartIdle();
                        Thread.Sleep(30 + (i * 7));
                        idle.Stop();
                        Assert.IsFalse(client.IsIdleActive, "the session of round " + i + " has ended");
                    }

                    client.Disconnect();
                }
            }
        }
    }
}
