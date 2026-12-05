namespace DRIT.Mail.Rfc.Imap
{
    using System;
    using System.Threading;
    using SystemText = System.Text.Encoding;

    using DRIT.Mail.Rfc.Net.Transport;

    /// <summary>
    ///     Represents an active IMAP IDLE session (RFC 2177). Created by
    ///     <see cref="ImapClient.StartIdle"/>. The session runs a background
    ///     thread that reads server-pushed untagged responses and raises
    ///     events. Callers must marshal event handlers to their own thread.
    ///     To issue any other command on the <see cref="ImapClient"/>, call
    ///     <see cref="Stop"/> (or <see cref="Dispose"/>) first.
    /// </summary>
    /// <remarks>
    ///     The session can last for hours. Every <see cref="ImapClientOptions.IdleKeepaliveInterval"/> it ends IDLE
    ///     with <c>DONE</c> and issues it again (a server drops a client that is silent for 30 minutes, RFC 2177 §3);
    ///     the read timeout of the connection is the keepalive interval plus <see cref="ImapClientOptions.Timeout"/>
    ///     while IDLE lasts, so a quiet mailbox does not time out. A server that ends IDLE by itself more than
    ///     <see cref="ImapClientOptions.IdleReissueLimit"/> times in a row ends the session with an error. An exception of an
    ///     event handler of the caller is reported by <see cref="Error"/> and does not end the session.
    /// </remarks>
    public sealed class ImapIdleSession : IDisposable
    {
        private readonly ImapClient client;
        private readonly ITextProtocolTransport transport;
        private readonly ImapCommandSender sender;
        private readonly ImapClientOptions options;
        private readonly Thread bgThread;
        private readonly object syncLock = new object();

        private string currentIdleTag;
        private bool stopRequested;
        private bool disposed;

        // the state of the IDLE command, under syncLock: the server is idling (the continuation was read), DONE was sent
        // for it, and the DONE was the keepalive (the server ending IDLE then is expected)
        private bool idling;
        private bool doneSent;
        private bool keepaliveDone;

        private int reissueCount;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapIdleSession"/> class.
        ///     Internal — created only by <see cref="ImapClient.StartIdle"/> after
        ///     the initial <c>IDLE</c> command has been sent and the <c>+</c>
        ///     continuation received.
        /// </summary>
        internal ImapIdleSession(
            ImapClient client,
            ITextProtocolTransport transport,
            ImapCommandSender sender,
            ImapClientOptions options,
            string idleTag)
        {
            this.client = client ?? throw new ArgumentNullException(nameof(client));
            this.transport = transport ?? throw new ArgumentNullException(nameof(transport));
            this.sender = sender ?? throw new ArgumentNullException(nameof(sender));
            this.options = options ?? throw new ArgumentNullException(nameof(options));
            this.currentIdleTag = idleTag;
            this.idling = true;

            this.bgThread = new Thread(this.Run)
            {
                IsBackground = true,
                Name = "ImapIdle",
            };
            this.bgThread.Start();
        }

        /// <summary>
        ///     Raised when the server reports a new message count
        ///     (<c>* N EXISTS</c>, where the count increased).
        /// </summary>
        public event EventHandler<ImapExistsEventArgs>? MessageArrived;

        /// <summary>
        ///     Raised when the server reports a message was permanently removed
        ///     (<c>* N EXPUNGE</c>).
        /// </summary>
        public event EventHandler<ImapExpungeEventArgs>? MessageExpunged;

        /// <summary>
        ///     Raised when the server reports a new recent-message count
        ///     (<c>* N RECENT</c>).
        /// </summary>
        public event EventHandler<ImapRecentEventArgs>? RecentChanged;

        /// <summary>
        ///     Raised when the server reports a flag change on a message
        ///     (<c>* N FETCH (FLAGS (...))</c>).
        /// </summary>
        public event EventHandler<ImapFlagsChangedEventArgs>? FlagsChanged;

        /// <summary>
        ///     Raised when the session fails (the connection is lost, the server misbehaves) or an event handler of the
        ///     caller throws. After a failure of the session the session has ended.
        /// </summary>
        public event EventHandler<ImapIdleErrorEventArgs>? Error;

        /// <summary>
        ///     Gets a value indicating whether the session is running: it was not stopped and its thread is alive.
        /// </summary>
        public bool IsActive
        {
            get
            {
                lock (this.syncLock)
                {
                    return !this.stopRequested && this.bgThread.IsAlive;
                }
            }
        }

        /// <summary>
        ///     Ends the session: sends <c>DONE</c> and waits (at most <see cref="ImapClientOptions.Timeout"/>) for the
        ///     server to end the IDLE command.
        /// </summary>
        public void Stop()
        {
            lock (this.syncLock)
            {
                if (this.stopRequested)
                {
                    return;
                }

                this.stopRequested = true;
            }

            // when the session is between two IDLE commands (a keepalive ended one), the thread sends the DONE for the
            // next one as soon as the server idles
            this.SendDone(false);

            if (this.bgThread.IsAlive && Thread.CurrentThread != this.bgThread)
            {
                this.bgThread.Join(this.options.Timeout == Timeout.InfiniteTimeSpan ? Timeout.Infinite : (int)Math.Min(this.options.Timeout.TotalMilliseconds, int.MaxValue));
            }
        }

        /// <summary>
        ///     Stops the session.
        /// </summary>
        public void Dispose()
        {
            if (this.disposed)
            {
                return;
            }

            this.disposed = true;
            this.Stop();
        }

        private void Run()
        {
            Timer? keepaliveTimer = null;

            try
            {
                if (this.options.IdleKeepaliveInterval > TimeSpan.Zero)
                {
                    int intervalMs = (int)Math.Min(this.options.IdleKeepaliveInterval.TotalMilliseconds, int.MaxValue);
                    keepaliveTimer = new Timer(
                        _ => this.OnKeepalive(),
                        null,
                        intervalMs,
                        intervalMs);
                }

                while (true)
                {
                    ImapResponse response = ImapResponseReader.ReadResponse(this.transport);

                    if (response.Kind == ImapResponseKind.Tagged &&
                        response.Tag == this.currentIdleTag)
                    {
                        bool shouldStop;
                        bool expected;
                        lock (this.syncLock)
                        {
                            this.idling = false;
                            this.doneSent = false;
                            expected = this.keepaliveDone;
                            this.keepaliveDone = false;
                            shouldStop = this.stopRequested;
                        }

                        if (shouldStop)
                        {
                            break;
                        }

                        // IDLE that the keepalive ended is issued again as often as it takes; IDLE that the server ended by
                        // itself is counted, so that a server that never lets it rest ends the session
                        if (expected)
                        {
                            this.reissueCount = 0;
                        }
                        else
                        {
                            this.reissueCount++;
                            if (this.reissueCount > this.options.IdleReissueLimit)
                            {
                                this.OnError(new ImapException(
                                    "IDLE reissue limit (" + this.options.IdleReissueLimit +
                                    ") reached without Stop()."));
                                break;
                            }
                        }

                        this.currentIdleTag = this.sender.Send(ImapCommandFormatter.Idle());
                        ImapResponseReader.ReadContinuation(this.transport);

                        bool stopMeanwhile;
                        lock (this.syncLock)
                        {
                            this.idling = true;
                            stopMeanwhile = this.stopRequested;
                        }

                        // Stop came while IDLE was issued again: its DONE could not be sent then
                        if (stopMeanwhile)
                        {
                            this.SendDone(false);
                        }
                    }
                    else if (response.Kind == ImapResponseKind.Untagged)
                    {
                        this.DispatchUntagged(response);
                    }
                }
            }
            catch (Exception ex)
            {
                this.OnError(ex);
            }
            finally
            {
                keepaliveTimer?.Dispose();
                lock (this.syncLock)
                {
                    this.idling = false;
                }

                this.client.OnIdleStopped();
            }
        }

        private void OnKeepalive()
        {
            lock (this.syncLock)
            {
                if (this.stopRequested)
                {
                    return;
                }
            }

            this.SendDone(true);
        }

        /// <summary>Ends the IDLE command that is running, once; nothing is sent when none is running.</summary>
        private void SendDone(bool keepalive)
        {
            lock (this.syncLock)
            {
                if (!this.idling || this.doneSent)
                {
                    return;
                }

                this.doneSent = true;
                this.keepaliveDone = keepalive;
            }

            try
            {
                byte[] doneBytes = SystemText.ASCII.GetBytes("DONE\r\n");
                this.transport.Write(doneBytes);
                this.transport.Flush();
            }
            catch
            {
                // the connection is gone: the thread that reads finds it out
            }
        }

        private void DispatchUntagged(ImapResponse response)
        {
            string text = response.Text;
            long n = ImapParser.ParseNumberKeyword(text, out string? keyword);

            if (string.Equals(keyword, "EXISTS", StringComparison.OrdinalIgnoreCase))
            {
                this.Raise(this.MessageArrived, new ImapExistsEventArgs((int)n));
            }
            else if (string.Equals(keyword, "EXPUNGE", StringComparison.OrdinalIgnoreCase))
            {
                this.Raise(this.MessageExpunged, new ImapExpungeEventArgs((int)n));
            }
            else if (string.Equals(keyword, "RECENT", StringComparison.OrdinalIgnoreCase))
            {
                this.Raise(this.RecentChanged, new ImapRecentEventArgs((int)n));
            }
            else if (text.IndexOf("FETCH", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                ImapMessageInfo info;
                try
                {
                    info = ImapParser.ParseFetchResponse(text, response.Literals);
                }
                catch (ImapProtocolException)
                {
                    // a response that cannot be read is not a change of flags
                    return;
                }

                this.Raise(this.FlagsChanged, new ImapFlagsChangedEventArgs((int)info.SequenceNumber, info.Flags));
            }
        }

        /// <summary>Raises an event; an exception of the handler of the caller is reported and does not end the session.</summary>
        private void Raise<T>(EventHandler<T>? handler, T args)
            where T : EventArgs
        {
            if (handler == null)
            {
                return;
            }

            try
            {
                handler(this, args);
            }
            catch (Exception ex)
            {
                this.OnError(ex);
            }
        }

        private void OnError(Exception ex)
        {
            try
            {
                this.Error?.Invoke(this, new ImapIdleErrorEventArgs(ex));
            }
            catch (Exception)
            {
                // the handler of the errors failed: there is nobody left to tell
            }
        }
    }
}
