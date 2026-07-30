namespace DRIT.Mail.Pst.UnitTest.PhysicalLayout
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AllocationValidatorTests
    {
        /// <summary>
        ///     Creates a PST, writes it to a stream, then re-opens it so the AMap pages
        ///     are read back from the stream.  AllocationValidator.Validate() requires a
        ///     fully persisted PST (it calls ReadAllPagesAfterFirst internally).
        /// </summary>
        private static PstFile CreateWrittenPstFile(MemoryStream stream)
        {
            using (var buildStream = new MemoryStream())
            {
                var built = new PstFile(buildStream);
                built.Write();
                buildStream.Position = 0;
                buildStream.CopyTo(stream);
            }
            stream.Position = 0;
            return new PstFile(stream);
        }

        private static PstFile CreateWrittenPstFileWithNode(MemoryStream stream)
        {
            using (var buildStream = new MemoryStream())
            {
                var built = new PstFile(buildStream);
                var node = built.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                built.NodeDatabase.SetNodeData(node, new byte[] { 0x01, 0x02, 0x03, 0x04 });
                built.Write();
                buildStream.Position = 0;
                buildStream.CopyTo(stream);
            }
            stream.Position = 0;
            return new PstFile(stream);
        }

        [TestMethod]
        public void Validate_ConsistentAllocation_NoErrors()
        {
            using (var stream = new MemoryStream())
            {
                var file = CreateWrittenPstFile(stream);
                var validator = new AllocationValidator(file);

                validator.Validate();

                Assert.AreEqual(0, validator.Results.Items.Count);
            }
        }

        [TestMethod]
        public void IsValid_AfterValidate_WithConsistentFile_ReturnsTrue()
        {
            using (var stream = new MemoryStream())
            {
                var file = CreateWrittenPstFile(stream);
                var validator = new AllocationValidator(file);

                validator.Validate();

                Assert.IsTrue(validator.IsValid());
            }
        }

        [TestMethod]
        public void Validate_ConsistentAllocation_ValidPageAllocations_ArePopulated()
        {
            using (var stream = new MemoryStream())
            {
                var file = CreateWrittenPstFile(stream);
                var validator = new AllocationValidator(file);

                validator.Validate();

                Assert.IsTrue(validator.ValidPageAllocations.Count > 0);
            }
        }

        [TestMethod]
        public void Validate_PstWithNode_BlocksShouldBeAllocated_IsEmpty()
        {
            using (var stream = new MemoryStream())
            {
                var file = CreateWrittenPstFileWithNode(stream);
                var validator = new AllocationValidator(file);

                validator.Validate();

                Assert.AreEqual(0, validator.BlocksShouldBeAllocated.Count);
            }
        }

        [TestMethod]
        public void Validate_PstWithNode_ValidBlockAllocations_ArePopulated()
        {
            using (var stream = new MemoryStream())
            {
                var file = CreateWrittenPstFileWithNode(stream);
                var validator = new AllocationValidator(file);

                validator.Validate();

                Assert.IsTrue(validator.ValidBlockAllocations.Count > 0);
            }
        }

        [TestMethod]
        public void Constructor_WithValidationResults_UsesProvidedResults()
        {
            using (var stream = new MemoryStream())
            {
                var file = CreateWrittenPstFile(stream);
                var results = new DRIT.Mail.Pst.Validation.ValidationResults();
                var validator = new AllocationValidator(file, results);

                validator.Validate();

                Assert.AreSame(results, validator.Results);
            }
        }
    }
}
