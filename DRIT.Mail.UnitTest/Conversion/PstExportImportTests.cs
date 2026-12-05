namespace DRIT.Mail.UnitTest.Conversion
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Msg;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Rfc.ICal;
    using DRIT.Mail.Rfc.VCard;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Exporting the folders of a PST to files and importing files into a PST folder.
    /// </summary>
    [TestClass]
    public class PstExportImportTests
    {
        private string directory;

        [TestInitialize]
        public void CreateDirectory()
        {
            this.directory = Path.Combine(Path.GetTempPath(), "drit-mail-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this.directory);
        }

        [TestCleanup]
        public void DeleteDirectory()
        {
            try
            {
                Directory.Delete(this.directory, true);
            }
            catch (IOException)
            {
            }
        }

        private static CompositeFolder Folder(PstFile pst, Class kind, string name)
        {
            var top = pst.Folders.GetFolderByDisplayName("Top of Personal Folders");
            return top.AddSubFolder(kind, name);
        }

        private static void AddMail(CompositeFolder folder, string subject, string body)
        {
            var mail = folder.AddEmailMessage();
            mail.Subject = subject;
            mail.Body = body;
            mail.Save();
        }

        // ------------------------------------------------------------------ exporting messages

        [TestMethod]
        public void ExportMessages_WithTheSameSubject_AreAllWritten()
        {
            var pst = new PstFile();
            var inbox = Folder(pst, Class.Mail, "Inbox");
            AddMail(inbox, "Re: status", "one");
            AddMail(inbox, "Re: status", "two");
            AddMail(inbox, string.Empty, "three");
            AddMail(inbox, string.Empty, "four");
            inbox.Write();

            var result = PstExporter.ExportFolderToEml(inbox, this.directory, false);

            Assert.AreEqual(4, result.ExportedCount);
            Assert.IsTrue(result.Succeeded);
            var files = Directory.GetFiles(this.directory, "*.eml");
            Assert.AreEqual(4, files.Length);
            var bodies = files.Select(f => File.ReadAllText(f)).ToList();
            foreach (var expected in new[] { "one", "two", "three", "four" })
            {
                Assert.IsTrue(bodies.Any(b => b.Contains(expected)), "the message with the body " + expected + " is exported");
            }
        }

        [TestMethod]
        public void ExportMessages_NestedFolders_AreExportedOnceEach()
        {
            var pst = new PstFile();
            var inbox = Folder(pst, Class.Mail, "Inbox");
            var sub = inbox.AddSubFolder(Class.Mail, "Sub");
            var subsub = sub.AddSubFolder(Class.Mail, "SubSub");
            AddMail(inbox, "in inbox", "a");
            AddMail(sub, "in sub", "b");
            AddMail(subsub, "in subsub", "c");
            inbox.Write();

            var result = PstExporter.ExportFolderToMsg(inbox, this.directory, true);

            Assert.AreEqual(3, result.ExportedCount);
            var files = Directory.GetFiles(this.directory, "*.msg", SearchOption.AllDirectories)
                .Select(f => f.Substring(this.directory.Length + 1)).OrderBy(f => f).ToArray();
            CollectionAssert.AreEqual(
                new[] { "in inbox.msg", Path.Combine("Sub", "in sub.msg"), Path.Combine("Sub", "SubSub", "in subsub.msg") }.OrderBy(f => f).ToArray(),
                files);
        }

        [TestMethod]
        public void ExportMessages_WithoutRecursion_LeavesTheSubFoldersAlone()
        {
            var pst = new PstFile();
            var inbox = Folder(pst, Class.Mail, "Inbox");
            var sub = inbox.AddSubFolder(Class.Mail, "Sub");
            AddMail(inbox, "top", "a");
            AddMail(sub, "below", "b");
            inbox.Write();

            var result = PstExporter.ExportFolderToMsg(inbox, this.directory, false);

            Assert.AreEqual(1, result.ExportedCount);
            Assert.AreEqual(0, Directory.GetDirectories(this.directory).Length);
        }

        [TestMethod]
        public void ExportMessages_SubjectsThatAreNotFileNames_GetUsableNames()
        {
            var pst = new PstFile();
            var inbox = Folder(pst, Class.Mail, "Inbox");
            AddMail(inbox, "CON", "a");
            AddMail(inbox, "Ends with dot.", "b");
            AddMail(inbox, "a/b:c*d?", "c");
            AddMail(inbox, new string('x', 300), "d");
            inbox.Write();

            var result = PstExporter.ExportFolderToMsg(inbox, this.directory, false);

            Assert.AreEqual(4, result.ExportedCount);
            var names = Directory.GetFiles(this.directory).Select(Path.GetFileName).ToList();
            Assert.AreEqual(4, names.Count);
            Assert.IsFalse(names.Any(n => string.Equals(Path.GetFileNameWithoutExtension(n), "CON", StringComparison.OrdinalIgnoreCase)), "a device name is not a file name");
            Assert.IsFalse(names.Any(n => Path.GetFileNameWithoutExtension(n).EndsWith(".", StringComparison.Ordinal)), "no trailing dot");
            Assert.IsTrue(names.All(n => n.Length <= 104), "the name is shortened");
        }

        [TestMethod]
        public void ExportMessages_ASecondRun_ReplacesTheFilesOfTheFirst()
        {
            var pst = new PstFile();
            var inbox = Folder(pst, Class.Mail, "Inbox");
            AddMail(inbox, "same", "a");
            AddMail(inbox, "same", "b");
            inbox.Write();

            PstExporter.ExportFolderToEml(inbox, this.directory, false);
            var second = PstExporter.ExportFolderToEml(inbox, this.directory, false);

            Assert.AreEqual(2, second.ExportedCount);
            Assert.AreEqual(2, Directory.GetFiles(this.directory).Length, "the files are replaced, not numbered again");
        }

        // ------------------------------------------------------------------ importing messages

        [TestMethod]
        public void ImportMessages_ListsTheFilesThatFailAndTheReason()
        {
            string good = Path.Combine(this.directory, "good.eml");
            File.WriteAllText(good, "From: a@example.com\r\nTo: b@example.com\r\nSubject: good\r\n\r\nbody\r\n");
            string badMsg = Path.Combine(this.directory, "bad.msg");
            File.WriteAllBytes(badMsg, Encoding.ASCII.GetBytes("this is not an MSG file"));
            File.WriteAllText(Path.Combine(this.directory, "note.msgbackup"), "not imported");

            var pst = new PstFile();
            var inbox = Folder(pst, Class.Mail, "Inbox");

            var emlResult = PstImporter.ImportEmlFiles(inbox, this.directory, false);
            var msgResult = PstImporter.ImportMsgFiles(inbox, this.directory, false);

            Assert.AreEqual(1, emlResult.ImportedCount);
            Assert.AreEqual(1, (int)emlResult, "the result converts to the count");
            Assert.IsTrue(emlResult.Succeeded);
            Assert.AreEqual(0, msgResult.ImportedCount);
            Assert.AreEqual(1, msgResult.Failures.Count, "only bad.msg is a failure; note.msgbackup is not an MSG file");
            Assert.AreEqual(badMsg, msgResult.Failures[0].Item);
            Assert.IsFalse(string.IsNullOrEmpty(msgResult.Failures[0].Message));
            Assert.AreEqual(1, inbox.GetMapiMessages().Count());
        }

        [TestMethod]
        public void ImportMessages_ExportedMsgFiles_AreImportedAgain()
        {
            var pst = new PstFile();
            var inbox = Folder(pst, Class.Mail, "Inbox");
            AddMail(inbox, "round", "trip body");
            inbox.Write();
            PstExporter.ExportFolderToMsg(inbox, this.directory, false);

            var target = Folder(pst, Class.Mail, "Target");
            var result = PstImporter.ImportMsgFiles(target, this.directory, false);

            Assert.AreEqual(1, result.ImportedCount);
            var imported = target.GetMapiMessages().Single();
            Assert.AreEqual("round", imported.Subject);
            Assert.AreEqual("trip body", imported.Body);
        }

        // ------------------------------------------------------------------ appointments

        private const string Ics =
            "BEGIN:VCALENDAR\r\nVERSION:2.0\r\nPRODID:-//test//EN\r\n" +
            "BEGIN:VEVENT\r\nUID:event-1@example.com\r\nDTSTAMP:20251101T000000Z\r\nDTSTART:20251122T093000Z\r\nDTEND:20251122T103000Z\r\n" +
            "SUMMARY:Planning\r\nLOCATION:Room 4\r\nDESCRIPTION:Agenda line 1\\nAgenda line 2\r\n" +
            "ORGANIZER;CN=Olga:mailto:olga@example.com\r\nATTENDEE;CN=Paul;ROLE=REQ-PARTICIPANT:mailto:paul@example.com\r\nATTENDEE;ROLE=OPT-PARTICIPANT:mailto:quinn@example.com\r\nEND:VEVENT\r\n" +
            "BEGIN:VEVENT\r\nUID:event-2@example.com\r\nDTSTAMP:20251101T000000Z\r\nDTSTART;VALUE=DATE:20251225\r\nDTEND;VALUE=DATE:20251226\r\nSUMMARY:Holiday\r\nEND:VEVENT\r\n" +
            "END:VCALENDAR\r\n";

        [TestMethod]
        public void ImportIcs_KeepsTimesTextAndAttendeesOfEveryEvent()
        {
            File.WriteAllText(Path.Combine(this.directory, "plan.ics"), Ics);
            var pst = new PstFile();
            var calendar = Folder(pst, Class.Appointment, "Calendar");

            var result = PstImporter.ImportIcsFiles(calendar, this.directory);

            Assert.AreEqual(2, result.ImportedCount);
            var appointments = calendar.GetMapiAppointments().OrderBy(a => a.Subject).ToList();
            var planning = appointments.Single(a => a.Subject == "Planning");
            Assert.AreEqual(new DateTime(2025, 11, 22, 9, 30, 0), planning.AppointmentStartWhole.Value);
            Assert.AreEqual(new DateTime(2025, 11, 22, 10, 30, 0), planning.AppointmentEndWhole.Value);
            Assert.AreEqual("Room 4", planning.Location);
            Assert.AreEqual("Agenda line 1\nAgenda line 2", planning.Body.Replace("\r\n", "\n"));
            Assert.AreEqual(false, planning.AppointmentSubType ?? false);
            Assert.AreEqual(2, planning.Recipients.Count);
            Assert.IsTrue(planning.Recipients.Any(r => r.EmailAddress == "paul@example.com" && r.RecipientType == 1));
            Assert.IsTrue(planning.Recipients.Any(r => r.EmailAddress == "quinn@example.com" && r.RecipientType == 2));

            var holiday = appointments.Single(a => a.Subject == "Holiday");
            Assert.AreEqual(true, holiday.AppointmentSubType);
            Assert.AreEqual(new DateTime(2025, 12, 25), holiday.AppointmentStartWhole.Value.Date);
        }

        [TestMethod]
        public void ExportAppointments_WritesTimesLocationDescriptionAndAttendees()
        {
            File.WriteAllText(Path.Combine(this.directory, "plan.ics"), Ics);
            var pst = new PstFile();
            var calendar = Folder(pst, Class.Appointment, "Calendar");
            PstImporter.ImportIcsFiles(calendar, this.directory);
            string output = Path.Combine(this.directory, "out");

            var result = PstExporter.ExportAppointmentsToIcs(calendar, output, false);

            Assert.AreEqual(2, result.ExportedCount);
            var planning = Calendar.Load(Path.Combine(output, "Planning.ics")).Events.Single();
            Assert.AreEqual("Planning", planning.Summary);
            Assert.AreEqual("Room 4", planning.Location);
            Assert.AreEqual(new DateTime(2025, 11, 22, 9, 30, 0), planning.Start.Value);
            Assert.IsTrue(planning.Start.IsUtc);
            Assert.AreEqual(new DateTime(2025, 11, 22, 10, 30, 0), planning.End.Value);
            Assert.IsTrue(planning.Description.Replace("\r\n", "\n").Contains("Agenda line 2"));
            Assert.IsTrue(planning.Attendees.Any(a => a.Email.EndsWith("paul@example.com", StringComparison.Ordinal)));
            Assert.IsTrue(planning.Attendees.Any(a => a.Email.EndsWith("quinn@example.com", StringComparison.Ordinal)));
            Assert.IsNotNull(planning.Organizer);

            var holiday = Calendar.Load(Path.Combine(output, "Holiday.ics")).Events.Single();
            Assert.IsTrue(holiday.Start.IsDateOnly);
            Assert.AreEqual(new DateTime(2025, 12, 25), holiday.Start.Value);
        }

        [TestMethod]
        public void ExportAppointments_ToASingleFile_HasAllEventsAndNoFileWhenThereAreNone()
        {
            File.WriteAllText(Path.Combine(this.directory, "plan.ics"), Ics);
            var pst = new PstFile();
            var calendar = Folder(pst, Class.Appointment, "Calendar");
            var empty = Folder(pst, Class.Appointment, "Empty");
            PstImporter.ImportIcsFiles(calendar, this.directory);
            string output = Path.Combine(this.directory, "single");

            PstExporter.ExportAppointmentsToIcs(calendar, output, true);
            var none = PstExporter.ExportAppointmentsToIcs(empty, Path.Combine(this.directory, "none"), true);

            Assert.AreEqual(2, Calendar.Load(Path.Combine(output, "Calendar.ics")).Events.Count);
            Assert.AreEqual(0, none.ExportedCount);
            Assert.AreEqual(0, Directory.GetFiles(Path.Combine(this.directory, "none")).Length);
        }

        // ------------------------------------------------------------------ contacts

        private const string Vcf =
            "BEGIN:VCARD\r\nVERSION:3.0\r\nFN:Ada Lovelace\r\nN:Lovelace;Ada;Augusta;Countess;\r\nORG:Analytical Engines\r\nTITLE:Programmer\r\n" +
            "EMAIL;TYPE=INTERNET:ada@example.com\r\nEMAIL;TYPE=INTERNET:ada.home@example.org\r\n" +
            "TEL;TYPE=WORK,VOICE:+44 20 7946 0000\r\nTEL;TYPE=CELL:+44 7700 900000\r\nTEL;TYPE=HOME,FAX:+44 20 7946 1111\r\n" +
            "ADR;TYPE=WORK:;;1 Engine Street;London;;N1 1AA;United Kingdom\r\nNOTE:First programmer\r\nURL:https://example.com/ada\r\nBDAY:1815-12-10\r\nEND:VCARD\r\n" +
            "BEGIN:VCARD\r\nVERSION:3.0\r\nFN:Charles Babbage\r\nN:Babbage;Charles;;;\r\nEMAIL:charles@example.com\r\nEND:VCARD\r\n";

        [TestMethod]
        public void ImportVcf_KeepsAddressesPhonesAndNotesOfEveryCard()
        {
            File.WriteAllText(Path.Combine(this.directory, "people.vcf"), Vcf);
            var pst = new PstFile();
            var contacts = Folder(pst, Class.Contact, "Contacts");

            var result = PstImporter.ImportVcfFiles(contacts, this.directory);

            Assert.AreEqual(2, result.ImportedCount);
            var ada = contacts.GetMapiContacts().Single(c => c.DisplayName == "Ada Lovelace");
            Assert.AreEqual("Ada", ada.GivenName);
            Assert.AreEqual("Lovelace", ada.Surname);
            Assert.AreEqual("Augusta", ada.MiddleName);
            Assert.AreEqual("Analytical Engines", ada.CompanyName);
            Assert.AreEqual("Programmer", ada.Title);
            Assert.AreEqual("ada@example.com", ada.Email1EmailAddress);
            Assert.AreEqual("ada.home@example.org", ada.Email2EmailAddress);
            Assert.AreEqual("+44 20 7946 0000", ada.BusinessTelephoneNumber);
            Assert.AreEqual("+44 7700 900000", ada.MobileTelephoneNumber);
            Assert.AreEqual("+44 20 7946 1111", ada.HomeFaxNumber);
            Assert.AreEqual("1 Engine Street", ada.WorkAddressStreet);
            Assert.AreEqual("London", ada.WorkAddressCity);
            Assert.AreEqual("N1 1AA", ada.WorkAddressPostalCode);
            Assert.AreEqual("United Kingdom", ada.WorkAddressCountry);
            Assert.AreEqual("First programmer", ada.Body);
            Assert.AreEqual("https://example.com/ada", ada.PersonalHomePage);
            Assert.AreEqual(new DateTime(1815, 12, 10), ada.Birthday.Value.Date);
        }

        [TestMethod]
        public void ExportContacts_WritesEmailPhoneAddressAndNote()
        {
            File.WriteAllText(Path.Combine(this.directory, "people.vcf"), Vcf);
            var pst = new PstFile();
            var contacts = Folder(pst, Class.Contact, "Contacts");
            PstImporter.ImportVcfFiles(contacts, this.directory);
            string output = Path.Combine(this.directory, "out");

            var result = PstExporter.ExportContactsToVcf(contacts, output);

            Assert.AreEqual(2, result.ExportedCount);
            var ada = VCard.Load(Path.Combine(output, "Ada Lovelace.vcf"));
            Assert.AreEqual("Ada Lovelace", ada.FormattedName);
            Assert.AreEqual("Lovelace", ada.Name.FamilyName);
            Assert.AreEqual("Analytical Engines", ada.Organization);
            Assert.AreEqual("Programmer", ada.Title);
            CollectionAssert.AreEquivalent(new[] { "ada@example.com", "ada.home@example.org" }, ada.Emails.Select(e => e.Address).ToArray());
            Assert.IsTrue(ada.PhoneNumbers.Any(p => p.Number == "+44 20 7946 0000" && p.Types.Contains(VCardPhoneType.Work)));
            Assert.IsTrue(ada.PhoneNumbers.Any(p => p.Number == "+44 7700 900000" && p.Types.Contains(VCardPhoneType.Cell)));
            Assert.IsTrue(ada.PhoneNumbers.Any(p => p.Number == "+44 20 7946 1111" && p.Types.Contains(VCardPhoneType.Fax)));
            Assert.AreEqual("1 Engine Street", ada.Addresses.Single().Street);
            Assert.AreEqual("London", ada.Addresses.Single().Locality);
            Assert.AreEqual("First programmer", ada.Note);
            Assert.AreEqual(new DateTime(1815, 12, 10), ada.Birthday.Value.Date);
        }

        [TestMethod]
        public void ImportVcf_ABrokenFile_DoesNotStopTheOtherFiles()
        {
            File.WriteAllText(Path.Combine(this.directory, "good.vcf"), Vcf);
            File.WriteAllBytes(Path.Combine(this.directory, "bad.vcf"), new byte[] { 0, 1, 2, 3 });
            var pst = new PstFile();
            var contacts = Folder(pst, Class.Contact, "Contacts");

            var result = PstImporter.ImportVcfFiles(contacts, this.directory);

            Assert.AreEqual(2, result.ImportedCount);
        }

        // ------------------------------------------------------------------ MSG to PST

        [TestMethod]
        public void MsgToPstMessage_ReturnsTheNewMessageOfTheFolder()
        {
            var pst = new PstFile();
            var inbox = Folder(pst, Class.Mail, "Inbox");
            AddMail(inbox, "old one", "x");
            inbox.Write();

            using (var stream = new MemoryStream())
            using (var msg = MsgMapiMessage.Create(stream))
            {
                msg.Subject = "the new one";
                msg.Body = "new body";
                msg.Save();

                var added = MailMessageConverter.MsgToPstMessage(msg, inbox);

                Assert.AreEqual("the new one", added.Subject);
                Assert.AreEqual("new body", added.Body);
            }

            Assert.AreEqual(2, inbox.GetMapiMessages().Count());
        }
    }
}
