namespace DRIT.Mail.Pst.UnitTest.NDBLayer.DataStructures
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.Blocks;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Block references stored in SL, SI, X and XX structures can carry a set bit 0 in files written by Outlook,
    ///     while the block B-tree never does. The reader must ignore that bit.
    /// </summary>
    [TestClass]
    public class BlockIdNormalizerTests
    {
        private const long WithBit0 = 0x1E64F;

        private const long WithoutBit0 = 0x1E64E;

        [TestMethod]
        public void ClearReservedBit_ClearsBitZeroOnly()
        {
            Assert.AreEqual(WithoutBit0, BlockIdNormalizer.ClearReservedBit(WithBit0));
            Assert.AreEqual(WithoutBit0, BlockIdNormalizer.ClearReservedBit(WithoutBit0));
            Assert.AreEqual(0L, BlockIdNormalizer.ClearReservedBit(0));
            Assert.AreEqual(0x2L, BlockIdNormalizer.ClearReservedBit(0x3), "The internal bit (bit 1) must be kept.");
            Assert.AreEqual(0x4L, BlockIdNormalizer.ClearReservedBit(0x5));
        }

        [TestMethod]
        public void UnicodeSLEntry_Read_ClearsReservedBitOfDataAndSubnodeReferences()
        {
            var bytes = new MemoryStream();
            var writer = new BinaryWriter(bytes);
            writer.Write(0x692U);
            writer.Write(0U);
            writer.Write((ulong)WithBit0);
            writer.Write((ulong)0x1E65B);
            bytes.Position = 0;

            var entry = new UnicodeSLEntry();
            entry.Read(new BinaryReader(bytes));

            Assert.AreEqual(WithoutBit0, entry.BlockIdValue);
            Assert.AreEqual(0x1E65AL, entry.SubNodeBlockIdValue);
        }

        [TestMethod]
        public void AnsiSLEntry_Read_ClearsReservedBitOfDataAndSubnodeReferences()
        {
            var bytes = new MemoryStream();
            var writer = new BinaryWriter(bytes);
            writer.Write(0x692U);
            writer.Write((uint)WithBit0);
            writer.Write((uint)0x1E65B);
            bytes.Position = 0;

            var entry = new AnsiSLEntry();
            entry.Read(new BinaryReader(bytes));

            Assert.AreEqual(WithoutBit0, entry.BlockIdValue);
            Assert.AreEqual(0x1E65AL, entry.SubNodeBlockIdValue);
        }

        [TestMethod]
        public void UnicodeSIEntry_Read_ClearsReservedBit()
        {
            var bytes = new MemoryStream();
            var writer = new BinaryWriter(bytes);
            writer.Write((ulong)0x692);
            writer.Write((ulong)WithBit0);
            bytes.Position = 0;

            var entry = new UnicodeSIEntry();
            entry.Read(new BinaryReader(bytes));

            Assert.AreEqual(WithoutBit0, entry.DataBid);
        }

        [TestMethod]
        public void AnsiSIEntry_Read_ClearsReservedBit()
        {
            var bytes = new MemoryStream();
            var writer = new BinaryWriter(bytes);
            writer.Write((uint)0x692);
            writer.Write((uint)WithBit0);
            bytes.Position = 0;

            var entry = new AnsiSIEntry();
            entry.Read(new BinaryReader(bytes));

            Assert.AreEqual(WithoutBit0, entry.DataBid);
        }

        [TestMethod]
        public void UnicodeXBlock_Read_ClearsReservedBitOfReferencedBlocks()
        {
            var block = new UnicodeXBlock();
            block.btype = 0x01;
            block.cLevel = 0x01;
            block.cEnt = 2;
            block.lcbTotal = 100;
            block.rgbid.Add(WithBit0);
            block.rgbid.Add(0x1E65A);

            var actual = new UnicodeXBlock();
            using (var stream = new MemoryStream())
            {
                block.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            CollectionAssert.AreEqual(new long[] { WithoutBit0, 0x1E65A }, actual.rgbid);
        }

        [TestMethod]
        public void AnsiXBlock_Read_ClearsReservedBitOfReferencedBlocks()
        {
            var block = new AnsiXBlock();
            block.btype = 0x01;
            block.cLevel = 0x01;
            block.cEnt = 2;
            block.lcbTotal = 100;
            block.rgbid.Add(WithBit0);
            block.rgbid.Add(0x1E65A);

            var actual = new AnsiXBlock();
            using (var stream = new MemoryStream())
            {
                block.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            CollectionAssert.AreEqual(new long[] { WithoutBit0, 0x1E65A }, actual.rgbid);
        }

        [TestMethod]
        public void UnicodeXXBlock_Read_ClearsReservedBitOfReferencedBlocks()
        {
            var block = new UnicodeXXBlock();
            block.btype = 0x01;
            block.cLevel = 0x02;
            block.cEnt = 2;
            block.lcbTotal = 100;
            block.rgbid.Add(WithBit0);
            block.rgbid.Add(0x1E65A);

            var actual = new UnicodeXXBlock();
            using (var stream = new MemoryStream())
            {
                block.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            CollectionAssert.AreEqual(new long[] { WithoutBit0, 0x1E65A }, actual.rgbid);
        }

        [TestMethod]
        public void AnsiXXBlock_Read_ClearsReservedBitOfReferencedBlocks()
        {
            var block = new AnsiXXBlock();
            block.btype = 0x01;
            block.cLevel = 0x02;
            block.cEnt = 2;
            block.lcbTotal = 100;
            block.rgbid.Add(WithBit0);
            block.rgbid.Add(0x1E65A);

            var actual = new AnsiXXBlock();
            using (var stream = new MemoryStream())
            {
                block.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            CollectionAssert.AreEqual(new long[] { WithoutBit0, 0x1E65A }, actual.rgbid);
        }

        [TestMethod]
        public void GetBlockEntryByBID_FindsBlockWhenReferenceHasReservedBitSet()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNodeWithData(NidType.NID_TYPE_INTERNAL, new byte[] { 1, 2, 3, 4 });
                long blockId = node.BlockIdValue;

                var exact = file.NodeDatabase.GetBlockEntryByBID(blockId);
                var withBit0 = file.NodeDatabase.GetBlockEntryByBID(blockId | 1);

                Assert.IsTrue(exact.IsFound);
                Assert.IsTrue(withBit0.IsFound, "A reference with bit 0 set must resolve to the same block.");
                Assert.AreSame(exact.Value, withBit0.Value);
            }
        }

        [TestMethod]
        public void GetBlockEntryByBID_ReturnsNotFoundForUnknownBlock()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                Assert.IsFalse(file.NodeDatabase.GetBlockEntryByBID(0x7FFF0).IsFound);
                Assert.IsFalse(file.NodeDatabase.GetBlockEntryByBID(0x7FFF1).IsFound);
            }
        }
    }
}
