namespace DRIT.Mail.Rfc.Imap.Auth
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Rfc.Net.Transport;
    using DRIT.Mail.Rfc.Sasl;

    /// <summary>
    ///     Performs IMAP authentication using LOGIN (RFC 9051 §6.1.2) or SASL
    ///     AUTHENTICATE (RFC 4959) via the shared
    ///     <see cref="SaslAuthenticatorFactory"/>. Mechanism selection follows
    ///     the precedence in DRIT_POP3_IMAP_CLIENT_PLAN.md §4.3.
    /// </summary>
    internal static class ImapAuthenticator
    {
        private static readonly string[] CredentialMechanismPreference =
        {
            "CRAM-MD5",
            "PLAIN",
            "LOGIN",
        };

        /// <summary>
        ///     Authenticates using the most appropriate mechanism available.
        /// </summary>
        public static void Authenticate(
            ImapCommandSender sender,
            ITextProtocolTransport transport,
            ImapClientOptions options,
            ImapServerCapabilities capabilities)
        {
            if (sender == null)
            {
                throw new ArgumentNullException(nameof(sender));
            }

            if (transport == null)
            {
                throw new ArgumentNullException(nameof(transport));
            }

            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            if (capabilities == null)
            {
                throw new ArgumentNullException(nameof(capabilities));
            }

            if (options.OAuth2Token != null)
            {
                if (!transport.IsEncrypted && RefusesCleartext(options))
                {
                    throw new ImapAuthenticationException(
                        "XOAUTH2 sends the access token in clear text and cannot be used over an unencrypted " +
                        "connection (set AllowInsecureAuthentication to allow it).");
                }

                AuthenticateXOAuth2(sender, transport, options.OAuth2Token, capabilities);
                return;
            }

            if (options.Credentials == null)
            {
                throw new InvalidOperationException(
                    "No credentials configured. Set ImapClientOptions.Credentials.");
            }

            bool isAuto = options.PreferredAuth == SaslAuthenticationMechanism.Auto;

            if (!isAuto && options.PreferredAuth == SaslAuthenticationMechanism.XOAuth2)
            {
                throw new ImapAuthenticationException(
                    "XOAUTH2 authentication requires an OAuth2Token, not password credentials.");
            }

            if (capabilities.SaslMechanisms.Count > 0 && HasSupportedCredentialMechanism(capabilities))
            {
                AuthenticateSasl(sender, transport, options, capabilities);
                return;
            }

            AuthenticateLogin(sender, transport, options.Credentials, RefusesCleartext(options), transport.IsEncrypted);
        }

        private static bool RefusesCleartext(ImapClientOptions options)
        {
            return options.RequireEncryption || !options.AllowInsecureAuthentication;
        }

        private static bool HasSupportedCredentialMechanism(ImapServerCapabilities capabilities)
        {
            foreach (string mech in CredentialMechanismPreference)
            {
                if (capabilities.SaslMechanisms.Contains(mech))
                {
                    return true;
                }
            }

            return false;
        }

        private static void AuthenticateSasl(
            ImapCommandSender sender,
            ITextProtocolTransport transport,
            ImapClientOptions options,
            ImapServerCapabilities capabilities)
        {
            var serverMechanisms = capabilities.SaslMechanisms
                .Where(m => m != "XOAUTH2")
                .ToList();

            string mechanism = SaslAuthenticatorFactory.Select(
                serverMechanisms,
                options.PreferredAuth,
                transport.IsEncrypted,
                RefusesCleartext(options),
                msg => new ImapAuthenticationException(msg));

            switch (mechanism)
            {
                case "PLAIN":
                    AuthenticatePlain(sender, transport, options.Credentials!);
                    break;
                case "LOGIN":
                    AuthenticateLoginSasl(sender, transport, options.Credentials!);
                    break;
                case "CRAM-MD5":
                    AuthenticateCramMd5(sender, transport, options.Credentials!);
                    break;
                default:
                    throw new ImapAuthenticationException(
                        "Unsupported SASL mechanism: " + mechanism + ".");
            }
        }

        private static void AuthenticateLogin(
            ImapCommandSender sender,
            ITextProtocolTransport transport,
            SaslCredentials credentials,
            bool requireEncryption,
            bool isEncrypted)
        {
            if (requireEncryption && !isEncrypted)
            {
                throw new ImapAuthenticationException(
                    "LOGIN transmits credentials in cleartext and cannot be " +
                    "used over an unencrypted connection (set AllowInsecureAuthentication to allow it).");
            }

            var cmd = ImapCommandFormatter.Login(credentials.UserName, credentials.Password);
            string tag = sender.Send(cmd);
            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            if (response.Kind != ImapResponseKind.Tagged || response.Tag != tag)
            {
                throw new ImapProtocolException(
                    "Unexpected response during LOGIN.");
            }

            if (response.Status != ImapResponseStatus.Ok)
            {
                throw new ImapAuthenticationException(
                    "LOGIN failed: " + response.Text);
            }
        }

        private static void AuthenticatePlain(
            ImapCommandSender sender,
            ITextProtocolTransport transport,
            SaslCredentials credentials)
        {
            byte[] payload = BuildPlainPayload(credentials);
            string initialResponse = Convert.ToBase64String(payload);

            var cmd = ImapCommandFormatter.Authenticate("PLAIN", initialResponse);
            string tag = sender.Send(cmd);
            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            if (response.Kind != ImapResponseKind.Tagged || response.Tag != tag)
            {
                throw new ImapProtocolException(
                    "Unexpected response during PLAIN authentication.");
            }

            if (response.Status != ImapResponseStatus.Ok)
            {
                throw new ImapAuthenticationException(
                    "PLAIN authentication failed: " + response.Text);
            }
        }

        private static void AuthenticateLoginSasl(
            ImapCommandSender sender,
            ITextProtocolTransport transport,
            SaslCredentials credentials)
        {
            var cmd = ImapCommandFormatter.Authenticate("LOGIN", null);
            sender.Send(cmd);

            ImapResponseReader.ReadContinuation(transport);

            string usernameB64 = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(credentials.UserName));
            transport.Write(Encoding.ASCII.GetBytes(usernameB64 + "\r\n"));
            transport.Flush();

            ImapResponseReader.ReadContinuation(transport);

            string passwordB64 = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(credentials.Password));
            transport.Write(Encoding.ASCII.GetBytes(passwordB64 + "\r\n"));
            transport.Flush();

            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            if (response.Kind != ImapResponseKind.Tagged)
            {
                throw new ImapProtocolException(
                    "Unexpected response during LOGIN SASL exchange.");
            }

            if (response.Status != ImapResponseStatus.Ok)
            {
                throw new ImapAuthenticationException(
                    "LOGIN SASL authentication failed: " + response.Text);
            }
        }

        private static void AuthenticateCramMd5(
            ImapCommandSender sender,
            ITextProtocolTransport transport,
            SaslCredentials credentials)
        {
            var cmd = ImapCommandFormatter.Authenticate("CRAM-MD5", null);
            sender.Send(cmd);

            string challengeB64 = ImapResponseReader.ReadContinuation(transport);

            byte[] challengeBytes;
            try
            {
                challengeBytes = Convert.FromBase64String(challengeB64);
            }
            catch (FormatException ex)
            {
                throw new ImapAuthenticationException(
                    "CRAM-MD5 challenge was not valid base64.", ex);
            }

            byte[] passwordBytes = Encoding.UTF8.GetBytes(credentials.Password);
            byte[] hmac;
            using (var md5 = new HMACMD5(passwordBytes))
            {
                hmac = md5.ComputeHash(challengeBytes);
            }

            string hexDigest = BytesToHex(hmac);
            string responseString = credentials.UserName + " " + hexDigest;
            string responseB64 = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(responseString));

            transport.Write(Encoding.ASCII.GetBytes(responseB64 + "\r\n"));
            transport.Flush();

            ImapResponse finalResponse = ImapResponseReader.ReadResponse(transport);

            if (finalResponse.Kind != ImapResponseKind.Tagged)
            {
                throw new ImapProtocolException(
                    "Unexpected response during CRAM-MD5 exchange.");
            }

            if (finalResponse.Status != ImapResponseStatus.Ok)
            {
                throw new ImapAuthenticationException(
                    "CRAM-MD5 authentication failed: " + finalResponse.Text);
            }
        }

        private static void AuthenticateXOAuth2(
            ImapCommandSender sender,
            ITextProtocolTransport transport,
            SaslOAuth2Token token,
            ImapServerCapabilities capabilities)
        {
            if (!capabilities.SaslMechanisms.Contains("XOAUTH2"))
            {
                throw new ImapAuthenticationException(
                    "The server does not advertise the XOAUTH2 mechanism.");
            }

            var sb = new StringBuilder();
            sb.Append("user=").Append(token.UserName);
            sb.Append((char)0x01);
            sb.Append("auth=Bearer ").Append(token.AccessToken);
            sb.Append((char)0x01);
            sb.Append((char)0x01);

            string initialResponse = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(sb.ToString()));

            var cmd = ImapCommandFormatter.Authenticate("XOAUTH2", initialResponse);
            string tag = sender.Send(cmd);
            ImapResponse response = ImapResponseReader.ReadResponse(transport);

            if (response.Kind == ImapResponseKind.Tagged &&
                response.Tag == tag &&
                response.Status == ImapResponseStatus.Ok)
            {
                return;
            }

            if (response.Kind == ImapResponseKind.Tagged &&
                response.Tag == tag)
            {
                throw new ImapAuthenticationException(
                    "XOAUTH2 authentication failed: " + response.Text);
            }

            if (response.Kind == ImapResponseKind.Continuation)
            {
                transport.Write(Encoding.ASCII.GetBytes("\r\n"));
                transport.Flush();

                ImapResponse finalResponse = ImapResponseReader.ReadResponse(transport);
                throw new ImapAuthenticationException(
                    "XOAUTH2 authentication failed: " + finalResponse.Text);
            }

            throw new ImapProtocolException(
                "Unexpected response during XOAUTH2: " + response.RawLine);
        }

        private static byte[] BuildPlainPayload(SaslCredentials credentials)
        {
            if (credentials.UserName.IndexOf('\0') >= 0 || credentials.Password.IndexOf('\0') >= 0)
            {
                throw new ArgumentException("The user name and the password of PLAIN must not contain NUL.");
            }

            byte[] userBytes = Encoding.UTF8.GetBytes(credentials.UserName);
            byte[] passBytes = Encoding.UTF8.GetBytes(credentials.Password);
            var payload = new byte[userBytes.Length + passBytes.Length + 2];
            int pos = 0;
            payload[pos++] = 0;
            Array.Copy(userBytes, 0, payload, pos, userBytes.Length);
            pos += userBytes.Length;
            payload[pos++] = 0;
            Array.Copy(passBytes, 0, payload, pos, passBytes.Length);
            return payload;
        }

        private static string BytesToHex(byte[] bytes)
        {
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }

            return sb.ToString();
        }
    }
}
