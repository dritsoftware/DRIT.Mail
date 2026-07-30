namespace DRIT.Mail.Pst.UnitTest.NDBLayer.DataStructures
{
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class NodeIDTests
    {
        [TestMethod]
        public void Create()
        {
            var node = NodeID.Create(NidType.NID_TYPE_INTERNAL, 1);
            Assert.AreEqual(0x21U, node.Value);
            Assert.AreEqual(NidType.NID_TYPE_INTERNAL, node.NidType);
            Assert.AreEqual(1U, node.NidIndex);
        }

        [TestMethod]
        public void Value_0x400()
        {
            var node = new NodeID() { Value = 0x400 };

            Assert.AreEqual(NidType.NID_TYPE_HID, node.NidType);
            Assert.AreEqual(32U, node.NidIndex);
        }

        [TestMethod]
        public void Normal_Folder()
        {
            var node = new NodeID() { NidType = NidType.NID_TYPE_NORMAL_FOLDER, NidIndex = 0x401 };
            Assert.AreEqual(0x8022U, node.Value);
        }

        [TestMethod]
        public void Normal_Message()
        {
            var node = new NodeID() { NidType = NidType.NID_TYPE_NORMAL_MESSAGE,NidIndex = 0x10000};
            Assert.AreEqual(0x200004U,node.Value);

            var node200024 = new NodeID() { Value = 0x200024 };
            Assert.AreEqual(0x10001U,node200024.NidIndex);
        }

        [TestMethod]
        public void SpecialInternalNids()
        {
            var nodeId = new NodeID() {Value = 0x12D};
            Assert.AreEqual(NidType.NID_TYPE_HIERARCHY_TABLE,nodeId.NidType);
            Assert.AreEqual(9U, nodeId.NidIndex);
        }

        [TestMethod]
        public void NidType_NidIndex()
        {
            NodeID node = 0;

            node.NidType = NidType.NID_TYPE_INTERNAL;

            Assert.AreEqual(1U, node.Value);
            Assert.AreEqual(NidType.NID_TYPE_INTERNAL, node.NidType);

            node.NidIndex = 1;
            Assert.AreEqual(0x21U, node.Value);
            Assert.AreEqual(NidType.NID_TYPE_INTERNAL, node.NidType);
            Assert.AreEqual(1U, node.NidIndex);
        }

        [TestMethod]
        public void SLBlock()
        {
            var nodeIdAttachmentTable = new NodeID();
            nodeIdAttachmentTable.Value = 0x671;
            Assert.AreEqual(NidType.NID_TYPE_ATTACHMENT_TABLE,nodeIdAttachmentTable.NidType);
            Assert.AreEqual(51U,nodeIdAttachmentTable.NidIndex);
            Assert.AreEqual(0x671, (int)SpecialInternalNid.NID_ATTACHMENT_TABLE);

            var nodeIdRecipientTable = new NodeID();
            nodeIdRecipientTable.Value = 0x692;
            Assert.AreEqual(NidType.NID_TYPE_RECIPIENT_TABLE, nodeIdRecipientTable.NidType);
            Assert.AreEqual(52U, nodeIdRecipientTable.NidIndex);
            Assert.AreEqual(0x692, (int)SpecialInternalNid.NID_RECIPIENT_TABLE);

            var nodeIdAttachment = new NodeID();
            nodeIdAttachment.Value = 0x80A5;
            Assert.AreEqual(NidType.NID_TYPE_ATTACHMENT, nodeIdAttachment.NidType);
            Assert.AreEqual(1029U, nodeIdAttachment.NidIndex);

            var nodeIdLtp1 = new NodeID();
            nodeIdLtp1.Value = 0x803F;
            Assert.AreEqual(NidType.NID_TYPE_LTP, nodeIdLtp1.NidType);
            Assert.AreEqual(1025U, nodeIdLtp1.NidIndex);

            var nodeIdLtp2 = new NodeID();
            nodeIdLtp2.Value = 0x805F;
            Assert.AreEqual(NidType.NID_TYPE_LTP, nodeIdLtp2.NidType);
            Assert.AreEqual(1026U, nodeIdLtp2.NidIndex);
        }
    }
}
