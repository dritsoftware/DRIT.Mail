namespace DRIT.Mail.Pst.UnitTest.Folders
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     An appointment, contact, task or e-mail that was added to a folder and never saved is not written as an empty
    ///     message: it is dropped when the file is written, and the items that were saved stay.
    /// </summary>
    [TestClass]
    public class UnsavedItemTests
    {
        [TestMethod]
        public void Appointments_AddedAndNotSaved_AreNotWritten()
        {
            var stream = new MemoryStream();
            using (var file = new PstFile(stream))
            {
                var calendar = file.Folders.Top.AddSubFolder(Class.Appointment, "Calendar");
                for (int i = 0; i < 3; i++)
                {
                    var saved = calendar.AddAppointment();
                    saved.Subject = "saved " + i;
                    saved.Start = new DateTime(2020, 1, 1, 9, 0, 0).AddDays(i);
                    saved.End = new DateTime(2020, 1, 1, 10, 0, 0).AddDays(i);
                    saved.Save();
                    calendar.AddAppointment().Subject = "forgotten " + i;
                }

                file.Write();
                Assert.AreEqual(3, calendar.Folder.ContentCount.GetValueOrDefault(), "the counter of the folder counts the saved items only");
            }

            using (var file = new PstFile(new MemoryStream(stream.ToArray())))
            {
                var calendar = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Calendar");
                var subjects = calendar.GetMapiMessages().Select(m => m.Subject).OrderBy(x => x).ToArray();
                CollectionAssert.AreEqual(new[] { "saved 0", "saved 1", "saved 2" }, subjects);
                Assert.AreEqual(0, file.Validate().Issues.Count, "no empty message is left in the file");
                Assert.AreEqual(3, calendar.ContentsTable.GetMessages().Count());
            }
        }

        [TestMethod]
        public void ContactsTasksAndEmails_AddedAndNotSaved_AreNotWritten()
        {
            var stream = new MemoryStream();
            using (var file = new PstFile(stream))
            {
                file.Folders.Top.AddSubFolder(Class.Contact, "Contacts").AddContact();
                file.Folders.Top.AddSubFolder(Class.Task, "Tasks").AddTask();
                file.Folders.Top.AddSubFolder(Class.Mail, "Mail").AddEmailMessage();
                file.Write();
            }

            using (var file = new PstFile(new MemoryStream(stream.ToArray())))
            {
                foreach (var name in new[] { "Contacts", "Tasks", "Mail" })
                {
                    Assert.AreEqual(0, file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == name).GetMapiMessages().Count(), name);
                }

                Assert.AreEqual(0, file.Validate().Issues.Count);
            }
        }

        [TestMethod]
        public void Appointment_SavedAfterAnEarlierWrite_IsStillWrittenOnce()
        {
            var stream = new MemoryStream();
            using (var file = new PstFile(stream))
            {
                var calendar = file.Folders.Top.AddSubFolder(Class.Appointment, "Calendar");
                var appointment = calendar.AddAppointment();
                appointment.Subject = "late";
                appointment.Save();
                file.Write();
                file.Write();
            }

            using (var file = new PstFile(new MemoryStream(stream.ToArray())))
            {
                var subjects = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Calendar").GetMapiMessages().Select(m => m.Subject).ToArray();
                CollectionAssert.AreEqual(new[] { "late" }, subjects);
            }
        }
    }
}
