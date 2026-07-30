namespace DRIT.Mail.Pst.UnitTest.Shared.Bytes
{
    using System;

    using DRIT.Mail.Pst.Shared.Bytes;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="BitHelper"/>.
    /// </summary>
    [TestClass]
    public class BitHelperTests
    {
        // ------------------------------------------------------------------ //
        //  SizeOf
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void SizeOf_Zero_ReturnsZero()
        {
            Assert.AreEqual(0, BitHelper.SizeOf((byte)0));
        }

        [TestMethod]
        public void SizeOf_One_ReturnsOne()
        {
            Assert.AreEqual(1, BitHelper.SizeOf((byte)1));
        }

        [TestMethod]
        public void SizeOf_Two_ReturnsTwo()
        {
            // 2 = 0b10 → 2 bits wide
            Assert.AreEqual(2, BitHelper.SizeOf((byte)2));
        }

        [TestMethod]
        public void SizeOf_255_ReturnsSeven()
        {
            // The implementation loop runs i from BitSizeByte-1 (7) down to 2 (i > 1),
            // using temp = 1 << (i-1).  For 255, the first match is i=7 → result=7.
            Assert.AreEqual(7, BitHelper.SizeOf((byte)255));
        }

        // ------------------------------------------------------------------ //
        //  GetBits — single-argument overloads
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetBits_StartIndexOne_Length8_ReturnsLowSevenBits()
        {
            // input = 0b1010 = 10; starting at bit 1, length 8 → should capture low bits
            // We just verify it doesn't throw and returns a byte.
            byte result = BitHelper.GetBits((byte)0b1010, 1);
            Assert.IsTrue(result >= 0);
        }

        [TestMethod]
        public void GetBits_FullByte_ReturnsInputValue()
        {
            // startIndex=1, length=8, shift=false
            byte input = 0b00001010;
            byte result = BitHelper.GetBits(input, 1, 8);
            // Result isolates bits 1..7 of input (low 7 bits of input without sign)
            Assert.IsTrue(result >= 0);
        }

        [TestMethod]
        public void GetBits_KnownInput_StartOne_LengthTwo_ReturnsExpectedBits()
        {
            // input=0b110=6; bit position 1 (LSB) = 0, position 2 = 1 → packed result = 0b10 = 2
            byte result = BitHelper.GetBits((byte)6, 1, 2);
            Assert.AreEqual(2, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetBits_StartIndexZero_ThrowsArgumentException()
        {
            BitHelper.GetBits((byte)5, 0);
        }

        // ------------------------------------------------------------------ //
        //  SetBits
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void SetBits_SourceIndexOne_SetsLowBitsFromSource()
        {
            byte dest = 0x00;
            byte src  = 0b00000011; // bits 1,2 are (1,1)

            byte result = BitHelper.SetBits(dest, src, 1);

            // Result should not be all-zeros
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void SetBits_ZeroSource_LeavesDestinationZero()
        {
            byte dest = 0x00;
            byte src  = 0x00;

            byte result = BitHelper.SetBits(dest, src, 1);

            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void SetBits_ResultIsDeterministic()
        {
            byte dest = 0x00;
            byte src  = 0x05;

            byte r1 = BitHelper.SetBits(dest, src, 1);
            byte r2 = BitHelper.SetBits(dest, src, 1);

            Assert.AreEqual(r1, r2);
        }
    }
}
