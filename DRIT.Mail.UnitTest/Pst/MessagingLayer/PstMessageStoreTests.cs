namespace DRIT.Mail.Pst.UnitTest.MessagingLayer
{
    using System.IO;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PstMessageStoreTests
    {
        private static PstMessageStore CreateStore(MemoryStream stream)
        {
            var file = PstFile.CreateBlank(stream);
            return PstMessageStore.Create(file);
        }

        [TestMethod]
        public void Create_SetsValidFolderMaskToZero()
        {
            using (var stream = new MemoryStream())
            {
                var store = CreateStore(stream);
                Assert.AreEqual(0, store.ValidFolderMask);
            }
        }

        [TestMethod]
        public void Create_SetsPstPasswordToZero()
        {
            using (var stream = new MemoryStream())
            {
                var store = CreateStore(stream);
                Assert.AreEqual(0, store.PstPassword);
            }
        }

        [TestMethod]
        public void Create_SetsPstBestBodyProptagToZero()
        {
            using (var stream = new MemoryStream())
            {
                var store = CreateStore(stream);
                Assert.AreEqual(0, store.PstBestBodyProptag);
            }
        }

        [TestMethod]
        public void IpmInboxEntryId_RoundTrip_ReturnsSetValue()
        {
            using (var stream = new MemoryStream())
            {
                var store = CreateStore(stream);
                var expected = new byte[] { 0x01, 0x02, 0x03, 0x04 };

                store.IpmInboxEntryId = expected;
                store.Write();

                CollectionAssert.AreEqual(expected, store.IpmInboxEntryId);
            }
        }

        [TestMethod]
        public void IpmOutboxEntryId_RoundTrip_ReturnsSetValue()
        {
            using (var stream = new MemoryStream())
            {
                var store = CreateStore(stream);
                var expected = new byte[] { 0x05, 0x06, 0x07, 0x08 };

                store.IpmOutboxEntryId = expected;
                store.Write();

                CollectionAssert.AreEqual(expected, store.IpmOutboxEntryId);
            }
        }

        [TestMethod]
        public void IpmSentMailEntryId_RoundTrip_ReturnsSetValue()
        {
            using (var stream = new MemoryStream())
            {
                var store = CreateStore(stream);
                var expected = new byte[] { 0x09, 0x0A, 0x0B, 0x0C };

                store.IpmSentMailEntryId = expected;
                store.Write();

                CollectionAssert.AreEqual(expected, store.IpmSentMailEntryId);
            }
        }
    }
}
