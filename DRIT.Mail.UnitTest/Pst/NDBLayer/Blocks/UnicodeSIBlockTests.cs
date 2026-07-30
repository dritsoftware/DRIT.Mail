namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Blocks
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.NDBLayer.Blocks;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeSIBlockTests
    {
        [TestMethod]
        public void Test()
        {
            var block = new UnicodeSIBlock();
            block.BlockType = 2;
            Assert.AreEqual(2, block.BlockType);
            block.Level = 1;
            Assert.AreEqual(1, block.Level);
            block.EntryCount = 1;
            Assert.AreEqual(1, block.EntryCount);
            block.dwPadding = 0;


            block.rgentries.Add(new UnicodeSIEntry());
            block.rgentries[0].Nid = 1;
            block.rgentries[0].DataBid = 2;

            Assert.AreEqual(1, block.Entries.ToList().Count);
        }

        [TestMethod]
        public void Write_Read()
        {
            var block = new UnicodeSIBlock();
            block.btype = 0x02;
            block.cLevel = 0x01;
            block.cEnt = 2;
            block.dwPadding = 0;
            

            block.rgentries.Add(new UnicodeSIEntry());
            block.rgentries[0].Nid = 1;
            block.rgentries[0].DataBid = 2;

            block.rgentries.Add(new UnicodeSIEntry());
            block.rgentries[1].Nid = 3;
            block.rgentries[1].DataBid = 4;

            var actual = new UnicodeSIBlock();
            using (var stream = new MemoryStream())
            {
                block.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(0x02, actual.btype);
            Assert.AreEqual(0x01, actual.cLevel);
            Assert.AreEqual(2, actual.cEnt);
            Assert.AreEqual(0U, actual.dwPadding);

            Assert.AreEqual(2, actual.rgentries.Count);
            Assert.AreEqual(1U, actual.rgentries[0].Nid);
            Assert.AreEqual(2U, actual.rgentries[0].DataBid);
            Assert.AreEqual(3U, actual.rgentries[1].Nid);
            Assert.AreEqual(4U, actual.rgentries[1].DataBid);
        }
    }
}
