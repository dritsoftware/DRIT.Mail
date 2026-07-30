namespace DRIT.Mail.Pst.UnitTest.Shared.Bytes
{
    using DRIT.Mail.Pst.Shared.Bytes;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for the internal <see cref="BitInfo"/> class.
    ///     Accessible because DRIT.Mail.dll declares InternalsVisibleTo for this test assembly.
    /// </summary>
    [TestClass]
    public class BitInfoTests
    {
        // ------------------------------------------------------------------ //
        //  Constructors
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Constructor_Byte_SetsValueProperty()
        {
            var info = new BitInfo(0b10110011);
            Assert.AreEqual((byte)0b10110011, info.Value);
        }

        [TestMethod]
        public void Constructor_ByteAndPosition_SetsBothProperties()
        {
            var info = new BitInfo(0xAB, 42L);
            Assert.AreEqual((byte)0xAB, info.Value);
            Assert.AreEqual(42L, info.Position);
        }

        // ------------------------------------------------------------------ //
        //  Indexer — get
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Indexer_Get_BitSetAtZero_ReturnsTrue()
        {
            var info = new BitInfo(0b00000001);
            Assert.IsTrue(info[0]);
        }

        [TestMethod]
        public void Indexer_Get_BitClearAtZero_ReturnsFalse()
        {
            var info = new BitInfo(0b11111110);
            Assert.IsFalse(info[0]);
        }

        [TestMethod]
        public void Indexer_Get_BitSetAtSeven_ReturnsTrue()
        {
            var info = new BitInfo(0b10000000);
            Assert.IsTrue(info[7]);
        }

        [TestMethod]
        public void Indexer_Get_AllBitsClear_AllReturnFalse()
        {
            var info = new BitInfo(0x00);
            for (int i = 0; i < 8; i++)
            {
                Assert.IsFalse(info[i], $"Expected bit {i} to be false");
            }
        }

        // ------------------------------------------------------------------ //
        //  Indexer — set
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Indexer_Set_TrueBit_SetsBitInValue()
        {
            var info = new BitInfo(0x00);

            info[3] = true;

            Assert.IsTrue(info[3]);
            Assert.AreEqual((byte)(1 << 3), info.Value);
        }

        [TestMethod]
        public void Indexer_Set_FalseBit_ClearsBitInValue()
        {
            var info = new BitInfo(0xFF);

            info[3] = false;

            Assert.IsFalse(info[3]);
            Assert.AreEqual((byte)(0xFF & ~(1 << 3)), info.Value);
        }

        [TestMethod]
        public void Indexer_Set_RoundTrip_SetThenClear_RestoresZero()
        {
            var info = new BitInfo(0x00);
            info[5] = true;
            info[5] = false;
            Assert.AreEqual(0x00, info.Value);
        }

        // ------------------------------------------------------------------ //
        //  ToString
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void ToString_AnyByte_ReturnsEightCharString()
        {
            var info = new BitInfo(0b10110011);
            string s = info.ToString();
            Assert.AreEqual(8, s.Length);
        }

        [TestMethod]
        public void ToString_Zero_ReturnsAllZeros()
        {
            var info = new BitInfo(0x00);
            Assert.AreEqual("00000000", info.ToString());
        }

        [TestMethod]
        public void ToString_0xFF_ReturnsAllOnes()
        {
            var info = new BitInfo(0xFF);
            Assert.AreEqual("11111111", info.ToString());
        }

        [TestMethod]
        public void ToString_MostSignificantBitSet_StartsWithOne()
        {
            var info = new BitInfo(0b10000000);
            string s = info.ToString();
            // bits are printed MSB first (index 7 down to 0)
            Assert.AreEqual('1', s[0]);
        }
    }
}
