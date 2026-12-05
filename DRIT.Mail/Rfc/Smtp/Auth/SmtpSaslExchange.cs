namespace DRIT.Mail.Rfc.Smtp.Auth
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Smtp.Transport;

    /// <summary>
    ///     The end of a SASL exchange of SMTP AUTH (RFC 4954). While the server waits for a SASL response every line that
    ///     the client sends is read as one, so an exchange that fails has to be finished before the connection can be used
    ///     again: a <c>334</c> that the mechanism does not expect is answered (an empty line for XOAUTH2, whose servers send
    ///     the error as a challenge, <c>*</c> to cancel for the others, RFC 4954 §4) and the final reply is read.
    /// </summary>
    internal static class SmtpSaslExchange
    {
        private const int MaxDetailLength = 512;

        /// <summary>
        ///     Reads the reply that ends the exchange and returns when it is <c>235</c>; any other reply ends the exchange
        ///     and throws.
        /// </summary>
        internal static void ReadSuccess(ISmtpTransport transport, string mechanism)
        {
            SmtpResponse response = SmtpReplyReader.ReadReply(transport);
            if (response.IsCode(SmtpReplyCode.AuthenticationSuccessful))
            {
                return;
            }

            if (response.IsCode(334))
            {
                throw Abort(transport, mechanism, response, "the server sent another challenge");
            }

            throw new SmtpAuthenticationException(
                mechanism + " authentication failed: " + response.Code + " " + response.Text,
                response);
        }

        /// <summary>
        ///     Answers the challenge <paramref name="challenge"/> so that the exchange ends, reads the final reply, and
        ///     returns the exception to throw. The decoded challenge (for XOAUTH2 a JSON error such as
        ///     <c>{"status":"401",...}</c>) is part of the message.
        /// </summary>
        internal static SmtpAuthenticationException Abort(ISmtpTransport transport, string mechanism, SmtpResponse challenge, string reason)
        {
            string? detail = DecodeChallenge(challenge.Text);
            bool xoauth2 = string.Equals(mechanism, "XOAUTH2", StringComparison.OrdinalIgnoreCase);
            transport.Write(Encoding.ASCII.GetBytes(xoauth2 ? "\r\n" : "*\r\n"));
            transport.Flush();

            SmtpResponse final = SmtpReplyReader.ReadReply(transport);
            var message = new StringBuilder();
            message.Append(mechanism).Append(" authentication failed: ").Append(reason).Append('.');
            if (detail != null)
            {
                message.Append(" Server error: ").Append(detail).Append('.');
            }

            message.Append(" Final reply: ").Append(final.Code).Append(' ').Append(final.Text);
            return new SmtpAuthenticationException(message.ToString(), final);
        }

        private static string? DecodeChallenge(string text)
        {
            string trimmed = (text ?? string.Empty).Trim();
            if (trimmed.Length == 0)
            {
                return null;
            }

            string decoded;
            try
            {
                decoded = Encoding.UTF8.GetString(Convert.FromBase64String(trimmed));
            }
            catch (FormatException)
            {
                decoded = trimmed;
            }

            var sb = new StringBuilder(Math.Min(decoded.Length, MaxDetailLength));
            foreach (char c in decoded)
            {
                if (sb.Length >= MaxDetailLength)
                {
                    sb.Append("...");
                    break;
                }

                // the text comes from the server and goes into an exception message: no control characters
                sb.Append(char.IsControl(c) ? ' ' : c);
            }

            string result = sb.ToString().Trim();
            return result.Length == 0 ? null : result;
        }
    }
}
