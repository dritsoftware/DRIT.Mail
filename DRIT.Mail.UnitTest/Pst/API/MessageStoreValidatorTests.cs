namespace DRIT.Mail.Pst.UnitTest.API
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MessageStoreValidatorTests
    {
        private static MessageStore CreateMessageStore(MemoryStream stream)
        {
            var file = PstFile.CreateBlank(stream);
            var pstMessageStore = PstMessageStore.Create(file);
            return new MessageStore(pstMessageStore);
        }

        [TestMethod]
        public void Constructor_StoresMessageStore()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);

                var validator = new MessageStoreValidator(messageStore);

                Assert.IsNotNull(validator);
            }
        }

        [TestMethod]
        public void GetValidationErrors_ValidStore_ReturnsNoErrors()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);
                messageStore.RecordKey = Guid.NewGuid();
                messageStore.RootMailboxFolderNid = 0x8022;
                var validator = new MessageStoreValidator(messageStore);

                var errors = validator.GetValidationErrors().ToList();

                Assert.AreEqual(0, errors.Count);
            }
        }

        [TestMethod]
        public void GetValidationErrors_MissingIpmSubTreeEntryId_ReturnsError()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);
                var validator = new MessageStoreValidator(messageStore);

                var errors = validator.GetValidationErrors().ToList();

                Assert.AreEqual(1, errors.Count);
                Assert.AreEqual("PR_IPM_SUBTREE_ENTRYID", errors[0]);
            }
        }
    }
}
