namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Blocks
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.Blocks;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Unicode4kXBlockTests
    {
        [TestMethod]
        public void Test()
        {
            var block = new Unicode4kXBlock();

            block.BlockType = 1;
            Assert.AreEqual(1, block.BlockType);
            block.Level = 1;
            Assert.AreEqual(1, block.Level);
            block.EntryCount = 2;
            Assert.AreEqual(2, block.EntryCount);
            block.TotalBytes = 100;
            Assert.AreEqual(100, block.TotalBytes);

            Assert.AreEqual(8188, Unicode4kXBlock.Unicode4kXBlockMaximumEntries);
            // 8,188 data blocks of 65,512 bytes (the capacity used to be calculated with the entry count of the 8 KB format).
            Assert.AreEqual(8188 * 65512, Unicode4kXBlock.Unicode4kXBlockMaximumCapacityBytes);
        }

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     Unicode 4k blocks should be increments of 512.
        /// </remarks>
        [TestMethod]
        public void Write_Read()
        {
            var block = new Unicode4kXBlock();
            block.btype = 0x01;
            block.cLevel = 0x01;
            block.cEnt = 2;
            block.lcbTotal = 100;

            block.rgbid.Add(2);
            block.rgbid.Add(4);

            var actual = new Unicode4kXBlock();
            byte[] buffer;
            using (var stream = new MemoryStream())
            {
                block.Write(new BinaryWriter(stream));
                buffer = stream.ToArray();
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(512,buffer.Length);
            Assert.AreEqual(0x01, actual.btype);
            Assert.AreEqual(0x01, actual.cLevel);
            Assert.AreEqual(2, actual.cEnt);
            Assert.AreEqual(100U, actual.lcbTotal);

            Assert.AreEqual(2, actual.rgbid.Count);

            Assert.AreEqual(2U, actual.rgbid[0]);
            Assert.AreEqual(4U, actual.rgbid[1]);
        }
    }
}
