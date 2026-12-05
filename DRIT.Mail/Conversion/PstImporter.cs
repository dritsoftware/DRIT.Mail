namespace DRIT.Mail.Conversion
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Rfc.ICal;
    using DRIT.Mail.Rfc.VCard;

    /// <summary>
    /// Imports messages, contacts, and appointments from files on disk
    /// (MSG, EML, VCF, ICS) into a PST folder.
    /// </summary>
    /// <remarks>
    /// A file that cannot be imported does not stop the import: it is listed, with the reason, in
    /// <see cref="PstImportResult.Failures"/>. The result converts to the number of imported items.
    /// </remarks>
    public static class PstImporter
    {
        /// <summary>
        /// Imports all MSG files from a directory into the specified PST folder.
        /// </summary>
        /// <param name="targetFolder">The PST folder to import into.</param>
        /// <param name="inputDirectory">The directory to scan for MSG files.</param>
        /// <param name="recursive"><c>true</c> to scan sub-directories; otherwise <c>false</c>.</param>
        /// <returns>The number of messages imported and the files that could not be imported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="targetFolder"/> or <paramref name="inputDirectory"/> is <c>null</c>.</exception>
        public static PstImportResult ImportMsgFiles(CompositeFolder targetFolder, string inputDirectory, bool recursive = true)
        {
            return Import(
                targetFolder,
                inputDirectory,
                ".msg",
                recursive,
                (file, folder, result) =>
                {
                    using (var message = MsgMapiMessage.Load(file))
                    {
                        folder.AddMapiMessage(message);
                    }

                    return 1;
                });
        }

        /// <summary>
        /// Imports all EML files from a directory into the specified PST folder.
        /// </summary>
        /// <param name="targetFolder">The PST folder to import into.</param>
        /// <param name="inputDirectory">The directory to scan for EML files.</param>
        /// <param name="recursive"><c>true</c> to scan sub-directories; otherwise <c>false</c>.</param>
        /// <returns>The number of messages imported and the files that could not be imported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="targetFolder"/> or <paramref name="inputDirectory"/> is <c>null</c>.</exception>
        public static PstImportResult ImportEmlFiles(CompositeFolder targetFolder, string inputDirectory, bool recursive = true)
        {
            return Import(
                targetFolder,
                inputDirectory,
                ".eml",
                recursive,
                (file, folder, result) =>
                {
                    folder.AddMapiMessage(MailMessageConverter.EmlToMapiMessage(file, MailMessageFormat.Pst));
                    return 1;
                });
        }

        /// <summary>
        /// Imports all VCF (vCard) files from a directory into the specified PST folder as contacts (every card of a
        /// file is a contact).
        /// </summary>
        /// <param name="targetFolder">The PST folder to import into.</param>
        /// <param name="inputDirectory">The directory to scan for VCF files.</param>
        /// <returns>The number of contacts imported and the files that could not be imported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="targetFolder"/> or <paramref name="inputDirectory"/> is <c>null</c>.</exception>
        public static PstImportResult ImportVcfFiles(CompositeFolder targetFolder, string inputDirectory)
        {
            return Import(
                targetFolder,
                inputDirectory,
                ".vcf",
                false,
                (file, folder, result) =>
                {
                    var cards = VCard.LoadAll(file);
                    var contacts = new List<MapiContact>();
                    foreach (var card in cards)
                    {
                        contacts.Add(CalendarContactConverter.VCardToContact(card));
                    }

                    // the file is imported as a whole: a card that cannot be converted leaves no part of the file behind
                    foreach (var contact in contacts)
                    {
                        folder.AddMapiMessage(contact);
                    }

                    return contacts.Count;
                });
        }

        /// <summary>
        /// Imports all ICS (iCalendar) files from a directory into the specified PST folder as appointments (every event
        /// of a file is an appointment).
        /// </summary>
        /// <param name="targetFolder">The PST folder to import into.</param>
        /// <param name="inputDirectory">The directory to scan for ICS files.</param>
        /// <returns>The number of appointments imported and the files that could not be imported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="targetFolder"/> or <paramref name="inputDirectory"/> is <c>null</c>.</exception>
        public static PstImportResult ImportIcsFiles(CompositeFolder targetFolder, string inputDirectory)
        {
            return Import(
                targetFolder,
                inputDirectory,
                ".ics",
                false,
                (file, folder, result) =>
                {
                    var appointments = CalendarContactConverter.EventsToAppointments(Calendar.Load(file), result.WarningList);
                    foreach (var appointment in appointments)
                    {
                        folder.AddMapiMessage(appointment);
                    }

                    return appointments.Count;
                });
        }

        private static PstImportResult Import(
            CompositeFolder targetFolder,
            string inputDirectory,
            string extension,
            bool recursive,
            Func<string, CompositeFolder, PstImportResult, int> import)
        {
            if (targetFolder == null) throw new ArgumentNullException(nameof(targetFolder));
            if (inputDirectory == null) throw new ArgumentNullException(nameof(inputDirectory));

            var result = new PstImportResult();
            var searchOption = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;

            // "*.msg" also matches ".msgbackup" on a file system that keeps short names: the extension is checked again
            var files = new List<string>();
            foreach (var file in Directory.GetFiles(inputDirectory, "*" + extension, searchOption))
            {
                if (string.Equals(Path.GetExtension(file), extension, StringComparison.OrdinalIgnoreCase))
                {
                    files.Add(file);
                }
            }

            files.Sort(StringComparer.OrdinalIgnoreCase);

            foreach (var file in files)
            {
                try
                {
                    result.ImportedCount += import(file, targetFolder, result);
                }
                catch (Exception ex) when (!IsFatal(ex))
                {
                    result.AddFailure(file, ex);
                }
            }

            if (result.ImportedCount > 0)
            {
                targetFolder.Write();
            }

            return result;
        }

        private static bool IsFatal(Exception ex)
        {
            return ex is OutOfMemoryException || ex is StackOverflowException || ex is System.Threading.ThreadAbortException;
        }
    }
}
