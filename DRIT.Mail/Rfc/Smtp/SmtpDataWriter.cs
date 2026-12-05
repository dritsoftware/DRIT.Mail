namespace DRIT.Mail.Rfc.Smtp
{
    using System;
    using System.IO;

    using DRIT.Mail.Rfc.Smtp.Transport;

    /// <summary>
    ///     Writes message data to a transport with SMTP dot-stuffing
    ///     (RFC 5321 §4.5.2) and the CRLF.CRLF terminator.
    /// </summary>
    internal static class SmtpDataWriter
    {
        private static readonly byte[] Crlf = { (byte)'\r', (byte)'\n' };
        private static readonly byte[] Terminator = { (byte)'.', (byte)'\r', (byte)'\n' };

        /// <summary>
        ///     Writes the specified message bytes to the transport with
        ///     dot-stuffing applied and the CRLF.CRLF terminator appended.
        /// </summary>
        /// <param name="transport">The transport to write to.</param>
        /// <param name="messageBytes">The raw message bytes (RFC 5322/2045 format).</param>
        public static void Write(ISmtpTransport transport, byte[] messageBytes)
        {
            if (transport == null)
            {
                throw new ArgumentNullException(nameof(transport));
            }

            if (messageBytes == null)
            {
                throw new ArgumentNullException(nameof(messageBytes));
            }

            var output = new MemoryStream();
            bool atLineStart = true;

            for (int i = 0; i < messageBytes.Length; i++)
            {
                byte b = messageBytes[i];

                // A line end is CRLF (RFC 5321 §2.3.8): a bare CR or LF is made CRLF, so that no server takes
                // "<CR>.<CR>" or "<LF>.<LF>" in the data for the end of it (SMTP smuggling).
                if (b == '\r' || b == '\n')
                {
                    if (b == '\r' && i + 1 < messageBytes.Length && messageBytes[i + 1] == '\n')
                    {
                        i++;
                    }

                    output.Write(Crlf, 0, 2);
                    atLineStart = true;
                    continue;
                }

                if (atLineStart && b == '.')
                {
                    output.WriteByte((byte)'.');
                }

                output.WriteByte(b);
                atLineStart = false;
            }

            // Ensure the message ends with CRLF before the terminator.
            if (messageBytes.Length == 0 || !atLineStart)
            {
                output.Write(Crlf, 0, 2);
            }

            // Write the end-of-data terminator.
            output.Write(Terminator, 0, 3);

            byte[] result = output.ToArray();
            transport.Write(result);
        }
    }
}