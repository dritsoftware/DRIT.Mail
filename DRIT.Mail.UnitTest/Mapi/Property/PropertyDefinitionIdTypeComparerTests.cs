namespace DRIT.Mail.Mapi.UnitTest.Property
{
    using DRIT.Mail.Mapi.Property;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PropertyDefinitionIdTypeComparerTests
    {
        [TestMethod]
        public void Equals()
        {
            var comparer = new PropertyDefinitionIdTypeEqualityComparer();

            var definition1 = new PropertyDefinition();
            definition1.PropertyID = 0x3002;
            definition1.DataType = new PropertyTypeDefinition(PropertyType.PtypString, PropertySize.Variable);

            var definition2 = new PropertyDefinition();
            definition2.PropertyID = 0x3002;
            definition2.DataType = new PropertyTypeDefinition(PropertyType.PtypString, PropertySize.Variable);

            Assert.IsTrue(comparer.Equals(null, null));
            Assert.IsFalse(comparer.Equals(definition1, null));
            Assert.IsFalse(comparer.Equals(null, definition2));
            Assert.IsTrue(comparer.Equals(definition1, definition2));

            definition2.PropertyID = 0x3003;
            Assert.IsFalse(comparer.Equals(definition1, definition2));
            definition1.PropertyID = 0x3002;

            definition2.DataType.PropertyType = PropertyType.PtypBinary;
            Assert.IsFalse(comparer.Equals(definition1, definition2));

        }
    }
}
