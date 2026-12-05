namespace DRIT.Mail.Rfc.Smtp.Auth
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Rfc.Smtp.Transport;

    /// <summary>
    ///     SASL CRAM-MD5 authentication (RFC 2195, RFC 4954). A
    ///     challenge-response mechanism: the server sends a base64-encoded
    ///     challenge, the client computes
    ///     <c>hex(HMAC-MD5(password, challenge))</c> and replies with
    ///     <c>username + " " + hexdigest</c>, base64-encoded.
    /// </summary>
    internal sealed class SmtpCramMd5Authenticator : ISmtpAuthenticator
    {
        /// <summary>
        ///     Gets the SASL mechanism name.
        /// </summary>
        public string Mechanism => "CRAM-MD5";

        /// <summary>
        ///     Performs the CRAM-MD5 AUTH exchange.
        /// </summary>
        /// <param name="transport">Specifies the transport value.</param>
        /// <param name="credentials">Specifies the credentials value.</param>
        public void Authenticate(ISmtpTransport transport, SmtpCredentials credentials)
        {
            if (transport == null)
            {
                throw new ArgumentNullException(nameof(transport));
            }

            if (credentials == null)
            {
                throw new ArgumentNullException(nameof(credentials));
            }

            // Send AUTH CRAM-MD5 (no initial response).
            transport.Write(SmtpCommandFormatter.Auth(this.Mechanism, null));
            transport.Flush();

            // Server responds with 334 <base64 challenge>
            SmtpResponse challengeResponse = SmtpReplyReader.ReadReply(transport);
            if (!challengeResponse.IsCode(334))
            {
                throw new SmtpAuthenticationException(
                    "CRAM-MD5 authentication failed at challenge: " +
                    challengeResponse.Code + " " + challengeResponse.Text,
                    challengeResponse);
            }

            // Decode the base64 challenge.
            byte[] challengeBytes;
            try
            {
                challengeBytes = Convert.FromBase64String(challengeResponse.Text);
            }
            catch (FormatException)
            {
                // the server waits for a response: the exchange is cancelled so that the connection stays usable
                throw SmtpSaslExchange.Abort(transport, this.Mechanism, challengeResponse, "the challenge was not valid base64");
            }

            // Compute HMAC-MD5(password, challenge).
            byte[] passwordBytes = Encoding.UTF8.GetBytes(credentials.Password);
            byte[] hmac;
            using (var md5 = new HMACMD5(passwordBytes))
            {
                hmac = md5.ComputeHash(challengeBytes);
            }

            // Build the response: "username " + hex(hmac)
            string hexDigest = BytesToHex(hmac);
            string responseString = credentials.UserName + " " + hexDigest;
            string responseBase64 = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(responseString));

            transport.Write(Encoding.ASCII.GetBytes(responseBase64 + "\r\n"));
            transport.Flush();

            // Final response: 235 on success, 535 on failure; a further 334 is cancelled.
            SmtpSaslExchange.ReadSuccess(transport, this.Mechanism);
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
