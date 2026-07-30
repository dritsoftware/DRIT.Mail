namespace DRIT.Mail.Pst.UnitTest.NDBLayer
{
    using System.IO;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="NodeDatabaseValidator"/> covering the NID high-water mark
    ///     validation restored by P3.1.
    ///
    ///     The validator checks that <c>rgnid[type]</c> in the header is always &gt;= the highest
    ///     NID index seen for that type across all top-level nodes and subnodes
    ///     ([MS-PST] §2.2.2.6).
    /// </summary>
    [TestClass]
    public class NodeDatabaseValidatorTests
    {
        // ------------------------------------------------------------------ //
        //  Helpers
        // ------------------------------------------------------------------ //

        private static NodeDatabaseValidator CreateValidator(PstFile file)
        {
            return new NodeDatabaseValidator(file.NodeDatabase);
        }

        // ------------------------------------------------------------------ //
        //  P3.1 tests
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Validate_BlankFile_NoNidHighWaterMarkErrors()
        {
            // A freshly created blank file has no user nodes.
            // The header counters are at their BuildRgnid() base values (>= 0).
            // Validation must report no high-water mark errors.
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var validator = CreateValidator(file);

                validator.Validate();

                foreach (var item in validator.Results.Items)
                    Assert.IsFalse(item.Contains("Header NID high-water mark is too low"),
                        $"Unexpected high-water mark error on blank file: {item}");
            }
        }

        [TestMethod]
        public void Validate_AfterAddingNodes_NoNidHighWaterMarkErrors()
        {
            // After allocating several nodes the counters are updated by AllocateNextNodeId.
            // The validator must find no high-water mark violations.
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_FOLDER);
                file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var validator = CreateValidator(file);
                validator.Validate();

                foreach (var item in validator.Results.Items)
                    Assert.IsFalse(item.Contains("Header NID high-water mark is too low"),
                        $"Unexpected high-water mark error after normal allocation: {item}");
            }
        }

        [TestMethod]
        public void Validate_WithHeaderCounterBelowActualMaxNidIndex_ReportsError()
        {
            // Allocate a node (which sets the counter), then manually lower the counter so it
            // falls below the NID index already in the NBT — the validator must detect this.
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);

                // Force the header counter for NORMAL_MESSAGE below the allocated NID index.
                uint nidIndex = node.NbtEntry.Nid.NidIndex;
                Assert.IsTrue(nidIndex > 0, "Test prerequisite: node must have a non-zero NID index.");

                file.NodeDatabase.File.Header.NodeIdCounters[(int)NidType.NID_TYPE_NORMAL_MESSAGE] = nidIndex - 1;

                var validator = CreateValidator(file);
                validator.Validate();

                bool errorFound = false;
                foreach (var item in validator.Results.Items)
                {
                    if (item.Contains("Header NID high-water mark is too low"))
                    {
                        errorFound = true;
                        break;
                    }
                }

                Assert.IsTrue(errorFound,
                    "Validator must report an error when header NID counter is below the max NID index in the NBT.");
            }
        }

        [TestMethod]
        public void Validate_WithHeaderCounterAboveActualMaxNidIndex_NoError()
        {
            // A counter higher than any existing NID index is valid (nodes may have been deleted).
            // The validator must NOT report an error in this case.
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                // Raise the counter well above what was allocated — this is normal after deletions.
                file.NodeDatabase.File.Header.NodeIdCounters[(int)NidType.NID_TYPE_INTERNAL] = 0xFFFF;

                var validator = CreateValidator(file);
                validator.Validate();

                foreach (var item in validator.Results.Items)
                    Assert.IsFalse(item.Contains("Header NID high-water mark is too low"),
                        $"A counter higher than any existing NID index must not produce an error: {item}");
            }
        }

        [TestMethod]
        public void Validate_HeaderCounterEqualToMaxNidIndex_NoError()
        {
            // Counter exactly equal to the max NID index is also valid.
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_FOLDER);

                uint nidIndex = node.NbtEntry.Nid.NidIndex;
                // Set counter exactly to the allocated NID index (the minimum valid value).
                file.NodeDatabase.File.Header.NodeIdCounters[(int)NidType.NID_TYPE_NORMAL_FOLDER] = nidIndex;

                var validator = CreateValidator(file);
                validator.Validate();

                foreach (var item in validator.Results.Items)
                    Assert.IsFalse(item.Contains("Header NID high-water mark is too low"),
                        $"Counter equal to max NID index must not produce an error: {item}");
            }
        }

        [TestMethod]
        public void Validate_ConsistentDatabase_ReturnsNoReferenceErrors()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node1 = file.NodeDatabase.AddNodeWithData(NidType.NID_TYPE_INTERNAL, new byte[] { 1, 2, 3, 4 });
                var node2 = file.NodeDatabase.AddNodeWithData(NidType.NID_TYPE_NORMAL_MESSAGE, new byte[] { 5, 6, 7, 8 });

                node1.Block.ReferenceCount = 2;
                node2.Block.ReferenceCount = 2;

                var validator = CreateValidator(file);
                validator.Validate();

                foreach (var item in validator.Results.Items)
                {
                    Assert.IsFalse(item.Contains("Couldn't find BBT entry in the RBT"),
                        $"Unexpected missing-reference error: {item}");
                    Assert.IsFalse(item.Contains("has different refcount in RBT"),
                        $"Unexpected refcount mismatch error: {item}");
                }
            }
        }

        [TestMethod]
        public void Validate_OrphanedBlock_ReportsError()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                var blockIdValue = file.NodeDatabase.AllocateNextBlockId();
                var orphanedEntry = file.NodeDatabase.CreateBBTEntry(blockIdValue, 0, 64);
                orphanedEntry.ReferenceCount = 1;
                orphanedEntry.UnalignedBlockSize = 64;
                file.NodeDatabase.Blocks.Add(blockIdValue, orphanedEntry);

                var validator = CreateValidator(file);
                validator.Validate();

                bool errorFound = false;
                foreach (var item in validator.Results.Items)
                {
                    if (item.Contains("Couldn't find BBT entry in the RBT"))
                    {
                        errorFound = true;
                        break;
                    }
                }

                Assert.IsTrue(errorFound, "Validator must report orphaned blocks without non-page references.");
            }
        }

        [TestMethod]
        public void Validate_CorruptedReferenceCount_ReportsError()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNodeWithData(NidType.NID_TYPE_INTERNAL, new byte[] { 1, 2, 3, 4, 5 });

                node.Block.ReferenceCount = 99;

                var validator = CreateValidator(file);
                validator.Validate();

                bool errorFound = false;
                foreach (var item in validator.Results.Items)
                {
                    if (item.Contains("has different refcount in RBT"))
                    {
                        errorFound = true;
                        break;
                    }
                }

                Assert.IsTrue(errorFound, "Validator must report mismatched block reference count.");
            }
        }
    }
}
