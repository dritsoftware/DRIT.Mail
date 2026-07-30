namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Blocks
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Blocks;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AnsiXBlockTests
    {
        [TestMethod]
        public void Test()
        {
            var block = new AnsiXBlock();

            block.BlockType = 1;
            Assert.AreEqual(1, block.BlockType);
            block.Level = 1;
            Assert.AreEqual(1, block.Level);
            block.EntryCount = 2;
            Assert.AreEqual(2, block.EntryCount);
            block.TotalBytes = 100;
            Assert.AreEqual(100, block.TotalBytes);

            Assert.AreEqual(2043, AnsiXBlock.AnsiXBlockMaximumEntries);
            Assert.AreEqual(16711740, AnsiXBlock.AnsiXBlockMaximumCapacityBytes);

            // P2.2: ANSI BIDs are 4 bytes; DataSize = 1+1+2+4+(cEnt*4) = 8+(2*4) = 16
            Assert.AreEqual(16, block.DataSize);
        }

        [TestMethod]
        public void Write_Read()
        {
            var block = new AnsiXBlock();
            block.btype = 0x01;
            block.cLevel = 0x01;
            block.cEnt = 2;
            block.lcbTotal = 100;
            

            block.rgbid.Add(2);
            block.rgbid.Add(3);

            var actual = new AnsiXBlock();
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
