namespace DRIT.Mail.Rfc.Smtp.Auth
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Smtp.Transport;

    /// <summary>
    ///     SASL LOGIN authentication (de-facto standard, widely supported).
    ///     A two-step challenge-response: the server sends a base64-encoded
    ///     "Username:" prompt, the client replies with the base64-encoded
    ///     username, the server sends a "Password:" prompt, and the client
    ///     replies with the base64-encoded password.
    /// </summary>
    internal sealed class SmtpLoginAuthenticator : ISmtpAuthenticator
    {
        /// <summary>
        ///     Gets the SASL mechanism name.
        /// </summary>
        public string Mechanism => "LOGIN";

        /// <summary>
        ///     Performs the LOGIN AUTH exchange.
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

            // Send AUTH LOGIN (no initial response).
            transport.Write(SmtpCommandFormatter.Auth(this.Mechanism, null));
            transport.Flush();

            // Server responds with 334 <base64 "Username:">
            SmtpResponse usernameChallenge = SmtpReplyReader.ReadReply(transport);
            if (!usernameChallenge.IsCode(334))
            {
                throw new SmtpAuthenticationException(
                    "LOGIN authentication failed at username challenge: " +
                    usernameChallenge.Code + " " + usernameChallenge.Text,
                    usernameChallenge);
            }

            // Send base64-encoded username.
            string usernameResponse = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(credentials.UserName));
            transport.Write(Encoding.ASCII.GetBytes(usernameResponse + "\r\n"));
            transport.Flush();

            // Server responds with 334 <base64 "Password:">
            SmtpResponse passwordChallenge = SmtpReplyReader.ReadReply(transport);
            if (!passwordChallenge.IsCode(334))
            {
                throw new SmtpAuthenticationException(
                    "LOGIN authentication failed at password challenge: " +
                    passwordChallenge.Code + " " + passwordChallenge.Text,
                    passwordChallenge);
            }

            // Send base64-encoded password.
            string passwordResponse = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(credentials.Password));
            transport.Write(Encoding.ASCII.GetBytes(passwordResponse + "\r\n"));
            transport.Flush();

            // Final response: 235 on success, 535 on failure.
            SmtpResponse finalResponse = SmtpReplyReader.ReadReply(transport);
            if (!finalResponse.IsCode(SmtpReplyCode.AuthenticationSuccessful))
            {
                throw new SmtpAuthenticationException(
                    "LOGIN authentication failed: " + finalResponse.Code + " " + finalResponse.Text,
                    finalResponse);
            }
        }
    }
}