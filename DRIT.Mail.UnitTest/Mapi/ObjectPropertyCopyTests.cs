namespace DRIT.Mail.UnitTest.Mapi
{
    using System.Linq;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Property;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Copying the properties of an item: an object property is a storage (the embedded message of an attachment),
    ///     not a value that can be written as a stream.
    /// </summary>
    [TestClass]
    public class ObjectPropertyCopyTests
    {
        [TestMethod]
        public void From_DoesNotCopyAnObjectProperty_ButCopiesTheOthers()
        {
            var source = new StubMapiPropertyReaderWriter();
            source.SetValue(0x3701, PropertyType.PtypObject, new byte[] { 1, 2, 3, 4 });
            source.SetString(0x3707, "name");

            var target = new StubMapiPropertyReaderWriter();
            target.From(source);

            var ids = target.GetPropertyIds().ToList();
            CollectionAssert.DoesNotContain(ids, (ushort)0x3701);
            CollectionAssert.Contains(ids, (ushort)0x3707);
        }
    }
}
