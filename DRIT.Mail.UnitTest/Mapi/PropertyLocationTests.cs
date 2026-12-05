namespace DRIT.Mail.Mapi.UnitTest
{
    using System;
    using System.Linq;
    using System.Reflection;

    using DRIT.Mail.Mapi.Property;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Where the accessors store their properties: the property set and the number of a named property, the number
    ///     of a tag, and the type. The values are those of the files of Outlook (the name map of a file says which set and
    ///     number a message has) and of MS-OXPROPS.
    /// </summary>
    [TestClass]
    public class PropertyLocationTests
    {
        private const string Appointment = "00062002-0000-0000-c000-000000000046";

        private const string Common = "00062008-0000-0000-c000-000000000046";

        private static object NewItem(string className)
        {
            var type = typeof(MapiMessage).Assembly.GetType("DRIT.Mail.Mapi." + className, true);
            if (type.GetConstructor(Type.EmptyTypes) != null)
            {
                return Activator.CreateInstance(type);
            }

            var stub = new StubMapiPropertyReaderWriter();
            var constructor = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Single(c => c.GetParameters().Length == 2 && c.GetParameters()[0].ParameterType == typeof(IMapiPropertyReader));
            return constructor.Invoke(new object[] { stub, stub });
        }

        private static object SampleValue(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            if (type == typeof(bool)) return true;
            if (type == typeof(int)) return 7;
            if (type == typeof(DateTime)) return new DateTime(2021, 3, 4, 5, 6, 7, DateTimeKind.Utc);
            if (type == typeof(byte[])) return new byte[] { 1, 2, 3 };
            if (type == typeof(string)) return "text";
            if (type.IsEnum) return Enum.GetValues(type).GetValue(0);
            throw new NotSupportedException(type.Name);
        }

        private static AbstractMapiPropertyReaderWriter Set(string className, string property)
        {
            var item = NewItem(className);
            var info = item.GetType().GetProperty(property);
            info.SetValue(item, SampleValue(info.PropertyType), null);
            return (AbstractMapiPropertyReaderWriter)((AbstractReadOnlyMapiItem)item).MapiPropertyReader;
        }

        private static void AssertNamedProperty(string className, string property, string propertySet, int number, ushort type)
        {
            var writer = Set(className, property);
            var map = writer.NamePropertyLookupMap.PropertyLongIdToPropertyIdMap.Forward;
            var stored = map.Keys
                .Where(k => k.PropertySetIdentifierGuid == new Guid(propertySet) && k.PropertyLongId == number)
                .Select(k => map[k])
                .ToArray();

            Assert.AreEqual(1, stored.Length, className + "." + property + " must be property 0x" + number.ToString("X4") + " of the set " + propertySet);
            Assert.AreEqual(type, (ushort)writer.GetPropertyType(stored[0]), "type of " + className + "." + property);
        }

        [DataTestMethod]
        [DataRow("MapiExceptionEmbeddedMessage", "AppointmentStartWhole", Appointment, 0x820D, (ushort)0x0040)]
        [DataRow("MapiExceptionEmbeddedMessage", "AppointmentEndWhole", Appointment, 0x820E, (ushort)0x0040)]
        [DataRow("MapiExceptionEmbeddedMessage", "FInvited", Appointment, 0x8229, (ushort)0x000B)]
        [DataRow("MapiExceptionEmbeddedMessage", "ExceptionReplaceTime", Appointment, 0x8228, (ushort)0x0040)]
        [DataRow("MapiExceptionEmbeddedMessage", "FExceptionalBody", Appointment, 0x8206, (ushort)0x000B)]
        [DataRow("MapiMeetingCancellation", "BusyStatus", Appointment, 0x8205, (ushort)0x0003)]
        [DataRow("MapiMeetingCancellation", "ResponseStatus", Appointment, 0x8218, (ushort)0x0003)]
        [DataRow("MapiMeetingCancellation", "IntendedBusyStatus", Appointment, 0x8224, (ushort)0x0003)]
        [DataRow("MapiMeetingRequest", "ChangeHighlight", Appointment, 0x8204, (ushort)0x0003)]
        [DataRow("MapiMeetingRequest", "IntendedBusyStatus", Appointment, 0x8224, (ushort)0x0003)]
        [DataRow("MapiMeetingRequest", "ForwardInstance", Appointment, 0x820A, (ushort)0x000B)]
        [DataRow("MapiMeetingResponse", "AppointmentCounterProposal", Appointment, 0x8257, (ushort)0x000B)]
        [DataRow("MapiMeetingResponse", "AppointmentProposedDuration", Appointment, 0x8256, (ushort)0x0003)]
        [DataRow("MapiMeetingResponse", "AppointmentProposedStartWhole", Appointment, 0x8250, (ushort)0x0040)]
        [DataRow("MapiMeetingResponse", "AppointmentProposedEndWhole", Appointment, 0x8251, (ushort)0x0040)]
        [DataRow("MapiMeetingResponse", "PromptSendUpdate", Common, 0x8045, (ushort)0x000B)]
        [DataRow("MapiMeetingForwardNotification", "PromptSendUpdate", Common, 0x8045, (ushort)0x000B)]
        [DataRow("MapiTask", "TaskMode", Common, 0x8518, (ushort)0x0003)]
        [DataRow("MapiTask", "TaskGlobalId", Common, 0x8519, (ushort)0x0102)]
        [DataRow("MapiTask", "CommonStart", Common, 0x8516, (ushort)0x0040)]
        [DataRow("MapiTask", "CommonEnd", Common, 0x8517, (ushort)0x0040)]
        [DataRow("MapiMessage", "CommonStart", Common, 0x8516, (ushort)0x0040)]
        [DataRow("MapiMessage", "CommonEnd", Common, 0x8517, (ushort)0x0040)]
        [DataRow("MapiAppointment", "ClipStart", Appointment, 0x8235, (ushort)0x0040)]
        [DataRow("MapiAppointment", "ClipEnd", Appointment, 0x8236, (ushort)0x0040)]
        [DataRow("MapiReminder", "ReminderType", Common, 0x851D, (ushort)0x0003)]
        public void NamedProperty_IsStoredInThePropertySetAndWithTheNumberOfOutlook(string className, string property, string propertySet, int number, ushort type)
        {
            AssertNamedProperty(className, property, propertySet, number, type);
        }

        [DataTestMethod]
        [DataRow("MapiExceptionAttachment", "AttachmentFlags", 0x7FFD, (ushort)0x0003)]
        [DataRow("MapiAddressBook", "PostOfficeBox", 0x3A2B, (ushort)0x001F)]
        public void Tag_IsStoredWithTheNumberAndTypeOfOutlook(string className, string property, int tag, ushort type)
        {
            var writer = Set(className, property);

            Assert.IsTrue(writer.IsPropertyIdSet((ushort)tag), className + "." + property + " must be tag 0x" + tag.ToString("X4"));
            Assert.AreEqual(type, (ushort)writer.GetPropertyType((ushort)tag));
        }

        [TestMethod]
        public void ClipStartAndClipEnd_AreTwoProperties()
        {
            var appointment = new MapiAppointment();
            appointment.ClipStart = new DateTime(2021, 1, 1, 9, 0, 0, DateTimeKind.Utc);
            appointment.ClipEnd = new DateTime(2021, 1, 1, 10, 0, 0, DateTimeKind.Utc);

            Assert.AreEqual(new DateTime(2021, 1, 1, 9, 0, 0, DateTimeKind.Utc), appointment.ClipStart);
            Assert.AreEqual(new DateTime(2021, 1, 1, 10, 0, 0, DateTimeKind.Utc), appointment.ClipEnd);
        }

        [TestMethod]
        public void TagConstants_HaveTheIdentifiersOfTheSpecification()
        {
            Assert.AreEqual(0x0E0C, (int)Constants.PidTagCorrelate);
            Assert.AreEqual(0x0E0D, (int)Constants.PidTagCorrelateMtsid);
            Assert.AreEqual(0x0028, (int)Constants.PidTagProofOfSubmissionRequested);
            Assert.AreEqual(0x3006, (int)Constants.PidTagProviderDisplay);
        }

        [TestMethod]
        public void MultipleStringAccessor_OfAPropertyThatOutlookStoresAsOneString_ReadsAListOfOne()
        {
            var stub = new StubMapiPropertyReaderWriter();
            var book = new MapiAddressBook(stub, stub);
            var writer = (AbstractMapiPropertyReaderWriter)book.MapiPropertyReader;
            writer.SetValue(0x3A1B, PropertyType.PtypString, System.Text.Encoding.Unicode.GetBytes("+36 1 555 0100"));

            CollectionAssert.AreEqual(new[] { "+36 1 555 0100" }, book.Business2TelephoneNumbers);
        }

        [TestMethod]
        public void MultipleStringAccessor_OfAListStoredAsAList_StillReadsTheList()
        {
            var stub = new StubMapiPropertyReaderWriter();
            var book = new MapiAddressBook(stub, stub);
            book.Business2TelephoneNumbers = new[] { "a", "b" };

            CollectionAssert.AreEqual(new[] { "a", "b" }, book.Business2TelephoneNumbers);
        }

        [TestMethod]
        public void NativeBody_IsTheNativeBodyPropertyAndNotTheBodyText()
        {
            var message = new MapiMessage();
            message.Body = "the body text";

            message.NativeBody = 3;

            Assert.AreEqual("the body text", message.Body);
            Assert.AreEqual(3, message.NativeBody);

            var writer = (AbstractMapiPropertyReaderWriter)message.MapiPropertyReader;
            Assert.AreEqual(PropertyType.PtypInteger32, writer.GetPropertyType(0x1016), "PidTagNativeBody is a 32-bit integer");
            Assert.AreEqual(PropertyType.PtypString, writer.GetPropertyType(0x1000), "PidTagBody is still the text");
        }

        [TestMethod]
        public void Body_SetAfterTheNativeBody_LeavesTheNativeBody()
        {
            var message = new MapiMessage();
            message.NativeBody = 2;

            message.Body = "text";

            Assert.AreEqual(2, message.NativeBody);
            Assert.AreEqual("text", message.Body);
        }
    }
}
