namespace DRIT.Mail.Pst.UnitTest.Shared.Bytes
{
    using System;

    using DRIT.Mail.Pst.Shared.Bytes;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for the internal <see cref="BitManipulation"/> class.
    ///     Accessible because DRIT.Mail.dll declares InternalsVisibleTo for this test assembly.
    /// </summary>
    [TestClass]
    public class BitManipulationTests
    {
        // ------------------------------------------------------------------ //
        //  GetBit — byte overload
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetBit_Byte_BitSetAtOffset0_ReturnsTrue()
        {
            Assert.IsTrue(BitManipulation.GetBit((byte)0b00000001, 0));
        }

        [TestMethod]
        public void GetBit_Byte_BitClearAtOffset0_ReturnsFalse()
        {
            Assert.IsFalse(BitManipulation.GetBit((byte)0b00000000, 0));
        }

        [TestMethod]
        public void GetBit_Byte_BitSetAtOffset7_ReturnsTrue()
        {
            Assert.IsTrue(BitManipulation.GetBit((byte)0b10000000, 7));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void GetBit_Byte_OffsetOutOfRange_Throws()
        {
            BitManipulation.GetBit((byte)0, 8);
        }

        // ------------------------------------------------------------------ //
        //  GetBit — ushort overload
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetBit_Ushort_BitSetAtOffset15_ReturnsTrue()
        {
            Assert.IsTrue(BitManipulation.GetBit((ushort)0x8000, 15));
        }

        [TestMethod]
        public void GetBit_Ushort_BitClearAtOffset15_ReturnsFalse()
        {
            Assert.IsFalse(BitManipulation.GetBit((ushort)0x0000, 15));
        }

        // ------------------------------------------------------------------ //
        //  GetBit — int overload
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetBit_Int_BitSetAtOffset0_ReturnsTrue()
        {
            Assert.IsTrue(BitManipulation.GetBit(1, 0));
        }

        [TestMethod]
        public void GetBit_Int_BitClearAtOffset31_ReturnsFalse()
        {
            Assert.IsFalse(BitManipulation.GetBit(0, 31));
        }

        // ------------------------------------------------------------------ //
        //  GetBit — uint overload
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetBit_Uint_BitSetAtOffset0_ReturnsTrue()
        {
            Assert.IsTrue(BitManipulation.GetBit(1u, 0));
        }

        // ------------------------------------------------------------------ //
        //  SetBit — byte overload
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void SetBit_Byte_SetToBitTrue_SetsCorrectly()
        {
            byte result = BitManipulation.SetBit((byte)0, 0, true);
            Assert.AreEqual((byte)1, result);
        }

        [TestMethod]
        public void SetBit_Byte_SetToBitFalse_ClearsCorrectly()
        {
            byte result = BitManipulation.SetBit((byte)0xFF, 0, false);
            Assert.AreEqual((byte)0xFE, result);
        }

        [TestMethod]
        public void SetBit_Byte_RoundTrip_SetThenClear()
        {
            byte value = 0b00000000;
            value = BitManipulation.SetBit(value, 3, true);
            Assert.IsTrue(BitManipulation.GetBit(value, 3));
            value = BitManipulation.SetBit(value, 3, false);
            Assert.IsFalse(BitManipulation.GetBit(value, 3));
        }

        // ------------------------------------------------------------------ //
        //  SetBit — int overload
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void SetBit_Int_SetToBitTrue_SetsCorrectly()
        {
            int result = BitManipulation.SetBit(0, 1, true);
            Assert.AreEqual(2, result);
        }

        [TestMethod]
        public void SetBit_Int_SetToBitFalse_ClearsCorrectly()
        {
            int result = BitManipulation.SetBit(0b111, 1, false);
            Assert.AreEqual(0b101, result);
        }

        // ------------------------------------------------------------------ //
        //  GetBits — byte overload
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetBits_Byte_ExtractsCorrectBitRange()
        {
            // bits 1..2 of 0b00001110 = 0b11 = 3
            int result = BitManipulation.GetBits((byte)0b00001110, 1, 2);
            Assert.AreEqual(3, result);
        }

        [TestMethod]
        public void GetBits_Byte_ZeroLengthReturnsZero()
        {
            int result = BitManipulation.GetBits((byte)0xFF, 0, 0);
            Assert.AreEqual(0, result);
        }

        // ------------------------------------------------------------------ //
        //  GetBits — int overload
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetBits_Int_ExtractsCorrectBitRange()
        {
            // bits 4..7 of 0b11110000 = 0b1111 = 15
            int result = BitManipulation.GetBits(0b11110000, 4, 4);
            Assert.AreEqual(15, result);
        }

        // ------------------------------------------------------------------ //
        //  ReverseBits
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void ReverseBits_KnownByte_ReturnsReversedByte()
        {
            // 0b10000000 reversed = 0b00000001
            byte result = BitManipulation.ReverseBits(0b10000000);
            Assert.AreEqual((byte)0b00000001, result);
        }

        [TestMethod]
        public void ReverseBits_Palindrome_ReturnsSameValue()
        {
            // 0b10011001 is a palindrome
            byte result = BitManipulation.ReverseBits(0b10011001);
            Assert.AreEqual((byte)0b10011001, result);
        }
    }
}
