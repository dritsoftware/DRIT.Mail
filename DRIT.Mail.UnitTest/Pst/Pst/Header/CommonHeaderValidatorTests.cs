namespace DRIT.Mail.Pst.UnitTest.Pst.Header
{
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="CommonHeaderValidator"/> covering the P4.1
    ///     relaxation of <c>bPlatformCreate</c> / <c>bPlatformAccess</c> validation.
    ///
    ///     [MS-PST] §2.2.2.6: these fields are <em>reserved</em>.  Implementations
    ///     SHOULD write 0x01, but readers SHOULD NOT reject files whose value differs.
    ///     The library therefore demotes non-standard values from hard errors to
    ///     informational warnings stored in <see cref="CommonHeaderValidator.Results"/>.
    /// </summary>
    [TestClass]
    public class CommonHeaderValidatorTests
    {
        // ------------------------------------------------------------------ //
        //  Helpers
        // ------------------------------------------------------------------ //

        private static UnicodeHeader BuildValidHeader()
        {
            var h = new UnicodeHeader();
            UnicodeHeaderTests.BuildSampleCommonHeader(h);   // sets bPlatformCreate=0x01, bPlatformAccess=0x01
            return h;
        }

        // ------------------------------------------------------------------ //
        //  Standard values — no warnings, IsValid() == true
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void IsValid_WithStandardPlatformValues_ReturnsTrue()
        {
            var h = BuildValidHeader();
            var validator = new CommonHeaderValidator(h);

            Assert.IsTrue(validator.IsValid());
        }

        [TestMethod]
        public void IsValid_WithStandardPlatformValues_AddsNoWarnings()
        {
            var h = BuildValidHeader();
            var validator = new CommonHeaderValidator(h);
            validator.IsValid();

            Assert.AreEqual(0, validator.Results.Items.Count,
                "Standard bPlatformCreate/bPlatformAccess values must not produce warnings.");
        }

        // ------------------------------------------------------------------ //
        //  Non-standard bPlatformCreate — warning, not an error
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void IsValid_WithNonStandardPlatformCreate_ReturnsTrue()
        {
            var h = BuildValidHeader();
            h.bPlatformCreate = 0x00;
            var validator = new CommonHeaderValidator(h);

            Assert.IsTrue(validator.IsValid(),
                "Non-standard bPlatformCreate must not cause IsValid() to return false.");
        }

        [TestMethod]
        public void IsValid_WithNonStandardPlatformCreate_AddsWarningContainingFieldName()
        {
            var h = BuildValidHeader();
            h.bPlatformCreate = 0x02;
            var validator = new CommonHeaderValidator(h);
            validator.IsValid();

            Assert.AreEqual(1, validator.Results.Items.Count,
                "Exactly one warning must be added for a non-standard bPlatformCreate.");
            StringAssert.Contains(validator.Results.Items[0], "bPlatformCreate",
                "Warning must identify the offending field by name.");
        }

        // ------------------------------------------------------------------ //
        //  Non-standard bPlatformAccess — warning, not an error
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void IsValid_WithNonStandardPlatformAccess_ReturnsTrue()
        {
            var h = BuildValidHeader();
            h.bPlatformAccess = 0x00;
            var validator = new CommonHeaderValidator(h);

            Assert.IsTrue(validator.IsValid(),
                "Non-standard bPlatformAccess must not cause IsValid() to return false.");
        }

        [TestMethod]
        public void IsValid_WithNonStandardPlatformAccess_AddsWarningContainingFieldName()
        {
            var h = BuildValidHeader();
            h.bPlatformAccess = 0x03;
            var validator = new CommonHeaderValidator(h);
            validator.IsValid();

            Assert.AreEqual(1, validator.Results.Items.Count,
                "Exactly one warning must be added for a non-standard bPlatformAccess.");
            StringAssert.Contains(validator.Results.Items[0], "bPlatformAccess",
                "Warning must identify the offending field by name.");
        }

        // ------------------------------------------------------------------ //
        //  Both non-standard — two warnings, still valid
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void IsValid_WithBothNonStandardPlatformFields_ReturnsTrueAndAddsTwoWarnings()
        {
            var h = BuildValidHeader();
            h.bPlatformCreate = 0x02;
            h.bPlatformAccess = 0x02;
            var validator = new CommonHeaderValidator(h);

            Assert.IsTrue(validator.IsValid(),
                "Non-standard platform bytes must not make IsValid() return false.");
            Assert.AreEqual(2, validator.Results.Items.Count,
                "One warning per non-standard field must be added (two fields → two warnings).");
        }

        // ------------------------------------------------------------------ //
        //  Invalid magic still causes IsValid() to return false (regression guard)
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void IsValid_WithInvalidDwMagic_ReturnsFalse()
        {
            var h = BuildValidHeader();
            h.dwMagic = 0x00000000;
            var validator = new CommonHeaderValidator(h);

            Assert.IsFalse(validator.IsValid(),
                "An invalid dwMagic must still cause IsValid() to return false.");
        }

        // ------------------------------------------------------------------ //
        //  Sprint 3 — ClientSignatureType property
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void ClientSignatureType_PST_ReturnsPst()
        {
            var h = BuildValidHeader();

            // BuildSampleCommonHeader sets wMagicClient to the PST bytes (0x53, 0x4D)
            Assert.AreEqual(DRIT.Mail.Pst.PhysicalLayout.Header.ClientSignatureType.Pst,
                h.ClientSignatureType);
        }

        [TestMethod]
        public void ClientSignatureType_OST_ReturnsOst()
        {
            var h = BuildValidHeader();
            h.ClientSignatureType = DRIT.Mail.Pst.PhysicalLayout.Header.ClientSignatureType.Ost;

            Assert.AreEqual(DRIT.Mail.Pst.PhysicalLayout.Header.ClientSignatureType.Ost,
                h.ClientSignatureType);
        }

        [TestMethod]
        public void ClientSignatureType_Unknown_ReturnsNull()
        {
            var h = BuildValidHeader();
            // Set wMagicClient to an unrecognised value
            h.wMagicClient = 0xFFFF;

            Assert.IsNull(h.ClientSignatureType);
        }
    }
}
