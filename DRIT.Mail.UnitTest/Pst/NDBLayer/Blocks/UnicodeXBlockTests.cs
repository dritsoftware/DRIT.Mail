namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Blocks
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Blocks;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeXBlockTests
    {
        [TestMethod]
        public void Test()
        {
            var block = new UnicodeXBlock();

            block.BlockType = 1;
            Assert.AreEqual(1, block.BlockType);
            block.Level = 1;
            Assert.AreEqual(1, block.Level);
            block.EntryCount = 2;
            Assert.AreEqual(2, block.EntryCount);
            block.TotalBytes = 100;
            Assert.AreEqual(100, block.TotalBytes);

            Assert.AreEqual(1021, UnicodeXBlock.UnicodeXBlockMaximumEntries);
            Assert.AreEqual(8347696, UnicodeXBlock.UnicodeXBlockMaximumCapacityBytes);
        }

        [TestMethod]
        public void GetPaddingSize()
        {
            var blockLessThan64 = new UnicodeXBlock();
            blockLessThan64.AddReferenceDataBlockRange(new long[]{1,2});
            blockLessThan64.cEnt = 2;
            Assert.AreEqual(24,blockLessThan64.GetPaddingSize());

            var block6 = new UnicodeXBlock();
            block6.AddReferenceDataBlockRange(new long[] { 1, 2, 3, 4, 5, 6});
            block6.cEnt = 6;
            Assert.AreEqual(56, block6.GetPaddingSize());

            var block8 = new UnicodeXBlock();
            block8.AddReferenceDataBlockRange(new long[] { 1, 2, 3, 4, 5, 6, 7, 8 });
            block8.cEnt = 8;
            Assert.AreEqual(40, block8.GetPaddingSize());

            var block11 = new UnicodeXBlock();
            block11.AddReferenceDataBlockRange(new long[] { 1, 2, 3, 4, 5, 6, 7, 8,9,10,11 });
            block11.cEnt = 11;
            Assert.AreEqual(16, block11.GetPaddingSize());
        }

        [TestMethod]
        public void Write_Read_6_entries()
        {
            var block = new UnicodeXBlock();
            block.btype = 0x01;
            block.cLevel = 0x01;
            block.cEnt = 6;
            block.lcbTotal = 44134;

            block.rgbid.Add(0x40);
            block.rgbid.Add(0x44);
            block.rgbid.Add(0x48);
            block.rgbid.Add(0x4C);
            block.rgbid.Add(0x50);
            block.rgbid.Add(0x54);

            block.BlockTrailer.Crc = 0x5E73764F;
            block.BlockTrailer.BlockSignature = 0xFD9A;
            block.BlockTrailer.BlockDataSize = 56;
            block.BlockTrailer.BlockId.BlockIdValue = 0x5A;

            var actual = new UnicodeXBlock();
            using (var stream = new MemoryStream())
            {
                block.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(0x01, actual.btype);
            Assert.AreEqual(0x01, actual.cLevel);
            Assert.AreEqual(6, actual.cEnt);
            Assert.AreEqual(44134U, actual.lcbTotal);

            Assert.AreEqual(6, actual.rgbid.Count);

            Assert.AreEqual(0x40U, actual.rgbid[0]);
            Assert.AreEqual(0x44U, actual.rgbid[1]);

            Assert.AreEqual(0xFD9A, block.BlockTrailer.BlockSignature);
        }

        [TestMethod]
        public void Write_Read()
        {
            var block = new UnicodeXBlock();
            block.btype = 0x01;
            block.cLevel = 0x01;
            block.cEnt = 2;
            block.lcbTotal = 100;
            
            block.rgbid.Add(2);
            block.rgbid.Add(3);

            var actual = new UnicodeXBlock();
            using (var stream = new MemoryStream())
            {
                block.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(0x01, actual.btype);
            Assert.AreEqual(0x01, actual.cLevel);
            Assert.AreEqual(2, actual.cEnt);
            Assert.AreEqual(100U, actual.lcbTotal);

            Assert.AreEqual(2, actual.rgbid.Count);

            Assert.AreEqual(2U, actual.rgbid[0]);
            Assert.AreEqual(3U, actual.rgbid[1]);
        }
    }
}
