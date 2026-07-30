namespace DRIT.Mail.Pst.UnitTest.Shared.Encodings
{
    using System;
    using System.Text;

    using DRIT.Mail.Pst.Shared.Encodings;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="HexConversion"/>.
    /// </summary>
    [TestClass]
    public class HexConversionTests
    {
        // ------------------------------------------------------------------ //
        //  ToHex — converts byte[] to hex ASCII byte pairs
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void ToHex_KnownBytes_ReturnsExpectedHexBytes()
        {
            // 0xDE → high nibble D (0x44), low nibble E (0x45)
            var input = new byte[] { 0xDE };
            byte[] result = input.ToHex();

            Assert.AreEqual(2, result.Length);
            Assert.AreEqual((byte)'D', result[0]);
            Assert.AreEqual((byte)'E', result[1]);
        }

        [TestMethod]
        public void ToHex_TwoBytes_ProducesFourHexBytes()
        {
            var input = new byte[] { 0xDE, 0xAD };
            byte[] result = input.ToHex();

            Assert.AreEqual(4, result.Length);
            Assert.AreEqual((byte)'D', result[0]);
            Assert.AreEqual((byte)'E', result[1]);
            Assert.AreEqual((byte)'A', result[2]);
            Assert.AreEqual((byte)'D', result[3]);
        }

        [TestMethod]
        public void ToHex_EmptyArray_ReturnsEmpty()
        {
            byte[] result = new byte[0].ToHex();
            Assert.AreEqual(0, result.Length);
        }

        [TestMethod]
        public void ToHex_LowNibbleOnly_ReturnsZeroPrefix()
        {
            // 0x0F → '0' (0x30), 'F' (0x46)
            var input = new byte[] { 0x0F };
            byte[] result = input.ToHex();

            Assert.AreEqual((byte)'0', result[0]);
            Assert.AreEqual((byte)'F', result[1]);
        }

        // ------------------------------------------------------------------ //
        //  FromHex — converts hex ASCII byte pairs back to bytes
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void FromHex_ValidHexBytes_ReturnsOriginalBytes()
        {
            // ToHex then FromHex must be identity
            var original = new byte[] { 0xDE, 0xAD };
            byte[] hexBytes = original.ToHex();
            byte[] result = HexConversion.FromHex(hexBytes);

            CollectionAssert.AreEqual(original, result);
        }

        [TestMethod]
        public void FromHex_SinglePair_ReturnsCorrectByte()
        {
            // 'F','F' = 0xFF
            var hexBytes = new byte[] { (byte)'F', (byte)'F' };
            byte[] result = HexConversion.FromHex(hexBytes);

            Assert.AreEqual(1, result.Length);
            Assert.AreEqual(0xFF, result[0]);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void FromHex_OddLengthInput_Throws()
        {
            HexConversion.FromHex(new byte[] { (byte)'F' });
        }

        // ------------------------------------------------------------------ //
        //  HexStringToByteArray
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void HexStringToByteArray_ValidHex_ReturnsCorrectBytes()
        {
            byte[] result = HexConversion.HexStringToByteArray("DEAD");

            Assert.AreEqual(2, result.Length);
            Assert.AreEqual(0xDE, result[0]);
            Assert.AreEqual(0xAD, result[1]);
        }

        [TestMethod]
        public void HexStringToByteArray_SingleByte_ReturnsOneByte()
        {
            byte[] result = HexConversion.HexStringToByteArray("FF");
            Assert.AreEqual(1, result.Length);
            Assert.AreEqual(0xFF, result[0]);
        }

        [TestMethod]
        public void HexStringToByteArray_LowercaseHex_Works()
        {
            byte[] result = HexConversion.HexStringToByteArray("dead");
            Assert.AreEqual(0xDE, result[0]);
            Assert.AreEqual(0xAD, result[1]);
        }

        // ------------------------------------------------------------------ //
        //  ToHexStringWithStringBuilder
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void ToHexStringWithStringBuilder_KnownBytes_ContainsHexFragments()
        {
            var input = new byte[] { 0xAB };
            string result = input.ToHexStringWithStringBuilder();

            Assert.IsTrue(result.Contains("AB"), "Expected 'AB' in output: " + result);
        }

        [TestMethod]
        public void ToHexStringWithStringBuilder_EmptyArray_ReturnsEmptyString()
        {
            string result = new byte[0].ToHexStringWithStringBuilder();
            Assert.AreEqual(string.Empty, result);
        }

        // ------------------------------------------------------------------ //
        //  ToHexBytes
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void ToHexBytes_SingleByte_ReturnsTwoElementHexArray()
        {
            byte[] result = HexConversion.ToHexBytes(0xDE);

            Assert.AreEqual(2, result.Length);
            Assert.AreEqual((byte)'D', result[0]);
            Assert.AreEqual((byte)'E', result[1]);
        }
    }
}
