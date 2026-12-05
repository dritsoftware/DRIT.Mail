namespace DRIT.Mail.Rfc.Smtp
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Rfc.Dkim;
    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Net.Transport;
    using DRIT.Mail.Rfc.Smtp.Auth;
    using DRIT.Mail.Rfc.Smtp.Transport;

    /// <summary>
    ///     Sends mail messages via SMTP (RFC 5321). One instance maintains a
    ///     single connection; use <see cref="Send(MimeMessage)"/> for one
    ///     message. Not thread-safe; use one instance per thread.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         <b>Connection lifecycle.</b> A <see cref="SmtpClient"/> wraps a
    ///         single TCP connection. Call <see cref="Connect"/> to open it,
    ///         <see cref="Send(MimeMessage)"/> to send messages, and
    ///         <see cref="Disconnect"/> (or <see cref="Dispose"/>) to close it.
    ///         If <see cref="SmtpClientOptions.AutoConnect"/> is <c>true</c>
    ///         (the default), <see cref="Send(MimeMessage)"/> connects
    ///         automatically on the first call.
    ///     </para>
    ///     <para>
    ///         <b>Error recovery.</b> If the server returns <c>421</c>
    ///         (service not available) or the connection drops, the client
    ///         marks itself as disconnected. Subsequent <see cref="Send"/>
    ///         calls throw <see cref="InvalidOperationException"/> unless
    ///         <see cref="SmtpClientOptions.AutoConnect"/> is <c>true</c>, in
    ///         which case a new connection is established. For batch sends,
    ///         a <c>421</c> or transport error aborts the batch
    ///         (<see cref="SmtpBatchResult.Aborted"/> is <c>true</c>); the
    ///         caller should create a new <see cref="SmtpClient"/> to resume.
    ///     </para>
    ///     <para>
    ///         <b>Timeouts.</b> All read and write operations honor
    ///         <see cref="SmtpClientOptions.Timeout"/>. A timeout throws
    ///         <see cref="SmtpTimeoutException"/> and leaves the client
    ///         disconnected.
    ///     </para>
    /// </remarks>
    public sealed class SmtpClient : IDisposable
    {
        private readonly SmtpClientOptions options;
        private readonly ISmtpTransport transport;
        private SmtpServerCapabilities capabilities = SmtpServerCapabilities.Empty;
        private bool disposed;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpClient"/> class
        ///     with a real TCP transport.
        /// </summary>
        /// <param name="options">The client configuration.</param>
        public SmtpClient(SmtpClientOptions options)
        {
            this.options = options ?? throw new ArgumentNullException(nameof(options));
            this.transport = new SmtpTransportAdapter(new TextProtocolTransport());
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpClient"/> class
        ///     with a custom transport. Used for testing with an in-process
        ///     transport.
        /// </summary>
        /// <param name="options">The client configuration.</param>
        /// <param name="transport">The transport to use.</param>
        public SmtpClient(SmtpClientOptions options, ISmtpTransport transport)
        {
            this.options = options ?? throw new ArgumentNullException(nameof(options));

            // If the caller passed a raw ITextProtocolTransport (not already an
            // ISmtpTransport adapter), wrap it so transport-level exceptions
            // are surfaced as SmtpException / SmtpTimeoutException.
            if (transport is SmtpTransportAdapter)
            {
                this.transport = transport;
            }
            else
            {
                this.transport = new SmtpTransportAdapter(transport);
            }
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
        ///     Gets the server capabilities advertised in the EHLO response.
        ///     Returns <see cref="SmtpServerCapabilities.Empty"/> before
        ///     <see cref="Connect"/> is called.
        /// </summary>
        public SmtpServerCapabilities Capabilities => this.capabilities;

        /// <summary>
        ///     Connects to the SMTP server, reads the greeting, sends EHLO
        ///     (or HELO fallback) to negotiate capabilities, and performs
        ///     STARTTLS or implicit TLS upgrade as configured.
        /// </summary>
        public void Connect()
        {
            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(SmtpClient));
            }

            if (this.IsConnected)
            {
                throw new InvalidOperationException("Already connected.");
            }

            try
            {
                if (this.transport is SmtpTransportAdapter adapter && adapter.Inner is TextProtocolTransport tcp)
                {
                    tcp.SetMaxLineLength(this.options.MaxLineLength);
                    tcp.SetTlsOptions(this.options.SslProtocols, this.options.CheckCertificateRevocation, this.options.ClientCertificates);
                }

                bool useImplicitTls = this.options.SslMode == SmtpSslMode.ImplicitTls;
                this.transport.Connect(
                    this.options.Host,
                    this.options.Port,
                    this.options.Timeout,
                    useImplicitTls,
                    this.options.CertificateValidationCallback);

                // Read the greeting (must be 220).
                SmtpResponse greeting = this.ReadReply();
                if (!greeting.IsCode(SmtpReplyCode.ServiceReady))
                {
                    throw new SmtpProtocolException(
                        $"Expected 220 greeting from server, got {greeting.Code}.", greeting);
                }

                // Send EHLO (initial).
                string clientDomain = this.options.ClientDomain ?? Environment.MachineName;
                this.capabilities = this.NegotiateEhlo(clientDomain);

                // STARTTLS upgrade if needed.
                bool needsStartTls = this.options.SslMode == SmtpSslMode.StartTls ||
                    (this.options.SslMode == SmtpSslMode.Auto && this.capabilities.SupportsStartTls);

                if (needsStartTls)
                {
                    if (!this.capabilities.SupportsStartTls)
                    {
                        throw new SmtpProtocolException(
                            "STARTTLS is required but the server does not advertise the STARTTLS extension.");
                    }

                    // Send STARTTLS.
                    this.WriteCommand(SmtpCommandFormatter.StartTls());
                    SmtpResponse startTlsResponse = this.ReadReply();

                    if (!startTlsResponse.IsCode(SmtpReplyCode.ServiceReady))
                    {
                        throw new SmtpProtocolException(
                            $"STARTTLS rejected by server: {startTlsResponse.Code}.", startTlsResponse);
                    }

                    // Upgrade to TLS.
                    this.transport.UpgradeToSsl(
                        this.options.Host, this.options.CertificateValidationCallback);

                    // Re-EHLO (RFC 3207 §4.2 — capabilities may change after TLS).
                    this.capabilities = this.NegotiateEhlo(clientDomain);
                }

                // Check RequireEncryption.
                if (this.options.RequireEncryption && !this.IsEncrypted)
                {
                    throw new SmtpProtocolException(
                        "Encryption is required but the connection is not encrypted. " +
                        "The server does not support STARTTLS.");
                }

                this.IsConnected = true;
            }
            catch
            {
                // Clean up the transport on any connect failure.
                this.transport.Close();
                this.capabilities = SmtpServerCapabilities.Empty;
                throw;
            }

            // Auto-authenticate if credentials are configured.
            if (this.options.AutoAuthenticate && HasCredentials(this.options))
            {
                this.Authenticate();
            }
        }

        private static bool HasCredentials(SmtpClientOptions options)
        {
            return options.Credentials != null || options.OAuth2Token != null;
        }

        private SmtpServerCapabilities NegotiateEhlo(string clientDomain)
        {
            this.WriteCommand(SmtpCommandFormatter.Ehlo(clientDomain));
            SmtpResponse ehloResponse = this.ReadReply();

            if (ehloResponse.IsPositive)
            {
                return SmtpServerCapabilities.Parse(ehloResponse);
            }

            // Fall back to HELO.
            this.WriteCommand(SmtpCommandFormatter.Helo(clientDomain));
            SmtpResponse heloResponse = this.ReadReply();
            if (!heloResponse.IsPositive)
            {
                throw new SmtpProtocolException(
                    $"EHLO and HELO both rejected by server. EHLO: {ehloResponse.Code}, HELO: {heloResponse.Code}.",
                    heloResponse);
            }

            return SmtpServerCapabilities.Empty;
        }

        /// <summary>
        ///     Authenticates with the server using the credentials configured
        ///     in <see cref="SmtpClientOptions"/>. The mechanism is selected
        ///     automatically based on the server's advertised mechanisms and
        ///     the <see cref="SmtpClientOptions.PreferredAuth"/> setting.
        /// </summary>
        /// <exception cref="SmtpAuthenticationException">
        ///     Thrown if authentication fails, no common mechanism exists, or
        ///     a plaintext mechanism would be used over an unencrypted
        ///     connection with <see cref="SmtpClientOptions.RequireEncryption"/>.
        /// </exception>
        public void Authenticate()
        {
            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(SmtpClient));
            }

            if (!this.IsConnected)
            {
                throw new InvalidOperationException("Not connected. Call Connect() first.");
            }

            if (this.capabilities.AuthMechanisms.Count == 0)
            {
                throw new SmtpAuthenticationException(
                    "The server does not advertise the AUTH extension.");
            }

            // XOAUTH2 takes precedence when an OAuth2 token is configured.
            if (this.options.OAuth2Token != null)
            {
                this.AuthenticateWithOAuth2(this.options.OAuth2Token);
                this.IsAuthenticated = true;
                return;
            }

            if (this.options.Credentials == null)
            {
                throw new InvalidOperationException(
                    "No credentials configured. Set SmtpClientOptions.Credentials or OAuth2Token.");
            }

            this.AuthenticateWithCredentials(this.options.Credentials);
            this.IsAuthenticated = true;
        }

        /// <summary>
        ///     Authenticates with the server using the specified credentials.
        /// </summary>
        /// <param name="credentials">The username/password credentials.</param>
        public void Authenticate(SmtpCredentials credentials)
        {
            if (credentials == null)
            {
                throw new ArgumentNullException(nameof(credentials));
            }

            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(SmtpClient));
            }

            if (!this.IsConnected)
            {
                throw new InvalidOperationException("Not connected. Call Connect() first.");
            }

            if (this.capabilities.AuthMechanisms.Count == 0)
            {
                throw new SmtpAuthenticationException(
                    "The server does not advertise the AUTH extension.");
            }

            this.AuthenticateWithCredentials(credentials);
            this.IsAuthenticated = true;
        }

        /// <summary>
        ///     Authenticates with the server using the specified OAuth 2.0 token.
        /// </summary>
        /// <param name="token">The OAuth 2.0 access token.</param>
        public void Authenticate(SmtpOAuth2Token token)
        {
            if (token == null)
            {
                throw new ArgumentNullException(nameof(token));
            }

            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(SmtpClient));
            }

            if (!this.IsConnected)
            {
                throw new InvalidOperationException("Not connected. Call Connect() first.");
            }

            if (this.capabilities.AuthMechanisms.Count == 0)
            {
                throw new SmtpAuthenticationException(
                    "The server does not advertise the AUTH extension.");
            }

            this.AuthenticateWithOAuth2(token);
            this.IsAuthenticated = true;
        }

        private void AuthenticateWithCredentials(SmtpCredentials credentials)
        {
            if (this.options.PreferredAuth == SmtpAuthenticationMechanism.XOAuth2)
            {
                throw new SmtpAuthenticationException(
                    "XOAUTH2 authentication requires an OAuth2Token, not password credentials.");
            }

            // XOAUTH2 needs a token: with a password it is not a candidate (as for IMAP and POP3)
            var serverMechanisms = new List<string>();
            foreach (string advertised in this.capabilities.AuthMechanisms)
            {
                if (!string.Equals(advertised, "XOAUTH2", StringComparison.OrdinalIgnoreCase))
                {
                    serverMechanisms.Add(advertised);
                }
            }

            if (serverMechanisms.Count == 0 && this.capabilities.AuthMechanisms.Count > 0)
            {
                throw new SmtpAuthenticationException(
                    "The server offers only XOAUTH2, which requires an OAuth2Token, not password credentials.");
            }

            string mechanism = SmtpAuthenticatorFactory.Select(
                serverMechanisms,
                this.options.PreferredAuth,
                this.IsEncrypted,
                this.options.RequireEncryption || !this.options.AllowInsecureAuthentication);

            ISmtpAuthenticator? authenticator = SmtpAuthenticatorFactory.Create(mechanism);
            if (authenticator == null)
            {
                throw new SmtpAuthenticationException(
                    $"Mechanism '{mechanism}' requires an OAuth 2.0 token, not password credentials.");
            }

            authenticator.Authenticate(this.transport, credentials);
        }

        private void AuthenticateWithOAuth2(SmtpOAuth2Token token)
        {
            if (!this.IsEncrypted && !this.options.AllowInsecureAuthentication)
            {
                throw new SmtpAuthenticationException(
                    "XOAUTH2 sends the access token in clear text and cannot be used over an unencrypted " +
                    "connection (set AllowInsecureAuthentication to allow it).");
            }

            // For OAuth2, force the mechanism to XOAUTH2 if the server supports it.
            if (!this.capabilities.AuthMechanisms.Contains("XOAUTH2"))
            {
                throw new SmtpAuthenticationException(
                    "The server does not advertise the XOAUTH2 mechanism.");
            }

            var authenticator = new SmtpXOAuth2Authenticator();
            authenticator.Authenticate(this.transport, token);
        }

        /// <summary>
        ///     Sends a single message via SMTP. Uses pipelining (RFC 2920)
        ///     when both the client and server support it; otherwise falls
        ///     back to sequential command/response. Automatically selects
        ///     8BITMIME (RFC 1652) and SMTPUTF8 (RFC 6531) envelope
        ///     parameters based on message content and server capabilities.
        /// </summary>
        /// <param name="message">The message to send.</param>
        /// <returns>
        ///     The delivery result. When the connection fails during the transaction (a disconnect, a timeout, a reply
        ///     that cannot be read), the result is not successful, <see cref="SmtpDeliveryResult.Error"/> holds the
        ///     exception, the recipient replies read until then are kept, and the connection is closed
        ///     (<see cref="IsConnected"/> is <c>false</c>): connect again before the next message.
        /// </returns>
        public SmtpDeliveryResult Send(MimeMessage message)
        {
            return this.Send(message, null);
        }

        /// <summary>
        ///     Sends a single message via SMTP, optionally applying a DKIM
        ///     signature before transmission. When <paramref name="dkimSigner"/>
        ///     is non-null, the message is serialized, signed, and the signed
        ///     bytes are sent verbatim — guaranteeing that the DKIM signature
        ///     validates at the receiver because the bytes on the wire are
        ///     identical to the signed bytes.
        /// </summary>
        /// <param name="message">The message to send.</param>
        /// <param name="dkimSigner">
        ///     The DKIM signer to apply, or null to send unsigned.
        /// </param>
        /// <returns>
        ///     The delivery result. When the connection fails during the transaction (a disconnect, a timeout, a reply
        ///     that cannot be read), the result is not successful, <see cref="SmtpDeliveryResult.Error"/> holds the
        ///     exception, the recipient replies read until then are kept, and the connection is closed
        ///     (<see cref="IsConnected"/> is <c>false</c>): connect again before the next message.
        /// </returns>
        public SmtpDeliveryResult Send(MimeMessage message, DkimSigner? dkimSigner)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(SmtpClient));
            }

            this.EnsureConnected();

            // Extract envelope from the MimeMessage before signing (signing
            // only adds a header; it doesn't change From/To/Cc/Bcc).
            string reversePath = GetReversePath(message);
            List<string> recipients = GetRecipients(message);

            if (recipients.Count == 0)
            {
                throw new ArgumentException("Message has no recipients (To, Cc, or Bcc).", nameof(message));
            }

            if (recipients.Count > this.options.MaxRecipientsPerMessage)
            {
                throw new SmtpProtocolException(
                    $"Message has {recipients.Count} recipients, exceeding the maximum " +
                    $"of {this.options.MaxRecipientsPerMessage}.");
            }

            // Serialize the message.
            byte[] rawBytes = SerializeMessage(message);

            // Apply DKIM signature if configured.
            if (dkimSigner != null)
            {
                rawBytes = dkimSigner.Sign(rawBytes);
            }

            // Compute MAIL FROM parameters (8BITMIME, SMTPUTF8).
            string? mailFromParameters = BuildMailFromParameters(rawBytes, reversePath, recipients);

            return this.SendRaw(rawBytes, recipients, reversePath, mailFromParameters);
        }

        /// <summary>
        ///     Sends pre-serialized message bytes via SMTP. This is the
        ///     DKIM-safe primitive: the caller produces the exact bytes to
        ///     transmit (e.g. by signing with <see cref="DkimSigner"/>), and
        ///     the client sends them verbatim. The envelope (MAIL FROM, RCPT
        ///     TO) is extracted by parsing the raw bytes.
        /// </summary>
        /// <param name="rawMessageBytes">The raw RFC 5322/2045 message bytes.</param>
        /// <returns>
        ///     The delivery result. When the connection fails during the transaction (a disconnect, a timeout, a reply
        ///     that cannot be read), the result is not successful, <see cref="SmtpDeliveryResult.Error"/> holds the
        ///     exception, the recipient replies read until then are kept, and the connection is closed
        ///     (<see cref="IsConnected"/> is <c>false</c>): connect again before the next message.
        /// </returns>
        public SmtpDeliveryResult Send(byte[] rawMessageBytes)
        {
            if (rawMessageBytes == null)
            {
                throw new ArgumentNullException(nameof(rawMessageBytes));
            }

            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(SmtpClient));
            }

            this.EnsureConnected();

            // Parse the raw bytes to extract the envelope.
            MimeMessage parsed;
            using (var ms = new MemoryStream(rawMessageBytes))
            {
                parsed = MimeMessage.Load(ms);
            }

            string reversePath = GetReversePath(parsed);
            List<string> recipients = GetRecipients(parsed);

            if (recipients.Count == 0)
            {
                throw new SmtpProtocolException("Message has no recipients (To, Cc, or Bcc).");
            }

            if (recipients.Count > this.options.MaxRecipientsPerMessage)
            {
                throw new SmtpProtocolException(
                    $"Message has {recipients.Count} recipients, exceeding the maximum " +
                    $"of {this.options.MaxRecipientsPerMessage}.");
            }

            // A Bcc header must not go to the other recipients (the Bcc recipients above were read from it).
            rawMessageBytes = StripBccHeader(rawMessageBytes);

            string? mailFromParameters = BuildMailFromParameters(rawMessageBytes, reversePath, recipients);

            return this.SendRaw(rawMessageBytes, recipients, reversePath, mailFromParameters);
        }

        /// <summary>
        ///     Sends multiple messages over a single connection. Each message
        ///     is sent as a separate MAIL FROM / RCPT TO / DATA transaction,
        ///     reusing the connection. Per-message failures are recorded and
        ///     the batch continues; fatal transport errors or 421 responses
        ///     abort the batch.
        /// </summary>
        /// <param name="messages">The messages to send.</param>
        /// <returns>The batch result with per-message delivery results.</returns>
        public SmtpBatchResult Send(IEnumerable<MimeMessage> messages)
        {
            return this.Send(messages, null);
        }

        /// <summary>
        ///     Sends multiple messages over a single connection, optionally
        ///     applying a DKIM signature to each message before transmission.
        /// </summary>
        /// <param name="messages">The messages to send.</param>
        /// <param name="dkimSigner">
        ///     The DKIM signer to apply to each message, or null to send
        ///     unsigned.
        /// </param>
        /// <returns>The batch result with per-message delivery results.</returns>
        public SmtpBatchResult Send(IEnumerable<MimeMessage> messages, DkimSigner? dkimSigner)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(SmtpClient));
            }

            this.EnsureConnected();

            var results = new List<SmtpDeliveryResult>();
            int succeeded = 0;
            int failed = 0;
            bool aborted = false;

            foreach (MimeMessage message in messages)
            {
                SmtpDeliveryResult result;

                if (message == null)
                {
                    result = new SmtpDeliveryResult(
                        false,
                        null,
                        Array.Empty<SmtpRecipientResult>(),
                        new ArgumentNullException("message"));
                }
                else
                {
                    try
                    {
                        result = this.Send(message, dkimSigner);
                    }
                    catch (SmtpException ex)
                    {
                        result = new SmtpDeliveryResult(false, null, Array.Empty<SmtpRecipientResult>(), ex);
                    }
                    catch (ArgumentException ex)
                    {
                        // an address or a value that cannot be sent (a control character in it): this message fails
                        result = new SmtpDeliveryResult(false, null, Array.Empty<SmtpRecipientResult>(), ex);
                    }
                }

                results.Add(result);

                if (result.Success)
                {
                    succeeded++;
                }
                else
                {
                    failed++;
                }

                if (result.Response != null &&
                    result.Response.IsCode(SmtpReplyCode.ServiceNotAvailable))
                {
                    aborted = true;
                    this.IsConnected = false;
                    break;
                }

                if (result.Error != null && (!this.IsConnected || !this.transport.IsConnected))
                {
                    aborted = true;
                    this.IsConnected = false;
                    break;
                }
            }

            return new SmtpBatchResult(results.Count, succeeded, failed, results, aborted);
        }

        private SmtpDeliveryResult SendRaw(
            byte[] rawBytes,
            List<string> recipients,
            string reversePath,
            string? mailFromParameters)
        {
            // An address that the server cannot take is refused before the first command is written.
            if (!this.capabilities.SupportsSmtpUtf8 && (HasNonAscii(reversePath) || HasNonAsciiInAddresses(recipients)))
            {
                throw new SmtpProtocolException(
                    "An address has characters that are not ASCII and the server does not support SMTPUTF8.");
            }

            SmtpCommandFormatter.MailFrom(reversePath, mailFromParameters);
            foreach (string recipient in recipients)
            {
                SmtpCommandFormatter.RcptTo(recipient);
            }

            // SIZE pre-check.
            if (this.capabilities.MaxMessageSize.HasValue &&
                rawBytes.Length > this.capabilities.MaxMessageSize.Value)
            {
                throw new SmtpProtocolException(
                    $"Message size ({rawBytes.Length} bytes) exceeds server maximum " +
                    $"({this.capabilities.MaxMessageSize.Value} bytes).");
            }

            // the recipient results live outside the transaction: what was read before a failure is kept
            var recipientResults = new List<SmtpRecipientResult>();
            try
            {
                if (this.CanPipeline())
                {
                    return this.SendPipelined(rawBytes, recipients, reversePath, mailFromParameters, recipientResults);
                }

                return this.SendSequential(rawBytes, recipients, reversePath, mailFromParameters, recipientResults);
            }
            catch (Exception ex) when (IsConnectionFailure(ex))
            {
                // The transaction stopped with replies still owed or data half sent: which reply belongs to which
                // command is no longer known, so the connection is never used again.
                this.MarkConnectionBroken();
                return new SmtpDeliveryResult(false, null, recipientResults, ex);
            }
        }

        private static bool IsConnectionFailure(Exception ex)
        {
            return ex is SmtpException
                || ex is TextProtocolException
                || ex is IOException
                || ex is InvalidOperationException;
        }

        /// <summary>
        ///     Closes a connection whose state is no longer known (a transaction failed half-way, a RSET failed).
        /// </summary>
        private void MarkConnectionBroken()
        {
            try
            {
                this.transport.Close();
            }
            catch (Exception)
            {
                // the connection is gone either way
            }

            this.IsConnected = false;
            this.IsAuthenticated = false;
        }

        /// <summary>
        ///     Ends a DATA that the server accepted (354) although no recipient was accepted: the server now reads message
        ///     text, so a RSET would become part of it. An empty message ends the DATA (RFC 2920 §3.1).
        /// </summary>
        private void AbortDataWithoutRecipients()
        {
            this.WriteCommand(System.Text.Encoding.ASCII.GetBytes(".\r\n"));
            this.ReadReply();
        }

        /// <summary>
        ///     Builds the MAIL FROM extension parameters (8BITMIME, SMTPUTF8)
        ///     based on message content and server capabilities.
        /// </summary>
        private string? BuildMailFromParameters(
            byte[] rawBytes,
            string reversePath,
            List<string> recipients)
        {
            var parts = new List<string>();

            // 8BITMIME: if the message contains 8-bit bytes and the server
            // supports 8BITMIME (RFC 1652).
            if (this.capabilities.SupportsEightBitMime && HasEightBitBytes(rawBytes))
            {
                parts.Add("BODY=8BITMIME");
            }

            // SMTPUTF8: if any envelope address has non-ASCII characters and
            // the server supports SMTPUTF8 (RFC 6531).
            if (this.capabilities.SupportsSmtpUtf8 &&
                (HasNonAscii(reversePath) || HasNonAsciiInAddresses(recipients)))
            {
                parts.Add("SMTPUTF8");
            }

            return parts.Count > 0 ? string.Join(" ", parts) : null;
        }

        private static bool HasEightBitBytes(byte[] data)
        {
            foreach (byte b in data)
            {
                if (b > 127)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasNonAscii(string s)
        {
            foreach (char c in s)
            {
                if (c > 127)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasNonAsciiInAddresses(List<string> addresses)
        {
            foreach (string addr in addresses)
            {
                if (HasNonAscii(addr))
                {
                    return true;
                }
            }

            return false;
        }

        private bool CanPipeline()
        {
            return this.options.UsePipelining && this.capabilities.SupportsPipelining;
        }

        private SmtpDeliveryResult SendSequential(
            byte[] rawBytes,
            List<string> recipients,
            string reversePath,
            string? mailFromParameters,
            List<SmtpRecipientResult> recipientResults)
        {
            // MAIL FROM.
            this.WriteCommand(SmtpCommandFormatter.MailFrom(reversePath, mailFromParameters));
            SmtpResponse mailResponse = this.ReadReply();

            if (!mailResponse.IsPositive)
            {
                return new SmtpDeliveryResult(false, mailResponse, Array.Empty<SmtpRecipientResult>(), null);
            }

            // RCPT TO for each recipient.
            bool anyAccepted = false;

            foreach (string address in recipients)
            {
                this.WriteCommand(SmtpCommandFormatter.RcptTo(address));
                SmtpResponse rcptResponse = this.ReadReply();
                bool accepted = rcptResponse.IsPositive;
                if (accepted)
                {
                    anyAccepted = true;
                }

                recipientResults.Add(new SmtpRecipientResult(address, accepted, rcptResponse));
            }

            if (!anyAccepted)
            {
                this.Reset();
                return new SmtpDeliveryResult(false, null, recipientResults, null);
            }

            // DATA.
            this.WriteCommand(SmtpCommandFormatter.Data());
            SmtpResponse dataResponse = this.ReadReply();

            if (!dataResponse.IsCode(SmtpReplyCode.StartMailInput))
            {
                this.Reset();
                return new SmtpDeliveryResult(false, dataResponse, recipientResults, null);
            }

            // Stream message with dot-stuffing.
            SmtpDataWriter.Write(this.transport, rawBytes);

            // Read final response.
            SmtpResponse finalResponse = this.ReadReply();

            return new SmtpDeliveryResult(
                finalResponse.IsPositive,
                finalResponse,
                recipientResults,
                null);
        }

        private SmtpDeliveryResult SendPipelined(
            byte[] rawBytes,
            List<string> recipients,
            string reversePath,
            string? mailFromParameters,
            List<SmtpRecipientResult> recipientResults)
        {
            // Write MAIL FROM, all RCPT TO, and DATA in one batch (RFC 2920).
            this.transport.Write(SmtpCommandFormatter.MailFrom(reversePath, mailFromParameters));
            foreach (string address in recipients)
            {
                this.transport.Write(SmtpCommandFormatter.RcptTo(address));
            }

            this.transport.Write(SmtpCommandFormatter.Data());
            this.transport.Flush();

            // Read MAIL FROM response.
            SmtpResponse mailResponse = this.ReadReply();
            if (!mailResponse.IsPositive)
            {
                // MAIL FROM failed. Drain remaining pipelined responses
                // (one per RCPT TO + one for DATA) to keep the connection
                // synchronized (RFC 2920 §3.1).
                for (int i = 0; i < recipients.Count; i++)
                {
                    this.ReadReply();
                }

                SmtpResponse drainedData = this.ReadReply(); // DATA response
                if (drainedData.IsCode(SmtpReplyCode.StartMailInput))
                {
                    this.AbortDataWithoutRecipients();
                }

                return new SmtpDeliveryResult(false, mailResponse, Array.Empty<SmtpRecipientResult>(), null);
            }

            // Read RCPT TO responses.
            bool anyAccepted = false;

            foreach (string address in recipients)
            {
                SmtpResponse rcptResponse = this.ReadReply();
                bool accepted = rcptResponse.IsPositive;
                if (accepted)
                {
                    anyAccepted = true;
                }

                recipientResults.Add(new SmtpRecipientResult(address, accepted, rcptResponse));
            }

            // Read DATA response.
            SmtpResponse dataResponse = this.ReadReply();

            if (!anyAccepted || !dataResponse.IsCode(SmtpReplyCode.StartMailInput))
            {
                if (dataResponse.IsCode(SmtpReplyCode.StartMailInput))
                {
                    // the server went into DATA without a recipient: a RSET now would be message text
                    this.AbortDataWithoutRecipients();
                }

                this.Reset();
                return new SmtpDeliveryResult(false, dataResponse, recipientResults, null);
            }

            // Stream message with dot-stuffing.
            SmtpDataWriter.Write(this.transport, rawBytes);

            // Read final response.
            SmtpResponse finalResponse = this.ReadReply();

            return new SmtpDeliveryResult(
                finalResponse.IsPositive,
                finalResponse,
                recipientResults,
                null);
        }

        /// <summary>
        ///     Sends a NOOP command to keep the connection alive or verify the
        ///     server is responsive.
        /// </summary>
        public void Noop()
        {
            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(SmtpClient));
            }

            this.EnsureConnected();

            this.WriteCommand(SmtpCommandFormatter.Noop());
            SmtpResponse response = this.ReadReply();

            if (!response.IsPositive)
            {
                throw new SmtpProtocolException($"NOOP rejected by server: {response.Code}.", response);
            }
        }

        /// <summary>
        ///     Sends a VRFY command (RFC 5321 §4.1.1.6) to verify a mailbox
        ///     address. Many servers disable VRFY for security reasons; in
        ///     that case the server returns a 252 (cannot verify) or 502
        ///     (not implemented) response, which this method surfaces as the
        ///     return value rather than throwing.
        /// </summary>
        /// <param name="address">The email address or user name to verify.</param>
        /// <returns>
        ///     The server response. A 2xx response indicates the address was
        ///     verified; 252 means the server cannot verify but will accept;
        ///     5xx means the address is invalid or VRFY is disabled.
        /// </returns>
        public SmtpResponse Verify(string address)
        {
            if (address == null)
            {
                throw new ArgumentNullException(nameof(address));
            }

            if (this.disposed)
            {
                throw new ObjectDisposedException(nameof(SmtpClient));
            }

            this.EnsureConnected();

            this.WriteCommand(SmtpCommandFormatter.Vrfy(address));
            return this.ReadReply();
        }

        /// <summary>
        ///     Sends a RSET command to abort the current transaction.
        /// </summary>
        public void Reset()
        {
            if (!this.IsConnected)
            {
                return;
            }

            try
            {
                this.WriteCommand(SmtpCommandFormatter.Rset());
                this.ReadReply();
            }
            catch (SmtpException)
            {
                // The caller handles the real error; a RSET that fails leaves the state of the server unknown, so the
                // connection is not used again.
                this.MarkConnectionBroken();
            }
        }

        /// <summary>
        ///     Sends QUIT and closes the connection. Safe to call multiple times.
        /// </summary>
        public void Disconnect()
        {
            if (!this.IsConnected)
            {
                return;
            }

            try
            {
                this.WriteCommand(SmtpCommandFormatter.Quit());
                this.ReadReply();
            }
            catch (SmtpException)
            {
                // Ignore errors on disconnect.
            }
            finally
            {
                this.transport.Close();
                this.IsConnected = false;
                this.IsAuthenticated = false;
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
                    // Ignore errors on dispose.
                }
            }

            this.transport.Dispose();
        }

        private void EnsureConnected()
        {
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
                throw new InvalidOperationException("Not connected. Call Connect() first or set AutoConnect = true.");
            }
        }

        private void WriteCommand(byte[] command)
        {
            this.transport.Write(command);
            this.transport.Flush();
        }

        private SmtpResponse ReadReply()
        {
            return SmtpReplyReader.ReadReply(this.transport);
        }

        /// <summary>
        ///     Removes the Bcc header (with its folded lines) from the header block of a message.
        /// </summary>
        internal static byte[] StripBccHeader(byte[] raw)
        {
            var output = new MemoryStream(raw.Length);
            bool inBcc = false;
            bool changed = false;
            int position = 0;
            while (position < raw.Length)
            {
                int lineEnd = Array.IndexOf(raw, (byte)'\n', position);
                int next = lineEnd < 0 ? raw.Length : lineEnd + 1;
                int contentEnd = lineEnd < 0 ? raw.Length : lineEnd;
                if (contentEnd > position && raw[contentEnd - 1] == (byte)'\r')
                {
                    contentEnd--;
                }

                if (contentEnd == position)
                {
                    // the empty line that ends the headers: the rest is the body
                    output.Write(raw, position, raw.Length - position);
                    break;
                }

                if (raw[position] != (byte)' ' && raw[position] != (byte)'\t')
                {
                    inBcc = IsBccHeaderLine(raw, position, contentEnd);
                }

                if (inBcc)
                {
                    changed = true;
                }
                else
                {
                    output.Write(raw, position, next - position);
                }

                position = next;
            }

            return changed ? output.ToArray() : raw;
        }

        private static bool IsBccHeaderLine(byte[] raw, int start, int end)
        {
            int i = start;
            string name = "bcc";
            for (int k = 0; k < name.Length; k++, i++)
            {
                if (i >= end || (raw[i] | 0x20) != name[k])
                {
                    return false;
                }
            }

            while (i < end && (raw[i] == (byte)' ' || raw[i] == (byte)'\t'))
            {
                i++;
            }

            return i < end && raw[i] == (byte)':';
        }

        private static byte[] SerializeMessage(MimeMessage message)
        {
            using var ms = new MemoryStream();
            using var writer = new MimeWriter(ms, true) { OmitBcc = true };
            writer.WriteMessage(message);
            return ms.ToArray();
        }

        private static string GetReversePath(MimeMessage message)
        {
            IReadOnlyList<MailboxAddress> fromMailboxes = message.From.Mailboxes;
            if (fromMailboxes.Count > 0)
            {
                return fromMailboxes[0].Address;
            }

            return string.Empty;
        }

        private static List<string> GetRecipients(MimeMessage message)
        {
            var recipients = new List<string>();

            foreach (MailboxAddress mailbox in message.To.Mailboxes)
            {
                recipients.Add(mailbox.Address);
            }

            foreach (MailboxAddress mailbox in message.Cc.Mailboxes)
            {
                recipients.Add(mailbox.Address);
            }

            foreach (MailboxAddress mailbox in message.Bcc.Mailboxes)
            {
                recipients.Add(mailbox.Address);
            }

            return recipients;
        }
    }
}
