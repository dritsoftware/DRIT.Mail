namespace DRIT.Mail.Mapi.UnitTest.Property
{
    using System;

    using DRIT.Mail.Mapi.Property;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PropertyDefinitionTests
    {
        [TestMethod]
        public void GetSystemType()
        {
            Assert.AreEqual(typeof(short), PropertyDefinition.GetSystemType(PropertyType.PtypInteger16));
            Assert.AreEqual(typeof(object), PropertyDefinition.GetSystemType((PropertyType)10000));
        }

        [TestMethod]
        public void GetName()
        {
            var pidNameDefinition = new PropertyDefinition() { CanonicalName = "PidNameAuthor" };
            Assert.AreEqual("Author", pidNameDefinition.GetName());

            var pidLidDefinition = new PropertyDefinition() { CanonicalName = "PidLidReminderTimeDate" };
            Assert.AreEqual("ReminderTimeDate", pidLidDefinition.GetName());

            var pidTagDefinition = new PropertyDefinition() { CanonicalName = "PidTagAlternateRecipientAllowed" };
            Assert.AreEqual("AlternateRecipientAllowed", pidTagDefinition.GetName());
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void GetName_invalid()
        {
            var definition = new PropertyDefinition() { CanonicalName = "Test" };
            definition.GetName();
        }
    }
}
