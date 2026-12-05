namespace DRIT.Mail
{
    using System;
    using System.IO;

    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg;

    /// <summary>
    ///     Writes a <see cref="MapiMessage"/> in one of the formats of <see cref="MailMessageFormat"/>. The message is
    ///     always written to the stream or file that is given: never into the storage it was loaded from. The result is
    ///     built in memory first, so a conversion that fails leaves no half written file.
    /// </summary>
    internal static class MailMessageSaver
    {
        /// <summary>
        ///     Writes the message to the stream.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="stream">The target.</param>
        /// <param name="format">The format.</param>
        internal static void Save(MapiMessage message, Stream stream, MailMessageFormat format)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using (var memory = new MemoryStream())
            {
                switch (format)
                {
                    case MailMessageFormat.Msg:
                        // A new MSG made from the properties of the message (a copy that shows what was changed after
                        // the load); the file the message was loaded from is not touched.
                        using (var copy = MsgMapiMessage.Create(memory))
                        {
                            copy.From(message);
                            copy.Save();
                        }

                        break;
                    case MailMessageFormat.Eml:
                        MailMessageConverter.MapiMessageToEml(message, memory);
                        break;
                    case MailMessageFormat.Html:
                        MailMessageConverter.MapiMessageToHtml(message, memory);
                        break;
                    case MailMessageFormat.ICal:
                        var appointment = message as MapiAppointment;
                        if (appointment == null)
                        {
                            RequireClass(message, format, "IPM.Appointment", "IPM.Schedule.Meeting");
                            appointment = new MapiAppointment();
                            appointment.From(message);
                        }

                        CalendarContactConverter.AppointmentsToCalendar(new[] { appointment }).Write(memory);
                        break;
                    case MailMessageFormat.VCard:
                        var contact = message as MapiContact;
                        if (contact == null)
                        {
                            RequireClass(message, format, "IPM.Contact");
                            contact = new MapiContact();
                            contact.From(message);
                        }

                        CalendarContactConverter.ContactToVCard(contact).Write(memory);
                        break;
                    default:
                        throw new NotSupportedException(
                            "Saving to format '" + format + "' is not supported (the formats are Msg, Eml, Html, ICal and VCard).");
                }

                memory.Position = 0;
                memory.CopyTo(stream);
            }
        }

        /// <summary>
        ///     Writes the message to the file; the file is created when the conversion has succeeded.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="fileName">The target file.</param>
        /// <param name="format">The format.</param>
        private static void RequireClass(MapiMessage message, MailMessageFormat format, params string[] classes)
        {
            string messageClass = message.MessageClass ?? string.Empty;
            foreach (var expected in classes)
            {
                if (messageClass.StartsWith(expected, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }

            throw new NotSupportedException(
                "A message of the class '" + messageClass + "' cannot be saved as " + format + " (it needs a class like " + classes[0] + ").");
        }

        internal static void Save(MapiMessage message, string fileName, MailMessageFormat format)
        {
            if (fileName == null)
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            using (var memory = new MemoryStream())
            {
                Save(message, memory, format);
                File.WriteAllBytes(fileName, memory.ToArray());
            }
        }
    }
}
