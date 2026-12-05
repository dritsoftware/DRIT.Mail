namespace DRIT.Mail.Rfc.Mbox
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     Writes MBOX mailbox files (RFC 4155) to a stream. Each message is
    ///     preceded by a From line and its body is <c>mboxrd</c>-quoted.
    ///     Always emits CRLF line endings. Not thread-safe.
    /// </summary>
    public sealed class MboxWriter : IDisposable
    {
        private static readonly byte[] CrLf = { (byte)'\r', (byte)'\n' };

        private readonly Stream stream;
        private readonly bool leaveOpen;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MboxWriter"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public MboxWriter(Stream stream)
            : this(stream, false)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MboxWriter"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="leaveOpen">The leave open used by the operation.</param>
        public MboxWriter(Stream stream, bool leaveOpen)
        {
            this.stream = stream ?? throw new ArgumentNullException(nameof(stream));
            this.leaveOpen = leaveOpen;
        }

        /// <summary>
        ///     Writes a message. The From line is derived from the message's
        ///     From/Sender/Return-Path and Date, or from
        ///     <paramref name="fromLine"/> if provided.
        /// </summary>
        /// <param name="message">The message to write.</param>
        /// <param name="fromLine">
        ///     The From line to use, or null to derive one from the message.
        /// </param>
        public void WriteMessage(MimeMessage message, MboxFromLine? fromLine = null)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            MboxFromLine effectiveFromLine = fromLine ?? DeriveFromLine(message);

            byte[] fromLineBytes = TextEncodings.Get("ISO-8859-1").GetBytes(effectiveFromLine.ToCanonicalString());
            this.stream.Write(fromLineBytes, 0, fromLineBytes.Length);
            this.stream.Write(CrLf, 0, CrLf.Length);

            using var ms = new MemoryStream();
            message.Write(ms);
            byte[] messageBytes = ms.ToArray();

            byte[] quoted = FromQuoting.Quote(messageBytes);
            this.stream.Write(quoted, 0, quoted.Length);

            this.stream.Write(CrLf, 0, CrLf.Length);
        }

        /// <summary>
        ///     Writes a message with an explicit envelope sender. The timestamp
        ///     is taken from the message Date, or <see cref="DateTimeOffset.UtcNow"/>
        ///     if absent.
        /// </summary>
        /// <param name="message">The message to write.</param>
        /// <param name="envelopeSender">The envelope sender for the From line.</param>
        public void WriteMessage(MimeMessage message, string envelopeSender)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            if (envelopeSender == null)
            {
                throw new ArgumentNullException(nameof(envelopeSender));
            }

            DateTimeOffset timestamp = message.Date ?? DateTimeOffset.UtcNow;
            var fromLine = new MboxFromLine(envelopeSender, timestamp, "From " + envelopeSender);
            this.WriteMessage(message, fromLine);
        }

        /// <summary>
        /// Processes the dispose data.
        /// </summary>
        public void Dispose()
        {
            if (!this.leaveOpen)
            {
                this.stream.Dispose();
            }
        }

        private static MboxFromLine DeriveFromLine(MimeMessage message)
        {
            string sender = DeriveEnvelopeSender(message);
            DateTimeOffset timestamp = message.Date ?? DateTimeOffset.UtcNow;
            return new MboxFromLine(sender, timestamp, "From " + sender);
        }

        internal static string DeriveEnvelopeSender(MimeMessage message)
        {
            string? returnPath = message.Headers.GetValue("Return-Path");
            if (!string.IsNullOrEmpty(returnPath))
            {
                string trimmed = returnPath.Trim();
                if (trimmed.Length >= 2 && trimmed[0] == '<' && trimmed[trimmed.Length - 1] == '>')
                {
                    return trimmed.Substring(1, trimmed.Length - 2);
                }

                return trimmed;
            }

            var fromMailboxes = message.From.Mailboxes;
            if (fromMailboxes.Count > 0)
            {
                return fromMailboxes[0].Address;
            }

            string? senderHeader = message.Headers.GetValue("Sender");
            if (!string.IsNullOrEmpty(senderHeader))
            {
                string trimmed = senderHeader.Trim();
                if (trimmed.Length >= 2 && trimmed[0] == '<' && trimmed[trimmed.Length - 1] == '>')
                {
                    return trimmed.Substring(1, trimmed.Length - 2);
                }

                return trimmed;
            }

            return "MAILER-DAEMON";
        }
    }
}
