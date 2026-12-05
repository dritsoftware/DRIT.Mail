namespace DRIT.Mail.Rfc.Pop3.Auth
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Rfc.Net.Transport;
    using DRIT.Mail.Rfc.Sasl;

    /// <summary>
    ///     Performs POP3 authentication using USER/PASS (RFC 1939 §7),
    ///     APOP (RFC 1939 §7), or SASL AUTH (RFC 5034) via the shared
    ///     <see cref="SaslAuthenticatorFactory"/>. Mechanism selection
    ///     follows the precedence in DRIT_POP3_IMAP_CLIENT_PLAN.md §4.2.
    /// </summary>
    internal static class Pop3Authenticator
    {
        /// <summary>
        ///     The SASL mechanisms this authenticator can drive with password
        ///     credentials, in preference order (strongest first). XOAUTH2 is
        ///     handled separately via <see cref="SaslOAuth2Token"/>.
        /// </summary>
        private static readonly string[] CredentialMechanismPreference =
        {
            "CRAM-MD5",
            "PLAIN",
            "LOGIN",
        };

        /// <summary>
        ///     Authenticates using the most appropriate mechanism available.
        /// </summary>
        /// <param name="apopTimestamp">
        ///     The APOP timestamp from the server greeting, or null.
        /// </param>
        /// <param name="transport">Specifies the transport value.</param>
        /// <param name="options">The options controlling the operation.</param>
        /// <param name="capabilities">Specifies the capabilities value.</param>
        public static void Authenticate(
            ITextProtocolTransport transport,
            Pop3ClientOptions options,
            Pop3ServerCapabilities capabilities,
            string? apopTimestamp)
        {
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
                    throw new Pop3AuthenticationException(
                        "XOAUTH2 sends the access token in clear text and cannot be used over an unencrypted " +
                        "connection (set AllowInsecureAuthentication to allow it).");
                }

                AuthenticateXOAuth2(transport, options.OAuth2Token, capabilities);
                return;
            }

            if (options.Credentials == null)
            {
                throw new InvalidOperationException(
                    "No credentials configured. Set Pop3ClientOptions.Credentials.");
            }

            bool isAuto = options.PreferredAuth == SaslAuthenticationMechanism.Auto;

            if (!isAuto && options.PreferredAuth == SaslAuthenticationMechanism.XOAuth2)
            {
                throw new Pop3AuthenticationException(
                    "XOAUTH2 authentication requires an OAuth2Token, not password credentials.");
            }

            if (!isAuto)
            {
                AuthenticateSasl(transport, options, capabilities);
                return;
            }

            if (capabilities.SupportsSasl && HasSupportedCredentialMechanism(capabilities))
            {
                AuthenticateSasl(transport, options, capabilities);
                return;
            }

            bool useApop = options.UseApop
                && !string.IsNullOrEmpty(apopTimestamp);

            if (useApop)
            {
                AuthenticateApop(transport, options.Credentials, apopTimestamp!);
                return;
            }

            AuthenticateUserPass(
                transport,
                options.Credentials,
                RefusesCleartext(options),
                transport.IsEncrypted);
        }

        private static bool RefusesCleartext(Pop3ClientOptions options)
        {
            return options.RequireEncryption || !options.AllowInsecureAuthentication;
        }

        private static bool HasSupportedCredentialMechanism(Pop3ServerCapabilities capabilities)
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
            ITextProtocolTransport transport,
            Pop3ClientOptions options,
            Pop3ServerCapabilities capabilities)
        {
            var serverMechanisms = capabilities.SaslMechanisms
                .Where(m => m != "XOAUTH2")
                .ToList();

            string mechanism = SaslAuthenticatorFactory.Select(
                serverMechanisms,
                options.PreferredAuth,
                transport.IsEncrypted,
                RefusesCleartext(options),
                msg => new Pop3AuthenticationException(msg));

            switch (mechanism)
            {
                case "PLAIN":
                    AuthenticatePlain(transport, options.Credentials!);
                    break;
                case "LOGIN":
                    AuthenticateLogin(transport, options.Credentials!);
                    break;
                case "CRAM-MD5":
                    AuthenticateCramMd5(transport, options.Credentials!);
                    break;
                default:
                    throw new Pop3AuthenticationException(
                        "Unsupported SASL mechanism: " + mechanism + ".");
            }
        }

        private static void AuthenticatePlain(
            ITextProtocolTransport transport,
            SaslCredentials credentials)
        {
            byte[] payload = BuildPlainPayload(credentials);
            string initialResponse = Convert.ToBase64String(payload);

            transport.Write(Pop3CommandFormatter.Auth("PLAIN", initialResponse));
            transport.Flush();

            Pop3Response response = Pop3ReplyReader.ReadReply(transport);
            if (!response.Success)
            {
                throw new Pop3AuthenticationException(
                    "PLAIN authentication failed: " + response.Text);
            }
        }

        private static void AuthenticateLogin(
            ITextProtocolTransport transport,
            SaslCredentials credentials)
        {
            transport.Write(Pop3CommandFormatter.Auth("LOGIN", null));
            transport.Flush();

            Pop3ReplyReader.ReadSaslChallenge(transport);

            string usernameResponse = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(credentials.UserName));
            transport.Write(Encoding.ASCII.GetBytes(usernameResponse + "\r\n"));
            transport.Flush();

            Pop3ReplyReader.ReadSaslChallenge(transport);

            string passwordResponse = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(credentials.Password));
            transport.Write(Encoding.ASCII.GetBytes(passwordResponse + "\r\n"));
            transport.Flush();

            Pop3Response response = Pop3ReplyReader.ReadReply(transport);
            if (!response.Success)
            {
                throw new Pop3AuthenticationException(
                    "LOGIN authentication failed: " + response.Text);
            }
        }

        private static void AuthenticateCramMd5(
            ITextProtocolTransport transport,
            SaslCredentials credentials)
        {
            transport.Write(Pop3CommandFormatter.Auth("CRAM-MD5", null));
            transport.Flush();

            string challengeB64 = Pop3ReplyReader.ReadSaslChallenge(transport);

            byte[] challengeBytes;
            try
            {
                challengeBytes = Convert.FromBase64String(challengeB64);
            }
            catch (FormatException ex)
            {
                throw new Pop3AuthenticationException(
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

            Pop3Response response = Pop3ReplyReader.ReadReply(transport);
            if (!response.Success)
            {
                throw new Pop3AuthenticationException(
                    "CRAM-MD5 authentication failed: " + response.Text);
            }
        }

        private static void AuthenticateXOAuth2(
            ITextProtocolTransport transport,
            SaslOAuth2Token token,
            Pop3ServerCapabilities capabilities)
        {
            if (!capabilities.SupportsSasl ||
                !capabilities.SaslMechanisms.Contains("XOAUTH2"))
            {
                throw new Pop3AuthenticationException(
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

            transport.Write(Pop3CommandFormatter.Auth("XOAUTH2", initialResponse));
            transport.Flush();

            byte[]? lineBytes = transport.ReadLine();
            if (lineBytes == null)
            {
                throw new Pop3ProtocolException(
                    "Connection closed by server during XOAUTH2 authentication.");
            }

            string line = Encoding.ASCII.GetString(lineBytes);

            if (line.StartsWith("+OK", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (line.StartsWith("-ERR", StringComparison.OrdinalIgnoreCase))
            {
                string text = line.Length > 4 ? line.Substring(4).Trim() : string.Empty;
                throw new Pop3AuthenticationException(
                    "XOAUTH2 authentication failed: " + text);
            }

            if (line == "+" || line.StartsWith("+ ", StringComparison.Ordinal))
            {
                transport.Write(Encoding.ASCII.GetBytes("\r\n"));
                transport.Flush();

                Pop3Response finalResponse = Pop3ReplyReader.ReadReply(transport);
                throw new Pop3AuthenticationException(
                    "XOAUTH2 authentication failed: " + finalResponse.Text);
            }

            throw new Pop3ProtocolException(
                $"Malformed XOAUTH2 response: '{line}'.");
        }

        private static void AuthenticateUserPass(
            ITextProtocolTransport transport,
            SaslCredentials credentials,
            bool requireEncryption,
            bool isEncrypted)
        {
            if (requireEncryption && !isEncrypted)
            {
                throw new Pop3AuthenticationException(
                    "USER/PASS transmits credentials in cleartext and cannot be " +
                    "used over an unencrypted connection (set AllowInsecureAuthentication to allow it).");
            }

            transport.Write(Pop3CommandFormatter.User(credentials.UserName));
            transport.Flush();

            Pop3Response userResponse = Pop3ReplyReader.ReadReply(transport);
            if (!userResponse.Success)
            {
                throw new Pop3AuthenticationException(
                    "USER rejected by server: " + userResponse.Text);
            }

            transport.Write(Pop3CommandFormatter.Pass(credentials.Password));
            transport.Flush();

            Pop3Response passResponse = Pop3ReplyReader.ReadReply(transport);
            if (!passResponse.Success)
            {
                throw new Pop3AuthenticationException(
                    "PASS rejected by server: " + passResponse.Text);
            }
        }

        private static void AuthenticateApop(
            ITextProtocolTransport transport,
            SaslCredentials credentials,
            string timestamp)
        {
            transport.Write(Pop3CommandFormatter.Apop(credentials.UserName, timestamp, credentials.Password));
            transport.Flush();

            Pop3Response response = Pop3ReplyReader.ReadReply(transport);
            if (!response.Success)
            {
                throw new Pop3AuthenticationException(
                    "APOP rejected by server: " + response.Text);
            }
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
