namespace DRIT.Mail.Pst.UnitTest.PhysicalLayout
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Validation;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     PstFile.Validate() has to work on any file that opened: it must not throw, it must return the structural
    ///     findings, and it must not report problems on files that are healthy.
    /// </summary>
    [TestClass]
    public class PstFileValidateTests
    {
        // The first AMap page is at 0x4400; every further page follows after the 253,952 bytes the previous one covers.
        private const int FirstAMapPageOffset = 0x4400;

        private const int AMapCoverage = 253952;

        private const int AMapDataBytes = 496;

        private static byte[] CreateMultiPagePst()
        {
            using (var stream = new MemoryStream())
            {
                var file = new PstFile(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                file.NodeDatabase.SetNodeData(node, new byte[700 * 1024]);
                file.Write();
                return stream.ToArray();
            }
        }

        [TestMethod]
        public void Validate_HealthyFileWithSeveralAMapPages_ReportsNoIssues()
        {
            var data = CreateMultiPagePst();
            Assert.IsTrue(data.Length > FirstAMapPageOffset + 2 * AMapCoverage, "Test prerequisite: more than two AMap pages.");

            var file = new PstFile(new MemoryStream(data));
            var results = file.Validate();

            Assert.AreEqual(0, results.Issues.Count, string.Join("; ", results.Issues.Take(5).Select(i => i.Message)));
        }

        [TestMethod]
        public void AMap_ReadAllPagesAfterFirst_LoadsEveryPageFromItsOwnPosition()
        {
            var data = CreateMultiPagePst();
            var file = new PstFile(new MemoryStream(data));
            var amap = file.Allocator.AMap;

            amap.ReadAllPagesAfterFirst(file.Stream);

            int expectedPages = (data.Length - FirstAMapPageOffset) / AMapCoverage;
            Assert.IsTrue(expectedPages >= 3);
            Assert.AreEqual(expectedPages, amap.Pages.Count);
            for (int page = 0; page < expectedPages; page++)
            {
                // Bit 0 of an AMap page is the most significant bit of its first byte.
                var expected = new List<int>();
                int offset = FirstAMapPageOffset + page * AMapCoverage;
                for (int bit = 0; bit < AMapDataBytes * 8; bit++)
                {
                    if (((data[offset + bit / 8] >> (7 - bit % 8)) & 1) == 1)
                    {
                        expected.Add(bit);
                    }
                }

                CollectionAssert.AreEqual(expected, amap.Pages[page].GetAllocatedBlockIndexes(), "AMap page " + page);
                Assert.AreEqual(page, amap.Pages[page].AMapPageIndex);
            }
        }

        [TestMethod]
        public void Validate_ReturnsStructuralFindingsAndDoesNotAccumulateThemAcrossCalls()
        {
            var data = CreateMultiPagePst();
            data[30] ^= 0xFF; // inside the part of the header covered by the partial CRC

            var file = new PstFile(new MemoryStream(data));
            var first = file.Validate();
            var second = file.Validate();

            Assert.IsTrue(first.Issues.Any(i => i.Message.Contains("Header CRC")), "The header corruption must be reported.");
            Assert.AreEqual(first.Issues.Count, second.Issues.Count);
        }

        [TestMethod]
        public void Validate_WhenAnAMapPageHasNoAllocations_ReportsErrorsInsteadOfThrowing()
        {
            var data = CreateMultiPagePst();
            int offset = FirstAMapPageOffset + 1 * AMapCoverage;
            for (int i = 0; i < AMapDataBytes; i++)
            {
                data[offset + i] = 0;
            }

            var file = new PstFile(new MemoryStream(data));
            var results = file.Validate();

            Assert.IsTrue(results.Issues.Any(i => i.Severity == ValidationSeverity.Error));
        }

        [TestMethod]
        public void BlockReferenceCounts_EveryBlockReferencedOnceHasReferenceCountTwo()
        {
            // A BBT entry's reference count is the number of references to the block plus one (the rule that holds
            // for every block of the Outlook-written files checked). The file has an X block, so blocks are referenced
            // from a node and from an X block.
            var file = new PstFile(new MemoryStream(CreateMultiPagePst()));

            var counts = file.NodeDatabase.GetBlockReferenceCounts();

            Assert.IsTrue(file.NodeDatabase.LargeBlocks.XBlocks.Count > 0, "Test prerequisite: an X block exists.");
            foreach (var entry in file.NodeDatabase.Blocks.Values)
            {
                long blockId = entry.BlockReference.BlockIdValue;
                Assert.IsTrue(counts.ContainsKey(blockId), "Block 0x" + blockId.ToString("X") + " has no reference.");
                Assert.AreEqual(counts[blockId] + 1, (int)entry.ReferenceCount, "Block 0x" + blockId.ToString("X"));
            }
        }

        [TestMethod]
        public void PstValidator_WhenOneValidatorThrows_RecordsItAndRunsTheOthers()
        {
            var file = new PstFile(new MemoryStream(CreateMultiPagePst()));
            var after = new RecordingValidator();
            var validator = new PstValidator(file, new IValidator[] { new ThrowingValidator(), after });

            validator.Validate();

            Assert.IsTrue(after.Ran, "The validator after the failing one must still run.");
            var issue = validator.Results.Issues.Single();
            Assert.AreEqual(ValidationSeverity.Error, issue.Severity);
            StringAssert.Contains(issue.Message, "ThrowingValidator");
            StringAssert.Contains(issue.Message, "boom");
        }

        private class ThrowingValidator : IValidator
        {
            public bool IsValid()
            {
                return false;
            }

            public void Validate()
            {
                throw new InvalidOperationException("boom");
            }

            public ValidationResults Results
            {
                get { return new ValidationResults(); }
            }
        }

        private class RecordingValidator : IValidator
        {
            public bool Ran { get; private set; }

            public bool IsValid()
            {
                return true;
            }

            public void Validate()
            {
                this.Ran = true;
            }

            public ValidationResults Results
            {
                get { return new ValidationResults(); }
            }
        }
    }
}
