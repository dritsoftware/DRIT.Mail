namespace DRIT.Mail.Pst.UnitTest.Algorithms
{
    using DRIT.Mail.Pst.Algorithms;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="CompressibleEncoder"/> covering the NDB_CRYPT_PERMUTE algorithm
    ///     defined in [MS-PST] §5.1.
    ///
    ///     P3.3 — verifies the static pre-computed encode table produces the same results
    ///     as the per-call allocation it replaced, and that repeated calls remain consistent.
    /// </summary>
    [TestClass]
    public class CompressibleEncoderTests
    {
        // ------------------------------------------------------------------ //
        //  Known-vector derivation
        //
        //  SubstitutionTable[0x00] = 0x47  →  _encodeTable[0x47] = 0x00
        //  SubstitutionTable[0x01] = 0xF1  →  _encodeTable[0xF1] = 0x01
        //  SubstitutionTable[0x41] = 0x83  →  _encodeTable[0x83] = 0x41
        //
        //  Encode(0x47) → _encodeTable[0x47] = 0x00
        //  Encode(0xF1) → _encodeTable[0xF1] = 0x01
        //  Encode(0x83) → _encodeTable[0x83] = 0x41
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Encode_KnownVector_FirstSubstitutionTableEntry()
        {
            // SubstitutionTable[0] = 0x47, so encoding 0x47 must yield 0x00.
            byte[] data = { 0x47 };
            CompressibleEncoder.Encode(data);
            Assert.AreEqual(0x00, data[0],
                "Encoding 0x47 must return 0x00 (reverse of SubstitutionTable[0]=0x47).");
        }

        [TestMethod]
        public void Encode_KnownVector_SecondSubstitutionTableEntry()
        {
            // SubstitutionTable[1] = 0xF1, so encoding 0xF1 must yield 0x01.
            byte[] data = { 0xF1 };
            CompressibleEncoder.Encode(data);
            Assert.AreEqual(0x01, data[0],
                "Encoding 0xF1 must return 0x01 (reverse of SubstitutionTable[1]=0xF1).");
        }

        [TestMethod]
        public void Encode_RoundTrip_AfterDecode_ReturnsOriginal()
        {
            // Any data encoded then decoded must equal the original.
            byte[] original = { 0x00, 0x41, 0x7F, 0xFF, 0xAB, 0x12 };
            byte[] data = (byte[])original.Clone();

            CompressibleEncoder.Encode(data);
            CompressibleEncoder.Decode(data);

            CollectionAssert.AreEqual(original, data,
                "Encode followed by Decode must be an identity transformation.");
        }

        [TestMethod]
        public void Decode_RoundTrip_AfterEncode_ReturnsOriginal()
        {
            // Any data decoded then encoded must equal the original (Decode is its own inverse too).
            byte[] original = { 0x10, 0x20, 0x30, 0x40, 0x50, 0x60, 0x70, 0x80 };
            byte[] data = (byte[])original.Clone();

            CompressibleEncoder.Decode(data);
            CompressibleEncoder.Encode(data);

            CollectionAssert.AreEqual(original, data,
                "Decode followed by Encode must be an identity transformation.");
        }

        [TestMethod]
        public void Encode_CalledMultipleTimes_ProducesSameResult()
        {
            // The static pre-computed table must produce identical output on repeated calls.
            byte[] input1 = { 0x00, 0x55, 0xAA, 0xFF };
            byte[] input2 = (byte[])input1.Clone();

            CompressibleEncoder.Encode(input1);
            CompressibleEncoder.Encode(input2);

            CollectionAssert.AreEqual(input1, input2,
                "Encode must produce the same output on every call for identical inputs.");
        }

        [TestMethod]
        public void Encode_EmptyArray_ReturnsEmptyArray()
        {
            byte[] data = new byte[0];
            var result = CompressibleEncoder.Encode(data);
            Assert.AreEqual(0, result.Length,
                "Encoding an empty array must return an empty array.");
        }

        [TestMethod]
        public void Encode_AllBytes_IsPermutation_NoValueLost()
        {
            // Encoding all 256 byte values must produce all 256 values (bijection).
            byte[] data = new byte[256];
            for (int i = 0; i < 256; i++)
                data[i] = (byte)i;

            CompressibleEncoder.Encode(data);

            bool[] seen = new bool[256];
            foreach (byte b in data)
                seen[b] = true;

            for (int i = 0; i < 256; i++)
                Assert.IsTrue(seen[i],
                    $"Encoded output is missing byte value 0x{i:X2} — encode table is not a bijection.");
        }

        [TestMethod]
        public void Encode_ModifiesDataInPlace_AndReturnsSameReference()
        {
            byte[] data = { 0x47, 0xF1 };
            var returned = CompressibleEncoder.Encode(data);
            Assert.AreSame(data, returned,
                "Encode must return the same array reference it was given.");
        }

        [TestMethod]
        public void GetDecoded_AppliesSubstitutionTable()
        {
            // SubstitutionTable[0x00] = 0x47, so ciphertext 0x00 decodes to 0x47.
            byte[] data = { 0x00 };

            var result = CompressibleEncoder.GetDecoded(data);

            Assert.AreSame(data, result, "GetDecoded must return the same array reference.");
            Assert.AreEqual(0x47, result[0],
                "Ciphertext 0x00 must decode to 0x47 (SubstitutionTable[0x00] = 0x47).");
        }

        [TestMethod]
        public void GetDecoded_EmptyArray_ReturnsEmptyArray()
        {
            byte[] empty = new byte[0];

            var result = CompressibleEncoder.GetDecoded(empty);

            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Length);
        }
    }
}
