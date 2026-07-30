namespace DRIT.Mail.Rfc.Smtp.Auth
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Smtp.Transport;

    /// <summary>
    ///     SASL PLAIN authentication (RFC 4616, RFC 4954). Sends the
    ///     credentials base64-encoded in a single round-trip. The PLAIN
    ///     payload is: <c>\0user\0pass</c> (authzid, authcid, password).
    /// </summary>
    internal sealed class SmtpPlainAuthenticator : ISmtpAuthenticator
    {
        /// <summary>
        ///     Gets the SASL mechanism name.
        /// </summary>
        public string Mechanism => "PLAIN";

        /// <summary>
        ///     Performs the PLAIN AUTH exchange.
        /// </summary>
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

            // PLAIN payload: \0username\0password
            var payload = new byte[credentials.UserName.Length + credentials.Password.Length + 2];
            int pos = 0;
            payload[pos++] = 0;
            byte[] userBytes = Encoding.UTF8.GetBytes(credentials.UserName);
            Array.Copy(userBytes, 0, payload, pos, userBytes.Length);
            pos += userBytes.Length;
            payload[pos++] = 0;
            byte[] passBytes = Encoding.UTF8.GetBytes(credentials.Password);
            Array.Copy(passBytes, 0, payload, pos, passBytes.Length);

            string initialResponse = Convert.ToBase64String(payload);

            transport.Write(SmtpCommandFormatter.Auth(this.Mechanism, initialResponse));
            transport.Flush();

            SmtpResponse response = SmtpReplyReader.ReadReply(transport);
            if (!response.IsCode(SmtpReplyCode.AuthenticationSuccessful))
            {
                throw new SmtpAuthenticationException(
                    "PLAIN authentication failed: " + response.Code + " " + response.Text,
                    response);
            }
        }
    }
}