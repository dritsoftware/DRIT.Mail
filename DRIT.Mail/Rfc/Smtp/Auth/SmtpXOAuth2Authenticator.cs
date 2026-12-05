namespace DRIT.Mail.Rfc.Smtp.Auth
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Smtp.Transport;

    /// <summary>
    ///     XOAUTH2 authentication (OAuth 2.0 access token). Used by Gmail and
    ///     Office 365. The SASL payload is:
    ///     <c>user=...\x01auth=Bearer ...\x01\x01</c>, base64-encoded.
    /// </summary>
    internal sealed class SmtpXOAuth2Authenticator
    {
        /// <summary>
        ///     Gets the SASL mechanism name.
        /// </summary>
        public string Mechanism => "XOAUTH2";

        /// <summary>
        ///     Performs the XOAUTH2 AUTH exchange.
        /// </summary>
        /// <param name="transport">The transport to read/write commands.</param>
        /// <param name="token">The OAuth 2.0 token.</param>
        public void Authenticate(ISmtpTransport transport, SmtpOAuth2Token token)
        {
            if (transport == null)
            {
                throw new ArgumentNullException(nameof(transport));
            }

            if (token == null)
            {
                throw new ArgumentNullException(nameof(token));
            }

            // XOAUTH2 payload: "user=<user>\x01auth=Bearer <token>\x01\x01"
            var sb = new StringBuilder();
            sb.Append("user=").Append(token.UserName);
            sb.Append((char)0x01);
            sb.Append("auth=Bearer ").Append(token.AccessToken);
            sb.Append((char)0x01);
            sb.Append((char)0x01);

            string initialResponse = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(sb.ToString()));

            transport.Write(SmtpCommandFormatter.Auth(this.Mechanism, initialResponse));
            transport.Flush();

            // a rejected token comes as a 334 with a JSON error, which has to be answered (SmtpSaslExchange)
            SmtpSaslExchange.ReadSuccess(transport, this.Mechanism);
        }
    }
}
