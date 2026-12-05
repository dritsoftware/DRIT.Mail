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

            // PLAIN payload: \0username\0password
            // the size is that of the UTF-8 bytes (RFC 4616), not of the characters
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

            string initialResponse = Convert.ToBase64String(payload);

            transport.Write(SmtpCommandFormatter.Auth(this.Mechanism, initialResponse));
            transport.Flush();

            SmtpSaslExchange.ReadSuccess(transport, this.Mechanism);
        }
    }
}
