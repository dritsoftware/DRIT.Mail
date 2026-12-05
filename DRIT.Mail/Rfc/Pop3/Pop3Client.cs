namespace DRIT.Mail.Rfc.Pop3
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Text.RegularExpressions;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Net.Transport;
    using DRIT.Mail.Rfc.Pop3.Auth;
    using DRIT.Mail.Rfc.Sasl;

    /// <summary>
    ///     Receives mail messages via POP3 (RFC 1939). One instance maintains a
    ///     single connection. Not thread-safe; use one instance per thread.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         <b>Connection lifecycle.</b> A <see cref="Pop3Client"/> wraps a
    ///         single TCP connection. Call <see cref="Connect"/> to open it,
    ///         <see cref="Authenticate"/> to log in, and <see cref="Disconnect"/>
    ///         (or <see cref="Dispose"/>) to close it. If
    ///         <see cref="Pop3ClientOptions.AutoConnect"/> is <c>true</c>
    ///         (the default), operations connect automatically.
    ///     </para>
    ///     <para>
    ///         <b>Timeouts.</b> All read and write operations honor
    ///         <see cref="Pop3ClientOptions.Timeout"/>. A timeout throws
    ///         <see cref="Pop3TimeoutException"/> and leaves the client
    ///         disconnected.
    ///     </para>
    ///     <para>
    ///         <b>Connection drops.</b> If the server closes the connection
    ///         unexpectedly (e.g. after an inactivity timeout or network
    ///         interruption), the next read or write will throw
    ///         <see cref="Pop3ProtocolException"/> or
    ///         <see cref="Pop3TimeoutException"/> and the client will be left
    ///         in the disconnected state. To recover, dispose the client and
    ///         create a new one with <see cref="Connect"/> +
    ///         <see cref="Authenticate"/>. POP3 has no stable message
    ///         identifiers across sessions beyond UIDL; use
    ///         <see cref="Pop3Client.ListMessagesWithUids"/> to map UIDs before
    ///         and after reconnect.
    ///     </para>
    /// </remarks>
    public sealed class Pop3Client : IDisposable
    {
        // The challenge of APOP is a message id (RFC 1939 §7: <process-ID.clock@hostname>): printable ASCII without spaces,
        // an address with one @, no nested brackets. A server that is free to choose any bytes can pick a challenge that
        // lets it learn the password from the digest (Leurent 2007), so nothing else is accepted.
        private static readonly Regex ApopTimestampRegex = new Regex(
            @"<[A-Za-z0-9!#$%&'*+/=?^_`{|}~.\-]{1,128}@[A-Za-z0-9.\-]{1,128}>",
            RegexOptions.Compiled);

        private readonly Pop3ClientOptions options;
        private readonly ITextProtocolTransport transport;
        private Pop3ServerCapabilities capabilities = Pop3ServerCapabilities.Empty;
        private string? apopTimestamp;
        private bool disposed;

        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3Client"/> class
        ///     with a real TCP transport.
        /// </summary>
        /// <param name="options">The client configuration.</param>
        public Pop3Client(Pop3ClientOptions options)
        {
            this.options = options ?? throw new ArgumentNullException(nameof(options));
            this.transport = new TextProtocolTransport();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3Client"/> class
        ///     with a custom transport. Used for testing with an in-process
        ///     transport.
        /// </summary>
        /// <param name="options">The client configuration.</param>
        /// <param name="transport">The transport to use.</param>
        public Pop3Client(Pop3ClientOptions options, ITextProtocolTransport transport)
        {
            this.options = options ?? throw new ArgumentNullException(nameof(options));
            this.transport = transport ?? throw new ArgumentNullException(nameof(transport));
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
        ///     Gets the server capabilities advertised in the CAPA response.
        ///     Returns <see cref="Pop3ServerCapabilities.Empty"/> before
        ///     <see cref="Connect"/> is called.
        /// </summary>
        public Pop3ServerCapabilities Capabilities => this.capabilities;

        /// <summary>
        ///     Connects to the POP3 server, reads the greeting, and performs
        ///     STLS or implicit TLS upgrade as configured.
        /// </summary>
        public void Connect()
        {
            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(Pop3Client));
            }

            if (this.IsConnected)
            {
                throw new InvalidOperationException("Already connected.");
            }

            try
            {
                (this.transport as TextProtocolTransport)?.SetMaxLineLength(this.options.MaxLineLength);
                (this.transport as TextProtocolTransport)?.SetTlsOptions(this.options.SslProtocols, this.options.CheckCertificateRevocation, this.options.ClientCertificates);
                bool useImplicitTls = this.options.SslMode == Pop3SslMode.ImplicitTls ||
                    (this.options.SslMode == Pop3SslMode.Auto && this.options.Port == 995);
                this.transport.Connect(
                    this.options.Host,
                    this.options.Port,
                    this.options.Timeout,
                    useImplicitTls,
                    this.options.CertificateValidationCallback);

                Pop3Response greeting = this.ReadReply();
                if (!greeting.Success)
                {
                    throw new Pop3ProtocolException(
                        $"Expected +OK greeting from server, got -ERR: {greeting.Text}");
                }

                this.apopTimestamp = ExtractApopTimestamp(greeting.Text);

                this.capabilities = this.QueryCapabilities();

                bool needsStartTls = !this.IsEncrypted &&
                    (this.options.SslMode == Pop3SslMode.StartTls ||
                     (this.options.SslMode == Pop3SslMode.Auto && this.capabilities.SupportsStls));

                if (needsStartTls)
                {
                    if (!this.capabilities.SupportsStls)
                    {
                        throw new Pop3ProtocolException(
                            "STLS is required but the server does not advertise the STLS capability.");
                    }

                    this.WriteCommand(Pop3CommandFormatter.Stls());
                    Pop3Response stlsResponse = this.ReadReply();

                    if (!stlsResponse.Success)
                    {
                        throw new Pop3ProtocolException(
                            $"STLS rejected by server: {stlsResponse.Text}");
                    }

                    this.transport.UpgradeToSsl(
                        this.options.Host, this.options.CertificateValidationCallback);

                    this.capabilities = this.QueryCapabilities();
                }

                if (this.options.RequireEncryption && !this.IsEncrypted)
                {
                    throw new Pop3ProtocolException(
                        "Encryption is required but the connection is not encrypted. " +
                        "The server does not support STLS.");
                }

                this.IsConnected = true;
            }
            catch (TextProtocolTimeoutException ex)
            {
                this.transport.Close();
                this.capabilities = Pop3ServerCapabilities.Empty;
                throw new Pop3TimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                this.transport.Close();
                this.capabilities = Pop3ServerCapabilities.Empty;
                throw new Pop3Exception(ex.Message, ex);
            }
            catch (Pop3Exception)
            {
                this.transport.Close();
                this.capabilities = Pop3ServerCapabilities.Empty;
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
        ///     in <see cref="Pop3ClientOptions"/>.
        /// </summary>
        /// <exception cref="Pop3AuthenticationException">
        ///     Thrown if authentication fails or is refused.
        /// </exception>
        public void Authenticate()
        {
            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(Pop3Client));
            }

            if (!this.IsConnected)
            {
                throw new InvalidOperationException("Not connected. Call Connect() first.");
            }

            try
            {
                Pop3Authenticator.Authenticate(
                    this.transport, this.options, this.capabilities, this.apopTimestamp);
                this.IsAuthenticated = true;
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new Pop3TimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new Pop3Exception(ex.Message, ex);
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
                throw new ObjectDisposedException(nameof(Pop3Client));
            }

            if (!this.IsConnected)
            {
                throw new InvalidOperationException("Not connected. Call Connect() first.");
            }

            var opts = new Pop3ClientOptions(this.options.Host, this.options.Port)
            {
                Credentials = credentials,
                UseApop = this.options.UseApop,
                RequireEncryption = this.options.RequireEncryption,
                AllowInsecureAuthentication = this.options.AllowInsecureAuthentication,
                PreferredAuth = this.options.PreferredAuth,
            };

            try
            {
                Pop3Authenticator.Authenticate(
                    this.transport, opts, this.capabilities, this.apopTimestamp);
                this.IsAuthenticated = true;
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new Pop3TimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new Pop3Exception(ex.Message, ex);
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
                throw new ObjectDisposedException(nameof(Pop3Client));
            }

            if (!this.IsConnected)
            {
                throw new InvalidOperationException("Not connected. Call Connect() first.");
            }

            var opts = new Pop3ClientOptions(this.options.Host, this.options.Port)
            {
                OAuth2Token = token,
                RequireEncryption = this.options.RequireEncryption,
                AllowInsecureAuthentication = this.options.AllowInsecureAuthentication,
            };

            try
            {
                Pop3Authenticator.Authenticate(
                    this.transport, opts, this.capabilities, this.apopTimestamp);
                this.IsAuthenticated = true;
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new Pop3TimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new Pop3Exception(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Sends QUIT and closes the connection. Safe to call multiple times.
        ///     QUIT commits any messages marked as deleted (DELE).
        /// </summary>
        public void Disconnect()
        {
            if (!this.IsConnected)
            {
                return;
            }

            try
            {
                this.WriteCommand(Pop3CommandFormatter.Quit());
                this.ReadReply();
            }
            catch (Pop3Exception)
            {
            }
            finally
            {
                this.transport.Close();
                this.IsConnected = false;
                this.IsAuthenticated = false;
            }
        }

        /// <summary>
        ///     Gets the mailbox status (STAT, RFC 1939 §5).
        /// </summary>
        /// <returns>The mailbox status with message count and total size.</returns>
        public Pop3MailboxStatus GetMailboxStatus()
        {
            this.EnsureConnected();

            this.WriteCommand(Pop3CommandFormatter.Stat());
            Pop3Response response = this.ReadReply();

            if (!response.Success)
            {
                throw new Pop3ProtocolException("STAT rejected by server: " + response.Text);
            }

            return ParseStatResponse(response.Text);
        }

        /// <summary>
        ///     Lists all messages with their sizes (LIST, RFC 1939 §5).
        /// </summary>
        /// <returns>A list of message information (number and size).</returns>
        public IReadOnlyList<Pop3MessageInfo> ListMessages()
        {
            this.EnsureConnected();

            this.WriteCommand(Pop3CommandFormatter.List());
            Pop3Response response = Pop3ReplyReader.ReadMultiLineReply(this.transport, this.options.MaxMessageSize);

            if (!response.Success)
            {
                throw new Pop3ProtocolException("LIST rejected by server: " + response.Text);
            }

            return ParseListResponse(response.BodyLines);
        }

        /// <summary>
        ///     Lists all messages with their UIDs (UIDL).
        /// </summary>
        /// <returns>A list of message information (number, size, and UID).</returns>
        public IReadOnlyList<Pop3MessageInfo> ListMessagesWithUids()
        {
            this.EnsureConnected();

            this.WriteCommand(Pop3CommandFormatter.Uidl());
            Pop3Response response = Pop3ReplyReader.ReadMultiLineReply(this.transport, this.options.MaxMessageSize);

            if (!response.Success)
            {
                throw new Pop3ProtocolException("UIDL rejected by server: " + response.Text);
            }

            return ParseUidlResponse(response.BodyLines);
        }

        /// <summary>
        ///     Retrieves and parses a message (RETR + MimeReader).
        /// </summary>
        /// <param name="messageNumber">The 1-based message number.</param>
        /// <returns>The parsed MIME message.</returns>
        public MimeMessage GetMessage(int messageNumber)
        {
            byte[] raw = this.GetMessageRaw(messageNumber);
            using var ms = new MemoryStream(raw);
            return MimeMessage.Load(ms);
        }

        /// <summary>
        ///     Retrieves a message as raw bytes (RETR, RFC 1939 §6). The
        ///     bytes are de-dot-stuffed per RFC 1939 §3.
        /// </summary>
        /// <param name="messageNumber">The 1-based message number.</param>
        /// <returns>The raw message bytes.</returns>
        public byte[] GetMessageRaw(int messageNumber)
        {
            this.EnsureConnected();
            ValidateMessageNumber(messageNumber);

            this.WriteCommand(Pop3CommandFormatter.Retr(messageNumber));
            return Pop3ReplyReader.ReadDataReply(this.transport, this.options.MaxMessageSize);
        }

        /// <summary>
        ///     Retrieves and parses message headers (TOP n 0).
        /// </summary>
        /// <param name="messageNumber">The 1-based message number.</param>
        /// <returns>The parsed MIME message (headers only).</returns>
        public MimeMessage GetMessageHeaders(int messageNumber)
        {
            byte[] raw = this.GetMessageHeadersRaw(messageNumber, 0);
            using var ms = new MemoryStream(raw);
            return MimeMessage.Load(ms);
        }

        /// <summary>
        ///     Retrieves message headers plus the first N lines of the body
        ///     (TOP n lineCount, TOP extension).
        /// </summary>
        /// <param name="messageNumber">The 1-based message number.</param>
        /// <param name="lineCount">
        ///     The number of body lines to retrieve. 0 = headers only.
        /// </param>
        /// <returns>The raw bytes of the headers and requested body lines.</returns>
        public string GetMessageHeaders(int messageNumber, int lineCount)
        {
            byte[] raw = this.GetMessageHeadersRaw(messageNumber, lineCount);
            return System.Text.Encoding.UTF8.GetString(raw);
        }

        /// <summary>
        ///     Marks a message as deleted (DELE, RFC 1939 §6). The deletion
        ///     is committed when <see cref="Disconnect"/> (QUIT) is called.
        /// </summary>
        /// <param name="messageNumber">The 1-based message number.</param>
        public void DeleteMessage(int messageNumber)
        {
            this.EnsureConnected();
            ValidateMessageNumber(messageNumber);

            this.WriteCommand(Pop3CommandFormatter.Dele(messageNumber));
            Pop3Response response = this.ReadReply();

            if (!response.Success)
            {
                throw new Pop3ProtocolException("DELE rejected by server: " + response.Text);
            }
        }

        /// <summary>
        ///     Resets the mailbox — undeletes all messages marked as deleted
        ///     (RSET, RFC 1939 §6).
        /// </summary>
        public void Reset()
        {
            this.EnsureConnected();

            this.WriteCommand(Pop3CommandFormatter.Rset());
            Pop3Response response = this.ReadReply();

            if (!response.Success)
            {
                throw new Pop3ProtocolException("RSET rejected by server: " + response.Text);
            }
        }

        /// <summary>
        ///     Sends a NOOP command to keep the connection alive.
        /// </summary>
        public void Noop()
        {
            this.EnsureConnected();

            this.WriteCommand(Pop3CommandFormatter.Noop());
            Pop3Response response = this.ReadReply();

            if (!response.Success)
            {
                throw new Pop3ProtocolException("NOOP rejected by server: " + response.Text);
            }
        }

        /// <summary>
        ///     Disposes the client, sending QUIT if still connected.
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

        private byte[] GetMessageHeadersRaw(int messageNumber, int lineCount)
        {
            this.EnsureConnected();
            ValidateMessageNumber(messageNumber);

            this.WriteCommand(Pop3CommandFormatter.Top(messageNumber, lineCount));
            return Pop3ReplyReader.ReadDataReply(this.transport, this.options.MaxMessageSize);
        }

        private Pop3ServerCapabilities QueryCapabilities()
        {
            this.WriteCommand(Pop3CommandFormatter.Capa());
            Pop3Response response = Pop3ReplyReader.ReadMultiLineReply(this.transport, this.options.MaxMessageSize);

            if (!response.Success)
            {
                return Pop3ServerCapabilities.Empty;
            }

            return Pop3ServerCapabilities.Parse(response.BodyLines);
        }

        private void EnsureConnected()
        {
            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(Pop3Client));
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

        private void WriteCommand(byte[] command)
        {
            try
            {
                this.transport.Write(command);
                this.transport.Flush();
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new Pop3TimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new Pop3Exception(ex.Message, ex);
            }
        }

        private Pop3Response ReadReply()
        {
            try
            {
                return Pop3ReplyReader.ReadReply(this.transport);
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new Pop3TimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new Pop3Exception(ex.Message, ex);
            }
        }

        /// <summary>
        ///     The challenge of the greeting for APOP, or null when the greeting has none that is valid (the client then
        ///     does not use APOP).
        /// </summary>
        internal static string? ExtractApopTimestamp(string greetingText)
        {
            if (greetingText == null)
            {
                return null;
            }

            // text with another bracket than the challenge's own, or two challenges, is not a greeting to trust
            MatchCollection matches = ApopTimestampRegex.Matches(greetingText);
            if (matches.Count != 1)
            {
                return null;
            }

            string candidate = matches[0].Value;
            string rest = greetingText.Remove(matches[0].Index, candidate.Length);
            return rest.IndexOf('<') >= 0 || rest.IndexOf('>') >= 0 ? null : candidate;
        }

        private static void ValidateMessageNumber(int messageNumber)
        {
            if (messageNumber < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(messageNumber), "Message number must be 1 or greater.");
            }
        }

        private static Pop3MailboxStatus ParseStatResponse(string text)
        {
            string[] parts = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                throw new Pop3ProtocolException($"Malformed STAT response: '{text}'.");
            }

            if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int count))
            {
                throw new Pop3ProtocolException($"Malformed STAT message count: '{parts[0]}'.");
            }

            if (!long.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out long size))
            {
                throw new Pop3ProtocolException($"Malformed STAT total size: '{parts[1]}'.");
            }

            return new Pop3MailboxStatus(count, size);
        }

        private static IReadOnlyList<Pop3MessageInfo> ParseListResponse(IReadOnlyList<string> bodyLines)
        {
            var result = new List<Pop3MessageInfo>(bodyLines.Count);

            foreach (string line in bodyLines)
            {
                string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2)
                {
                    continue;
                }

                if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
                {
                    continue;
                }

                if (!long.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out long size))
                {
                    continue;
                }

                result.Add(new Pop3MessageInfo(number, size, null));
            }

            return result;
        }

        private static IReadOnlyList<Pop3MessageInfo> ParseUidlResponse(IReadOnlyList<string> bodyLines)
        {
            var result = new List<Pop3MessageInfo>(bodyLines.Count);

            foreach (string line in bodyLines)
            {
                string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2)
                {
                    continue;
                }

                if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
                {
                    continue;
                }

                result.Add(new Pop3MessageInfo(number, 0, parts[1]));
            }

            return result;
        }
    }
}
