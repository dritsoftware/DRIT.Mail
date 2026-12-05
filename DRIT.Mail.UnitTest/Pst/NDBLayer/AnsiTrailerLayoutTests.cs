namespace DRIT.Mail.Pst.UnitTest.NDBLayer
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Blocks;
    using DRIT.Mail.Pst.NDBLayer.Pages;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     In 32-bit (ANSI) files the block id comes before the CRC in page and block trailers; in 64-bit files it is the
    ///     other way round. Other readers (Outlook, libpff) find the trailer of an ANSI file unusable otherwise.
    /// </summary>
    [TestClass]
    public class AnsiTrailerLayoutTests
    {
        private static byte[] Written(Action<BinaryWriter> write)
        {
            using (var stream = new MemoryStream())
            {
                write(new BinaryWriter(stream));
                return stream.ToArray();
            }
        }

        [TestMethod]
        public void PageTrailer_WritesBlockIdBeforeCrc()
        {
            var trailer = new AnsiPageTrailer();
            trailer.ptype = PageType.ptypeBBT;
            trailer.ptypeRepeat = PageType.ptypeBBT;
            trailer.wSig = 0x0102;
            trailer.BlockIdValue = 0x11223344;
            trailer.Crc = 0xAABBCCDD;

            var bytes = Written(trailer.Write);

            CollectionAssert.AreEqual(
                new byte[] { 0x80, 0x80, 0x02, 0x01, 0x44, 0x33, 0x22, 0x11, 0xDD, 0xCC, 0xBB, 0xAA },
                bytes);
        }

        [TestMethod]
        public void PageTrailer_ReadsWhatItWrites()
        {
            var trailer = new AnsiPageTrailer();
            trailer.ptype = PageType.ptypeNBT;
            trailer.ptypeRepeat = PageType.ptypeNBT;
            trailer.wSig = 7;
            trailer.BlockIdValue = 0x11223344;
            trailer.Crc = 0xAABBCCDD;
            var bytes = Written(trailer.Write);

            var read = new AnsiPageTrailer();
            read.Read(new BinaryReader(new MemoryStream(bytes)));

            Assert.AreEqual(0x11223344L, read.BlockIdValue);
            Assert.AreEqual(0xAABBCCDDL, read.Crc);
        }

        [TestMethod]
        public void BlockTrailer_WritesBlockIdBeforeCrc()
        {
            var trailer = new AnsiBlockTrailer();
            trailer.cb = 0x0304;
            trailer.wSig = 0x0102;
            trailer.dwCRC = 0xAABBCCDD;
            trailer.bid.BlockIdValue = 0x11223344;

            var bytes = Written(trailer.Write);

            CollectionAssert.AreEqual(
                new byte[] { 0x04, 0x03, 0x02, 0x01, 0x44, 0x33, 0x22, 0x11, 0xDD, 0xCC, 0xBB, 0xAA },
                bytes);
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(7)]
        [DataRow(8)]
        [DataRow(200)]
        public void SIBlock_Write_FillsWholeBlocksOfSixtyFourBytesWithoutAPaddingField(int entries)
        {
            var block = new AnsiSIBlock();
            block.EntryCount = entries;
            for (int i = 0; i < entries; i++)
            {
                block.rgentries.Add(new AnsiSIEntry { Nid = 4 + i * 4, DataBid = 2 });
            }

            block.blockTrailer.BlockDataSize = 4 + entries * 8;
            var bytes = Written(block.Write);

            Assert.AreEqual(0, bytes.Length % 64);
            Assert.IsTrue(bytes.Length - (4 + entries * 8 + 12) < 64);
            // The first entry follows cEnt directly.
            if (entries > 0)
            {
                Assert.AreEqual(4, bytes[4]);
            }
        }
    }
}
