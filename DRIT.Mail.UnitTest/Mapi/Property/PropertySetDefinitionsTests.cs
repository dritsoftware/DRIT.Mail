namespace DRIT.Mail.Mapi.UnitTest.Property
{
    using System;

    using DRIT.Mail.Mapi.Property;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PropertySetDefinitionsTests
    {
        [TestMethod]
        public void Test()
        {
            var definitions = new PropertySetDefinitions();

            Assert.AreEqual(PropertySetIdentifier.Common, definitions.GetByGuid(new Guid("00062008-0000-0000-C000-000000000046")).PropertySetIdentifier);
            Assert.AreEqual(PropertySetIdentifier.Common, definitions.GetByName("PSETID_Common").PropertySetIdentifier);
        }
    }
}
