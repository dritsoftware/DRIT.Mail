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
        private int reissueCount;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapIdleSession"/> class.
        ///     Internal — created only by <see cref="ImapClient.StartIdle"/> after
        ///     the initial <c>IDLE</c> command has been sent and the <c>+</c>
        ///     continuation received.
        /// </summary>
        /// <param name="client">The owning client.</param>
        /// <param name="transport">The transport to read from.</param>
        /// <param name="sender">The command sender for re-issuing IDLE.</param>
        /// <param name="options">The client options (keepalive, reissue limit).</param>
        /// <param name="idleTag">The tag assigned to the initial IDLE command.</param>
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
        ///     Raised when the transport or protocol encounters an error during
        ///     IDLE. After this event fires, the session is no longer active.
        /// </summary>
        public event EventHandler<ImapIdleErrorEventArgs>? Error;

        /// <summary>
        ///     Gets a value indicating whether the IDLE session is still
        ///     running (the background thread is alive and <see cref="Stop"/>
        ///     has not been called).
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
        ///     Stops the IDLE session by sending <c>DONE</c>, waiting for the
        ///     tagged <c>OK</c>, and joining the background thread. Safe to call
        ///     multiple times.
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

            this.SendDone();

            if (this.bgThread.IsAlive)
            {
                this.bgThread.Join(this.options.Timeout);
            }
        }

        /// <summary>
        ///     Stops the session (if still active) and releases resources.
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
                    int intervalMs = (int)this.options.IdleKeepaliveInterval.TotalMilliseconds;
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
                        lock (this.syncLock)
                        {
                            shouldStop = this.stopRequested;
                        }

                        if (shouldStop)
                        {
                            break;
                        }

                        this.reissueCount++;
                        if (this.reissueCount > this.options.IdleReissueLimit)
                        {
                            this.OnError(new ImapException(
                                "IDLE reissue limit (" + this.options.IdleReissueLimit +
                                ") reached without Stop()."));
                            break;
                        }

                        this.currentIdleTag = this.sender.Send(ImapCommandFormatter.Idle());
                        ImapResponseReader.ReadContinuation(this.transport);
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

            this.SendDone();
        }

        private void SendDone()
        {
            try
            {
                byte[] doneBytes = SystemText.ASCII.GetBytes("DONE\r\n");
                this.transport.Write(doneBytes);
                this.transport.Flush();
            }
            catch
            {
            }
        }

        private void DispatchUntagged(ImapResponse response)
        {
            string text = response.Text;
            long n = ImapParser.ParseNumberKeyword(text, out string? keyword);

            if (string.Equals(keyword, "EXISTS", StringComparison.OrdinalIgnoreCase))
            {
                this.MessageArrived?.Invoke(this, new ImapExistsEventArgs((int)n));
            }
            else if (string.Equals(keyword, "EXPUNGE", StringComparison.OrdinalIgnoreCase))
            {
                this.MessageExpunged?.Invoke(this, new ImapExpungeEventArgs((int)n));
            }
            else if (string.Equals(keyword, "RECENT", StringComparison.OrdinalIgnoreCase))
            {
                this.RecentChanged?.Invoke(this, new ImapRecentEventArgs((int)n));
            }
            else if (text.IndexOf("FETCH", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                try
                {
                    ImapMessageInfo info = ImapParser.ParseFetchResponse(
                        text, response.Literals);
                    this.FlagsChanged?.Invoke(this, new ImapFlagsChangedEventArgs(
                        (int)info.SequenceNumber, info.Flags));
                }
                catch
                {
                }
            }
        }

        private void OnError(Exception ex)
        {
            this.Error?.Invoke(this, new ImapIdleErrorEventArgs(ex));
        }
    }
}