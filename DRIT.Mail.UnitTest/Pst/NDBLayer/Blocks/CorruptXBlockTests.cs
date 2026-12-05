namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Blocks
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.NDBLayer.Blocks;
    using DRIT.Mail.Pst.Validation;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     X and XX blocks read counts and block references from the file. Corruption in those values has to be
    ///     recorded in the validation results; it must not surface as an exception from the reader.
    /// </summary>
    [TestClass]
    public class CorruptXBlockTests
    {
        private const int HeaderSize = 8;

        [TestMethod]
        public void UnicodeXBlock_Read_RecordsReferenceThatIsNotAValidBlockIdAndReadsTheRest()
        {
            var bytes = WriteUnicodeXBlock(new UnicodeXBlock(), 0x01, 3, 0x40, 0x44, 0x48);
            PutUInt64(bytes, HeaderSize + 8, ulong.MaxValue);

            var results = new ValidationResults();
            var block = new UnicodeXBlock();
            block.Read(new BinaryReader(new MemoryStream(bytes)), results);

            CollectionAssert.AreEqual(new long[] { 0x40, 0x48 }, block.rgbid);
            Assert.AreEqual(1, results.Issues.Count(i => i.Severity == ValidationSeverity.Error));
            Assert.AreEqual(3, block.cEnt, "The declared count is kept as read.");
            Assert.AreEqual(100U, block.lcbTotal);
            Assert.AreEqual(block.DataSize, block.BlockTrailer.BlockDataSize, "The trailer after the entries must still be read.");
        }

        [TestMethod]
        public void UnicodeXBlock_Read_RecordsEntryCountThatDoesNotFitInTheBlock()
        {
            var bytes = WriteUnicodeXBlock(new UnicodeXBlock(), 0x01, 2, 0x40, 0x44);
            PutUInt16(bytes, 2, 60000);

            var results = new ValidationResults();
            var block = new UnicodeXBlock();
            block.Read(new BinaryReader(new MemoryStream(bytes)), results);

            Assert.IsTrue(results.Issues.Any(i => i.Severity == ValidationSeverity.Error));
            Assert.IsTrue(block.rgbid.Count < 60000);
            Assert.IsTrue(block.rgbid.Count <= (bytes.Length - HeaderSize - 16) / 8);
        }

        [TestMethod]
        public void UnicodeXBlock_Read_WithoutValidationResultsDoesNotThrowOnInvalidReference()
        {
            var bytes = WriteUnicodeXBlock(new UnicodeXBlock(), 0x01, 2, 0x40, 0x44);
            PutUInt64(bytes, HeaderSize, 0x8000000000000040UL);

            var block = new UnicodeXBlock();
            block.Read(new BinaryReader(new MemoryStream(bytes)));

            CollectionAssert.AreEqual(new long[] { 0x44 }, block.rgbid);
        }

        [TestMethod]
        public void UnicodeXXBlock_Read_RecordsReferenceThatIsNotAValidBlockIdAndReadsTheRest()
        {
            var bytes = WriteUnicodeXBlock(new UnicodeXXBlock(), 0x02, 3, 0x1036, 0x202E, 0x2032);
            PutUInt64(bytes, HeaderSize, ulong.MaxValue - 1);

            var results = new ValidationResults();
            var block = new UnicodeXXBlock();
            block.Read(new BinaryReader(new MemoryStream(bytes)), results);

            CollectionAssert.AreEqual(new long[] { 0x202E, 0x2032 }, block.rgbid);
            Assert.AreEqual(1, results.Issues.Count(i => i.Severity == ValidationSeverity.Error));
        }

        [TestMethod]
        public void AnsiXBlock_Read_RecordsEntryCountThatDoesNotFitInTheBlock()
        {
            var block = new AnsiXBlock();
            block.btype = 0x01;
            block.cLevel = 0x01;
            block.cEnt = 2;
            block.lcbTotal = 100;
            block.rgbid.Add(0x40);
            block.rgbid.Add(0x44);
            byte[] bytes;
            using (var stream = new MemoryStream())
            {
                block.Write(new BinaryWriter(stream));
                bytes = stream.ToArray();
            }

            PutUInt16(bytes, 2, 60000);

            var results = new ValidationResults();
            var actual = new AnsiXBlock();
            actual.Read(new BinaryReader(new MemoryStream(bytes)), results);

            Assert.IsTrue(results.Issues.Any(i => i.Severity == ValidationSeverity.Error));
            Assert.IsTrue(actual.rgbid.Count <= (bytes.Length - HeaderSize - 12) / 4);
        }

        [TestMethod]
        public void XBlock_Read_ValidBlockRecordsNoIssues()
        {
            var bytes = WriteUnicodeXBlock(new UnicodeXBlock(), 0x01, 3, 0x40, 0x44, 0x48);

            var results = new ValidationResults();
            var block = new UnicodeXBlock();
            block.Read(new BinaryReader(new MemoryStream(bytes)), results);

            CollectionAssert.AreEqual(new long[] { 0x40, 0x44, 0x48 }, block.rgbid);
            Assert.AreEqual(0, results.Issues.Count);
        }

        private static byte[] WriteUnicodeXBlock(UnicodeXBlock block, byte level, int entries, params long[] ids)
        {
            block.btype = 0x01;
            block.cLevel = level;
            block.cEnt = (ushort)entries;
            block.lcbTotal = 100;
            block.BlockTrailer.BlockDataSize = block.DataSize;
            block.rgbid.AddRange(ids);
            using (var stream = new MemoryStream())
            {
                block.Write(new BinaryWriter(stream));
                return stream.ToArray();
            }
        }

        private static byte[] WriteUnicodeXBlock(UnicodeXXBlock block, byte level, int entries, params long[] ids)
        {
            block.btype = 0x01;
            block.cLevel = level;
            block.cEnt = (ushort)entries;
            block.lcbTotal = 100;
            block.BlockTrailer.BlockDataSize = block.DataSize;
            block.rgbid.AddRange(ids);
            using (var stream = new MemoryStream())
            {
                block.Write(new BinaryWriter(stream));
                return stream.ToArray();
            }
        }

        private static void PutUInt64(byte[] bytes, int offset, ulong value)
        {
            BitConverter.GetBytes(value).CopyTo(bytes, offset);
        }

        private static void PutUInt16(byte[] bytes, int offset, ushort value)
        {
            BitConverter.GetBytes(value).CopyTo(bytes, offset);
        }
    }
}
