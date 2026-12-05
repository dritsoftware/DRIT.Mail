namespace DRIT.Mail.Pst.UnitTest.PhysicalLayout
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     File positions beyond 2 GB and 4 GB: a Unicode file can be that big, and nothing may keep a position in 32 bits.
    ///     The files here are sparse streams that only keep the few blocks that are written.
    /// </summary>
    [TestClass]
    public class PstLargeFileTests
    {
        private static long PositionBehindAllocationMapPage(int pageIndex, int firstPagePosition, long coverage)
        {
            // Eight kilobytes behind an allocation map page (and its page map), clear of the pages of the file.
            return firstPagePosition + (long)pageIndex * coverage + 8192;
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode, 8600, 0x4400, 253952L, 2147483648L)]
        [DataRow(NdbVersion.Unicode4k, 130, 0x22000, 16678912L, 2147483648L)]
        [DataRow(NdbVersion.Unicode4k, 260, 0x22000, 16678912L, 4294967296L)]
        public void Block_AtAPositionBeyond2And4Gigabytes_IsWrittenAndReadBack(NdbVersion version, int pageIndex, int firstPage, long coverage, long minimumPosition)
        {
            long position = PositionBehindAllocationMapPage(pageIndex, firstPage, coverage);
            Assert.IsTrue(position > minimumPosition);
            var data = Enumerable.Range(0, 5000).Select(i => (byte)(i % 253)).ToArray();
            var stream = new SparseStream();
            long blockId;
            uint nid;
            using (var file = PstFile.CreateBlank(stream, new PstCreateArguments(ClientSignatureType.Pst, version) { Encryption = PstEncryption.None }))
            {
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                blockId = 0x1000;
                file.NodeDatabase.SetNodeData(node, data, blockId, position);
                nid = (uint)node.Nid;
                file.Write();
            }

            Assert.IsTrue(stream.Length > position, "the file reaches the block");
            Assert.IsTrue(stream.KeptBytes < 256L * 1024 * 1024, "the test file stays sparse");
            using (var file = new PstFile(stream))
            {
                var entry = file.NodeDatabase.Blocks[blockId];
                Assert.AreEqual(position, entry.GetBlockStartPosition());
                var node = file.NodeDatabase.GetNode(nid).Value;
                CollectionAssert.AreEqual(data, file.NodeDatabase.GetBlockData(node));
                Assert.IsTrue(file.Header.Root.ibFileEof >= position + 5000, "the end of file in the header is behind the block");
                // The file has no folders, so only what concerns the allocation, the blocks and their checksums is checked.
                var results = new DRIT.Mail.Pst.Validation.ValidationResults();
                new AllocationValidator(file, results).Validate();
                new NodeDatabaseValidator(file.NodeDatabase, results).Validate();
                new CrcValidator(file, results).Validate();
                var errors = results.Issues.Where(i => i.Severity == DRIT.Mail.Pst.Validation.ValidationSeverity.Error).Select(i => i.Message).ToArray();
                Assert.AreEqual(0, errors.Length, string.Join(" | ", errors.Take(6)));
            }
        }

        /// <summary>
        ///     The offsets of an ANSI file have 32 bits: a block that would end behind 4 GB gets a message that says so,
        ///     not an arithmetic overflow.
        /// </summary>
        [TestMethod]
        public void AnsiFile_WhoseBlockWouldEndBehind4Gigabytes_ReportsThatTheFileIsFull()
        {
            // In the allocation map page that holds the end of the address space, 4,000 bytes before it.
            long position = uint.MaxValue - 4000 - (uint.MaxValue - 4000) % 64;
            Assert.IsTrue(position > 0x4400 + 16912L * 253952 && position + 8000 > uint.MaxValue);
            var stream = new SparseStream();
            using (var file = PstFile.CreateBlank(stream, new PstCreateArguments(ClientSignatureType.Pst, NdbVersion.Ansi) { Encryption = PstEncryption.None }))
            {
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                var exception = AssertThrows<InvalidOperationException>(() => file.NodeDatabase.SetNodeData(node, new byte[8000], 0x1000, position));
                StringAssert.Contains(exception.Message, "Unicode");
            }
        }

        private static T AssertThrows<T>(Action action) where T : Exception
        {
            try
            {
                action();
            }
            catch (T exception)
            {
                return exception;
            }

            Assert.Fail("expected " + typeof(T).Name);
            return null;
        }

        /// <summary>
        ///     Every 496th allocation map page (125,960,192 bytes) has an FMap page behind it, which Outlook writes full of
        ///     0xFF: the file must keep the space of the second one, at 158,484,480, free of data.
        /// </summary>
        [TestMethod]
        public void File_ThatReachesTheSecondFMapPosition_HasAnFMapPageThere()
        {
            const long secondFMapPosition = 158484480;
            var stream = new SparseStream();
            using (var file = PstFile.CreateBlank(stream, new PstCreateArguments(ClientSignatureType.Pst, NdbVersion.Unicode) { Encryption = PstEncryption.None }))
            {
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                file.NodeDatabase.SetNodeData(node, new byte[100], 0x1000, secondFMapPosition + 100 * 1024 * 1024);
                file.Write();
            }

            foreach (long position in new[] { 32524288L, secondFMapPosition })
            {
                var page = new byte[512];
                stream.Position = position;
                stream.Read(page, 0, 512);
                Assert.AreEqual(0x82, page[496], "page type FMap at " + position);
                Assert.AreEqual(position, BitConverter.ToInt64(page, 504), "the id of the page is its position");
                Assert.IsTrue(page.Take(496).All(b => b == 0xFF));
                Assert.AreEqual(0xA1AAE76Eu, BitConverter.ToUInt32(page, 500));
            }

            using (var file = new PstFile(stream))
            {
                var results = new DRIT.Mail.Pst.Validation.ValidationResults();
                new AllocationValidator(file, results).Validate();
                var errors = results.Issues.Where(x => x.Severity == DRIT.Mail.Pst.Validation.ValidationSeverity.Error).Select(x => x.Message).ToArray();
                Assert.AreEqual(0, errors.Length, string.Join(" | ", errors.Take(5)));
            }
        }
    }
}
