using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DRIT.Mail.Mapi.Property;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Mapi.UnitTest.Property
{
    [TestClass]
    public class ReflectionPropertyDefinitionsTests
    {
        [TestMethod]
        public void Construct()
        {
            var propertyDefinitions = new ReflectionPropertyDefinitions();
        }

        [DataTestMethod]
        [DataRow("PidLidPromptSendUpdate", "Common")] // 0x8045 is also a property of the address set
        [DataRow("PidLidWorkAddressStreet", "Address")]
        [DataRow("PidLidIsRecurring", "Meeting")] // 0x5 is also a number of the calendar assistant set
        [DataRow("PidLidGlobalObjectId", "Meeting")] // below 0x8000
        [DataRow("PidLidAppointmentSubType", "Appointment")]
        [DataRow("PidLidTaskStatus", "Task")]
        [DataRow("PidLidCommonStart", "Common")] // 0x8516 is also a number of the messaging set
        [DataRow("PidLidReminderSet", "Common")]
        public void GetPropertySetIdentifier_OfAKnownProperty_IsTheSetOfTheRealFiles(string name, string expected)
        {
            Assert.AreEqual(expected, ReflectionPropertyDefinitions.GetPropertySetIdentifier(name).ToString());
        }

        [TestMethod]
        public void GetPropertySetIdentifier_OfAPropertyThatIsNotKnown_IsNullAndNotAGuess()
        {
            // The set of a property that is not in the table is not worked out from its number.
            Assert.IsNull(ReflectionPropertyDefinitions.GetPropertySetIdentifier("PidLidNotAProperty"));
        }

        [TestMethod]
        public void TheTable_AgreesWithTheSetsThatTheAccessorsUse()
        {
            // The library's own accessors read and write these properties in the set that they name: the table agrees.
            Assert.AreEqual("Appointment", ReflectionPropertyDefinitions.GetPropertySetIdentifier(nameof(Constants.PidLidAppointmentStartWhole)).ToString());
            Assert.AreEqual("Appointment", ReflectionPropertyDefinitions.GetPropertySetIdentifier(nameof(Constants.PidLidClipEnd)).ToString());
            Assert.AreEqual("Address", ReflectionPropertyDefinitions.GetPropertySetIdentifier(nameof(Constants.PidLidEmail1EmailAddress)).ToString());
        }
    }
}
