namespace DRIT.Mail.Conversion
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.MessagingLayer;

    /// <summary>
    /// Exports messages, contacts, and appointments from a PST folder to
    /// individual files on disk (MSG, EML, VCF, ICS).
    /// </summary>
    /// <remarks>
    /// The files are named after the subject (or the name of the contact); items with the same name get a number
    /// (<c>Re status.msg</c>, <c>Re status (2).msg</c>), so none is overwritten. A file that already exists in the
    /// directory is replaced by the export. An item that cannot be converted is listed in
    /// <see cref="PstExportResult.Failures"/> and the export goes on with the next one.
    /// </remarks>
    public static class PstExporter
    {
        private const int MaxNameLength = 100;

        private static readonly string[] ReservedNames =
        {
            "CON", "PRN", "AUX", "NUL",
            "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9",
        };

        /// <summary>
        /// Exports all messages in a folder to individual MSG files.
        /// </summary>
        /// <param name="folder">The PST folder to export from.</param>
        /// <param name="outputDirectory">The directory to write the MSG files to.</param>
        /// <param name="recursive"><c>true</c> to export sub-folders recursively (each in a directory of its own); otherwise <c>false</c>.</param>
        /// <returns>The number of files and the items that could not be exported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="folder"/> or <paramref name="outputDirectory"/> is <c>null</c>.</exception>
        public static PstExportResult ExportFolderToMsg(CompositeFolder folder, string outputDirectory, bool recursive = true)
        {
            return ExportMessages(folder, outputDirectory, recursive, ".msg", (message, path) => MailMessageConverter.PstMessageToMsg(message, path));
        }

        /// <summary>
        /// Exports all messages in a folder to individual EML files.
        /// </summary>
        /// <param name="folder">The PST folder to export from.</param>
        /// <param name="outputDirectory">The directory to write the EML files to.</param>
        /// <param name="recursive"><c>true</c> to export sub-folders recursively (each in a directory of its own); otherwise <c>false</c>.</param>
        /// <returns>The number of files and the items that could not be exported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="folder"/> or <paramref name="outputDirectory"/> is <c>null</c>.</exception>
        public static PstExportResult ExportFolderToEml(CompositeFolder folder, string outputDirectory, bool recursive = true)
        {
            return ExportMessages(folder, outputDirectory, recursive, ".eml", (message, path) => MailMessageConverter.MapiMessageToEml(message, path));
        }

        /// <summary>
        /// Exports all contacts in a folder to individual VCF (vCard) files.
        /// </summary>
        /// <param name="folder">The PST folder to export from.</param>
        /// <param name="outputDirectory">The directory to write the VCF files to.</param>
        /// <returns>The number of files and the items that could not be exported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="folder"/> or <paramref name="outputDirectory"/> is <c>null</c>.</exception>
        public static PstExportResult ExportContactsToVcf(CompositeFolder folder, string outputDirectory)
        {
            if (folder == null) throw new ArgumentNullException(nameof(folder));
            if (outputDirectory == null) throw new ArgumentNullException(nameof(outputDirectory));

            Directory.CreateDirectory(outputDirectory);
            var result = new PstExportResult();
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var contact in Enumerate(folder.GetMapiContacts(), folder.DisplayName, result))
            {
                string subject = null;
                try
                {
                    subject = contact.DisplayName;
                    string filePath = Path.Combine(outputDirectory, UniqueName(names, subject, ".vcf"));
                    var vcard = CalendarContactConverter.ContactToVCard(contact);
                    using (var memory = new MemoryStream())
                    {
                        vcard.Write(memory);
                        File.WriteAllBytes(filePath, memory.ToArray());
                    }

                    result.ExportedCount++;
                }
                catch (Exception ex) when (!IsFatal(ex))
                {
                    result.AddFailure(Describe(folder, subject), ex);
                }
            }

            return result;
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
        /// <returns>The number of files and the items that could not be exported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="folder"/> or <paramref name="outputDirectory"/> is <c>null</c>.</exception>
        public static PstExportResult ExportAppointmentsToIcs(CompositeFolder folder, string outputDirectory, bool singleFile = false)
        {
            if (folder == null) throw new ArgumentNullException(nameof(folder));
            if (outputDirectory == null) throw new ArgumentNullException(nameof(outputDirectory));

            Directory.CreateDirectory(outputDirectory);
            var result = new PstExportResult();
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var all = new List<MapiAppointment>();

            foreach (var appointment in Enumerate(folder.GetMapiAppointments(), folder.DisplayName, result))
            {
                if (singleFile)
                {
                    all.Add(appointment);
                    continue;
                }

                string subject = null;
                try
                {
                    subject = appointment.Subject;
                    string filePath = Path.Combine(outputDirectory, UniqueName(names, subject, ".ics"));
                    WriteCalendar(CalendarContactConverter.AppointmentsToCalendar(new[] { appointment }), filePath);
                    result.ExportedCount++;
                }
                catch (Exception ex) when (!IsFatal(ex))
                {
                    result.AddFailure(Describe(folder, subject), ex);
                }
            }

            if (singleFile && all.Count > 0)
            {
                try
                {
                    string filePath = Path.Combine(outputDirectory, UniqueName(names, folder.DisplayName, ".ics"));
                    WriteCalendar(CalendarContactConverter.AppointmentsToCalendar(all), filePath);
                    result.ExportedCount++;
                }
                catch (Exception ex) when (!IsFatal(ex))
                {
                    result.AddFailure(Describe(folder, null), ex);
                }
            }

            return result;
        }

        private static PstExportResult ExportMessages(
            CompositeFolder folder,
            string outputDirectory,
            bool recursive,
            string extension,
            Action<PstMapiMessage, string> write)
        {
            if (folder == null) throw new ArgumentNullException(nameof(folder));
            if (outputDirectory == null) throw new ArgumentNullException(nameof(outputDirectory));

            var result = new PstExportResult();
            ExportMessages(folder, outputDirectory, recursive, extension, write, result);
            return result;
        }

        private static void ExportMessages(
            CompositeFolder folder,
            string outputDirectory,
            bool recursive,
            string extension,
            Action<PstMapiMessage, string> write,
            PstExportResult result)
        {
            Directory.CreateDirectory(outputDirectory);
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var message in Enumerate(folder.GetMapiMessages(), folder.DisplayName, result))
            {
                string subject = null;
                try
                {
                    subject = message.Subject;
                    write(message, Path.Combine(outputDirectory, UniqueName(names, subject, extension)));
                    result.ExportedCount++;
                }
                catch (Exception ex) when (!IsFatal(ex))
                {
                    result.AddFailure(Describe(folder, subject), ex);
                }
            }

            if (!recursive)
            {
                return;
            }

            // the direct sub folders only: each of them exports its own sub folders
            var directories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var subFolder in folder.SubFolders)
            {
                string directory = null;
                try
                {
                    directory = Path.Combine(outputDirectory, UniqueName(directories, subFolder.DisplayName, string.Empty));
                    ExportMessages(subFolder, directory, true, extension, write, result);
                }
                catch (Exception ex) when (!IsFatal(ex))
                {
                    result.AddFailure("folder " + subFolder.DisplayName, ex);
                }
            }
        }

        /// <summary>
        /// Walks the items of a folder; damage in the list of the items is recorded as a failure of the folder.
        /// </summary>
        private static IEnumerable<T> Enumerate<T>(IEnumerable<T> items, string folderName, PstExportResult result)
        {
            IEnumerator<T> enumerator = null;
            try
            {
                enumerator = items.GetEnumerator();
                while (true)
                {
                    bool hasNext = false;
                    try
                    {
                        hasNext = enumerator.MoveNext();
                    }
                    catch (Exception ex) when (!IsFatal(ex))
                    {
                        result.AddFailure("folder " + folderName, ex);
                    }

                    if (!hasNext)
                    {
                        yield break;
                    }

                    yield return enumerator.Current;
                }
            }
            finally
            {
                enumerator?.Dispose();
            }
        }

        private static void WriteCalendar(DRIT.Mail.Rfc.ICal.Calendar calendar, string filePath)
        {
            using (var memory = new MemoryStream())
            {
                calendar.Write(memory);
                File.WriteAllBytes(filePath, memory.ToArray());
            }
        }

        private static string Describe(CompositeFolder folder, string subject)
        {
            return "folder " + folder.DisplayName + ", item '" + (subject ?? string.Empty) + "'";
        }

        private static bool IsFatal(Exception ex)
        {
            return ex is OutOfMemoryException || ex is StackOverflowException || ex is System.Threading.ThreadAbortException;
        }

        /// <summary>
        /// The file name for a name that has not been used in the directory yet: <c>name.ext</c>, then
        /// <c>name (2).ext</c> and so on.
        /// </summary>
        private static string UniqueName(HashSet<string> used, string name, string extension)
        {
            string stem = SanitizeFileName(name);
            string candidate = stem + extension;
            int number = 2;
            while (!used.Add(candidate))
            {
                candidate = stem + " (" + number.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")" + extension;
                number++;
            }

            return candidate;
        }

        internal static string SanitizeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "unnamed";
            }

            var invalid = Path.GetInvalidFileNameChars();
            var sb = new StringBuilder(name.Length);
            foreach (char c in name)
            {
                sb.Append(c < ' ' || Array.IndexOf(invalid, c) >= 0 ? '_' : c);
            }

            string result = sb.ToString();
            if (result.Length > MaxNameLength)
            {
                int length = MaxNameLength;
                if (char.IsHighSurrogate(result[length - 1]))
                {
                    length--;
                }

                result = result.Substring(0, length);
            }

            // Windows does not keep a trailing dot or space
            result = result.Trim().TrimEnd('.', ' ');
            if (result.Length == 0)
            {
                return "unnamed";
            }

            // a device name is not a file name, with or without an extension
            int dot = result.IndexOf('.');
            string device = dot < 0 ? result : result.Substring(0, dot);
            if (Array.Exists(ReservedNames, r => string.Equals(r, device.TrimEnd(), StringComparison.OrdinalIgnoreCase)))
            {
                result = "_" + result;
            }

            return result;
        }
    }
}
