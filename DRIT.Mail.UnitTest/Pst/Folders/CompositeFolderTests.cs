using System;
using System.Linq;

namespace DRIT.Mail.Pst.UnitTest.Folders
{
    using System.IO;

    using DRIT.Mail.Mapi.API;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Pst.PhysicalLayout;

    [TestClass]
    public class CompositeFolderTests
    {
        [TestMethod]
        public void AddAppointment()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);
                
                var expectedCalendarFolder = file.Folders.Top.AddSubFolder(Class.Appointment, "Calendar");

                var expectedAppointment = expectedCalendarFolder.AddAppointment();

                expectedAppointment.Subject = "TestAppointment";
                expectedAppointment.Start = new DateTime(2010, 1, 2, 12, 0, 0);
                expectedAppointment.End = new DateTime(2010, 1, 2, 13, 0, 0);

                expectedAppointment.Save();

                expectedCalendarFolder.Write();
                var actualCalendarFolder = file.Folders.GetFolderByDisplayName("Calendar");

                var actualAppointment = actualCalendarFolder.GetMapiAppointments().First();

                var firstContentRow = expectedCalendarFolder.ContentsTable.GetMessages().First();
                Assert.AreEqual("TestAppointment", firstContentRow.Subject.Substring(2, firstContentRow.Subject.Length - 2));
                Assert.AreEqual("TestAppointment", actualAppointment.Subject);
            }
        }

        [TestMethod]
        public void AddContact()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);
                
                var expectedContactFolder = file.Folders.Top.AddSubFolder(Class.Contact, "Contacts");

                var expectedContact = expectedContactFolder.AddContact();

                expectedContact.HomeAddress.City = "TestHomeAddressCity";
                expectedContact.HomeAddress.Country = "TestHomeAddressCountry";
                expectedContact.HomeAddress.PostalCode = "TestHomeAddressPostalCode";

                expectedContact.Save();

                expectedContactFolder.Write();
                var actualContactsFolder = file.Folders.GetFolderByDisplayName("Contacts");

                var actualContact = actualContactsFolder.GetMapiContacts().First();

                //Assert.AreEqual("TestAppointment", expectedContactFolder.ContentsTable.GetMessages().First().Subject);
                Assert.AreEqual("TestHomeAddressCity", actualContact.HomeAddressCity);
            }
        }

        [TestMethod]
        public void AddEmailMessage()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);
                
                var topFolder = file.Folders.GetFolderByDisplayName("Top of Personal Folders");

                var expectedEmailFolder = topFolder.AddSubFolder(Class.Mail, "Inbox");

                var expectedEmail = expectedEmailFolder.AddEmailMessage();

                expectedEmail.Subject = "TestSubject";
                
                expectedEmail.Save();

                expectedEmailFolder.Write();
                var actualEmailFolder = file.Folders.GetFolderByDisplayName("Inbox");

                var actualEmail = actualEmailFolder.GetMapiEmailMessages().First();

                var firstContentRow = expectedEmailFolder.ContentsTable.GetMessages().First();
                Assert.AreEqual("TestSubject", firstContentRow.Subject.Substring(2, firstContentRow.Subject.Length - 2));
                Assert.AreEqual("TestSubject", actualEmail.Subject);
            }
        }

        [TestMethod]
        public void AddTask()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);
               
                var topFolder = file.Folders.GetFolderByDisplayName("Top of Personal Folders");

                var expectedTaskFolder = topFolder.AddSubFolder(Class.Task, "Tasks");

                var expectedTask = expectedTaskFolder.AddTask();

                expectedTask.Subject = "TestTask";
                expectedTask.DueDate = new DateTime(2010, 1, 2, 12, 0, 0);
               

                expectedTask.Save();

                expectedTaskFolder.Write();
                var actualTaskFolder = file.Folders.GetFolderByDisplayName("Tasks");

                var actualTask = actualTaskFolder.GetMapiTasks().First();
                var firstContentRow = expectedTaskFolder.ContentsTable.GetMessages().First();
                Assert.AreEqual("TestTask", firstContentRow.Subject.Substring(2, firstContentRow.Subject.Length - 2));
                Assert.AreEqual("TestTask", actualTask.Subject);
            }
        }
    }
}
