namespace DRIT.Mail.Rfc.Pop3
{
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Rfc.Net;

    /// <summary>
    ///     Builds POP3 command lines as ASCII-encoded byte arrays, each
    ///     terminated with CRLF (RFC 1939).
    /// </summary>
    internal static class Pop3CommandFormatter
    {
        /// <summary>
        ///     Formats a USER command.
        /// </summary>
        /// <param name="userName">A value indicating whether user name.</param>
        public static byte[] User(string userName)
        {
            return Encode("USER " + CommandArgument.Check(userName, nameof(userName)) + "\r\n");
        }

        /// <summary>
        ///     Formats a PASS command.
        /// </summary>
        /// <param name="password">Specifies the password value.</param>
        public static byte[] Pass(string password)
        {
            return Encode("PASS " + CommandArgument.Check(password, nameof(password)) + "\r\n");
        }

        /// <summary>
        ///     Formats an APOP command (RFC 1939 §7).
        /// </summary>
        /// <param name="userName">The user name.</param>
        /// <param name="timestamp">The timestamp from the server greeting.</param>
        /// <param name="password">Specifies the password value.</param>
        public static byte[] Apop(string userName, string timestamp, string password)
        {
            string digest = ComputeApopDigest(timestamp, password);
            return Encode("APOP " + CommandArgument.Check(userName, nameof(userName)) + " " + digest + "\r\n");
        }

        /// <summary>
        ///     Formats a STAT command (RFC 1939 §5).
        /// </summary>
        public static byte[] Stat()
        {
            return Encode("STAT\r\n");
        }

        /// <summary>
        ///     Formats a LIST command for all messages (RFC 1939 §5).
        /// </summary>
        public static byte[] List()
        {
            return Encode("LIST\r\n");
        }

        /// <summary>
        ///     Formats a LIST command for a specific message.
        /// </summary>
        /// <param name="messageNumber">The message number used by the operation.</param>
        public static byte[] List(int messageNumber)
        {
            return Encode("LIST " + messageNumber + "\r\n");
        }

        /// <summary>
        ///     Formats a UIDL command for all messages.
        /// </summary>
        public static byte[] Uidl()
        {
            return Encode("UIDL\r\n");
        }

        /// <summary>
        ///     Formats a UIDL command for a specific message.
        /// </summary>
        /// <param name="messageNumber">The message number used by the operation.</param>
        public static byte[] Uidl(int messageNumber)
        {
            return Encode("UIDL " + messageNumber + "\r\n");
        }

        /// <summary>
        ///     Formats a RETR command (RFC 1939 §6).
        /// </summary>
        /// <param name="messageNumber">The message number used by the operation.</param>
        public static byte[] Retr(int messageNumber)
        {
            return Encode("RETR " + messageNumber + "\r\n");
        }

        /// <summary>
        ///     Formats a TOP command (TOP extension).
        /// </summary>
        /// <param name="messageNumber">The 1-based message number.</param>
        /// <param name="lineCount">
        ///     The number of lines of the body to retrieve. 0 = headers only.
        /// </param>
        public static byte[] Top(int messageNumber, int lineCount)
        {
            return Encode("TOP " + messageNumber + " " + lineCount + "\r\n");
        }

        /// <summary>
        ///     Formats a DELE command (RFC 1939 §6).
        /// </summary>
        /// <param name="messageNumber">The message number used by the operation.</param>
        public static byte[] Dele(int messageNumber)
        {
            return Encode("DELE " + messageNumber + "\r\n");
        }

        /// <summary>
        ///     Formats a RSET command (RFC 1939 §6).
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
        ///     Formats a QUIT command (RFC 1939 §6).
        /// </summary>
        public static byte[] Quit()
        {
            return Encode("QUIT\r\n");
        }

        /// <summary>
        ///     Formats a STLS command (RFC 2595).
        /// </summary>
        public static byte[] Stls()
        {
            return Encode("STLS\r\n");
        }

        /// <summary>
        ///     Formats a CAPA command (RFC 2449).
        /// </summary>
        public static byte[] Capa()
        {
            return Encode("CAPA\r\n");
        }

        /// <summary>
        ///     Formats an AUTH command (RFC 5034).
        /// </summary>
        /// <param name="mechanism">The SASL mechanism name.</param>
        /// <param name="initialResponse">
        ///     The base64-encoded initial response, or null.
        /// </param>
        public static byte[] Auth(string mechanism, string? initialResponse = null)
        {
            CommandArgument.Check(mechanism, nameof(mechanism));
            if (string.IsNullOrEmpty(initialResponse))
            {
                return Encode("AUTH " + mechanism + "\r\n");
            }

            return Encode("AUTH " + mechanism + " " + CommandArgument.Check(initialResponse, nameof(initialResponse)) + "\r\n");
        }

        private static byte[] Encode(string s)
        {
            return Encoding.UTF8.GetBytes(s);
        }

        private static string ComputeApopDigest(string timestamp, string password)
        {
            string combined = timestamp + password;
            byte[] combinedBytes = Encoding.UTF8.GetBytes(combined);
            byte[] hash;
            using (var md5 = MD5.Create())
            {
                hash = md5.ComputeHash(combinedBytes);
            }

            var sb = new StringBuilder(hash.Length * 2);
            foreach (byte b in hash)
            {
                sb.Append(b.ToString("x2"));
            }

            return sb.ToString();
        }
    }
}
