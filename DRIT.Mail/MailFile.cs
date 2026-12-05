namespace DRIT.Mail
{
    using System;
    using System.IO;

    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Rfc.Dkim;
    using DRIT.Mail.Rfc.EmlZip;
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
        /// Loads a mail message from a file in the specified format. An iCalendar file with one event is loaded as an
        /// appointment and a vCard file with one card as a contact; a PST or MBOX file holds many messages and is opened
        /// with <see cref="OpenPst(string)"/> or <see cref="OpenMbox(string)"/>.
        /// </summary>
        /// <param name="fileName">The path of the file to load.</param>
        /// <param name="format">The format of the file.</param>
        /// <returns>An <see cref="IMailMessage"/> representing the loaded message.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="fileName"/> is <c>null</c>.</exception>
        public static IMailMessage Load(string fileName, MailMessageFormat format)
        {
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));

            if (format == MailMessageFormat.Msg)
            {
                // Reads the file into memory and closes it; the message does not depend on a stream of this method.
                return new MailMessageAdapter(MsgMapiMessage.Load(fileName), MailMessageFormat.Msg);
            }

            using (var fileStream = File.OpenRead(fileName))
            {
                return Load(fileStream, format);
            }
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
                    // The message reads the streams of its properties when they are asked for, so it gets a copy of the
                    // data that it owns: the caller may dispose the stream that was passed.
                    var copy = new MemoryStream();
                    stream.CopyTo(copy);
                    copy.Position = 0;
                    return new MailMessageAdapter(MsgMapiMessage.Load(copy), MailMessageFormat.Msg);
                case MailMessageFormat.Eml:
                    var mapiFromEml = MailMessageConverter.EmlToMapiMessage(stream, MailMessageFormat.Msg);
                    return new MailMessageAdapter(mapiFromEml, MailMessageFormat.Eml);
                case MailMessageFormat.ICal:
                    var calendar = Rfc.ICal.Calendar.Load(stream);
                    var events = calendar.Events;
                    if (events.Count == 0)
                    {
                        throw new InvalidDataException("The iCalendar data has no event.");
                    }

                    if (events.Count > 1)
                    {
                        throw new NotSupportedException(
                            "The iCalendar data has " + events.Count + " events and a message is one item: read it with Calendar.Load, "
                            + "or import the events with PstImporter.ImportIcsFiles.");
                    }

                    return new MailMessageAdapter(CalendarContactConverter.EventToAppointment(events[0], calendar, null, null), MailMessageFormat.ICal);
                case MailMessageFormat.VCard:
                    var cards = Rfc.VCard.VCard.LoadAll(stream);
                    if (cards.Count == 0)
                    {
                        throw new InvalidDataException("The vCard data has no card.");
                    }

                    if (cards.Count > 1)
                    {
                        throw new NotSupportedException(
                            "The vCard data has " + cards.Count + " cards and a message is one item: read it with VCard.LoadAll, "
                            + "or import the cards with PstImporter.ImportVcfFiles.");
                    }

                    return new MailMessageAdapter(CalendarContactConverter.VCardToContact(cards[0]), MailMessageFormat.VCard);
                case MailMessageFormat.Pst:
                    throw new NotSupportedException("A PST file is a store of folders, not one message: open it with MailFile.OpenPst.");
                case MailMessageFormat.Mbox:
                    throw new NotSupportedException("An MBOX file holds many messages: open it with MailFile.OpenMbox.");
                default:
                    throw new NotSupportedException($"Loading format '{format}' is not supported (the formats are Msg, Eml, ICal and VCard).");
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

            // The file is written when the conversion has succeeded: a failure leaves no empty file.
            using (var memory = new MemoryStream())
            {
                message.Save(memory, format);
                File.WriteAllBytes(fileName, memory.ToArray());
            }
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
                // the messages are already parsed: converting them directly keeps what was fetched (writing them out
                // and reading them again would change it)
                result.Add(MailMessageConverter.MimeMessageToMapi(mime));
            }

            return result;
        }

        /// <summary>
        /// Opens a PST file from disk for reading.
        /// </summary>
        /// <param name="fileName">The path of the PST file.</param>
        /// <returns>A <see cref="PstFile"/> representing the opened file.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="fileName"/> is <c>null</c>.</exception>
        /// <exception cref="System.IO.FileNotFoundException">Thrown when the file does not exist (no file is created).</exception>
        /// <exception cref="System.IO.InvalidDataException">Thrown when the file is empty.</exception>
        /// <remarks>
        ///     The file is opened read-only, so a read-only file, or one another program has open for reading, can be
        ///     read. Specification: [MS-PST] — Outlook Personal Folders (.pst) File Format.
        /// </remarks>
        public static PstFile OpenPst(string fileName)
        {
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));
            return PstFile.OpenRead(fileName);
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
            if (stream.CanSeek && stream.Length == 0)
            {
                // The PstFile constructor would create a new PST in an empty stream; opening for reading must not.
                throw new System.IO.InvalidDataException("The stream is empty, so it does not contain a PST file.");
            }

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
        /// Opens a ZIP archive containing EML files and loads its messages.
        /// For streaming access to large archives, use <see cref="EmlZipReader"/>
        /// directly.
        /// </summary>
        /// <param name="fileName">The path to the ZIP archive.</param>
        /// <returns>A collection of the archive's EML messages.</returns>
        public static EmlZipMessageCollection OpenEmlZip(string fileName)
        {
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));
            return EmlZipMessageCollection.Load(fileName);
        }

        /// <summary>
        /// Opens a ZIP stream containing EML files and loads its messages.
        /// </summary>
        /// <param name="stream">The ZIP stream to read.</param>
        /// <returns>A collection of the archive's EML messages.</returns>
        public static EmlZipMessageCollection OpenEmlZip(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            return EmlZipMessageCollection.Load(stream);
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

            public void Dispose()
            {
                (this.mapiMessage as IDisposable)?.Dispose();
            }

            public void Save(string fileName, MailMessageFormat format)
            {
                MailMessageSaver.Save(this.mapiMessage, fileName, format);
            }

            public void Save(Stream stream, MailMessageFormat format)
            {
                MailMessageSaver.Save(this.mapiMessage, stream, format);
            }
        }
    }
}
