namespace DRIT.Mail.Conversion
{
    using System;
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
    public static class PstImporter
    {
        /// <summary>
        /// Imports all MSG files from a directory into the specified PST folder.
        /// </summary>
        /// <param name="targetFolder">The PST folder to import into.</param>
        /// <param name="inputDirectory">The directory to scan for MSG files.</param>
        /// <param name="recursive"><c>true</c> to scan sub-directories; otherwise <c>false</c>.</param>
        /// <returns>The number of messages successfully imported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="targetFolder"/> or <paramref name="inputDirectory"/> is <c>null</c>.</exception>
        public static int ImportMsgFiles(CompositeFolder targetFolder, string inputDirectory, bool recursive = true)
        {
            if (targetFolder == null) throw new ArgumentNullException(nameof(targetFolder));
            if (inputDirectory == null) throw new ArgumentNullException(nameof(inputDirectory));

            var searchOption = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            var files = Directory.GetFiles(inputDirectory, "*.msg", searchOption);
            int count = 0;

            foreach (var file in files)
            {
                try
                {
                    var msgMessage = MsgMapiMessage.Load(file);
                    targetFolder.AddMapiMessage(msgMessage);
                    count++;
                }
                catch
                {
                }
            }

            if (count > 0)
            {
                targetFolder.Write();
            }

            return count;
        }

        /// <summary>
        /// Imports all EML files from a directory into the specified PST folder.
        /// </summary>
        /// <param name="targetFolder">The PST folder to import into.</param>
        /// <param name="inputDirectory">The directory to scan for EML files.</param>
        /// <param name="recursive"><c>true</c> to scan sub-directories; otherwise <c>false</c>.</param>
        /// <returns>The number of messages successfully imported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="targetFolder"/> or <paramref name="inputDirectory"/> is <c>null</c>.</exception>
        public static int ImportEmlFiles(CompositeFolder targetFolder, string inputDirectory, bool recursive = true)
        {
            if (targetFolder == null) throw new ArgumentNullException(nameof(targetFolder));
            if (inputDirectory == null) throw new ArgumentNullException(nameof(inputDirectory));

            var searchOption = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            var files = Directory.GetFiles(inputDirectory, "*.eml", searchOption);
            int count = 0;

            foreach (var file in files)
            {
                try
                {
                    var mapiMessage = MailMessageConverter.EmlToMapiMessage(file, MailMessageFormat.Pst);
                    targetFolder.AddMapiMessage(mapiMessage);
                    count++;
                }
                catch
                {
                }
            }

            if (count > 0)
            {
                targetFolder.Write();
            }

            return count;
        }

        /// <summary>
        /// Imports all VCF (vCard) files from a directory into the specified PST folder as contacts.
        /// </summary>
        /// <param name="targetFolder">The PST folder to import into.</param>
        /// <param name="inputDirectory">The directory to scan for VCF files.</param>
        /// <returns>The number of contacts successfully imported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="targetFolder"/> or <paramref name="inputDirectory"/> is <c>null</c>.</exception>
        public static int ImportVcfFiles(CompositeFolder targetFolder, string inputDirectory)
        {
            if (targetFolder == null) throw new ArgumentNullException(nameof(targetFolder));
            if (inputDirectory == null) throw new ArgumentNullException(nameof(inputDirectory));

            var files = Directory.GetFiles(inputDirectory, "*.vcf", SearchOption.TopDirectoryOnly);
            int count = 0;

            foreach (var file in files)
            {
                try
                {
                    var contact = VcfToMapiContact(file);
                    targetFolder.AddMapiMessage(contact);
                    count++;
                }
                catch
                {
                }
            }

            if (count > 0)
            {
                targetFolder.Write();
            }

            return count;
        }

        /// <summary>
        /// Imports all ICS (iCalendar) files from a directory into the specified PST folder as appointments.
        /// </summary>
        /// <param name="targetFolder">The PST folder to import into.</param>
        /// <param name="inputDirectory">The directory to scan for ICS files.</param>
        /// <returns>The number of appointments successfully imported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="targetFolder"/> or <paramref name="inputDirectory"/> is <c>null</c>.</exception>
        public static int ImportIcsFiles(CompositeFolder targetFolder, string inputDirectory)
        {
            if (targetFolder == null) throw new ArgumentNullException(nameof(targetFolder));
            if (inputDirectory == null) throw new ArgumentNullException(nameof(inputDirectory));

            var files = Directory.GetFiles(inputDirectory, "*.ics", SearchOption.TopDirectoryOnly);
            int count = 0;

            foreach (var file in files)
            {
                try
                {
                    var appointment = IcsToMapiAppointment(file);
                    targetFolder.AddMapiMessage(appointment);
                    count++;
                }
                catch
                {
                }
            }

            if (count > 0)
            {
                targetFolder.Write();
            }

            return count;
        }

        private static MapiContact VcfToMapiContact(string vcfFileName)
        {
            var vcard = VCard.Load(vcfFileName);
            var contact = new MapiContact();
            if (vcard.FormattedName != null)
            {
                contact.DisplayName = vcard.FormattedName;
            }

            if (vcard.Name != null)
            {
                if (vcard.Name.GivenName != null)
                {
                    contact.GivenName = vcard.Name.GivenName;
                }

                if (vcard.Name.FamilyName != null)
                {
                    contact.Surname = vcard.Name.FamilyName;
                }
            }

            if (vcard.Organization != null)
            {
                contact.CompanyName = vcard.Organization;
            }

            return contact;
        }

        private static MapiAppointment IcsToMapiAppointment(string icsFileName)
        {
            var calendar = Calendar.Load(icsFileName);
            var appointment = new MapiAppointment();
            if (calendar.Events.Count > 0)
            {
                var evt = calendar.Events[0];
                if (evt.Summary != null)
                {
                    appointment.Subject = evt.Summary;
                }

                if (evt.Location != null)
                {
                    appointment.Location = evt.Location;
                }
            }

            return appointment;
        }
    }
}