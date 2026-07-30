namespace DRIT.Mail.Pst.UnitTest.Shared.Bytes
{
    using System.Collections;

    using DRIT.Mail.Pst.Shared.Bytes;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="BitArrayExtensions"/>.
    /// </summary>
    [TestClass]
    public class BitArrayExtensionsTests
    {
        // ------------------------------------------------------------------ //
        //  GetByteArray
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetByteArray_EightBits_ReturnsOneByte()
        {
            var bits = new BitArray(new byte[] { 0b10101010 });

            byte[] result = bits.GetByteArray();

            Assert.AreEqual(1, result.Length);
            Assert.AreEqual(0b10101010, result[0]);
        }

        [TestMethod]
        public void GetByteArray_AllZeroBits_ReturnsByteZero()
        {
            var bits = new BitArray(8, false);
            byte[] result = bits.GetByteArray();

            Assert.AreEqual(1, result.Length);
            Assert.AreEqual(0x00, result[0]);
        }

        [TestMethod]
        public void GetByteArray_AllOneBits_ReturnsFFByte()
        {
            var bits = new BitArray(8, true);
            byte[] result = bits.GetByteArray();

            Assert.AreEqual(1, result.Length);
            Assert.AreEqual(0xFF, result[0]);
        }

        // ------------------------------------------------------------------ //
        //  GetInt32
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetInt32_KnownBitArray_ReturnsExpectedInteger()
        {
            // 32-bit value with bit 0 set → integer 1
            var bits = new BitArray(32, false);
            bits[0] = true;

            int result = bits.GetInt32();

            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void GetInt32_AllZeroBits_ReturnsZero()
        {
            var bits = new BitArray(32, false);
            Assert.AreEqual(0, bits.GetInt32());
        }

        // ------------------------------------------------------------------ //
        //  Reverse
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Reverse_TwoBlocksOfEight_SwapsBlocks()
        {
            // First block = 0xFF, second block = 0x00 → after reverse: 0x00, 0xFF
            var bits = new BitArray(new byte[] { 0xFF, 0x00 });

            bits.Reverse(8);

            byte[] result = bits.GetByteArray();
            Assert.AreEqual(0x00, result[0]);
            Assert.AreEqual(0xFF, result[1]);
        }

        // ------------------------------------------------------------------ //
        //  ShiftArithmeticallyRight
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void ShiftArithmeticallyRight_ShiftsByOne_MovesHighBitToLow()
        {
            // 0b00000010 → shift right 1 → 0b00000001
            var bits = new BitArray(new byte[] { 0b00000010 });

            bits.ShiftArithmeticallyRight(1);

            byte[] result = bits.GetByteArray();
            Assert.AreEqual(0b00000001, result[0]);
        }

        [TestMethod]
        public void ShiftArithmeticallyRight_ShiftByZero_IsNoOp()
        {
            var bits = new BitArray(new byte[] { 0b10110011 });

            bits.ShiftArithmeticallyRight(0);

            byte[] result = bits.GetByteArray();
            Assert.AreEqual(0b10110011, result[0]);
        }

        // ------------------------------------------------------------------ //
        //  ShiftArithmeticallyLeft
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void ShiftArithmeticallyLeft_ShiftsByOne_MovesLowBitUp()
        {
            // 0b00000001 → shift left 1 → 0b00000010
            var bits = new BitArray(new byte[] { 0b00000001 });

            bits.ShiftArithmeticallyLeft(1);

            byte[] result = bits.GetByteArray();
            Assert.AreEqual(0b00000010, result[0]);
        }
    }
}
