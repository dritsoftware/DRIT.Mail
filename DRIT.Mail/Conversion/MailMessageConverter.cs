namespace DRIT.Mail.Conversion
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Msg;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Rfc.Mbox;
    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Mime.Parsing;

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

            // built in memory: a message that cannot be converted leaves no empty or half written file
            using var memory = new MemoryStream();
            PstMessageToMsg(pstMessage, memory);
            File.WriteAllBytes(msgFileName, memory.ToArray());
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

            var result = targetFolder.AddCopy(msgMessage);
            targetFolder.Write();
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

            using var memory = new MemoryStream();
            MapiMessageToEml(message, memory);
            File.WriteAllBytes(emlFileName, memory.ToArray());
        }

        /// <summary>
        /// Converts a <see cref="MimeMessage"/> to a <see cref="MapiMessage"/> (a <see cref="MapiEmailMessage"/> in memory).
        /// </summary>
        /// <param name="message">The MIME message to convert.</param>
        /// <returns>The equivalent MAPI message.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="message"/> is <c>null</c>.</exception>
        public static MapiMessage MimeMessageToMapi(MimeMessage message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));
            return MimeToMapi(message, MailMessageFormat.Msg);
        }

        /// <summary>
        /// Converts an EML stream to a <see cref="MapiMessage"/>: a <see cref="MapiEmailMessage"/> in memory, with the
        /// sender, all recipients, the subject, date, threading headers, importance, bodies and attachments.
        /// </summary>
        /// <param name="emlStream">The stream containing the EML data.</param>
        /// <param name="targetFormat">Reserved: the message is always a <see cref="MapiEmailMessage"/>; the format is chosen when it is saved.</param>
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

            using var memory = new MemoryStream();
            MapiMessageToHtml(message, memory);
            File.WriteAllBytes(htmlFileName, memory.ToArray());
        }

        private static string BuildHtml(MapiMessage message)
        {
            // The body that is shown below the header: the content of the <body> of the HTML (the whole HTML document
            // of the message is not put in a <div> of another document), with the images that it refers to by
            // Content-ID in the page itself.
            string bodyHtml = null;
            var styles = new StringBuilder();
            string html = message.BodyHtml;
            string rtfText = null;
            if (string.IsNullOrEmpty(html) && string.IsNullOrEmpty(message.Body))
            {
                // a message that has only the RTF body: the HTML it encapsulates, or its text
                bool rtfIsHtml;
                string rtfBody = RtfBody(message, out rtfIsHtml);
                if (rtfIsHtml)
                {
                    html = rtfBody;
                }
                else
                {
                    rtfText = rtfBody;
                }
            }

            if (!string.IsNullOrEmpty(html))
            {
                bodyHtml = ResolveContentIds(ExtractBodyContent(html, styles), message);
            }

            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html>\n<html>\n<head>\n");
            sb.Append("<meta charset=\"utf-8\">\n");

            var subject = message.Subject;
            if (!string.IsNullOrEmpty(subject))
            {
                sb.Append("<title>").Append(EscapeHtml(subject)).Append("</title>\n");
            }

            sb.Append(styles);
            sb.Append("</head>\n<body>\n");

            sb.Append("<div class=\"header\">\n");

            var senderEmail = message.SenderEmailAddress;
            var senderName = message.SenderName;
            if (!string.IsNullOrEmpty(senderEmail) || !string.IsNullOrEmpty(senderName))
            {
                sb.Append("<div><b>From:</b> ");
                if (!string.IsNullOrEmpty(senderName) && !string.IsNullOrEmpty(senderEmail) && senderName != senderEmail)
                {
                    sb.Append(EscapeHtml(senderName)).Append(" &lt;").Append(EscapeHtml(senderEmail)).Append("&gt;");
                }
                else
                {
                    sb.Append(EscapeHtml(string.IsNullOrEmpty(senderEmail) ? senderName : senderEmail));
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
                sb.Append("<div><b>Date:</b> ").Append(submitTime.Value.ToString("r", System.Globalization.CultureInfo.InvariantCulture)).Append("</div>\n");
            }

            var attachmentNames = ListedAttachments(message, html);
            if (attachmentNames.Count > 0)
            {
                var escaped = new List<string>();
                foreach (var attachmentName in attachmentNames)
                {
                    escaped.Add(EscapeHtml(attachmentName));
                }

                sb.Append("<div><b>Attachments:</b> ").Append(string.Join(", ", escaped)).Append("</div>\n");
            }

            sb.Append("</div>\n<hr>\n");

            if (!string.IsNullOrEmpty(bodyHtml))
            {
                sb.Append(bodyHtml);
                sb.Append('\n');
            }
            else
            {
                string text = string.IsNullOrEmpty(message.Body) ? rtfText : message.Body;

                if (!string.IsNullOrEmpty(text))
                {
                    sb.Append("<pre>").Append(EscapeHtml(text)).Append("</pre>\n");
                }
            }

            sb.Append("</body>\n</html>");
            return sb.ToString();
        }

        /// <summary>
        /// The body of a message that has only the RTF body: the HTML that the RTF encapsulates (<paramref name="isHtml"/>
        /// is true), otherwise the text of the RTF. Null when there is no RTF or it is damaged.
        /// </summary>
        internal static string RtfBody(MapiMessage message, out bool isHtml)
        {
            isHtml = false;
            try
            {
                byte[] compressed = message.RtfCompressed;
                if (compressed == null || compressed.Length == 0)
                {
                    return null;
                }

                byte[] rtf = DRIT.Mail.Mapi.Algorithms.CLZF.DecompressRTF(compressed);
                if (rtf == null)
                {
                    return null;
                }

                string html = RtfText.ToHtml(rtf);
                if (!string.IsNullOrWhiteSpace(html))
                {
                    isHtml = true;
                    return html;
                }

                return RtfText.ToPlainText(rtf);
            }
            catch (Exception)
            {
                // damaged RTF: the message has no body from it
                isHtml = false;
                return null;
            }
        }

        /// <summary>
        /// The content of the body element of an HTML document (the whole text when it has none), and the style
        /// elements of the document, which are collected in <paramref name="styles"/>.
        /// </summary>
        private static string ExtractBodyContent(string html, StringBuilder styles)
        {
            foreach (System.Text.RegularExpressions.Match style in System.Text.RegularExpressions.Regex.Matches(
                html,
                @"<style\b[^>]*>.*?</style\s*>",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Singleline))
            {
                styles.Append(style.Value).Append('\n');
            }

            var open = System.Text.RegularExpressions.Regex.Match(html, @"<body\b[^>]*>", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (open.Success)
            {
                int start = open.Index + open.Length;
                int end = html.LastIndexOf("</body", StringComparison.OrdinalIgnoreCase);
                string inner = end > start ? html.Substring(start, end - start) : html.Substring(start);
                return inner.Trim();
            }

            // no body element: the document element, the head and the document type are not part of the content
            string result = System.Text.RegularExpressions.Regex.Replace(
                html,
                @"<!doctype[^>]*>|</?html\b[^>]*>|<head\b[^>]*>.*?</head\s*>",
                string.Empty,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Singleline);
            return result.Trim();
        }

        /// <summary>
        /// Replaces <c>cid:</c> references by <c>data:</c> addresses of the attachments, so the images are shown in the
        /// page that is saved.
        /// </summary>
        private static string ResolveContentIds(string html, MapiMessage message)
        {
            if (message.Attachments == null || html.IndexOf("cid:", StringComparison.OrdinalIgnoreCase) < 0)
            {
                return html;
            }

            foreach (var attachment in message.Attachments)
            {
                string contentId = TrimMessageId(TryGetString(attachment, Constants.PidTagAttachContentId));
                if (string.IsNullOrEmpty(contentId))
                {
                    continue;
                }

                byte[] data = attachment.AttachDataBinary;
                if (data == null)
                {
                    continue;
                }

                string mediaType = attachment.AttachMimeTag;
                if (string.IsNullOrWhiteSpace(mediaType) || mediaType.IndexOf('/') < 0)
                {
                    mediaType = GuessMediaType(attachment.AttachLongFilename ?? attachment.AttachFilename);
                }

                string uri = "data:" + mediaType + ";base64," + Convert.ToBase64String(data);
                html = System.Text.RegularExpressions.Regex.Replace(
                    html,
                    "cid:" + System.Text.RegularExpressions.Regex.Escape(contentId),
                    uri.Replace("$", "$$"),
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            }

            return html;
        }

        /// <summary>The names of the attachments that are not images inside the HTML.</summary>
        private static List<string> ListedAttachments(MapiMessage message, string html)
        {
            var names = new List<string>();
            if (message.Attachments == null)
            {
                return names;
            }

            foreach (var attachment in message.Attachments)
            {
                string contentId = TrimMessageId(TryGetString(attachment, Constants.PidTagAttachContentId));
                if (!string.IsNullOrEmpty(contentId) && !string.IsNullOrEmpty(html)
                    && html.IndexOf("cid:" + contentId, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    continue;
                }

                string name = !string.IsNullOrEmpty(attachment.AttachLongFilename) ? attachment.AttachLongFilename : attachment.AttachFilename;
                if (string.IsNullOrEmpty(name))
                {
                    name = attachment.IsEmbeddedMessage ? "message.eml" : "attachment";
                }

                names.Add(name);
            }

            return names;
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

                // the time of the From line is the time of delivery, as it is in an mbox of a mail server
                DateTime? delivered = message.GetNullableTime(Constants.PidTagMessageDeliveryTime);
                if (delivered.HasValue)
                {
                    string sender = MboxWriter.DeriveEnvelopeSender(mime);
                    var time = new DateTimeOffset(DateTime.SpecifyKind(delivered.Value, DateTimeKind.Utc));
                    writer.WriteMessage(mime, new MboxFromLine(sender, time, "From " + sender));
                }
                else
                {
                    writer.WriteMessage(mime);
                }
            }
        }

        private const int MaxEmbeddedDepth = 16;

        private static MimeMessage MapiToMime(MapiMessage message)
        {
            return MapiToMime(message, 0);
        }

        private static MimeMessage MapiToMime(MapiMessage message, int depth)
        {
            var builder = new MimeMessageBuilder();
            var emitted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            string subject = message.Subject;
            if (!string.IsNullOrEmpty(subject))
            {
                builder.Subject(subject);
            }

            // Outlook stores the message id with its angle brackets; the builder adds them.
            var internetMessageId = TrimMessageId(TryGetInternetMessageId(message));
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

            // The properties first, the transport headers of a message that was received as the second source.
            string inReplyTo = FirstMessageId(TryGetString(message, Constants.PidTagInReplyToId) ?? GetTransportHeader(message, "In-Reply-To"));
            if (!string.IsNullOrEmpty(inReplyTo))
            {
                builder.InReplyTo(inReplyTo);
            }

            string references = (TryGetString(message, Constants.PidTagInternetReferences) ?? GetTransportHeader(message, "References"))?.Trim();
            if (!string.IsNullOrEmpty(references))
            {
                builder.References(references);
            }

            var replyTo = GetReplyTo(message);
            if (replyTo.Count > 0)
            {
                builder.ReplyTo(replyTo.ToArray());
            }

            int? importance = TryGetInteger(message, Constants.PidTagImportance);
            if (importance.HasValue && importance.Value != 1)
            {
                builder.Header("Importance", importance.Value >= 2 ? "high" : "low");
                emitted.Add("Importance");
            }

            int? sensitivity = TryGetInteger(message, Constants.PidTagSensitivity);
            if (sensitivity.HasValue && sensitivity.Value >= 1 && sensitivity.Value <= 3)
            {
                builder.Header("Sensitivity", sensitivity.Value == 1 ? "Personal" : sensitivity.Value == 2 ? "Private" : "Company-Confidential");
                emitted.Add("Sensitivity");
            }

            AddCustomHeadersToBuilder(builder, message, emitted);

            string textBody = message.Body;
            string htmlBody = message.BodyHtml;
            if (string.IsNullOrEmpty(textBody) && string.IsNullOrEmpty(htmlBody))
            {
                // only an RTF body: the HTML that it encapsulates, or its text
                bool rtfIsHtml;
                string rtfBody = RtfBody(message, out rtfIsHtml);
                if (rtfIsHtml)
                {
                    htmlBody = rtfBody;
                }
                else
                {
                    textBody = rtfBody;
                }
            }

            if (!string.IsNullOrEmpty(textBody))
            {
                builder.TextBody(textBody, Encoding.UTF8);
            }

            if (!string.IsNullOrEmpty(htmlBody))
            {
                builder.HtmlBody(htmlBody, Encoding.UTF8);
            }

            if (message.Attachments != null)
            {
                foreach (var attachment in message.Attachments)
                {
                    AddAttachmentToBuilder(builder, attachment, htmlBody, depth);
                }
            }

            return builder.Build();
        }

        private static void AddAttachmentToBuilder(MimeMessageBuilder builder, MapiAttachment attachment, string html, int depth)
        {
            var fileName = !string.IsNullOrEmpty(attachment.AttachLongFilename)
                ? attachment.AttachLongFilename
                : attachment.AttachFilename;

            if (attachment.IsEmbeddedMessage)
            {
                // An attached message is a message/rfc822 part (not dropped for having no bytes).
                if (attachment.EmbeddedMessage != null && depth < MaxEmbeddedDepth)
                {
                    builder.AttachMessage(MapiToMime(attachment.EmbeddedMessage, depth + 1), fileName ?? "message.eml");
                }

                return;
            }

            // An empty file is still an attachment, and so is a file whose data is not there (it keeps its name and its
            // place in the list); an attachment that is not a file by value (a link, an OLE object) has no bytes to write.
            byte[] data = attachment.AttachDataBinary;
            if (data == null)
            {
                if (attachment.AttachMethod.HasValue && attachment.AttachMethod.Value != 1)
                {
                    return;
                }

                data = new byte[0];
            }

            string name = fileName ?? "attachment";
            string mediaType = attachment.AttachMimeTag;
            if (string.IsNullOrWhiteSpace(mediaType) || mediaType.IndexOf('/') < 0)
            {
                mediaType = GuessMediaType(name);
            }

            if (string.Equals(mediaType, "message/rfc822", StringComparison.OrdinalIgnoreCase))
            {
                // a message that was attached as a file (an .eml): it is a message/rfc822 part again when it can be read
                MimeMessage attached = null;
                try
                {
                    attached = MimeMessage.Load(new MemoryStream(data));
                }
                catch (Exception)
                {
                    mediaType = "application/octet-stream";
                }

                if (attached != null)
                {
                    builder.AttachMessage(attached, name);
                    return;
                }
            }

            string contentId = TrimMessageId(TryGetString(attachment, Constants.PidTagAttachContentId));
            if (!string.IsNullOrEmpty(contentId))
            {
                int flags = attachment.AttachFlags ?? 0;
                bool referenced = !string.IsNullOrEmpty(html) && html.IndexOf("cid:" + contentId, StringComparison.OrdinalIgnoreCase) >= 0;
                if ((flags & 4) != 0 || referenced)
                {
                    builder.InlineAttachment(contentId, data, mediaType, name);
                    return;
                }
            }

            builder.Attachment(name, data, mediaType);
        }

        private static string GuessMediaType(string fileName)
        {
            string extension = Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();
            switch (extension)
            {
                case ".txt": return "text/plain";
                case ".htm":
                case ".html": return "text/html";
                case ".csv": return "text/csv";
                case ".ics": return "text/calendar";
                case ".vcf": return "text/vcard";
                case ".pdf": return "application/pdf";
                case ".zip": return "application/zip";
                case ".xml": return "application/xml";
                case ".json": return "application/json";
                case ".doc": return "application/msword";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".xls": return "application/vnd.ms-excel";
                case ".xlsx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case ".ppt": return "application/vnd.ms-powerpoint";
                case ".pptx": return "application/vnd.openxmlformats-officedocument.presentationml.presentation";
                case ".png": return "image/png";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".gif": return "image/gif";
                case ".bmp": return "image/bmp";
                case ".svg": return "image/svg+xml";
                case ".mp3": return "audio/mpeg";
                case ".mp4": return "video/mp4";
                case ".eml": return "message/rfc822";
                default: return "application/octet-stream";
            }
        }

        private static string TrimMessageId(string id)
        {
            if (id == null)
            {
                return null;
            }

            id = id.Trim();
            if (id.Length >= 2 && id[0] == '<' && id[id.Length - 1] == '>')
            {
                id = id.Substring(1, id.Length - 2);
            }

            return id;
        }

        /// <summary>The first <c>&lt;id&gt;</c> of a header that can have several (In-Reply-To), without its brackets.</summary>
        private static string FirstMessageId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            int open = value.IndexOf('<');
            int close = open < 0 ? -1 : value.IndexOf('>', open + 1);
            return open >= 0 && close > open ? value.Substring(open + 1, close - open - 1).Trim() : value.Trim();
        }

        private static string GetTransportHeader(MapiMessage message, string name)
        {
            try
            {
                var headers = message.Headers;
                if (headers == null)
                {
                    return null;
                }

                foreach (var header in headers)
                {
                    if (string.Equals(header.Name, name, StringComparison.OrdinalIgnoreCase))
                    {
                        return header.Value;
                    }
                }
            }
            catch
            {
            }

            return null;
        }

        private static List<MailboxAddress> GetReplyTo(MapiMessage message)
        {
            var result = new List<MailboxAddress>();
            try
            {
                foreach (var entry in FlatEntryList.Parse(message.GetBinary(Constants.PidTagReplyRecipientEntries)))
                {
                    result.Add(new MailboxAddress(string.IsNullOrEmpty(entry.Key) || entry.Key == entry.Value ? null : entry.Key, entry.Value));
                }
            }
            catch
            {
            }

            if (result.Count == 0)
            {
                string header = GetTransportHeader(message, "Reply-To");
                if (!string.IsNullOrWhiteSpace(header))
                {
                    result.AddRange(DRIT.Mail.Rfc.Mime.Parsing.AddressParser.Parse(header).Mailboxes);
                }
            }

            return result;
        }

        private static string TryGetString(MapiMessage message, ushort propertyId)
        {
            try
            {
                return message.GetString(propertyId);
            }
            catch
            {
                return null;
            }
        }

        private static string TryGetString(MapiAttachment attachment, ushort propertyId)
        {
            try
            {
                return attachment.GetString(propertyId);
            }
            catch
            {
                return null;
            }
        }

        private static int? TryGetInteger(MapiMessage message, ushort propertyId)
        {
            try
            {
                return message.GetNullableInteger32(propertyId);
            }
            catch
            {
                return null;
            }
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

        /// <summary>
        ///     Headers of the transport of the message that are not copied into a message that is made from it: the
        ///     signatures and the results of the check of the old message do not hold for the new one, and a copy of them
        ///     would be taken for a statement of this sender.
        /// </summary>
        private static bool IsStaleTransportHeader(string name)
        {
            return string.Equals(name, "DKIM-Signature", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "DomainKey-Signature", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "Authentication-Results", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "Return-Path", StringComparison.OrdinalIgnoreCase)
                || name.StartsWith("ARC-", StringComparison.OrdinalIgnoreCase);
        }

        private static void AddCustomHeadersToBuilder(MimeMessageBuilder builder, MapiMessage message, ISet<string> emitted)
        {
            var headers = message.Headers;
            if (headers == null || headers.Count == 0)
            {
                return;
            }

            foreach (var header in headers)
            {
                if (StandardHeaders.Contains(header.Name) || emitted.Contains(header.Name) || IsStaleTransportHeader(header.Name))
                {
                    continue;
                }

                builder.Header(header.Name, header.Value);
            }
        }

        private static MapiMessage MimeToMapi(MimeMessage mime, MailMessageFormat targetFormat)
        {
            return MimeToMapi(mime, targetFormat, 0);
        }

        private static MapiMessage MimeToMapi(MimeMessage mime, MailMessageFormat targetFormat, int depth)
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

            // the time of delivery is the time that the last server wrote in its Received header
            DateTime? received = ReceivedTime(mime);
            if (received.HasValue)
            {
                try
                {
                    ((MapiEmailMessage)message).MessageDeliveryTime = received.Value;
                }
                catch (Exception)
                {
                    // a time that cannot be stored is not delivery time
                }
            }

            if (mime.From != null)
            {
                foreach (var addr in mime.From.Mailboxes)
                {
                    if (!string.IsNullOrEmpty(addr.Name))
                    {
                        message.SenderName = addr.Name;
                    }

                    if (!string.IsNullOrEmpty(addr.Address))
                    {
                        message.SenderEmailAddress = addr.Address;
                        message.SenderAddressType = "SMTP";
                    }

                    break;
                }
            }

            // The recipients (they were not copied at all), and the text that a mail program shows for them.
            AddMapiRecipients(message, mime.To, 1);
            AddMapiRecipients(message, mime.Cc, 2);
            AddMapiRecipients(message, mime.Bcc, 3);
            TrySetString(message, Constants.PidTagDisplayTo, DisplayNames(mime.To));
            TrySetString(message, Constants.PidTagDisplayCc, DisplayNames(mime.Cc));
            TrySetString(message, Constants.PidTagDisplayBcc, DisplayNames(mime.Bcc));

            // Threading, Reply-To, importance and sensitivity.
            string inReplyTo = mime.Headers.GetValue("In-Reply-To");
            if (!string.IsNullOrWhiteSpace(inReplyTo))
            {
                TrySetString(message, Constants.PidTagInReplyToId, inReplyTo.Trim());
            }

            if (!string.IsNullOrWhiteSpace(mime.References))
            {
                TrySetString(message, Constants.PidTagInternetReferences, mime.References.Trim());
            }

            var replyTo = new List<KeyValuePair<string, string>>();
            foreach (var mailbox in mime.ReplyTo.Mailboxes)
            {
                if (!string.IsNullOrEmpty(mailbox.Address))
                {
                    replyTo.Add(new KeyValuePair<string, string>(string.IsNullOrEmpty(mailbox.Name) ? mailbox.Address : mailbox.Name, mailbox.Address));
                }
            }

            if (replyTo.Count > 0)
            {
                TrySetString(message, Constants.PidTagReplyRecipientNames, string.Join("; ", replyTo.Select(x => x.Key)));
                try
                {
                    message.SetBinary(Constants.PidTagReplyRecipientEntries, FlatEntryList.Build(replyTo));
                }
                catch
                {
                }
            }

            int importance = ParseImportance(mime.Headers);
            if (importance != 1)
            {
                TrySetInteger(message, Constants.PidTagImportance, importance);
            }

            int sensitivity = ParseSensitivity(mime.Headers.GetValue("Sensitivity"));
            if (sensitivity != 0)
            {
                TrySetInteger(message, Constants.PidTagSensitivity, sensitivity);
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
                    string attachmentName = attachment.FileName;
                    if (string.IsNullOrEmpty(attachmentName) && attachment.ContentType != null
                        && string.Equals(attachment.ContentType.MediaType + "/" + attachment.ContentType.MediaSubtype, "message/rfc822", StringComparison.OrdinalIgnoreCase))
                    {
                        attachmentName = AttachedMessageName(attachment.GetContent());
                    }

                    if (!string.IsNullOrEmpty(attachmentName))
                    {
                        mapiAttachment.AttachLongFilename = attachmentName;
                        mapiAttachment.AttachFilename = ShortFileName(attachmentName);
                        mapiAttachment.AttachExtension = Path.GetExtension(attachmentName);
                        TrySetString(mapiAttachment, Constants.PidTagDisplayName, attachmentName);
                    }

                    // An attached message is an embedded message (when it can be read), as a mail program shows it.
                    if (attachment.ContentType != null && depth < MaxEmbeddedDepth
                        && string.Equals(attachment.ContentType.MediaType + "/" + attachment.ContentType.MediaSubtype, "message/rfc822", StringComparison.OrdinalIgnoreCase))
                    {
                        MimeMessage inner = null;
                        try
                        {
                            inner = MimeMessage.Load(new MemoryStream(attachment.GetContent() ?? new byte[0]));
                        }
                        catch (Exception)
                        {
                            // not a message: it stays a file
                        }

                        if (inner != null)
                        {
                            mapiAttachment.AttachMethod = 5;
                            mapiAttachment.EmbeddedMessage = MimeToMapi(inner, targetFormat, depth + 1);
                            message.Attachments.Add(mapiAttachment);
                            continue;
                        }
                    }

                    // The attachment is a file by value, with its media type; an inline image keeps its Content-ID
                    // (without brackets) and is hidden from the list of attachments (ATT_MHTML_REF, MS-OXCMSG 2.2.2.18).
                    mapiAttachment.AttachMethod = 1;
                    if (attachment.ContentType != null)
                    {
                        mapiAttachment.AttachMimeTag = attachment.ContentType.MediaType + "/" + attachment.ContentType.MediaSubtype;
                    }

                    string contentId = TrimMessageId(attachment.ContentId);
                    if (attachment.IsInline && !string.IsNullOrEmpty(contentId))
                    {
                        TrySetString(mapiAttachment, Constants.PidTagAttachContentId, contentId);
                        mapiAttachment.AttachFlags = 4;
                        mapiAttachment.RenderingPosition = -1;
                        mapiAttachment.AttachmentHidden = true;
                    }

                    // An empty file is an attachment too.
                    var content = attachment.GetContent();
                    if (content != null)
                    {
                        mapiAttachment.AttachDataBinary = content;
                    }

                    message.Attachments.Add(mapiAttachment);
                }
            }

            return message;
        }

        /// <summary>The name of a message that was attached without one: its subject and <c>.eml</c>.</summary>
        private static string AttachedMessageName(byte[] content)
        {
            string subject = null;
            try
            {
                subject = MimeMessage.Load(new MemoryStream(content ?? new byte[0])).Subject;
            }
            catch (Exception)
            {
            }

            if (string.IsNullOrWhiteSpace(subject))
            {
                return "message.eml";
            }

            var invalid = Path.GetInvalidFileNameChars();
            var chars = subject.Trim().ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (Array.IndexOf(invalid, chars[i]) >= 0)
                {
                    chars[i] = '_';
                }
            }

            string name = new string(chars);
            return (name.Length > 100 ? name.Substring(0, 100) : name) + ".eml";
        }

        private static void AddMapiRecipients(MapiMessage message, InternetAddressList addresses, int recipientType)
        {
            if (addresses == null)
            {
                return;
            }

            // Members of a group are recipients too.
            foreach (MailboxAddress mailbox in addresses.Mailboxes)
            {
                if (string.IsNullOrEmpty(mailbox.Address))
                {
                    continue;
                }

                var recipient = new MapiRecipient();
                recipient.EmailAddress = mailbox.Address;
                recipient.DisplayName = string.IsNullOrEmpty(mailbox.Name) ? mailbox.Address : mailbox.Name;
                recipient.AddressType = "SMTP";
                recipient.RecipientType = recipientType;
                recipient.ObjectType = 6;
                recipient.DisplayType = 0;
                TrySetString(recipient, Constants.PidTagSmtpAddress, mailbox.Address);
                message.Recipients.Add(recipient);
            }
        }

        private static string DisplayNames(InternetAddressList addresses)
        {
            if (addresses == null)
            {
                return null;
            }

            var names = new List<string>();
            foreach (MailboxAddress mailbox in addresses.Mailboxes)
            {
                names.Add(string.IsNullOrEmpty(mailbox.Name) ? mailbox.Address : mailbox.Name);
            }

            return names.Count == 0 ? null : string.Join("; ", names);
        }

        /// <summary>MAPI importance: 0 low, 1 normal, 2 high, from Importance, X-Priority, Priority or X-MSMail-Priority.</summary>
        private static int ParseImportance(MimeHeaderCollection headers)
        {
            string importance = headers.GetValue("Importance");
            if (!string.IsNullOrWhiteSpace(importance))
            {
                string value = importance.Trim().ToLowerInvariant();
                return value == "high" ? 2 : value == "low" ? 0 : 1;
            }

            string priority = headers.GetValue("X-Priority");
            if (!string.IsNullOrWhiteSpace(priority))
            {
                string digits = priority.Trim().Substring(0, 1);
                return digits == "1" || digits == "2" ? 2 : digits == "4" || digits == "5" ? 0 : 1;
            }

            string other = (headers.GetValue("Priority") ?? headers.GetValue("X-MSMail-Priority") ?? string.Empty).Trim().ToLowerInvariant();
            return other == "urgent" || other == "high" ? 2 : other == "non-urgent" || other == "low" ? 0 : 1;
        }

        /// <summary>MAPI sensitivity: 0 none, 1 personal, 2 private, 3 confidential.</summary>
        private static int ParseSensitivity(string value)
        {
            switch ((value ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "personal": return 1;
                case "private": return 2;
                case "company-confidential": return 3;
                default: return 0;
            }
        }

        private static string ShortFileName(string fileName)
        {
            string name = Path.GetFileNameWithoutExtension(fileName);
            string extension = Path.GetExtension(fileName);
            if (name.Length > 8)
            {
                name = name.Substring(0, 8);
            }

            if (extension.Length > 4)
            {
                extension = extension.Substring(0, 4);
            }

            return name + extension;
        }

        private static void TrySetString(MapiMessage message, ushort propertyId, string value)
        {
            if (value == null)
            {
                return;
            }

            try
            {
                message.SetString(propertyId, value);
            }
            catch
            {
            }
        }

        private static void TrySetString(AbstractMapiItem item, ushort propertyId, string value)
        {
            if (value == null)
            {
                return;
            }

            try
            {
                item.SetString(propertyId, value);
            }
            catch
            {
            }
        }

        private static void TrySetInteger(MapiMessage message, ushort propertyId, int value)
        {
            try
            {
                message.SetInteger32(propertyId, value);
            }
            catch
            {
            }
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

        /// <summary>The date of the first (topmost) Received header: when the message arrived at the last server.</summary>
        private static DateTime? ReceivedTime(MimeMessage mime)
        {
            try
            {
                var received = mime.Headers.GetAll("Received");
                if (received == null || received.Count == 0)
                {
                    return null;
                }

                string value = received[0].Value ?? string.Empty;
                int semicolon = value.LastIndexOf(';');
                if (semicolon < 0)
                {
                    return null;
                }

                DateTimeOffset? date = DateParser.Parse(value.Substring(semicolon + 1).Trim());
                return date.HasValue ? date.Value.UtcDateTime : (DateTime?)null;
            }
            catch (Exception)
            {
                return null;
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
