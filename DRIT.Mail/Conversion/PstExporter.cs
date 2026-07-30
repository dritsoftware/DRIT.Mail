namespace DRIT.Mail.Conversion
{
    using System;
    using System.IO;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Rfc.ICal;
    using DRIT.Mail.Rfc.VCard;

    /// <summary>
    /// Exports messages, contacts, and appointments from a PST folder to
    /// individual files on disk (MSG, EML, VCF, ICS).
    /// </summary>
    public static class PstExporter
    {
        /// <summary>
        /// Exports all messages in a folder to individual MSG files.
        /// </summary>
        /// <param name="folder">The PST folder to export from.</param>
        /// <param name="outputDirectory">The directory to write the MSG files to.</param>
        /// <param name="recursive"><c>true</c> to export sub-folders recursively; otherwise <c>false</c>.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="folder"/> or <paramref name="outputDirectory"/> is <c>null</c>.</exception>
        public static void ExportFolderToMsg(CompositeFolder folder, string outputDirectory, bool recursive = true)
        {
            if (folder == null) throw new ArgumentNullException(nameof(folder));
            if (outputDirectory == null) throw new ArgumentNullException(nameof(outputDirectory));

            Directory.CreateDirectory(outputDirectory);

            foreach (var message in folder.GetMapiMessages())
            {
                var fileName = SanitizeFileName(message.Subject) + ".msg";
                var filePath = Path.Combine(outputDirectory, fileName);
                MailMessageConverter.PstMessageToMsg(message, filePath);
            }

            if (recursive)
            {
                var subFolderEnumerator = folder.GetDepthFirstSubFolderEnumerator();
                while (subFolderEnumerator.MoveNext())
                {
                    var subFolder = subFolderEnumerator.Current;
                    var subDir = Path.Combine(outputDirectory, SanitizeFileName(subFolder.DisplayName));
                    ExportFolderToMsg(subFolder, subDir, true);
                }
            }
        }

        /// <summary>
        /// Exports all messages in a folder to individual EML files.
        /// </summary>
        /// <param name="folder">The PST folder to export from.</param>
        /// <param name="outputDirectory">The directory to write the EML files to.</param>
        /// <param name="recursive"><c>true</c> to export sub-folders recursively; otherwise <c>false</c>.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="folder"/> or <paramref name="outputDirectory"/> is <c>null</c>.</exception>
        public static void ExportFolderToEml(CompositeFolder folder, string outputDirectory, bool recursive = true)
        {
            if (folder == null) throw new ArgumentNullException(nameof(folder));
            if (outputDirectory == null) throw new ArgumentNullException(nameof(outputDirectory));

            Directory.CreateDirectory(outputDirectory);

            foreach (var message in folder.GetMapiMessages())
            {
                var fileName = SanitizeFileName(message.Subject) + ".eml";
                var filePath = Path.Combine(outputDirectory, fileName);
                MailMessageConverter.MapiMessageToEml(message, filePath);
            }

            if (recursive)
            {
                var subFolderEnumerator = folder.GetDepthFirstSubFolderEnumerator();
                while (subFolderEnumerator.MoveNext())
                {
                    var subFolder = subFolderEnumerator.Current;
                    var subDir = Path.Combine(outputDirectory, SanitizeFileName(subFolder.DisplayName));
                    ExportFolderToEml(subFolder, subDir, true);
                }
            }
        }

        /// <summary>
        /// Exports all contacts in a folder to individual VCF (vCard) files.
        /// </summary>
        /// <param name="folder">The PST folder to export from.</param>
        /// <param name="outputDirectory">The directory to write the VCF files to.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="folder"/> or <paramref name="outputDirectory"/> is <c>null</c>.</exception>
        public static void ExportContactsToVcf(CompositeFolder folder, string outputDirectory)
        {
            if (folder == null) throw new ArgumentNullException(nameof(folder));
            if (outputDirectory == null) throw new ArgumentNullException(nameof(outputDirectory));

            Directory.CreateDirectory(outputDirectory);

            foreach (var contact in folder.GetMapiContacts())
            {
                var fileName = SanitizeFileName(contact.DisplayName) + ".vcf";
                var filePath = Path.Combine(outputDirectory, fileName);
                MapiContactToVcf(contact, filePath);
            }
        }

        /// <summary>
        /// Exports all appointments in a folder to ICS (iCalendar) files.
        /// </summary>
        /// <param name="folder">The PST folder to export from.</param>
        /// <param name="outputDirectory">The directory to write the ICS files to.</param>
        /// <param name="singleFile">
        /// <c>true</c> to write all appointments into a single ICS file;
        /// <c>false</c> to write one ICS file per appointment.
        /// </param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="folder"/> or <paramref name="outputDirectory"/> is <c>null</c>.</exception>
        public static void ExportAppointmentsToIcs(CompositeFolder folder, string outputDirectory, bool singleFile = false)
        {
            if (folder == null) throw new ArgumentNullException(nameof(folder));
            if (outputDirectory == null) throw new ArgumentNullException(nameof(outputDirectory));

            Directory.CreateDirectory(outputDirectory);

            if (singleFile)
            {
                var filePath = Path.Combine(outputDirectory, SanitizeFileName(folder.DisplayName) + ".ics");
                MapiAppointmentsToSingleIcs(folder, filePath);
            }
            else
            {
                foreach (var appointment in folder.GetMapiAppointments())
                {
                    var fileName = SanitizeFileName(appointment.Subject) + ".ics";
                    var filePath = Path.Combine(outputDirectory, fileName);
                    MapiAppointmentToIcs(appointment, filePath);
                }
            }
        }

        private static void MapiContactToVcf(MapiContact contact, string filePath)
        {
            var builder = new VCardBuilder().FormattedName(contact.DisplayName ?? string.Empty);
            if (!string.IsNullOrEmpty(contact.GivenName) || !string.IsNullOrEmpty(contact.Surname))
            {
                builder.Name(contact.Surname, contact.GivenName);
            }

            if (!string.IsNullOrEmpty(contact.CompanyName))
            {
                builder.Organization(contact.CompanyName);
            }

            var vcard = builder.Build();
            vcard.Write(filePath);
        }

        private static void MapiAppointmentToIcs(MapiAppointment appointment, string filePath)
        {
            var calendar = new CalendarBuilder()
                .Event(b => b.Summary(appointment.Subject ?? string.Empty))
                .Build();
            calendar.Write(filePath);
        }

        private static void MapiAppointmentsToSingleIcs(CompositeFolder folder, string filePath)
        {
            var builder = new CalendarBuilder();
            foreach (var appointment in folder.GetMapiAppointments())
            {
                builder.Event(b => b.Summary(appointment.Subject ?? string.Empty));
            }

            var calendar = builder.Build();
            calendar.Write(filePath);
        }

        private static string SanitizeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "unnamed";
            }

            var invalid = Path.GetInvalidFileNameChars();
            foreach (var c in invalid)
            {
                name = name.Replace(c, '_');
            }

            if (name.Length > 100)
            {
                name = name.Substring(0, 100);
            }

            return name.Trim();
        }
    }
}