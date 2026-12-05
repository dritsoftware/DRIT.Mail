namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Blocks
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.NDBLayer.Blocks;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AnsiSLBlockTests
    {
        [TestMethod]
        public void Test()
        {
            var block = new AnsiSLBlock();

            Assert.AreEqual(16, block.TotalSizeWithoutEntries);
            Assert.AreEqual(681, block.MaximumNumberOfEntries);

            block.BlockType = 2;
            Assert.AreEqual(2, block.BlockType);
            block.Level = 0;
            Assert.AreEqual(0, block.Level);
            block.EntryCount = 1;
            Assert.AreEqual(1, block.EntryCount);
            block.dwPadding = 0;

            block.rgentries.Add(new AnsiSLEntry());
            block.rgentries[0].NidValue = 1;
            block.rgentries[0].BlockIdValue = 2;
            block.rgentries[0].SubNodeBlockIdValue = 4;

            Assert.AreEqual(28, block.TotalSize);

            Assert.AreEqual(1, block.Entries.ToList().Count);
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(5)]
        [DataRow(100)]
        [DataRow(681)]
        public void Write_FillsWholeBlocksOfSixtyFourBytesWithTheTrailerAtTheEnd(int entries)
        {
            // The 32-bit layout has no padding field after cEnt: 4 bytes of header, 12 bytes per entry, padding, 12 bytes of trailer.
            var block = new AnsiSLBlock();
            block.EntryCount = entries;
            for (int i = 0; i < entries; i++)
            {
                block.rgentries.Add(new AnsiSLEntry { NidValue = (uint)(4 + i * 4), BlockIdValue = 2, SubNodeBlockIdValue = 0 });
            }

            block.blockTrailer.BlockDataSize = 4 + entries * 12;
            block.blockTrailer.bid.BlockIdValue = 0x1234;
            using (var stream = new MemoryStream())
            {
                block.Write(new BinaryWriter(stream));

                Assert.AreEqual(0, stream.Length % 64);
                Assert.IsTrue(stream.Length - (4 + entries * 12 + 12) < 64, "no more than the padding to the next 64 bytes");
                stream.Position = stream.Length - 12;
                var trailer = new AnsiBlockTrailer();
                trailer.Read(new BinaryReader(stream));
                Assert.AreEqual(4 + entries * 12, trailer.cb);
                Assert.AreEqual(0x1234L, trailer.bid.BlockIdValue);
            }
        }

        [TestMethod]
        public void Write_Read()
        {
            var block = new AnsiSLBlock();
            block.btype = 0x02;
            block.cLevel = 0x00;
            block.cEnt = 2;
            block.dwPadding = 0;

            block.rgentries.Add(new AnsiSLEntry());
            block.rgentries[0].NidValue = 1;
            block.rgentries[0].BlockIdValue = 2;
            block.rgentries[0].SubNodeBlockIdValue = 4;

            block.rgentries.Add(new AnsiSLEntry()); 
            block.rgentries[1].NidValue = 4;
            block.rgentries[1].BlockIdValue = 8;
            block.rgentries[1].SubNodeBlockIdValue = 6;

            var actual = new AnsiSLBlock();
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
