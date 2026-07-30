namespace DRIT.Mail
{
    using System;
    using System.IO;

    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Rfc.Dkim;
    using DRIT.Mail.Rfc.Imap;
    using DRIT.Mail.Rfc.Mbox;
    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Pop3;
    using DRIT.Mail.Rfc.Smtp;

    /// <summary>
    /// Provides static entry points for loading, saving, sending, and receiving
    /// mail messages across all formats supported by the library.
    /// </summary>
    public static class MailFile
    {
        /// <summary>
        /// Loads a mail message from a file, auto-detecting the format from the file extension.
        /// </summary>
        /// <param name="fileName">The path of the file to load.</param>
        /// <returns>An <see cref="IMailMessage"/> representing the loaded message.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="fileName"/> is <c>null</c>.</exception>
        public static IMailMessage Load(string fileName)
        {
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));

            var format = DetectFormatFromExtension(fileName);
            return Load(fileName, format);
        }

        /// <summary>
        /// Loads a mail message from a file in the specified format.
        /// </summary>
        /// <param name="fileName">The path of the file to load.</param>
        /// <param name="format">The format of the file.</param>
        /// <returns>An <see cref="IMailMessage"/> representing the loaded message.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="fileName"/> is <c>null</c>.</exception>
        public static IMailMessage Load(string fileName, MailMessageFormat format)
        {
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));

            byte[] fileData;
            using (var fileStream = File.OpenRead(fileName))
            using (var memoryStream = new MemoryStream())
            {
                fileStream.CopyTo(memoryStream);
                fileData = memoryStream.ToArray();
            }

            using var stream = new MemoryStream(fileData);
            return Load(stream, format);
        }

        /// <summary>
        /// Loads a mail message from a stream in the specified format.
        /// </summary>
        /// <param name="stream">The stream to read from.</param>
        /// <param name="format">The format of the data in the stream.</param>
        /// <returns>An <see cref="IMailMessage"/> representing the loaded message.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="stream"/> is <c>null</c>.</exception>
        public static IMailMessage Load(Stream stream, MailMessageFormat format)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));

            switch (format)
            {
                case MailMessageFormat.Msg:
                    return new MailMessageAdapter(MsgMapiMessage.Load(stream), MailMessageFormat.Msg);
                case MailMessageFormat.Eml:
                    var mapiFromEml = MailMessageConverter.EmlToMapiMessage(stream, MailMessageFormat.Msg);
                    return new MailMessageAdapter(mapiFromEml, MailMessageFormat.Eml);
                default:
                    throw new NotSupportedException($"Loading format '{format}' from a stream is not supported.");
            }
        }

        /// <summary>
        /// Saves a message to a file in the specified format.
        /// </summary>
        /// <param name="message">The message to save.</param>
        /// <param name="fileName">The path of the file to write.</param>
        /// <param name="format">The target format.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="message"/> or <paramref name="fileName"/> is <c>null</c>.</exception>
        public static void Save(IMailMessage message, string fileName, MailMessageFormat format)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));

            using var stream = File.Create(fileName);
            message.Save(stream, format);
        }

        /// <summary>
        ///     Sends a <see cref="MapiMessage"/> via SMTP by converting it to
        ///     MIME and sending through the specified <see cref="SmtpClient"/>.
        ///     The client must already be connected (and authenticated if
        ///     required).
        /// </summary>
        /// <param name="smtp">The connected SMTP client.</param>
        /// <param name="message">The MAPI message to send.</param>
        /// <returns>The delivery result.</returns>
        public static SmtpDeliveryResult Send(SmtpClient smtp, MapiMessage message)
        {
            if (smtp == null) throw new ArgumentNullException(nameof(smtp));
            if (message == null) throw new ArgumentNullException(nameof(message));

            MimeMessage mime = MailMessageConverter.MapiMessageToMime(message);
            return smtp.Send(mime);
        }

        /// <summary>
        ///     Sends a <see cref="MapiMessage"/> via SMTP with an optional DKIM
        ///     signature. The message is converted to MIME, signed, and sent.
        /// </summary>
        /// <param name="smtp">The connected SMTP client.</param>
        /// <param name="message">The MAPI message to send.</param>
        /// <param name="dkimSigner">
        ///     The DKIM signer to apply, or null to send unsigned.
        /// </param>
        /// <returns>The delivery result.</returns>
        public static SmtpDeliveryResult Send(SmtpClient smtp, MapiMessage message, DkimSigner? dkimSigner)
        {
            if (smtp == null) throw new ArgumentNullException(nameof(smtp));
            if (message == null) throw new ArgumentNullException(nameof(message));

            MimeMessage mime = MailMessageConverter.MapiMessageToMime(message);
            return smtp.Send(mime, dkimSigner);
        }

        /// <summary>
        ///     Receives a single message from a connected <see cref="Pop3Client"/>
        ///     and converts it to a <see cref="MapiMessage"/>. The client must
        ///     already be connected (and authenticated if required). The message
        ///     is fetched via <c>RETR</c>, parsed to MIME by
        ///     <see cref="MimeMessage.Load"/>, then converted to MAPI by
        ///     <see cref="MailMessageConverter"/>.
        /// </summary>
        /// <param name="pop3">The connected POP3 client.</param>
        /// <param name="messageNumber">The 1-based message number to retrieve.</param>
        /// <returns>The received message as a <see cref="MapiMessage"/>.</returns>
        public static MapiMessage Receive(Pop3Client pop3, int messageNumber)
        {
            if (pop3 == null) throw new ArgumentNullException(nameof(pop3));
            if (messageNumber < 1) throw new ArgumentOutOfRangeException(nameof(messageNumber), "Message number must be 1 or greater.");

            byte[] raw = pop3.GetMessageRaw(messageNumber);
            using var stream = new MemoryStream(raw);
            return MailMessageConverter.EmlToMapiMessage(stream, MailMessageFormat.Msg);
        }

        /// <summary>
        ///     Receives all messages from a connected <see cref="Pop3Client"/>
        ///     and converts them to <see cref="MapiMessage"/> objects. The
        ///     client must already be connected (and authenticated if
        ///     required). Uses <c>LIST</c> to enumerate message numbers, then
        ///     <c>RETR</c> to fetch each one.
        /// </summary>
        /// <param name="pop3">The connected POP3 client.</param>
        /// <returns>The received messages as <see cref="MapiMessage"/> objects.</returns>
        public static System.Collections.Generic.IReadOnlyList<MapiMessage> Receive(Pop3Client pop3)
        {
            if (pop3 == null) throw new ArgumentNullException(nameof(pop3));

            var infos = pop3.ListMessages();
            var result = new System.Collections.Generic.List<MapiMessage>(infos.Count);
            foreach (var info in infos)
            {
                byte[] raw = pop3.GetMessageRaw(info.MessageNumber);
                using var stream = new MemoryStream(raw);
                result.Add(MailMessageConverter.EmlToMapiMessage(stream, MailMessageFormat.Msg));
            }

            return result;
        }

        /// <summary>
        ///     Receives a single message from a connected <see cref="ImapClient"/>
        ///     and converts it to a <see cref="MapiMessage"/>. The client must
        ///     already be connected, authenticated, and have a mailbox selected.
        ///     The message is fetched via <c>BODY.PEEK[]</c>, parsed to MIME by
        ///     <see cref="MimeMessage.Load"/>, then converted to MAPI by
        ///     <see cref="MailMessageConverter"/>.
        /// </summary>
        /// <param name="imap">The connected IMAP client with a selected mailbox.</param>
        /// <param name="messageSet">The message set (typically a single message).</param>
        /// <returns>The received message as a <see cref="MapiMessage"/>.</returns>
        public static MapiMessage Receive(ImapClient imap, ImapMessageSet messageSet)
        {
            if (imap == null) throw new ArgumentNullException(nameof(imap));
            if (messageSet == null) throw new ArgumentNullException(nameof(messageSet));

            byte[] raw = imap.FetchMessageRaw(messageSet, ImapFetchOptions.Body);
            using var stream = new MemoryStream(raw);
            return MailMessageConverter.EmlToMapiMessage(stream, MailMessageFormat.Msg);
        }

        /// <summary>
        ///     Receives multiple messages from a connected
        ///     <see cref="ImapClient"/> and converts them to
        ///     <see cref="MapiMessage"/> objects. The client must already be
        ///     connected, authenticated, and have a mailbox selected.
        /// </summary>
        /// <param name="imap">The connected IMAP client with a selected mailbox.</param>
        /// <param name="messageSet">The message set to fetch.</param>
        /// <returns>The received messages as <see cref="MapiMessage"/> objects.</returns>
        public static System.Collections.Generic.IReadOnlyList<MapiMessage> ReceiveAll(ImapClient imap, ImapMessageSet messageSet)
        {
            if (imap == null) throw new ArgumentNullException(nameof(imap));
            if (messageSet == null) throw new ArgumentNullException(nameof(messageSet));

            var messages = imap.FetchMessages(messageSet, ImapFetchOptions.Body);
            var result = new System.Collections.Generic.List<MapiMessage>(messages.Count);
            foreach (var mime in messages)
            {
                using var stream = new MemoryStream();
                mime.Write(stream);
                stream.Position = 0;
                result.Add(MailMessageConverter.EmlToMapiMessage(stream, MailMessageFormat.Msg));
            }

            return result;
        }

        /// <summary>
        /// Opens a PST file from disk for reading.
        /// </summary>
        /// <param name="fileName">The path of the PST file.</param>
        /// <returns>A <see cref="PstFile"/> representing the opened file.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="fileName"/> is <c>null</c>.</exception>
        /// <remarks>Specification: [MS-PST] — Outlook Personal Folders (.pst) File Format.</remarks>
        public static PstFile OpenPst(string fileName)
        {
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));
            return new PstFile(fileName);
        }

        /// <summary>
        /// Opens a PST file from a stream for reading.
        /// </summary>
        /// <param name="stream">The stream containing the PST data.</param>
        /// <returns>A <see cref="PstFile"/> representing the opened file.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="stream"/> is <c>null</c>.</exception>
        /// <remarks>Specification: [MS-PST] — Outlook Personal Folders (.pst) File Format.</remarks>
        public static PstFile OpenPst(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            return new PstFile(stream);
        }

        /// <summary>
        ///     Opens an MBOX file for reading. Returns a collection of all
        ///     messages. For streaming access to large archives, use
        ///     <see cref="MboxReader"/> directly.
        /// </summary>
        /// <param name="fileName">The path to the MBOX file.</param>
        /// <returns>A collection of all messages in the MBOX file.</returns>
        public static MboxMessageCollection OpenMbox(string fileName)
        {
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));
            return MboxMessageCollection.Load(fileName);
        }

        /// <summary>
        ///     Opens an MBOX stream for reading. Returns a collection of all
        ///     messages.
        /// </summary>
        /// <param name="stream">The stream to read from.</param>
        /// <returns>A collection of all messages in the MBOX stream.</returns>
        public static MboxMessageCollection OpenMbox(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            return MboxMessageCollection.Load(stream);
        }

        /// <summary>
        /// Detects the <see cref="MailMessageFormat"/> from a file's extension.
        /// </summary>
        /// <param name="fileName">The file name or path to inspect.</param>
        /// <returns>The detected <see cref="MailMessageFormat"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="fileName"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Thrown when the file has no extension.</exception>
        /// <exception cref="NotSupportedException">Thrown when the extension is not recognized.</exception>
        public static MailMessageFormat DetectFormatFromExtension(string fileName)
        {
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));

            var ext = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(ext))
            {
                throw new ArgumentException("Cannot detect format: file has no extension.", nameof(fileName));
            }

            switch (ext.ToLowerInvariant())
            {
                case ".msg":
                    return MailMessageFormat.Msg;
                case ".eml":
                    return MailMessageFormat.Eml;
                case ".ics":
                    return MailMessageFormat.ICal;
                case ".vcf":
                    return MailMessageFormat.VCard;
                case ".pst":
                    return MailMessageFormat.Pst;
                case ".mbox":
                    return MailMessageFormat.Mbox;
                case ".html":
                case ".htm":
                    return MailMessageFormat.Html;
                case ".oft":
                    return MailMessageFormat.Msg;
                default:
                    throw new NotSupportedException($"Cannot detect format from extension '{ext}'.");
            }
        }

        private sealed class MailMessageAdapter : IMailMessage
        {
            private readonly MapiMessage mapiMessage;
            private readonly MailMessageFormat sourceFormat;

            public MailMessageAdapter(MapiMessage mapiMessage, MailMessageFormat sourceFormat)
            {
                this.mapiMessage = mapiMessage;
                this.sourceFormat = sourceFormat;
            }

            public MapiMessage MapiMessage => this.mapiMessage;
            public MailMessageFormat SourceFormat => this.sourceFormat;

            public void Save(string fileName, MailMessageFormat format)
            {
                if (fileName == null) throw new ArgumentNullException(nameof(fileName));
                using var stream = File.Create(fileName);
                this.Save(stream, format);
            }

            public void Save(Stream stream, MailMessageFormat format)
            {
                switch (format)
                {
                    case MailMessageFormat.Msg:
                        var msg = this.mapiMessage as MsgMapiMessage;
                        if (msg != null)
                        {
                            msg.Save();
                        }
                        else
                        {
                            using var msgStream = new MemoryStream();
                            var newMsg = MsgMapiMessage.Create(msgStream);
                            newMsg.From(this.mapiMessage);
                            newMsg.Save();
                            msgStream.Position = 0;
                            msgStream.CopyTo(stream);
                        }

                        break;
                    case MailMessageFormat.Eml:
                        MailMessageConverter.MapiMessageToEml(this.mapiMessage, stream);
                        break;
                    case MailMessageFormat.Html:
                        MailMessageConverter.MapiMessageToHtml(this.mapiMessage, stream);
                        break;
                    default:
                        throw new NotSupportedException($"Saving to format '{format}' is not supported.");
                }
            }
        }
    }
}