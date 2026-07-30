namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Blocks
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Blocks;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Unicode4KBlockTrailerTests
    {
        [TestMethod]
        public void Test()
        {
            var trailer = new Unicode4kBlockTrailer();

            trailer.BlockDataSize = 1;
            Assert.AreEqual(1, trailer.BlockDataSize);

            trailer.BlockSignature = 2;
            Assert.AreEqual(2, trailer.BlockSignature);

            trailer.Crc = 3;
            Assert.AreEqual(3, trailer.Crc);

            trailer.bid.Value = 4;
            Assert.AreEqual(4, trailer.BlockId.BlockIdValue);

        }

        [TestMethod]
        public void Write_Read()
        {
            var trailer = new Unicode4kBlockTrailer();
            trailer.cb = 1;
            trailer.wSig = 2;
            trailer.dwCRC = 3;
            trailer.bid.Value = 4;
            trailer.UncompressedBlockDataSize = 5;

            var actual = new Unicode4kBlockTrailer();
            using (var stream = new MemoryStream())
            {
                trailer.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(1, trailer.cb);
            Assert.AreEqual(2, trailer.wSig);
            Assert.AreEqual(3U, trailer.dwCRC);
            Assert.AreEqual(4U, trailer.bid.Value);
            Assert.AreEqual(5U, trailer.UncompressedBlockDataSize);
        }
    }
}
