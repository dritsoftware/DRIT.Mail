namespace DRIT.Mail.Conversion
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Msg;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Rfc.Mbox;
    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    /// Provides conversion methods between the various mail message formats
    /// supported by the library (MSG, EML, MBOX, PST, MIME, MAPI).
    /// </summary>
    public static class MailMessageConverter
    {
        /// <summary>
        /// Converts a PST-backed <see cref="MapiMessage"/> to MSG format and writes it to the supplied stream.
        /// </summary>
        /// <param name="pstMessage">The PST message to convert.</param>
        /// <param name="msgStream">The stream to write the MSG data to.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="pstMessage"/> or <paramref name="msgStream"/> is <c>null</c>.</exception>
        public static void PstMessageToMsg(MapiMessage pstMessage, Stream msgStream)
        {
            if (pstMessage == null) throw new ArgumentNullException(nameof(pstMessage));
            if (msgStream == null) throw new ArgumentNullException(nameof(msgStream));

            var msgMessage = MsgMapiMessage.Create(msgStream);
            msgMessage.From(pstMessage);
            msgMessage.Save();
        }

        /// <summary>
        /// Converts a PST-backed <see cref="MapiMessage"/> to MSG format and writes it to a file.
        /// </summary>
        /// <param name="pstMessage">The PST message to convert.</param>
        /// <param name="msgFileName">The path of the MSG file to create.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="msgFileName"/> is <c>null</c>.</exception>
        public static void PstMessageToMsg(MapiMessage pstMessage, string msgFileName)
        {
            if (msgFileName == null) throw new ArgumentNullException(nameof(msgFileName));

            using var stream = new FileStream(msgFileName, FileMode.Create, FileAccess.ReadWrite);
            PstMessageToMsg(pstMessage, stream);
        }

        /// <summary>
        /// Converts an MSG message to a PST-backed message stored inside the specified folder.
        /// </summary>
        /// <param name="msgMessage">The MSG message to convert.</param>
        /// <param name="targetFolder">The PST folder that will store the converted message.</param>
        /// <returns>The newly created <see cref="PstMapiMessage"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="msgMessage"/> or <paramref name="targetFolder"/> is <c>null</c>.</exception>
        public static PstMapiMessage MsgToPstMessage(MsgMapiMessage msgMessage, CompositeFolder targetFolder)
        {
            if (msgMessage == null) throw new ArgumentNullException(nameof(msgMessage));
            if (targetFolder == null) throw new ArgumentNullException(nameof(targetFolder));

            targetFolder.AddMapiMessage((MapiMessage)msgMessage);
            targetFolder.Write();

            PstMapiMessage result = null;
            foreach (var msg in targetFolder.GetMapiMessages())
            {
                result = msg;
            }

            return result;
        }

        /// <summary>
        /// Converts a <see cref="MapiMessage"/> to EML format and writes it to the supplied stream.
        /// </summary>
        /// <param name="message">The MAPI message to convert.</param>
        /// <param name="emlStream">The stream to write the EML data to.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="message"/> or <paramref name="emlStream"/> is <c>null</c>.</exception>
        public static void MapiMessageToEml(MapiMessage message, Stream emlStream)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));
            if (emlStream == null) throw new ArgumentNullException(nameof(emlStream));

            var mime = MapiToMime(message);
            mime.Write(emlStream);
        }

        /// <summary>
        ///     Converts a <see cref="MapiMessage"/> to a <see cref="MimeMessage"/>.
        /// </summary>
        /// <param name="message">The MAPI message to convert.</param>
        /// <returns>The equivalent MIME message.</returns>
        public static MimeMessage MapiMessageToMime(MapiMessage message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));
            return MapiToMime(message);
        }

        /// <summary>
        /// Converts a <see cref="MapiMessage"/> to EML format and writes it to a file.
        /// </summary>
        /// <param name="message">The MAPI message to convert.</param>
        /// <param name="emlFileName">The path of the EML file to create.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="emlFileName"/> is <c>null</c>.</exception>
        public static void MapiMessageToEml(MapiMessage message, string emlFileName)
        {
            if (emlFileName == null) throw new ArgumentNullException(nameof(emlFileName));

            using var stream = File.Create(emlFileName);
            MapiMessageToEml(message, stream);
        }

        /// <summary>
        /// Converts an EML stream to a <see cref="MapiMessage"/> in the specified target format.
        /// </summary>
        /// <param name="emlStream">The stream containing the EML data.</param>
        /// <param name="targetFormat">The desired output message format.</param>
        /// <returns>The converted <see cref="MapiMessage"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="emlStream"/> is <c>null</c>.</exception>
        public static MapiMessage EmlToMapiMessage(Stream emlStream, MailMessageFormat targetFormat)
        {
            if (emlStream == null) throw new ArgumentNullException(nameof(emlStream));

            var mime = MimeMessage.Load(emlStream);
            return MimeToMapi(mime, targetFormat);
        }

        /// <summary>
        /// Converts an EML file to a <see cref="MapiMessage"/> in the specified target format.
        /// </summary>
        /// <param name="emlFileName">The path of the EML file to read.</param>
        /// <param name="targetFormat">The desired output message format.</param>
        /// <returns>The converted <see cref="MapiMessage"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="emlFileName"/> is <c>null</c>.</exception>
        public static MapiMessage EmlToMapiMessage(string emlFileName, MailMessageFormat targetFormat)
        {
            if (emlFileName == null) throw new ArgumentNullException(nameof(emlFileName));

            var mime = MimeMessage.Load(emlFileName);
            return MimeToMapi(mime, targetFormat);
        }

        /// <summary>
        ///     Converts all messages in an MBOX stream to <see cref="MapiMessage"/> objects.
        ///     Each message is read from the MBOX stream, parsed as MIME, then
        ///     converted to a <see cref="MapiMessage"/> in the specified target format.
        /// </summary>
        /// <param name="mboxStream">The MBOX stream to read from.</param>
        /// <param name="targetFormat">
        ///     The target format for the converted messages (e.g.
        ///     <see cref="MailMessageFormat.Msg"/>).
        /// </param>
        /// <returns>A read-only list of converted <see cref="MapiMessage"/> objects.</returns>
        public static IReadOnlyList<MapiMessage> MboxToMapiMessages(Stream mboxStream, MailMessageFormat targetFormat)
        {
            if (mboxStream == null) throw new ArgumentNullException(nameof(mboxStream));

            var result = new List<MapiMessage>();
            using var reader = new MboxReader(mboxStream);
            MimeMessage? mimeMessage;
            while ((mimeMessage = reader.ReadMessage()) != null)
            {
                MapiMessage mapiMessage = MimeToMapi(mimeMessage, targetFormat);
                result.Add(mapiMessage);
            }

            return result;
        }

        /// <summary>
        /// Converts a <see cref="MapiMessage"/> to HTML format and writes it to the supplied stream.
        /// The output includes message headers (From, To, Cc, Subject, Date) and the HTML body.
        /// </summary>
        /// <param name="message">The MAPI message to convert.</param>
        /// <param name="htmlStream">The stream to write the HTML data to.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="message"/> or <paramref name="htmlStream"/> is <c>null</c>.</exception>
        public static void MapiMessageToHtml(MapiMessage message, Stream htmlStream)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));
            if (htmlStream == null) throw new ArgumentNullException(nameof(htmlStream));

            var html = BuildHtml(message);
            var bytes = Encoding.UTF8.GetBytes(html);
            htmlStream.Write(bytes, 0, bytes.Length);
        }

        /// <summary>
        /// Converts a <see cref="MapiMessage"/> to HTML format and writes it to a file.
        /// </summary>
        /// <param name="message">The MAPI message to convert.</param>
        /// <param name="htmlFileName">The path of the HTML file to create.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="htmlFileName"/> is <c>null</c>.</exception>
        public static void MapiMessageToHtml(MapiMessage message, string htmlFileName)
        {
            if (htmlFileName == null) throw new ArgumentNullException(nameof(htmlFileName));

            using var stream = File.Create(htmlFileName);
            MapiMessageToHtml(message, stream);
        }

        private static string BuildHtml(MapiMessage message)
        {
            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html>\n<html>\n<head>\n");
            sb.Append("<meta charset=\"utf-8\">\n");

            var subject = message.Subject;
            if (!string.IsNullOrEmpty(subject))
            {
                sb.Append("<title>").Append(EscapeHtml(subject)).Append("</title>\n");
            }

            sb.Append("</head>\n<body>\n");

            sb.Append("<div class=\"header\">\n");

            var senderEmail = message.SenderEmailAddress;
            var senderName = message.SenderName;
            if (!string.IsNullOrEmpty(senderEmail))
            {
                sb.Append("<div><b>From:</b> ");
                if (!string.IsNullOrEmpty(senderName) && senderName != senderEmail)
                {
                    sb.Append(EscapeHtml(senderName)).Append(" &lt;").Append(EscapeHtml(senderEmail)).Append("&gt;");
                }
                else
                {
                    sb.Append(EscapeHtml(senderEmail));
                }

                sb.Append("</div>\n");
            }

            if (message.Recipients != null)
            {
                var toRecipients = new List<string>();
                var ccRecipients = new List<string>();
                foreach (var recipient in message.Recipients)
                {
                    var rt = recipient.RecipientType;
                    var email = recipient.EmailAddress;
                    var name = recipient.DisplayName;
                    var formatted = !string.IsNullOrEmpty(name) && name != email
                        ? EscapeHtml(name) + " &lt;" + EscapeHtml(email) + "&gt;"
                        : EscapeHtml(email);
                    if (rt == 1) toRecipients.Add(formatted);
                    else if (rt == 2) ccRecipients.Add(formatted);
                }

                if (toRecipients.Count > 0)
                {
                    sb.Append("<div><b>To:</b> ").Append(string.Join(", ", toRecipients)).Append("</div>\n");
                }

                if (ccRecipients.Count > 0)
                {
                    sb.Append("<div><b>Cc:</b> ").Append(string.Join(", ", ccRecipients)).Append("</div>\n");
                }
            }

            if (!string.IsNullOrEmpty(subject))
            {
                sb.Append("<div><b>Subject:</b> ").Append(EscapeHtml(subject)).Append("</div>\n");
            }

            var submitTime = TryGetClientSubmitTime(message);
            if (submitTime.HasValue)
            {
                sb.Append("<div><b>Date:</b> ").Append(submitTime.Value.ToString("r")).Append("</div>\n");
            }

            sb.Append("</div>\n<hr>\n");

            if (!string.IsNullOrEmpty(message.BodyHtml))
            {
                sb.Append(message.BodyHtml);
                sb.Append('\n');
            }
            else if (!string.IsNullOrEmpty(message.Body))
            {
                sb.Append("<pre>").Append(EscapeHtml(message.Body)).Append("</pre>\n");
            }

            sb.Append("</body>\n</html>");
            return sb.ToString();
        }

        private static string EscapeHtml(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text ?? string.Empty;
            }

            return text
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;");
        }

        /// <summary>
        ///     Writes <see cref="MapiMessage"/> objects to an MBOX stream.
        ///     Each message is converted to MIME via
        ///     <see cref="MapiMessageToMime"/> and then written with an
        ///     MBOX From line and <c>mboxrd</c> quoting.
        /// </summary>
        /// <param name="messages">The messages to write.</param>
        /// <param name="mboxStream">The stream to write the MBOX data to.</param>
        public static void MapiMessagesToMbox(IEnumerable<MapiMessage> messages, Stream mboxStream)
        {
            if (messages == null) throw new ArgumentNullException(nameof(messages));
            if (mboxStream == null) throw new ArgumentNullException(nameof(mboxStream));

            using var writer = new MboxWriter(mboxStream, true);
            foreach (MapiMessage message in messages)
            {
                if (message == null) continue;
                MimeMessage mime = MapiToMime(message);
                writer.WriteMessage(mime);
            }
        }

        private static MimeMessage MapiToMime(MapiMessage message)
        {
            var builder = new MimeMessageBuilder();

            string subject = message.Subject;
            if (!string.IsNullOrEmpty(subject))
            {
                builder.Subject(subject);
            }

            var internetMessageId = TryGetInternetMessageId(message);
            if (!string.IsNullOrEmpty(internetMessageId))
            {
                builder.MessageId(internetMessageId);
            }

            var submitTime = TryGetClientSubmitTime(message);
            if (submitTime.HasValue)
            {
                builder.Date(new DateTimeOffset(submitTime.Value, TimeSpan.Zero));
            }

            var senderName = message.SenderName;
            var senderEmail = message.SenderEmailAddress;
            if (!string.IsNullOrEmpty(senderEmail))
            {
                builder.From(new MailboxAddress(string.IsNullOrEmpty(senderName) ? null : senderName, senderEmail));
            }

            AddRecipientsToBuilder(builder, message, 1, "To");
            AddRecipientsToBuilder(builder, message, 2, "Cc");
            AddRecipientsToBuilder(builder, message, 3, "Bcc");

            AddCustomHeadersToBuilder(builder, message);

            if (!string.IsNullOrEmpty(message.Body))
            {
                builder.TextBody(message.Body, Encoding.UTF8);
            }

            if (!string.IsNullOrEmpty(message.BodyHtml))
            {
                builder.HtmlBody(message.BodyHtml, Encoding.UTF8);
            }

            if (message.Attachments != null)
            {
                foreach (var attachment in message.Attachments)
                {
                    var fileName = !string.IsNullOrEmpty(attachment.AttachLongFilename)
                        ? attachment.AttachLongFilename
                        : attachment.AttachFilename;
                    var data = attachment.AttachDataBinary;
                    if (data != null && data.Length > 0)
                    {
                        builder.Attachment(fileName ?? "attachment", data, null);
                    }
                }
            }

            return builder.Build();
        }

        private static void AddRecipientsToBuilder(MimeMessageBuilder builder, MapiMessage message, int recipientType, string field)
        {
            if (message.Recipients == null) return;

            foreach (var recipient in message.Recipients)
            {
                var rt = recipient.RecipientType;
                if (rt.HasValue && rt.Value == recipientType && !string.IsNullOrEmpty(recipient.EmailAddress))
                {
                    var name = recipient.DisplayName;
                    switch (field)
                    {
                        case "To":
                            builder.To(new MailboxAddress(string.IsNullOrEmpty(name) ? null : name, recipient.EmailAddress));
                            break;
                        case "Cc":
                            builder.Cc(new MailboxAddress(string.IsNullOrEmpty(name) ? null : name, recipient.EmailAddress));
                            break;
                        case "Bcc":
                            builder.Bcc(new MailboxAddress(string.IsNullOrEmpty(name) ? null : name, recipient.EmailAddress));
                            break;
                    }
                }
            }
        }

        private static readonly HashSet<string> StandardHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Date",
            "From",
            "To",
            "Cc",
            "Bcc",
            "Reply-To",
            "Subject",
            "Message-ID",
            "In-Reply-To",
            "References",
            "MIME-Version",
            "Content-Type",
            "Content-Transfer-Encoding",
            "Content-Disposition",
        };

        private static void AddCustomHeadersToBuilder(MimeMessageBuilder builder, MapiMessage message)
        {
            var headers = message.Headers;
            if (headers == null || headers.Count == 0)
            {
                return;
            }

            foreach (var header in headers)
            {
                if (StandardHeaders.Contains(header.Name))
                {
                    continue;
                }

                builder.Header(header.Name, header.Value);
            }
        }

        private static MapiMessage MimeToMapi(MimeMessage mime, MailMessageFormat targetFormat)
        {
            MapiMessage message = new MapiEmailMessage();

            message.MessageClass = "IPM.Note";

            var transportHeaders = BuildTransportMessageHeaders(mime.Headers);
            if (!string.IsNullOrEmpty(transportHeaders))
            {
                ((MapiEmailMessage)message).TransportMessageHeaders = transportHeaders;
            }

            if (mime.Subject != null)
            {
                message.Subject = mime.Subject;
            }

            if (mime.MessageId != null)
            {
                var id = mime.MessageId;
                if (id.StartsWith("<") && id.EndsWith(">"))
                {
                    id = id.Substring(1, id.Length - 2);
                }

                TrySetInternetMessageId(message, id);
            }

            if (mime.Date.HasValue)
            {
                TrySetClientSubmitTime(message, mime.Date.Value.UtcDateTime);
            }

            if (mime.From != null)
            {
                foreach (var addr in mime.From)
                {
                    if (addr is MailboxAddress mailbox)
                    {
                        if (!string.IsNullOrEmpty(mailbox.Name))
                        {
                            message.SenderName = mailbox.Name;
                        }

                        if (!string.IsNullOrEmpty(mailbox.Address))
                        {
                            message.SenderEmailAddress = mailbox.Address;
                        }

                        break;
                    }
                }
            }

            if (mime.TextBody != null)
            {
                message.Body = mime.TextBody;
            }

            if (mime.HtmlBody != null)
            {
                message.BodyHtml = mime.HtmlBody;
            }

            if (mime.Attachments != null)
            {
                foreach (var attachment in mime.Attachments)
                {
                    var mapiAttachment = new MapiAttachment();
                    if (!string.IsNullOrEmpty(attachment.FileName))
                    {
                        mapiAttachment.AttachLongFilename = attachment.FileName;
                    }

                    var content = attachment.GetContent();
                    if (content != null && content.Length > 0)
                    {
                        mapiAttachment.AttachDataBinary = content;
                    }

                    message.Attachments.Add(mapiAttachment);
                }
            }

            return message;
        }

        private static string TryGetInternetMessageId(MapiMessage message)
        {
            try
            {
                return message.GetString(Constants.PidTagInternetMessageId);
            }
            catch
            {
                return null;
            }
        }

        private static void TrySetInternetMessageId(MapiMessage message, string value)
        {
            try
            {
                message.SetString(Constants.PidTagInternetMessageId, value);
            }
            catch
            {
            }
        }

        private static DateTime? TryGetClientSubmitTime(MapiMessage message)
        {
            try
            {
                return message.GetNullableTime(Constants.PidTagClientSubmitTime);
            }
            catch
            {
                return null;
            }
        }

        private static void TrySetClientSubmitTime(MapiMessage message, DateTime value)
        {
            try
            {
                message.SetTime(Constants.PidTagClientSubmitTime, value);
            }
            catch
            {
            }
        }

        private static string BuildTransportMessageHeaders(MimeHeaderCollection headers)
        {
            if (headers == null)
            {
                return null;
            }

            var sb = new StringBuilder();
            foreach (var header in headers)
            {
                sb.Append(header.Name).Append(": ").Append(header.Value);
                foreach (var parameter in header.Parameters)
                {
                    sb.Append("; ").Append(parameter.Name).Append('=').Append(parameter.Value);
                }

                sb.Append("\r\n");
            }

            return sb.Length == 0 ? null : sb.ToString();
        }
    }
}