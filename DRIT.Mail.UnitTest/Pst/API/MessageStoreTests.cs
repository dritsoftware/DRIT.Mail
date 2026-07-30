namespace DRIT.Mail.Pst.UnitTest.API
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MessageStoreTests
    {
        private static MessageStore CreateMessageStore(MemoryStream stream)
        {
            var file = PstFile.CreateBlank(stream);
            var pstMessageStore = PstMessageStore.Create(file);
            return new MessageStore(pstMessageStore);
        }

        [TestMethod]
        public void SubTreeEntryId_WhenIpmSubTreeEntryIdIsNull_ReturnsNull()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);

                Assert.IsNull(messageStore.SubTreeEntryId);
            }
        }

        [TestMethod]
        public void SubTreeEntryId_WhenSet_ReturnsCorrectNid()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);
                messageStore.RecordKey = Guid.NewGuid();
                messageStore.RootMailboxFolderNid = 0x8022;

                var subTreeEntryId = messageStore.SubTreeEntryId;

                Assert.IsNotNull(subTreeEntryId);
                Assert.AreEqual(0x8022U, (uint)subTreeEntryId.Nid);
            }
        }

        [TestMethod]
        public void From_SetsUpMessageStoreCorrectly()
        {
            using (var stream1 = new MemoryStream())
            using (var stream2 = new MemoryStream())
            {
                var pstStore1 = PstMessageStore.Create(new PstFile(stream1));
                var pstStore2 = PstMessageStore.Create(new PstFile(stream2));

                var sourceStore = new MessageStore(pstStore2);
                sourceStore.DisplayName = "TestStore";

                var result = MessageStore.From(pstStore1, pstStore2);

                Assert.IsNotNull(result);
                Assert.AreEqual("TestStore", result.DisplayName);
            }
        }

        [TestMethod]
        public void RootMailboxFolderNid_Get_ReturnsNidFromEntryId()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);
                messageStore.RecordKey = Guid.NewGuid();
                messageStore.RootMailboxFolderNid = 0x8022;

                Assert.AreEqual(0x8022U, (uint)messageStore.RootMailboxFolderNid);
            }
        }

        [TestMethod]
        public void SearchFolderNid_Get_ReturnsNidFromEntryId()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);
                messageStore.RecordKey = Guid.NewGuid();
                messageStore.SearchFolderNid = 0x8042;

                Assert.AreEqual(0x8042U, (uint)messageStore.SearchFolderNid);
            }
        }

        [TestMethod]
        public void CommonViewsNid_Get_ReturnsNidFromEntryId()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);
                messageStore.RecordKey = Guid.NewGuid();
                messageStore.CommonViewsNid = 0x80C2;

                Assert.AreEqual(0x80C2U, (uint)messageStore.CommonViewsNid);
            }
        }

        [TestMethod]
        public void DeletedItemsFolderNid_Get_ReturnsNidFromEntryId()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);
                messageStore.RecordKey = Guid.NewGuid();
                messageStore.DeletedItemsFolderNid = 0x8062;

                Assert.AreEqual(0x8062U, (uint)messageStore.DeletedItemsFolderNid);
            }
        }

        [TestMethod]
        public void DisplayName_Get_ReturnsStoredValue()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);
                messageStore.DisplayName = "TestDisplayName";

                Assert.AreEqual("TestDisplayName", messageStore.DisplayName);
            }
        }

        [TestMethod]
        public void EnsureRecordKey_WhenNotSet_GeneratesAndPersists()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);
                Assert.IsNull(messageStore.RecordKey);

                var key = messageStore.EnsureRecordKey();

                Assert.AreNotEqual(Guid.Empty, key);
                Assert.AreEqual(key, messageStore.RecordKey);
            }
        }

        [TestMethod]
        public void EnsureRecordKey_WhenAlreadySet_ReturnsExisting()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);
                var existingKey = Guid.NewGuid();
                messageStore.RecordKey = existingKey;

                var returned = messageStore.EnsureRecordKey();

                Assert.AreEqual(existingKey, returned);
            }
        }

        [TestMethod]
        public void PasswordHash_Get_ReturnsStoredValue()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);
                messageStore.PasswordHash = 12345;

                Assert.AreEqual(12345, messageStore.PasswordHash);
            }
        }

        [TestMethod]
        public void RecordKey_WhenByteArrayIsNull_ReturnsNull()
        {
            using (var stream = new MemoryStream())
            {
                var messageStore = CreateMessageStore(stream);

                Assert.IsNull(messageStore.RecordKey);
            }
        }
    }
}
