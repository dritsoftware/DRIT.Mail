namespace DRIT.Mail.Pst.UnitTest.Pst.Structures
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.Structures;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PstEntryIdTests
    {
        private static byte[] BuildEntryIdBytes(uint flags, Guid uid, uint nid)
        {
            using (var ms = new MemoryStream())
            {
                var writer = new BinaryWriter(ms);
                writer.Write(flags);
                writer.Write(uid.ToByteArray());
                writer.Write(nid);
                return ms.ToArray();
            }
        }

        [TestMethod]
        public void Constructor_ByteArray_ReadsFlagsCorrectly()
        {
            uint expectedFlags = 0x00000001;
            var bytes = BuildEntryIdBytes(expectedFlags, Guid.NewGuid(), 0x8022);

            var entryId = new PstEntryId(bytes);

            Assert.AreEqual(expectedFlags, entryId.Flags);
        }

        [TestMethod]
        public void Constructor_ByteArray_ReadsUidCorrectly()
        {
            var expectedUid = Guid.NewGuid();
            var bytes = BuildEntryIdBytes(0, expectedUid, 0);

            var entryId = new PstEntryId(bytes);

            Assert.AreEqual(expectedUid, entryId.Uid);
        }

        [TestMethod]
        public void Constructor_ByteArray_ReadsNidCorrectly()
        {
            uint expectedNid = 0x00008022;
            var bytes = BuildEntryIdBytes(0, Guid.Empty, expectedNid);

            var entryId = new PstEntryId(bytes);

            Assert.AreEqual(expectedNid, (uint)entryId.Nid);
        }

        [TestMethod]
        public void Read_ByteArray_OverwritesExistingFields()
        {
            var entryId = new PstEntryId(BuildEntryIdBytes(1, Guid.NewGuid(), 100));

            var newGuid = Guid.NewGuid();
            entryId.Read(BuildEntryIdBytes(2, newGuid, 200));

            Assert.AreEqual(2U, entryId.Flags);
            Assert.AreEqual(newGuid, entryId.Uid);
            Assert.AreEqual(200U, (uint)entryId.Nid);
        }

        [TestMethod]
        public void Read_BinaryReader_AllFields()
        {
            uint expectedFlags = 0x00000005;
            var expectedUid = Guid.NewGuid();
            uint expectedNid = 0x00008042;
            var bytes = BuildEntryIdBytes(expectedFlags, expectedUid, expectedNid);

            var entryId = new PstEntryId(Guid.Empty, (NodeID)0U);
            using (var ms = new MemoryStream(bytes))
            using (var reader = new BinaryReader(ms))
            {
                entryId.Read(reader);
            }

            Assert.AreEqual(expectedFlags, entryId.Flags);
            Assert.AreEqual(expectedUid, entryId.Uid);
            Assert.AreEqual(expectedNid, (uint)entryId.Nid);
        }

        [TestMethod]
        public void Constructor_GuidNodeId_FlagsAlwaysZero()
        {
            var uid = Guid.NewGuid();
            NodeID nid = 0x8022U;

            var entryId = new PstEntryId(uid, nid);

            Assert.AreEqual(0U, entryId.Flags);
        }

        [TestMethod]
        public void ToByteArray_RoundTrip()
        {
            var uid = Guid.NewGuid();
            var bytes = BuildEntryIdBytes(0, uid, 0x8022U);
            var original = new PstEntryId(bytes);

            var roundTripped = new PstEntryId(original.ToByteArray());

            Assert.AreEqual(original.Flags, roundTripped.Flags);
            Assert.AreEqual(original.Uid, roundTripped.Uid);
            Assert.AreEqual((uint)original.Nid, (uint)roundTripped.Nid);
        }

        [TestMethod]
        public void Write_FieldsAtCorrectByteOffsets()
        {
            uint flags = 0x0000000A;
            var uid = Guid.NewGuid();
            uint nid = 0x00008062;
            var entryId = new PstEntryId(uid, (NodeID)nid);
            entryId.Flags = flags;

            byte[] bytes;
            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                entryId.Write(writer);
                bytes = ms.ToArray();
            }

            var guidBytes = new byte[16];
            Array.Copy(bytes, 4, guidBytes, 0, 16);

            Assert.AreEqual(flags, BitConverter.ToUInt32(bytes, 0));
            Assert.AreEqual(uid, new Guid(guidBytes));
            Assert.AreEqual(nid, BitConverter.ToUInt32(bytes, 20));
        }
    }
}
