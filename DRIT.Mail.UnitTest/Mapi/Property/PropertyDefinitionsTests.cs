namespace DRIT.Mail.Mapi.UnitTest.Property
{
    using DRIT.Mail.Mapi.Property;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PropertyDefinitionsTests
    {
        [TestMethod]
        public void Test_Add()
        {
            var definitions = new PropertyDefinitions();

            var pidNameDefinition = new PropertyDefinition() { CanonicalName = "PidNameAuthor", PropertyName = "Author"};
            var pidLidDefinition = new PropertyDefinition() { CanonicalName = "PidLidReminderTimeDate", PropertySetDefinition = new PropertySetDefinitions().GetByIdentifier(PropertySetIdentifier.Common), PropertyLongID = 0x00008505 };
            var pidTagDefinition = new PropertyDefinition() { CanonicalName = "PidTagAlternateRecipientAllowed", PropertyID = 0x0002 };

            definitions.Add(pidNameDefinition);
            definitions.Add(pidLidDefinition);
            definitions.Add(pidTagDefinition);

            Assert.AreEqual(pidNameDefinition, definitions.ByCanonicalName["PidNameAuthor"]);
            Assert.AreEqual(pidLidDefinition, definitions.ByCanonicalName["PidLidReminderTimeDate"]);
            Assert.AreEqual(pidTagDefinition, definitions.ByCanonicalName["PidTagAlternateRecipientAllowed"]);

            Assert.AreEqual(pidNameDefinition, definitions.ByName["Author"]);
            Assert.AreEqual(pidLidDefinition, definitions.ByName["ReminderTimeDate"]);
            Assert.AreEqual(pidTagDefinition, definitions.ByName["AlternateRecipientAllowed"]);
        }

        [TestMethod]
        public void FitsInFourBytes()
        {
            Assert.IsFalse(PropertyTypeDefinitions.Get(PropertyType.PtypMultipleInteger32).FitsInFourBytes);
        }
    }
}
