namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Blocks
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.NDBLayer.Blocks;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeSLBlockTests
    {
        [TestMethod]
        public void Test()
        {
            var block = new UnicodeSLBlock();

            Assert.AreEqual(24, block.TotalSizeWithoutEntries);
            Assert.AreEqual(340, block.MaximumNumberOfEntries);

            block.BlockType = 2;
            Assert.AreEqual(2, block.BlockType);
            block.Level = 0;
            Assert.AreEqual(0, block.Level);
            block.EntryCount = 1;
            Assert.AreEqual(1, block.EntryCount);
            block.dwPadding = 0;

            block.rgentries.Add(new UnicodeSLEntry());
            block.rgentries[0].NidValue = 1;
            block.rgentries[0].BlockIdValue = 2;
            block.rgentries[0].SubNodeBlockIdValue = 4;

            Assert.AreEqual(48, block.TotalSize);
            Assert.AreEqual(1, block.Entries.ToList().Count);
        }

        [TestMethod]
        public void PaddingSize()
        {
            //var blockLessThan64 = new UnicodeXBlock();
            //blockLessThan64.AddReferenceDataBlockRange(new long[] { 1, 2 });
            //blockLessThan64.cEnt = 2;
            //Assert.AreEqual(24, blockLessThan64.GetPaddingSize());

            
            Assert.AreEqual(0, UnicodeSLBlock.CalculatePaddingSize(192));
            Assert.AreEqual(8, UnicodeSLBlock.CalculatePaddingSize(120));

        }

        [TestMethod]
        public void Write_Read()
        {
            var block = new UnicodeSLBlock();
            block.btype = 0x02;
            block.cLevel = 0x00;
            block.cEnt = 2;
            block.dwPadding = 0;
            

            block.rgentries.Add(new UnicodeSLEntry());
            block.rgentries[0].NidValue = 1;
            block.rgentries[0].BlockIdValue = 2;
            block.rgentries[0].SubNodeBlockIdValue = 4;

            block.rgentries.Add(new UnicodeSLEntry());
            block.rgentries[1].NidValue = 4;
            block.rgentries[1].BlockIdValue = 8;
            block.rgentries[1].SubNodeBlockIdValue = 6;

            var actual = new UnicodeSLBlock();
            using (var stream = new MemoryStream())
            {
                block.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(0x02, actual.btype);
            Assert.AreEqual(0x00, actual.cLevel);
            Assert.AreEqual(2, actual.cEnt);
            Assert.AreEqual(0U, actual.dwPadding);

            Assert.AreEqual(2, actual.rgentries.Count);
            Assert.AreEqual(1U, actual.rgentries[0].NidValue);
            Assert.AreEqual(2U, actual.rgentries[0].BlockIdValue);
            Assert.AreEqual(4U, actual.rgentries[0].SubNodeBlockIdValue);
            Assert.AreEqual(4U, actual.rgentries[1].NidValue);
            Assert.AreEqual(8U, actual.rgentries[1].BlockIdValue);
            Assert.AreEqual(6U, actual.rgentries[1].SubNodeBlockIdValue);
        }
    }
}
