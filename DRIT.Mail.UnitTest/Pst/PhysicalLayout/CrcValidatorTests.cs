namespace DRIT.Mail.Pst.UnitTest.PhysicalLayout
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class CrcValidatorTests
    {
        [TestMethod]
        public void Constructor_WithValidFile_CreatesInstance()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var validator = new CrcValidator(file);

                Assert.IsNotNull(validator);
            }
        }

        [TestMethod]
        public void Validate_BlankPst_IsValid()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var validator = new CrcValidator(file);

                validator.Validate();

                Assert.IsTrue(validator.IsValid());
            }
        }

        [TestMethod]
        public void Validate_BlankPst_HasNoErrors()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var validator = new CrcValidator(file);

                validator.Validate();

                Assert.AreEqual(0, validator.Results.Items.Count);
            }
        }

        [TestMethod]
        public void Validate_PstWithNode_IsValid()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                file.NodeDatabase.SetNodeData(node, new byte[] { 0x01, 0x02, 0x03, 0x04 });
                file.NodeDatabase.Write();

                var validator = new CrcValidator(file);
                validator.Validate();

                Assert.IsTrue(validator.IsValid());
            }
        }

        [TestMethod]
        public void IsValid_BeforeValidate_ReturnsTrue()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var validator = new CrcValidator(file);

                Assert.IsTrue(validator.IsValid());
            }
        }
    }
}
