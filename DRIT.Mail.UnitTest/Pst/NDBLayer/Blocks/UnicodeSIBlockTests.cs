namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Blocks
{
    using System;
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
        [TestMethod]
        public void PaddingSize_MakesWholeBlockAMultipleOf64()
        {
            // Size includes the 16 byte trailer: 8 + 16 * cEnt + 16.
            var expectedPadding = new[] { 24, 8, 56, 40, 24, 8, 56, 40 };
            for (int entries = 1; entries <= expectedPadding.Length; entries++)
            {
                var block = new UnicodeSIBlock();
                block.cEnt = (ushort)entries;

                Assert.AreEqual(24 + 16 * entries, block.Size);
                Assert.AreEqual(expectedPadding[entries - 1], block.PaddingSize, "entries=" + entries);
                Assert.AreEqual(0, (block.Size + block.PaddingSize) % 64, "entries=" + entries);
            }

            for (int entries = 0; entries <= 340; entries++)
            {
                var block = new UnicodeSIBlock();
                block.cEnt = (ushort)entries;
                Assert.IsTrue(block.PaddingSize >= 0 && block.PaddingSize < 64, "entries=" + entries);
                Assert.AreEqual(0, (block.Size + block.PaddingSize) % 64, "entries=" + entries);
            }
        }

        [TestMethod]
        public void Read_FindsTrailerAtEndOfBlockLaidOutAsInTheSpecification()
        {
            // Layout: btype, cLevel, cEnt, dwPadding, SIENTRY[cEnt] (nid + padding, bid), rgbPadding, BLOCKTRAILER.
            // The whole block is a multiple of 64 bytes. Cases with more than one entry failed when the padding was
            // computed as Size % 64.
            for (int entries = 1; entries <= 8; entries++)
            {
                int dataSize = 8 + 16 * entries;
                int totalSize = (dataSize + 16 + 63) / 64 * 64;
                var bytes = new byte[totalSize];
                using (var writer = new BinaryWriter(new MemoryStream(bytes)))
                {
                    writer.Write((byte)0x02);
                    writer.Write((byte)0x01);
                    writer.Write((ushort)entries);
                    writer.Write(0U);
                    for (int i = 0; i < entries; i++)
                    {
                        writer.Write((ulong)(0x692 + i));
                        writer.Write((ulong)(0x1000 + 4 * i));
                    }

                    writer.Seek(totalSize - 16, SeekOrigin.Begin);
                    writer.Write((ushort)dataSize);
                    writer.Write((ushort)0x1234);
                    writer.Write(0xAABBCCDDU);
                    writer.Write(0x2036UL);
                }

                var block = new UnicodeSIBlock();
                var stream = new MemoryStream(bytes);
                block.Read(new BinaryReader(stream));

                Assert.AreEqual(totalSize, stream.Position, "entries=" + entries);
                Assert.AreEqual(entries, block.rgentries.Count);
                for (int i = 0; i < entries; i++)
                {
                    Assert.AreEqual(0x692L + i, block.rgentries[i].Nid);
                    Assert.AreEqual(0x1000L + 4 * i, block.rgentries[i].DataBid);
                }

                Assert.AreEqual(dataSize, block.BlockTrailer.BlockDataSize, "entries=" + entries);
                Assert.AreEqual(0x1234, block.BlockTrailer.BlockSignature);
                Assert.AreEqual(0xAABBCCDDL, block.BlockTrailer.Crc);
                Assert.AreEqual(0x2036L, block.BlockTrailer.BlockId.BlockIdValue);
            }
        }

        [TestMethod]
        public void Write_PlacesTrailerAtTheEndOfAnAlignedBlock()
        {
            for (int entries = 1; entries <= 8; entries++)
            {
                var block = new UnicodeSIBlock();
                block.btype = 0x02;
                block.cLevel = 0x01;
                block.cEnt = (ushort)entries;
                for (int i = 0; i < entries; i++)
                {
                    block.rgentries.Add(new UnicodeSIEntry { Nid = 0x692 + i, DataBid = 0x1000 + 4 * i });
                }

                block.BlockTrailer.BlockDataSize = 8 + 16 * entries;
                block.BlockTrailer.BlockId.BlockIdValue = 0x2036;

                using (var stream = new MemoryStream())
                {
                    block.Write(new BinaryWriter(stream));

                    Assert.AreEqual(0, stream.Length % 64, "entries=" + entries);
                    Assert.AreEqual((block.Size + block.PaddingSize), stream.Length, "entries=" + entries);

                    // The trailer is the last 16 bytes: cb (2), wSig (2), CRC (4), bid (8).
                    var all = stream.ToArray();
                    Assert.AreEqual(8 + 16 * entries, BitConverter.ToUInt16(all, all.Length - 16), "entries=" + entries);
                    Assert.AreEqual(0x2036UL, BitConverter.ToUInt64(all, all.Length - 8), "entries=" + entries);
                }
            }
        }
    }
}
