namespace DRIT.Mail.Pst.UnitTest.LTPLayer.HeapOnNode
{
    using System.Linq;

    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.Validation;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Invalid heap headers must be recorded as validation issues, never thrown.
    /// </summary>
    [TestClass]
    public class HeapOnNodeValidatorTests
    {
        private static HeapOnNodeHeader ValidHeader()
        {
            return new HeapOnNodeHeader
            {
                ibHnpm = 0x10,
                bSig = 0xEC,
                bClientSig = HeapClientSignature.PropertyContext,
                hidUserRoot = 0x20,
            };
        }

        [TestMethod]
        public void ValidateHeader_ValidHeader_RecordsNoIssues()
        {
            var validator = new HeapOnNodeValidator(null);

            validator.ValidateHeader(ValidHeader(), 100);

            Assert.AreEqual(0, validator.ValidationResults.Issues.Count);
        }

        [TestMethod]
        public void ValidateHeader_WrongSignature_RecordsErrorWithTheValue()
        {
            var validator = new HeapOnNodeValidator(null);
            var header = ValidHeader();
            header.bSig = 0x5A;

            validator.ValidateHeader(header, 100);

            var issue = validator.ValidationResults.Issues.Single();
            Assert.AreEqual(ValidationSeverity.Error, issue.Severity);
            StringAssert.Contains(issue.Message, "0x5A");
        }

        [TestMethod]
        public void ValidateHeader_UndefinedClientSignature_RecordsErrorInsteadOfThrowing()
        {
            var validator = new HeapOnNodeValidator(null);
            var header = ValidHeader();
            header.bClientSig = (HeapClientSignature)0x01;

            validator.ValidateHeader(header, 100);

            var issue = validator.ValidationResults.Issues.Single();
            Assert.AreEqual(ValidationSeverity.Error, issue.Severity);
            StringAssert.Contains(issue.Message, "bClientSig");
            StringAssert.Contains(issue.Message, "0x01");
        }

        [TestMethod]
        public void ValidateHeader_EveryDefinedClientSignatureIsAccepted()
        {
            foreach (HeapClientSignature signature in System.Enum.GetValues(typeof(HeapClientSignature)))
            {
                var validator = new HeapOnNodeValidator(null);
                var header = ValidHeader();
                header.bClientSig = signature;

                validator.ValidateHeader(header, 100);

                Assert.AreEqual(0, validator.ValidationResults.Issues.Count, signature.ToString());
            }
        }
    }
}
