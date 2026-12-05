namespace DRIT.Mail.Pst.UnitTest.API
{
    using System;
    using System.Linq;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ClassConverterTests
    {
        private static readonly Class[] MessageClasses = Enum.GetValues(typeof(Class)).Cast<Class>().Where(c => c != Class.ContactRecipientCache).ToArray();

        [TestMethod]
        public void EveryClassOfAMessage_ConvertsToANameAndBack()
        {
            foreach (var @class in MessageClasses)
            {
                var name = ClassConverter.ConvertToClass(@class);

                Assert.IsFalse(string.IsNullOrEmpty(name), @class.ToString());
                Assert.AreEqual(@class, ClassConverter.ConvertFromClass(name), name);
            }
        }

        [TestMethod]
        public void EveryClassOfAMessage_CanBeSetOnAMessage()
        {
            foreach (var @class in MessageClasses)
            {
                var stub = new StubMapiPropertyReaderWriter();
                var message = new Message(new MapiMessage(stub, stub));

                message.Class = @class;

                Assert.AreEqual(@class, message.Class);
            }
        }

        [TestMethod]
        public void EveryClassOfAFolder_ConvertsToANameAndBack()
        {
            foreach (var @class in new[] { Class.Appointment, Class.Contact, Class.Mail, Class.Journal, Class.Task, Class.Note, Class.ContactRecipientCache })
            {
                var name = ClassConverter.ConvertToContainerClass(@class);

                Assert.IsTrue(name.StartsWith("IPF."), name);
                Assert.AreEqual(@class, ClassConverter.ConvertFromContainerClass(name), name);
            }
        }

        [DataTestMethod]
        [DataRow("IPM.Note.SMIME.MultipartSigned", Class.Mail)]
        [DataRow("ipm.note", Class.Mail)]
        [DataRow("IPM.Appointment.Occurrence", Class.Appointment)]
        [DataRow("IPM.Schedule.Meeting.Request", Class.MeetingRequest)]
        [DataRow("IPM.Schedule.Meeting.Request.Foo", Class.MeetingRequest)]
        [DataRow("IPM.Schedule.Meeting.Resp.Pos", Class.MeetingResponsePositive)]
        [DataRow("IPM.Schedule.Meeting.Canceled", Class.MeetingCancellation)]
        [DataRow("IPM.TaskRequest.Update", Class.TaskRequestUpdate)]
        [DataRow("IPM.TaskRequest", Class.TaskRequest)]
        [DataRow("IPM.Task", Class.Task)]
        [DataRow("IPM.Activity", Class.Journal)]
        [DataRow("IPM.StickyNote", Class.Note)]
        [DataRow("REPORT.IPM.Note.DR", Class.Report)]
        public void MessageClassOfAMessage_IsTheClassWithTheLongestNameItBeginsWith(string messageClass, Class expected)
        {
            Assert.AreEqual(expected, ClassConverter.ConvertFromClass(messageClass));
        }

        [DataTestMethod]
        [DataRow("IPM.Notes")]
        [DataRow("IPM.Schedule.Meeting.Notification.Forward")]
        [DataRow("Custom.Class")]
        [DataRow("")]
        public void MessageClassThatIsNoClass_IsNull(string messageClass)
        {
            Assert.IsNull(ClassConverter.ConvertFromClass(messageClass));
        }

        [TestMethod]
        public void ClassThatBelongsToFoldersOnly_IsRefusedAsAMessageClass()
        {
            Assert.ThrowsException<ArgumentException>(() => ClassConverter.ConvertToClass(Class.ContactRecipientCache));
        }

        [TestMethod]
        public void ClassThatBelongsToMessagesOnly_IsRefusedAsAFolderClass()
        {
            Assert.ThrowsException<ArgumentException>(() => ClassConverter.ConvertToContainerClass(Class.MeetingRequest));
        }

        [TestMethod]
        public void NullClass_ConvertsToNull()
        {
            Assert.IsNull(ClassConverter.ConvertToClass(null));
            Assert.IsNull(ClassConverter.ConvertToContainerClass(null));
        }
    }
}
