namespace DRIT.Mail.Rfc.Imap
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;

    using DRIT.Mail.Rfc.Imap.Auth;
    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Net.Transport;
    using DRIT.Mail.Rfc.Sasl;

    /// <summary>
    ///     Receives and manages mail via IMAP4rev1/IMAP4rev2 (RFC 9051).
    ///     One instance maintains a single connection. Not thread-safe; use one
    ///     instance per thread. IDLE runs on a background thread and must not
    ///     be combined with other commands on the same instance.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         <b>Connection lifecycle.</b> A <see cref="ImapClient"/> wraps a
    ///         single TCP connection. Call <see cref="Connect"/> to open it,
    ///         <see cref="Authenticate"/> to log in, and <see cref="Disconnect"/>
    ///         (or <see cref="Dispose"/>) to close it. If
    ///         <see cref="ImapClientOptions.AutoConnect"/> is <c>true</c>
    ///         (the default), operations connect automatically.
    ///     </para>
    ///     <para>
    ///         <b>Timeouts.</b> All read and write operations honor
    ///         <see cref="ImapClientOptions.Timeout"/>. A timeout throws
    ///         <see cref="ImapTimeoutException"/> and leaves the client
    ///         disconnected.
    ///     </para>
    ///     <para>
    ///         <b>Connection drops.</b> If the server closes the connection
    ///         unexpectedly (e.g. after a <c>BYE</c> response, a network
    ///         interruption, or an idle timeout), the next read or write will
    ///         throw <see cref="ImapProtocolException"/> or
    ///         <see cref="ImapTimeoutException"/> and the client will be left
    ///         in the disconnected state. To recover, dispose the client and
    ///         create a new one with <see cref="Connect"/> +
    ///         <see cref="Authenticate"/> + <see cref="SelectFolder"/>. Any
    ///         cached sequence numbers are invalid after a reconnect; use UIDs
    ///         (<see cref="ImapMessageSet.FromUids"/>) for stable message
    ///         identification across reconnects, provided the mailbox
    ///         <c>UIDVALIDITY</c> value has not changed.
    ///     </para>
    /// </remarks>
    public sealed class ImapClient : IDisposable
    {
        private readonly ImapClientOptions options;
        private readonly ITextProtocolTransport transport;
        private ImapCommandSender sender;
        private ImapServerCapabilities capabilities = ImapServerCapabilities.Empty;
        private ImapMailbox? selectedMailbox;
        private bool disposed;
        private bool idleActive;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapClient"/> class
        ///     with a real TCP transport.
        /// </summary>
        /// <param name="options">The client configuration.</param>
        public ImapClient(ImapClientOptions options)
        {
            this.options = options ?? throw new ArgumentNullException(nameof(options));
            this.transport = new TextProtocolTransport();
            this.sender = new ImapCommandSender(this.transport);
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapClient"/> class
        ///     with a custom transport. Used for testing with an in-process
        ///     transport.
        /// </summary>
        /// <param name="options">The client configuration.</param>
        /// <param name="transport">The transport to use.</param>
        public ImapClient(ImapClientOptions options, ITextProtocolTransport transport)
        {
            this.options = options ?? throw new ArgumentNullException(nameof(options));
            this.transport = transport ?? throw new ArgumentNullException(nameof(transport));
            this.sender = new ImapCommandSender(this.transport);
        }

        /// <summary>
        ///     Gets a value indicating whether the client is connected to the server.
        /// </summary>
        public bool IsConnected { get; private set; }

        /// <summary>
        ///     Gets a value indicating whether the client has authenticated.
        /// </summary>
        public bool IsAuthenticated { get; private set; }

        /// <summary>
        ///     Gets a value indicating whether the connection is encrypted (TLS).
        /// </summary>
        public bool IsEncrypted => this.transport.IsEncrypted;

        /// <summary>
        ///     Gets the server capabilities advertised in the CAPABILITY response.
        ///     Returns <see cref="ImapServerCapabilities.Empty"/> before
        ///     <see cref="Connect"/> is called.
        /// </summary>
        public ImapServerCapabilities Capabilities => this.capabilities;

        /// <summary>
        ///     Gets the currently selected mailbox, or null if no mailbox is
        ///     selected.
        /// </summary>
        public ImapMailbox? SelectedMailbox => this.selectedMailbox;

        /// <summary>
        ///     Gets a value indicating whether an IDLE session is currently
        ///     active. While <c>true</c>, all commands except
        ///     <see cref="Disconnect"/> and <see cref="Dispose"/> throw
        ///     <see cref="ImapIdleActiveException"/>.
        /// </summary>
        public bool IsIdleActive => this.idleActive;

        /// <summary>
        ///     Connects to the IMAP server, reads the greeting, performs
        ///     STARTTLS or implicit TLS upgrade as configured, and optionally
        ///     authenticates.
        /// </summary>
        public void Connect()
        {
            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(ImapClient));
            }

            if (this.IsConnected)
            {
                throw new InvalidOperationException("Already connected.");
            }

            try
            {
                (this.transport as TextProtocolTransport)?.SetMaxLineLength(this.options.MaxLineLength);
                (this.transport as TextProtocolTransport)?.SetTlsOptions(this.options.SslProtocols, this.options.CheckCertificateRevocation, this.options.ClientCertificates);
                bool useImplicitTls = this.options.SslMode == ImapSslMode.ImplicitTls ||
                    (this.options.SslMode == ImapSslMode.Auto && this.options.Port == 993);
                this.transport.Connect(
                    this.options.Host,
                    this.options.Port,
                    this.options.Timeout,
                    useImplicitTls,
                    this.options.CertificateValidationCallback);

                ImapResponse greeting = ImapResponseReader.ReadResponse(this.transport, this.options.MaxLiteralSize);
                if (greeting.Kind != ImapResponseKind.Untagged ||
                    !greeting.Text.StartsWith("OK", StringComparison.OrdinalIgnoreCase))
                {
                    throw new ImapProtocolException(
                        $"Expected * OK greeting from server, got: {greeting.RawLine}");
                }

                this.capabilities = this.QueryCapabilities();

                bool needsStartTls = !this.IsEncrypted &&
                    (this.options.SslMode == ImapSslMode.StartTls ||
                     (this.options.SslMode == ImapSslMode.Auto && this.capabilities.SupportsStartTls));

                if (needsStartTls)
                {
                    if (!this.capabilities.SupportsStartTls)
                    {
                        throw new ImapProtocolException(
                            "STARTTLS is required but the server does not advertise it.");
                    }

                    this.SendCommand(ImapCommandFormatter.StartTls());
                    this.transport.UpgradeToSsl(
                        this.options.Host, this.options.CertificateValidationCallback);
                    this.capabilities = this.QueryCapabilities();
                }

                if (this.options.RequireEncryption && !this.IsEncrypted)
                {
                    throw new ImapProtocolException(
                        "Encryption is required but the connection is not encrypted. " +
                        "The server does not support STARTTLS.");
                }

                this.IsConnected = true;
            }
            catch (TextProtocolTimeoutException ex)
            {
                this.transport.Close();
                this.capabilities = ImapServerCapabilities.Empty;
                throw new ImapTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                this.transport.Close();
                this.capabilities = ImapServerCapabilities.Empty;
                throw new ImapException(ex.Message, ex);
            }
            catch (ImapException)
            {
                this.transport.Close();
                this.capabilities = ImapServerCapabilities.Empty;
                throw;
            }

            if (this.options.AutoAuthenticate &&
                (this.options.Credentials != null || this.options.OAuth2Token != null))
            {
                this.Authenticate();
            }
        }

        /// <summary>
        ///     Authenticates with the server using the credentials configured
        ///     in <see cref="ImapClientOptions"/>.
        /// </summary>
        public void Authenticate()
        {
            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(ImapClient));
            }

            if (!this.IsConnected)
            {
                throw new InvalidOperationException("Not connected. Call Connect() first.");
            }

            try
            {
                ImapAuthenticator.Authenticate(
                    this.sender, this.transport, this.options, this.capabilities);
                this.IsAuthenticated = true;
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new ImapTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new ImapException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Authenticates with the specified credentials.
        /// </summary>
        /// <param name="credentials">The username/password credentials.</param>
        public void Authenticate(SaslCredentials credentials)
        {
            if (credentials == null)
            {
                throw new ArgumentNullException(nameof(credentials));
            }

            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(ImapClient));
            }

            if (!this.IsConnected)
            {
                throw new InvalidOperationException("Not connected. Call Connect() first.");
            }

            var opts = new ImapClientOptions(this.options.Host, this.options.Port)
            {
                Credentials = credentials,
                RequireEncryption = this.options.RequireEncryption,
                AllowInsecureAuthentication = this.options.AllowInsecureAuthentication,
                PreferredAuth = this.options.PreferredAuth,
            };

            try
            {
                ImapAuthenticator.Authenticate(
                    this.sender, this.transport, opts, this.capabilities);
                this.IsAuthenticated = true;
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new ImapTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new ImapException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Authenticates with the specified OAuth 2.0 token.
        /// </summary>
        /// <param name="token">The OAuth 2.0 access token.</param>
        public void Authenticate(SaslOAuth2Token token)
        {
            if (token == null)
            {
                throw new ArgumentNullException(nameof(token));
            }

            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(ImapClient));
            }

            if (!this.IsConnected)
            {
                throw new InvalidOperationException("Not connected. Call Connect() first.");
            }

            var opts = new ImapClientOptions(this.options.Host, this.options.Port)
            {
                OAuth2Token = token,
                RequireEncryption = this.options.RequireEncryption,
                AllowInsecureAuthentication = this.options.AllowInsecureAuthentication,
            };

            try
            {
                ImapAuthenticator.Authenticate(
                    this.sender, this.transport, opts, this.capabilities);
                this.IsAuthenticated = true;
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new ImapTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new ImapException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Sends LOGOUT and closes the connection. Safe to call multiple times.
        /// </summary>
        public void Disconnect()
        {
            if (!this.IsConnected)
            {
                return;
            }

            try
            {
                this.SendCommand(ImapCommandFormatter.Logout());
            }
            catch (ImapException)
            {
            }
            finally
            {
                this.transport.Close();
                this.IsConnected = false;
                this.IsAuthenticated = false;
                this.selectedMailbox = null;
            }
        }

        /// <summary>
        ///     Queries the server for its capabilities (CAPABILITY, RFC 9051
        ///     §6.1.1).
        /// </summary>
        /// <returns>The server capabilities.</returns>
        public ImapServerCapabilities GetCapabilities()
        {
            this.EnsureConnected();
            return this.QueryCapabilities();
        }

        /// <summary>
        ///     Selects a mailbox for read-write access (SELECT, RFC 9051 §6.3.1).
        /// </summary>
        /// <param name="mailboxName">The mailbox name (e.g. <c>INBOX</c>).</param>
        /// <returns>The mailbox metadata.</returns>
        public ImapMailbox SelectFolder(string mailboxName)
        {
            if (mailboxName == null)
            {
                throw new ArgumentNullException(nameof(mailboxName));
            }

            this.EnsureConnected();

            var builder = new ImapMailboxBuilder(mailboxName);
            this.SendCommand(ImapCommandFormatter.Select(mailboxName), builder.ProcessUntagged);
            this.selectedMailbox = builder.Build();
            return this.selectedMailbox;
        }

        /// <summary>
        ///     Selects a mailbox for read-only access (EXAMINE, RFC 9051 §6.3.2).
        /// </summary>
        /// <param name="mailboxName">The mailbox name.</param>
        /// <returns>The mailbox metadata.</returns>
        public ImapMailbox ExamineFolder(string mailboxName)
        {
            if (mailboxName == null)
            {
                throw new ArgumentNullException(nameof(mailboxName));
            }

            this.EnsureConnected();

            var builder = new ImapMailboxBuilder(mailboxName, isReadOnly: true);
            this.SendCommand(ImapCommandFormatter.Examine(mailboxName), builder.ProcessUntagged);
            this.selectedMailbox = builder.Build();
            return this.selectedMailbox;
        }

        /// <summary>
        ///     Closes the currently selected mailbox (CLOSE, RFC 9051 §6.4.2).
        ///     Implicitly expunges messages marked as <c>\Deleted</c>.
        /// </summary>
        public void CloseFolder()
        {
            this.EnsureConnected();
            this.SendCommand(ImapCommandFormatter.Close());
            this.selectedMailbox = null;
        }

        /// <summary>
        ///     Fetches message information for the specified message set.
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="options">The fetch options.</param>
        /// <returns>The fetched message information.</returns>
        public IReadOnlyList<ImapMessageInfo> FetchMessageInfos(ImapMessageSet messages, ImapFetchOptions options)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            this.EnsureConnected();
            this.EnsureMailboxSelected();

            var fetchResults = new List<ImapMessageInfo>();
            var cmd = ImapCommandFormatter.Fetch(messages, options);
            this.SendCommand(cmd, response =>
            {
                if (response.Kind == ImapResponseKind.Untagged)
                {
                    ImapMessageInfo info = ImapParser.ParseFetchResponse(
                        response.Text, response.Literals);
                    fetchResults.Add(info);
                }
            });

            return fetchResults;
        }

        /// <summary>
        ///     Fetches a single message and parses it via <see cref="MimeMessage.Load"/>.
        /// </summary>
        /// <param name="messages">The message set (typically a single message).</param>
        /// <param name="options">The fetch options (must include <see cref="ImapFetchOptions.Body"/>).</param>
        /// <returns>The parsed MIME message.</returns>
        public MimeMessage FetchMessage(ImapMessageSet messages, ImapFetchOptions options)
        {
            byte[] raw = this.FetchMessageRaw(messages, options);
            using var ms = new MemoryStream(raw);
            return MimeMessage.Load(ms);
        }

        /// <summary>
        ///     Fetches a single message as raw bytes.
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="options">The fetch options (must include <see cref="ImapFetchOptions.Body"/>).</param>
        /// <returns>The raw message bytes.</returns>
        public byte[] FetchMessageRaw(ImapMessageSet messages, ImapFetchOptions options)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            this.EnsureConnected();
            this.EnsureMailboxSelected();

            byte[]? bodyBytes = null;
            var cmd = ImapCommandFormatter.Fetch(messages, options);
            this.SendCommand(cmd, response =>
            {
                if (response.Kind == ImapResponseKind.Untagged && response.Literals.Count > 0)
                {
                    bodyBytes = response.Literals[response.Literals.Count - 1];
                }
            });

            if (bodyBytes == null)
            {
                throw new ImapProtocolException("No body data in FETCH response.");
            }

            return bodyBytes;
        }

        /// <summary>
        ///     Fetches multiple messages and parses them via
        ///     <see cref="MimeMessage.Load"/>.
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="options">The fetch options.</param>
        /// <returns>The parsed MIME messages.</returns>
        public IReadOnlyList<MimeMessage> FetchMessages(ImapMessageSet messages, ImapFetchOptions options)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            this.EnsureConnected();
            this.EnsureMailboxSelected();

            var results = new List<MimeMessage>();
            var cmd = ImapCommandFormatter.Fetch(messages, options);
            this.SendCommand(cmd, response =>
            {
                if (response.Kind == ImapResponseKind.Untagged && response.Literals.Count > 0)
                {
                    byte[] bodyBytes = response.Literals[response.Literals.Count - 1];
                    try
                    {
                        using var ms = new MemoryStream(bodyBytes);
                        results.Add(MimeMessage.Load(ms));
                    }
                    catch
                    {
                    }
                }
            });

            return results;
        }

        /// <summary>
        ///     Sends a NOOP command to keep the connection alive (RFC 9051
        ///     §6.1.2).
        /// </summary>
        public void Noop()
        {
            this.EnsureConnected();
            this.SendCommand(ImapCommandFormatter.Noop());
        }

        /// <summary>
        ///     Lists mailboxes matching the given pattern (LIST, RFC 9051
        ///     §6.3.8). The reference is the base context (often empty) and
        ///     the pattern uses IMAP wildcards (<c>*</c> = any depth,
        ///     <c>%</c> = one level).
        /// </summary>
        /// <param name="reference">The reference mailbox name (often empty).</param>
        /// <param name="pattern">The mailbox name pattern. Default is <c>*</c>.</param>
        /// <returns>The list of folders matching the pattern.</returns>
        public IReadOnlyList<ImapFolder> ListFolders(string reference = "", string pattern = "*")
        {
            this.EnsureConnected();

            var folders = new List<ImapFolder>();
            this.SendCommand(ImapCommandFormatter.List(reference, pattern), response =>
            {
                if (response.Kind == ImapResponseKind.Untagged)
                {
                    ImapFolder? folder = ImapParser.ParseListResponse(response.Text);
                    if (folder != null)
                    {
                        folders.Add(folder);
                    }
                }
            });

            return folders;
        }

        /// <summary>
        ///     Lists subscribed mailboxes matching the given pattern (LSUB,
        ///     RFC 9051 §6.3.9).
        /// </summary>
        /// <param name="reference">The reference mailbox name (often empty).</param>
        /// <param name="pattern">The mailbox name pattern. Default is <c>*</c>.</param>
        /// <returns>The list of subscribed folders matching the pattern.</returns>
        public IReadOnlyList<ImapFolder> ListSubscribedFolders(string reference = "", string pattern = "*")
        {
            this.EnsureConnected();

            var folders = new List<ImapFolder>();
            this.SendCommand(ImapCommandFormatter.Lsub(reference, pattern), response =>
            {
                if (response.Kind == ImapResponseKind.Untagged)
                {
                    ImapFolder? folder = ImapParser.ParseListResponse(response.Text);
                    if (folder != null)
                    {
                        folders.Add(folder);
                    }
                }
            });

            return folders;
        }

        /// <summary>
        ///     Creates a new mailbox (CREATE, RFC 9051 §6.3.3).
        /// </summary>
        /// <param name="mailboxName">The mailbox name to create.</param>
        public void CreateFolder(string mailboxName)
        {
            if (mailboxName == null)
            {
                throw new ArgumentNullException(nameof(mailboxName));
            }

            this.EnsureConnected();
            this.SendCommand(ImapCommandFormatter.Create(mailboxName));
        }

        /// <summary>
        ///     Deletes a mailbox (DELETE, RFC 9051 §6.3.4).
        /// </summary>
        /// <param name="mailboxName">The mailbox name to delete.</param>
        public void DeleteFolder(string mailboxName)
        {
            if (mailboxName == null)
            {
                throw new ArgumentNullException(nameof(mailboxName));
            }

            this.EnsureConnected();
            this.SendCommand(ImapCommandFormatter.Delete(mailboxName));
        }

        /// <summary>
        ///     Renames a mailbox (RENAME, RFC 9051 §6.3.5).
        /// </summary>
        /// <param name="oldName">The current mailbox name.</param>
        /// <param name="newName">The new mailbox name.</param>
        public void RenameFolder(string oldName, string newName)
        {
            if (oldName == null)
            {
                throw new ArgumentNullException(nameof(oldName));
            }

            if (newName == null)
            {
                throw new ArgumentNullException(nameof(newName));
            }

            this.EnsureConnected();
            this.SendCommand(ImapCommandFormatter.Rename(oldName, newName));
        }

        /// <summary>
        ///     Subscribes to a mailbox (SUBSCRIBE, RFC 9051 §6.3.6).
        /// </summary>
        /// <param name="mailboxName">The mailbox name to subscribe to.</param>
        public void SubscribeFolder(string mailboxName)
        {
            if (mailboxName == null)
            {
                throw new ArgumentNullException(nameof(mailboxName));
            }

            this.EnsureConnected();
            this.SendCommand(ImapCommandFormatter.Subscribe(mailboxName));
        }

        /// <summary>
        ///     Unsubscribes from a mailbox (UNSUBSCRIBE, RFC 9051 §6.3.7).
        /// </summary>
        /// <param name="mailboxName">The mailbox name to unsubscribe from.</param>
        public void UnsubscribeFolder(string mailboxName)
        {
            if (mailboxName == null)
            {
                throw new ArgumentNullException(nameof(mailboxName));
            }

            this.EnsureConnected();
            this.SendCommand(ImapCommandFormatter.Unsubscribe(mailboxName));
        }

        /// <summary>
        ///     Queries mailbox status without selecting it (STATUS, RFC 9051
        ///     §6.3.10).
        /// </summary>
        /// <param name="mailboxName">The mailbox name to query.</param>
        /// <param name="items">The status items to request.</param>
        /// <returns>The mailbox status.</returns>
        public ImapMailboxStatus GetFolderStatus(string mailboxName, ImapStatusItems items)
        {
            if (mailboxName == null)
            {
                throw new ArgumentNullException(nameof(mailboxName));
            }

            this.EnsureConnected();

            ImapMailboxStatus? status = null;
            this.SendCommand(ImapCommandFormatter.Status(mailboxName, items), response =>
            {
                if (response.Kind == ImapResponseKind.Untagged)
                {
                    ImapMailboxStatus? s = ImapParser.ParseStatusResponse(response.Text);
                    if (s != null)
                    {
                        status = s;
                    }
                }
            });

            return status ?? new ImapMailboxStatus(null, null, null, null, null);
        }

        /// <summary>
        ///     Sets, adds, or removes message flags (STORE, RFC 9051 §6.4.6).
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="flags">The system flags to store.</param>
        /// <param name="op">The flag operation.</param>
        public void SetFlags(ImapMessageSet messages, ImapMessageFlags flags, ImapFlagOperation op)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            this.EnsureConnected();
            this.EnsureMailboxSelected();
            this.SendCommand(ImapCommandFormatter.Store(messages, op, flags, silent: false));
        }

        /// <summary>
        ///     Adds the specified flags to messages (STORE +FLAGS).
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="flags">The flags to add.</param>
        public void AddFlags(ImapMessageSet messages, ImapMessageFlags flags)
        {
            this.SetFlags(messages, flags, ImapFlagOperation.Add);
        }

        /// <summary>
        ///     Removes the specified flags from messages (STORE -FLAGS).
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="flags">The flags to remove.</param>
        public void RemoveFlags(ImapMessageSet messages, ImapMessageFlags flags)
        {
            this.SetFlags(messages, flags, ImapFlagOperation.Remove);
        }

        /// <summary>
        ///     Adds user-defined keywords to messages (STORE +FLAGS).
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="keywords">The user-defined keywords (e.g. <c>$Junk</c>).</param>
        public void AddFlags(ImapMessageSet messages, params string[] keywords)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            if (keywords == null)
            {
                throw new ArgumentNullException(nameof(keywords));
            }

            this.EnsureConnected();
            this.EnsureMailboxSelected();
            this.SendCommand(ImapCommandFormatter.Store(messages, ImapFlagOperation.Add, keywords, silent: false));
        }

        /// <summary>
        ///     Removes user-defined keywords from messages (STORE -FLAGS).
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="keywords">The user-defined keywords to remove.</param>
        public void RemoveFlags(ImapMessageSet messages, params string[] keywords)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            if (keywords == null)
            {
                throw new ArgumentNullException(nameof(keywords));
            }

            this.EnsureConnected();
            this.EnsureMailboxSelected();
            this.SendCommand(ImapCommandFormatter.Store(messages, ImapFlagOperation.Remove, keywords, silent: false));
        }

        /// <summary>
        ///     Copies messages to another mailbox (COPY, RFC 9051 §6.4.7).
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="destinationMailbox">The destination mailbox name.</param>
        public void CopyMessages(ImapMessageSet messages, string destinationMailbox)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            if (destinationMailbox == null)
            {
                throw new ArgumentNullException(nameof(destinationMailbox));
            }

            this.EnsureConnected();
            this.EnsureMailboxSelected();
            this.SendCommand(ImapCommandFormatter.Copy(messages, destinationMailbox));
        }

        /// <summary>
        ///     Moves messages to another mailbox (MOVE, RFC 6851). Requires
        ///     the server to advertise the <c>MOVE</c> capability.
        /// </summary>
        /// <param name="messages">The message set.</param>
        /// <param name="destinationMailbox">The destination mailbox name.</param>
        public void MoveMessages(ImapMessageSet messages, string destinationMailbox)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            if (destinationMailbox == null)
            {
                throw new ArgumentNullException(nameof(destinationMailbox));
            }

            this.EnsureConnected();
            this.EnsureMailboxSelected();

            if (!this.capabilities.SupportsMove)
            {
                throw new ImapProtocolException(
                    "Server does not support the MOVE extension (RFC 6851).");
            }

            this.SendCommand(ImapCommandFormatter.Move(messages, destinationMailbox));
        }

        /// <summary>
        ///     Permanently removes all messages marked <c>\Deleted</c> in the
        ///     currently selected mailbox (EXPUNGE, RFC 9051 §6.4.3).
        ///     Returns the sequence numbers of expunged messages (from
        ///     <c>* N EXPUNGE</c> untagged responses), which should be used
        ///     to renumber any local message sequence tracking.
        /// </summary>
        /// <returns>
        ///     The list of expunged sequence numbers, in the order received.
        ///     Sequence numbers greater than an expunged number must be
        ///     decremented.
        /// </returns>
        public IReadOnlyList<long> Expunge()
        {
            this.EnsureConnected();
            this.EnsureMailboxSelected();

            var expunged = new List<long>();
            this.SendCommand(ImapCommandFormatter.Expunge(), response =>
            {
                if (response.Kind == ImapResponseKind.Untagged)
                {
                    long n = ImapParser.ParseNumberKeyword(response.Text, out string? keyword);
                    if (string.Equals(keyword, "EXPUNGE", StringComparison.OrdinalIgnoreCase))
                    {
                        expunged.Add(n);
                    }
                }
            });

            return expunged;
        }

        /// <summary>
        ///     Searches the selected mailbox for messages matching the specified
        ///     criteria (SEARCH, RFC 9051 §6.4.4). Returns the matching sequence
        ///     numbers.
        /// </summary>
        /// <param name="criteria">The search criteria.</param>
        /// <returns>The matching sequence numbers.</returns>
        public IReadOnlyList<long> Search(ImapSearchCriteria criteria)
        {
            if (criteria == null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            this.EnsureConnected();
            this.EnsureMailboxSelected();

            var results = new List<long>();
            this.SendCommand(ImapCommandFormatter.Search(criteria), response =>
            {
                if (response.Kind == ImapResponseKind.Untagged)
                {
                    var numbers = ImapParser.ParseSearchResponse(response.Text);
                    results.AddRange(numbers);
                }
            });

            return results;
        }

        /// <summary>
        ///     Searches the selected mailbox for messages matching the specified
        ///     criteria, returning UIDs (UID SEARCH, RFC 9051 §6.4.4).
        /// </summary>
        /// <param name="criteria">The search criteria.</param>
        /// <returns>The matching UIDs.</returns>
        public IReadOnlyList<long> SearchUids(ImapSearchCriteria criteria)
        {
            if (criteria == null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            this.EnsureConnected();
            this.EnsureMailboxSelected();

            var results = new List<long>();
            this.SendCommand(ImapCommandFormatter.UidSearch(criteria), response =>
            {
                if (response.Kind == ImapResponseKind.Untagged)
                {
                    var numbers = ImapParser.ParseSearchResponse(response.Text);
                    results.AddRange(numbers);
                }
            });

            return results;
        }

        /// <summary>
        ///     Searches for messages matching the specified criteria, then fetches
        ///     the matching messages. This is a convenience wrapper over
        ///     <see cref="Search"/> + <see cref="FetchMessages"/>.
        /// </summary>
        /// <param name="criteria">The search criteria.</param>
        /// <param name="options">The fetch options (must include <see cref="ImapFetchOptions.Body"/>).</param>
        /// <returns>The parsed MIME messages matching the search.</returns>
        public IReadOnlyList<MimeMessage> SearchAndFetch(ImapSearchCriteria criteria, ImapFetchOptions options)
        {
            if (criteria == null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            var sequenceNumbers = this.Search(criteria);
            if (sequenceNumbers.Count == 0)
            {
                return new List<MimeMessage>();
            }

            var set = ImapMessageSet.FromSequenceNumbers(sequenceNumbers);
            return this.FetchMessages(set, options);
        }

        /// <summary>
        ///     Fetches a partial body section (RFC 9051 §6.4.5). Used for
        ///     large-attachment streaming: <c>BODY.PEEK[section]&lt;offset.length&gt;</c>
        ///     fetches a byte range within the specified MIME section.
        /// </summary>
        /// <param name="messages">The message set (typically a single message).</param>
        /// <param name="section">The MIME section path (e.g. <c>"1"</c>, <c>"2.1"</c>, <c>"HEADER"</c>, <c>"TEXT"</c>).</param>
        /// <param name="offset">The byte offset within the section.</param>
        /// <param name="length">The number of bytes to fetch.</param>
        /// <returns>The raw bytes of the partial body section.</returns>
        public byte[] FetchBodyPart(ImapMessageSet messages, string section, long offset, int length)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            if (section == null)
            {
                throw new ArgumentNullException(nameof(section));
            }

            this.EnsureConnected();
            this.EnsureMailboxSelected();

            byte[]? bodyBytes = null;
            var cmd = ImapCommandFormatter.FetchBodyPart(messages, section, offset, length);
            this.SendCommand(cmd, response =>
            {
                if (response.Kind == ImapResponseKind.Untagged && response.Literals.Count > 0)
                {
                    bodyBytes = response.Literals[response.Literals.Count - 1];
                }
            });

            if (bodyBytes == null)
            {
                throw new ImapProtocolException("No body data in FETCH response.");
            }

            return bodyBytes;
        }

        /// <summary>
        ///     Starts an IDLE session (RFC 2177) that pushes server notifications
        ///     via events. Requires the server to advertise the <c>IDLE</c>
        ///     capability. A mailbox must be selected. The returned
        ///     <see cref="ImapIdleSession"/> runs a background thread that reads
        ///     untagged responses and raises events. Callers must call
        ///     <see cref="ImapIdleSession.Stop"/> before issuing any other
        ///     command on this client.
        /// </summary>
        /// <returns>The IDLE session.</returns>
        /// <exception cref="ImapProtocolException">
        ///     Thrown if the server does not advertise IDLE.
        /// </exception>
        /// <exception cref="ImapIdleActiveException">
        ///     Thrown if an IDLE session is already active.
        /// </exception>
        public ImapIdleSession StartIdle()
        {
            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(ImapClient));
            }

            this.EnsureConnected();
            this.EnsureMailboxSelected();

            if (this.idleActive)
            {
                throw new ImapIdleActiveException("An IDLE session is already active.");
            }

            if (!this.capabilities.SupportsIdle)
            {
                throw new ImapProtocolException(
                    "Server does not support the IDLE extension (RFC 2177).");
            }

            string tag;
            try
            {
                tag = this.sender.Send(ImapCommandFormatter.Idle());
                ImapResponseReader.ReadContinuation(this.transport);
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new ImapTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new ImapException(ex.Message, ex);
            }

            this.idleActive = true;

            // the server may say nothing for as long as the keepalive interval: a read that waits as long as a command
            // waits for its reply would end every session of a quiet mailbox
            (this.transport as TextProtocolTransport)?.SetReadTimeout(this.IdleReadTimeout());

            return new ImapIdleSession(this, this.transport, this.sender, this.options, tag);
        }

        /// <summary>
        ///     Called by <see cref="ImapIdleSession"/> when the background
        ///     thread exits, to clear the <see cref="IsIdleActive"/> flag.
        /// </summary>
        internal void OnIdleStopped()
        {
            this.idleActive = false;
            try
            {
                (this.transport as TextProtocolTransport)?.SetReadTimeout(this.options.Timeout);
            }
            catch (Exception)
            {
                // the connection is gone
            }
        }

        private TimeSpan IdleReadTimeout()
        {
            if (this.options.Timeout == System.Threading.Timeout.InfiniteTimeSpan || this.options.IdleKeepaliveInterval <= TimeSpan.Zero)
            {
                return System.Threading.Timeout.InfiniteTimeSpan;
            }

            // the keepalive ends IDLE, and the server has the time of a command to answer it
            return this.options.IdleKeepaliveInterval + this.options.Timeout;
        }

        /// <summary>
        ///     Disposes the client, sending LOGOUT if still connected.
        /// </summary>
        public void Dispose()
        {
            if (this.disposed)
            {
                return;
            }

            this.disposed = true;

            if (this.IsConnected)
            {
                try
                {
                    this.Disconnect();
                }
                catch
                {
                }
            }

            this.transport.Dispose();
        }

        private ImapResponse SendCommand(ImapCommand command, Action<ImapResponse>? untaggedHandler = null)
        {
            if (this.idleActive)
            {
                throw new ImapIdleActiveException(
                    "Cannot issue commands while IDLE is active. Stop the IDLE session first.");
            }

            string tag;
            try
            {
                tag = this.sender.Send(command);
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new ImapTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new ImapException(ex.Message, ex);
            }

            while (true)
            {
                ImapResponse response;
                try
                {
                    response = ImapResponseReader.ReadResponse(this.transport, this.options.MaxLiteralSize);
                }
                catch (TextProtocolTimeoutException ex)
                {
                    throw new ImapTimeoutException(ex.Message, ex);
                }
                catch (TextProtocolException ex)
                {
                    throw new ImapException(ex.Message, ex);
                }

                if (response.Kind == ImapResponseKind.Tagged)
                {
                    if (response.Tag == tag)
                    {
                        if (response.Status == ImapResponseStatus.No)
                        {
                            throw new ImapProtocolException(
                                "Server returned NO: " + response.Text);
                        }

                        if (response.Status == ImapResponseStatus.Bad)
                        {
                            throw new ImapProtocolException(
                                "Server returned BAD: " + response.Text);
                        }

                        return response;
                    }

                    throw new ImapProtocolException(
                        "Unexpected tagged response '" + response.Tag + "' (expected '" + tag + "').");
                }

                untaggedHandler?.Invoke(response);
            }
        }

        private ImapServerCapabilities QueryCapabilities()
        {
            string? capText = null;
            this.SendCommand(ImapCommandFormatter.Capability(), response =>
            {
                if (response.Kind == ImapResponseKind.Untagged &&
                    response.Text.StartsWith("CAPABILITY", StringComparison.OrdinalIgnoreCase))
                {
                    capText = response.Text.Substring("CAPABILITY".Length).TrimStart();
                }
            });

            if (capText != null)
            {
                return ImapServerCapabilities.Parse(capText);
            }

            return ImapServerCapabilities.Empty;
        }

        private void EnsureConnected()
        {
            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(ImapClient));
            }

            if (this.IsConnected)
            {
                return;
            }

            if (this.options.AutoConnect)
            {
                this.Connect();
            }
            else
            {
                throw new InvalidOperationException(
                    "Not connected. Call Connect() first or set AutoConnect = true.");
            }
        }

        private void EnsureMailboxSelected()
        {
            if (this.selectedMailbox == null)
            {
                throw new ImapMailboxNotSelectedException(
                    "No mailbox is selected. Call SelectFolder() first.");
            }
        }

        private sealed class ImapMailboxBuilder
        {
            private readonly string name;
            private bool isReadOnly;
            private int exists;
            private int recent;
            private long uidValidity;
            private long uidNext;
            private ImapMessageFlags permanentFlags;
            private int firstUnseen;

            public ImapMailboxBuilder(string name, bool isReadOnly = false)
            {
                this.name = name;
                this.isReadOnly = isReadOnly;
            }

            public void ProcessUntagged(ImapResponse response)
            {
                if (response.Kind != ImapResponseKind.Untagged)
                {
                    return;
                }

                string text = response.Text;

                if (text.StartsWith("OK", StringComparison.OrdinalIgnoreCase))
                {
                    if (response.ResponseCode != null)
                    {
                        this.ProcessResponseCode(response.ResponseCode);
                    }

                    return;
                }

                int spaceIdx = text.IndexOf(' ');
                if (spaceIdx < 0)
                {
                    return;
                }

                string before = text.Substring(0, spaceIdx);
                string after = text.Substring(spaceIdx + 1);

                if (string.Equals(after, "EXISTS", StringComparison.OrdinalIgnoreCase))
                {
                    int.TryParse(before, NumberStyles.Integer, CultureInfo.InvariantCulture, out this.exists);
                }
                else if (string.Equals(after, "RECENT", StringComparison.OrdinalIgnoreCase))
                {
                    int.TryParse(before, NumberStyles.Integer, CultureInfo.InvariantCulture, out this.recent);
                }
                else if (after.StartsWith("FLAGS", StringComparison.OrdinalIgnoreCase))
                {
                    this.permanentFlags = ImapParser.ParseFlags(after);
                }
            }

            private void ProcessResponseCode(string code)
            {
                if (code.StartsWith("UIDVALIDITY", StringComparison.OrdinalIgnoreCase))
                {
                    long.TryParse(code.Substring(11).Trim(), NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out this.uidValidity);
                }
                else if (code.StartsWith("UIDNEXT", StringComparison.OrdinalIgnoreCase))
                {
                    long.TryParse(code.Substring(7).Trim(), NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out this.uidNext);
                }
                else if (code.StartsWith("UNSEEN", StringComparison.OrdinalIgnoreCase))
                {
                    int.TryParse(code.Substring(6).Trim(), NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out this.firstUnseen);
                }
                else if (code.StartsWith("PERMANENTFLAGS", StringComparison.OrdinalIgnoreCase))
                {
                    int parenStart = code.IndexOf('(');
                    if (parenStart >= 0)
                    {
                        string flagList = code.Substring(parenStart);
                        this.permanentFlags = ImapParser.ParseFlags(flagList);
                    }
                }
                else if (string.Equals(code, "READ-ONLY", StringComparison.OrdinalIgnoreCase))
                {
                    this.isReadOnly = true;
                }
            }

            public ImapMailbox Build()
            {
                return new ImapMailbox(
                    this.name, this.isReadOnly, this.exists, this.recent,
                    this.uidValidity, this.uidNext, this.permanentFlags,
                    this.firstUnseen);
            }
        }
    }
}
