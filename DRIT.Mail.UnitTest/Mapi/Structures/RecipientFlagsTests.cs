namespace DRIT.Mail.Mapi.UnitTest.Structures
{
    using DRIT.Mail.Mapi.Structures;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class RecipientFlagsTests
    {
        [TestMethod]
        public void Test()
        {
            var flags = new RecipientFlags(0);

            flags.DifferentTransportResponsibleForDelivery = true;
            Assert.IsTrue(flags.DifferentTransportResponsibleForDelivery);

            Assert.IsFalse(flags.IsAddressTypeIncluded);
            flags.IsAddressTypeIncluded = true;
            Assert.IsTrue(flags.IsAddressTypeIncluded);

            Assert.IsFalse(flags.IsDisplayNameIncluded);
            flags.IsDisplayNameIncluded = true;
            Assert.IsTrue(flags.IsDisplayNameIncluded);

            flags.IsAddressTypeIncluded = false;
            Assert.IsFalse(flags.IsAddressTypeIncluded);
            Assert.IsTrue(flags.IsDisplayNameIncluded);
        }
    }
}
