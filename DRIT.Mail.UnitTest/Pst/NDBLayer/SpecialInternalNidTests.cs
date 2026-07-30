namespace DRIT.Mail.Pst.UnitTest.NDBLayer
{
    using DRIT.Mail.Pst.NDBLayer;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Tests for <see cref="SpecialInternalNid"/> constant correctness per [MS-PST] §2.4.1.
    /// </summary>
    [TestClass]
    public class SpecialInternalNidTests
    {
        // ------------------------------------------------------------------ //
        //  P2.3 — NID_ROOT_ASSOC_CONTENTS_TABLE was incorrectly set to 0x12E,
        //          the same value as NID_ROOT_CONTENTS_TABLE.  The spec defines
        //          them as two distinct consecutive values (§2.4.1):
        //            NID_ROOT_CONTENTS_TABLE       = 0x12E
        //            NID_ROOT_ASSOC_CONTENTS_TABLE = 0x12F
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void NID_ROOT_CONTENTS_TABLE_HasCorrectValue()
        {
            Assert.AreEqual(0x12Eu, (uint)SpecialInternalNid.NID_ROOT_CONTENTS_TABLE,
                "NID_ROOT_CONTENTS_TABLE must equal 0x12E per [MS-PST] §2.4.1.");
        }

        [TestMethod]
        public void NID_ROOT_ASSOC_CONTENTS_TABLE_HasCorrectValue()
        {
            Assert.AreEqual(0x12Fu, (uint)SpecialInternalNid.NID_ROOT_ASSOC_CONTENTS_TABLE,
                "NID_ROOT_ASSOC_CONTENTS_TABLE must equal 0x12F per [MS-PST] §2.4.1.");
        }

        [TestMethod]
        public void NID_ROOT_CONTENTS_TABLE_And_NID_ROOT_ASSOC_CONTENTS_TABLE_AreDistinct()
        {
            Assert.AreNotEqual(
                SpecialInternalNid.NID_ROOT_CONTENTS_TABLE,
                SpecialInternalNid.NID_ROOT_ASSOC_CONTENTS_TABLE,
                "NID_ROOT_CONTENTS_TABLE and NID_ROOT_ASSOC_CONTENTS_TABLE must be distinct values.");
        }
    }
}
