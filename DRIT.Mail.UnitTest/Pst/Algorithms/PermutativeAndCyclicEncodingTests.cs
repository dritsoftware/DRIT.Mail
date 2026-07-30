namespace DRIT.Mail.Pst.UnitTest.Algorithms
{
    using DRIT.Mail.Pst.Algorithms;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="PermutativeAndCyclicEncoding"/> covering the NDB_CRYPT_PERMUTE
    ///     and NDB_CRYPT_CYCLIC algorithms defined in [MS-PST] §5.1 and §5.2.
    /// </summary>
    [TestClass]
    public class PermutativeAndCyclicEncodingTests
    {
        [TestMethod]
        public void CryptPermute_Encode_ProducesExpectedBytes()
        {
            // encrypt=true selects table1; for cb=1 the function writes table1[0] into data[1].
            // table1[0] = 65 (0x41).
            var data = new byte[] { 0xFF, 0x00 };

            PermutativeAndCyclicEncoding.CryptPermute(data, 1, true);

            Assert.AreEqual(PermutativeAndCyclicEncoding.table1[0], data[1]);
        }

        [TestMethod]
        public void CryptPermute_Decode_InvertsEncode()
        {
            // encrypt=false selects table3; for cb=1 the function writes table3[0] into data[1].
            // table3[0] = 71 (0x47).
            var data = new byte[] { 0xFF, 0x00 };

            PermutativeAndCyclicEncoding.CryptPermute(data, 1, false);

            Assert.AreEqual(PermutativeAndCyclicEncoding.table3[0], data[1]);
        }

        [TestMethod]
        public void CryptCyclic_ProducesExpectedBytes()
        {
            // Known vector: input={0x01}, key=0, expected output=51.
            // Derivation (key=0, w=0):
            //   b = 0x01
            //   b = b + (byte)w         = 0x01 + 0x00 = 1
            //   b = table1[1]           = 54
            //   b = b + (byte)(w >> 8)  = 54  + 0x00 = 54
            //   b = table2[54]          = 142
            //   b = b - (byte)(w >> 8)  = 142 - 0x00 = 142
            //   b = table3[142]         = 51
            //   b = b - (byte)w         = 51  - 0x00 = 51
            var data = new byte[] { 0x01 };

            PermutativeAndCyclicEncoding.CryptCyclic(data, 1, 0);

            Assert.AreEqual(51, data[0]);
        }
    }
}
