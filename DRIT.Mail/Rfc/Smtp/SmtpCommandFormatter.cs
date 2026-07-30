namespace DRIT.Mail.Rfc.Smtp
{
    using System.Text;

    /// <summary>
    ///     Builds SMTP command lines as ASCII-encoded byte arrays, each
    ///     terminated with CRLF (RFC 5321 §4.1.1).
    /// </summary>
    internal static class SmtpCommandFormatter
    {
        /// <summary>
        ///     Formats an EHLO command.
        /// </summary>
        public static byte[] Ehlo(string domain)
        {
            return Encode("EHLO " + domain + "\r\n");
        }

        /// <summary>
        ///     Formats a HELO command.
        /// </summary>
        public static byte[] Helo(string domain)
        {
            return Encode("HELO " + domain + "\r\n");
        }

        /// <summary>
        ///     Formats a MAIL FROM command.
        /// </summary>
        /// <param name="address">The reverse-path (envelope sender) address.</param>
        /// <param name="parameters">
        ///     Optional extension parameters (e.g. <c>BODY=8BITMIME</c>), or null.
        /// </param>
        public static byte[] MailFrom(string address, string? parameters = null)
        {
            var sb = new StringBuilder();
            sb.Append("MAIL FROM:<").Append(address).Append('>');
            if (!string.IsNullOrEmpty(parameters))
            {
                sb.Append(' ').Append(parameters);
            }

            sb.Append("\r\n");
            return Encode(sb.ToString());
        }

        /// <summary>
        ///     Formats a RCPT TO command.
        /// </summary>
        /// <param name="address">The forward-path (envelope recipient) address.</param>
        public static byte[] RcptTo(string address)
        {
            return Encode("RCPT TO:<" + address + ">\r\n");
        }

        /// <summary>
        ///     Formats a DATA command.
        /// </summary>
        public static byte[] Data()
        {
            return Encode("DATA\r\n");
        }

        /// <summary>
        ///     Formats a QUIT command.
        /// </summary>
        public static byte[] Quit()
        {
            return Encode("QUIT\r\n");
        }

        /// <summary>
        ///     Formats a RSET command.
        /// </summary>
        public static byte[] Rset()
        {
            return Encode("RSET\r\n");
        }

        /// <summary>
        ///     Formats a NOOP command.
        /// </summary>
        public static byte[] Noop()
        {
            return Encode("NOOP\r\n");
        }

        /// <summary>
        ///     Formats a VRFY command (RFC 5321 §4.1.1.6) to verify a
        ///     mailbox address.
        /// </summary>
        /// <param name="address">The address or user name to verify.</param>
        public static byte[] Vrfy(string address)
        {
            return Encode("VRFY " + address + "\r\n");
        }

        /// <summary>
        ///     Formats a STARTTLS command (RFC 3207).
        /// </summary>
        public static byte[] StartTls()
        {
            return Encode("STARTTLS\r\n");
        }

        /// <summary>
        ///     Formats an AUTH command with the specified mechanism and an
        ///     optional initial response (RFC 4954).
        /// </summary>
        /// <param name="mechanism">The SASL mechanism name (e.g. "PLAIN").</param>
        /// <param name="initialResponse">
        ///     The base64-encoded initial response, or null to send the
        ///     mechanism alone and wait for a server challenge.
        /// </param>
        public static byte[] Auth(string mechanism, string? initialResponse = null)
        {
            if (string.IsNullOrEmpty(initialResponse))
            {
                return Encode("AUTH " + mechanism + "\r\n");
            }

            return Encode("AUTH " + mechanism + " " + initialResponse + "\r\n");
        }

        private static byte[] Encode(string s)
        {
            return Encoding.ASCII.GetBytes(s);
        }
    }
}