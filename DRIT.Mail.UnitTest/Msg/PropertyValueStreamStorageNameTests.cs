namespace DRIT.Mail.Msg.UnitTest
{
    using DRIT.Mail.Mapi.Property;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PropertyValueStreamStorageNameTests
    {
        [TestMethod]
        public void Name()
        {
            var storageName = new StreamName();
            storageName.PropertyIdentifier = Constants.PidTagCreationTime;
            storageName.PropertyType = PropertyType.PtypTime;

            Assert.AreEqual("__substg1.0_30070040", storageName.Name);
        }

        [TestMethod]
        public void PropertyValueStreamStorageName_Create()
        {
            var storageName = StreamName.Parse("__substg1.0_30070040");
            Assert.AreEqual(Constants.PidTagCreationTime, storageName.PropertyIdentifier);
            Assert.AreEqual(PropertyType.PtypTime, storageName.PropertyType);
        }
    }
}
