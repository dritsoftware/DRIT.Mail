namespace DRIT.Mail.Pst.UnitTest.Algorithms
{
    using System.Linq;

    using DRIT.Mail.Pst.Algorithms;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="CyclicEncoder"/> covering the NDB_CRYPT_CYCLIC algorithm
    ///     defined in [MS-PST] §5.2.
    /// </summary>
    [TestClass]
    public class CyclicEncoderTests
    {
        // ------------------------------------------------------------------ //
        //  Known-vector tests — values computed from the spec tables.
        //
        //  For key=0:  w = (ushort)(0 ^ (0 >> 16)) = 0x0000  (lo=0x00, hi=0x00)
        //              Encode(0x41):
        //                b = 0x41 + 0x00 = 0x41 → table1[0x41] = 211 = 0xD3
        //                b = 0xD3 + 0x00 = 0xD3 → table2[0xD3] = 186 = 0xBA
        //                b = 0xBA - 0x00 = 0xBA → table3[0xBA] = 250 = 0xFA
        //                b = 0xFA - 0x00 = 0xFA
        //
        //  For key=1:  w = 1  (lo=0x01, hi=0x00)
        //              Encode(0x00) byte[0]:
        //                b = 0x00 + 0x01 = 0x01 → table1[0x01] = 54 = 0x36
        //                b = 0x36 + 0x00 = 0x36 → table2[0x36] = 142 = 0x8E
        //                b = 0x8E - 0x00 = 0x8E → table3[0x8E] = 51 = 0x33
        //                b = 0x33 - 0x01 = 0x32
        //              w++ → w=2, Encode(0x00) byte[1]:
        //                b = 0x00 + 0x02 = 0x02 → table1[0x02] = 19 = 0x13
        //                b = 0x13 + 0x00 = 0x13 → table2[0x13] = 131 = 0x83
        //                b = 0x83 - 0x00 = 0x83 → table3[0x83] = 164 = 0xA4
        //                b = 0xA4 - 0x02 = 0xA2
        // ------------------------------------------------------------------ //

        // The known-vector for key=0, plaintext=0x41 ('A')
        private const byte KnownPlaintext = 0x41;
        private const byte KnownCiphertext_Key0 = 0xFA;

        // The known-vector for key=1, plaintext=0x00 (two consecutive bytes)
        private const byte KnownCiphertext_Key1_Byte0 = 0x32;
        private const byte KnownCiphertext_Key1_Byte1 = 0xA2;

        [TestMethod]
        public void Encode_KnownVector_Key0()
        {
            byte[] data = { KnownPlaintext };
            CyclicEncoder.Encode(data, 0u);
            Assert.AreEqual(KnownCiphertext_Key0, data[0],
                "Encode(0x41, key=0)[0] must match the spec-derived known vector.");
        }

        [TestMethod]
        public void Encode_KnownVector_Key1_TwoBytes()
        {
            byte[] data = { 0x00, 0x00 };
            CyclicEncoder.Encode(data, 1u);
            Assert.AreEqual(KnownCiphertext_Key1_Byte0, data[0],
                "Encode(0x00, key=1)[0] must match the spec-derived known vector.");
            Assert.AreEqual(KnownCiphertext_Key1_Byte1, data[1],
                "Encode(0x00, key=1)[1] must reflect w=2 (w increments per byte).");
        }

        private static byte[] Hex(string hex)
        {
            var bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = System.Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }

            return bytes;
        }

        /// <summary>
        ///     Vectors taken from a file this library wrote with the cyclic encoding, whose attachment (the bytes i % 251) libpff
        ///     decoded to the right content: two data blocks of the chain, with the ids 0x44 and 0x48 as keys, and the first
        ///     32 bytes of each as they are stored in the file.
        /// </summary>
        [DataTestMethod]
        [DataRow(0x44u, "8bcdf8d7ad9168c0432c2fa9cd368672e2caa3dd18bd1256b1c6f92ac489289a", 0)]
        [DataRow(0x48u, "1805747fbebc59f3f72d58c8876b0bf402e8d5bd5d475c310d7fbe695ee1d107", 8176)]
        public void Decode_BytesAsStoredInAFileThatLibpffReadsCorrectly_GiveTheContent(uint key, string stored, int firstIndex)
        {
            var data = Hex(stored);

            CyclicEncoder.Decode(data, key);

            var expected = new byte[32];
            for (int i = 0; i < expected.Length; i++)
            {
                expected[i] = (byte)((firstIndex + i) % 251);
            }

            CollectionAssert.AreEqual(expected, data);
        }

        [TestMethod]
        public void Decode_IsExactInverse_Key0()
        {
            byte[] data = { KnownCiphertext_Key0 };
            CyclicEncoder.Decode(data, 0u);
            Assert.AreEqual(KnownPlaintext, data[0],
                "Decode must exactly invert Encode for the key=0 known vector.");
        }

        [TestMethod]
        public void Decode_IsExactInverse_Key1_TwoBytes()
        {
            byte[] data = { KnownCiphertext_Key1_Byte0, KnownCiphertext_Key1_Byte1 };
            CyclicEncoder.Decode(data, 1u);
            Assert.AreEqual(0x00, data[0]);
            Assert.AreEqual(0x00, data[1]);
        }

        [TestMethod]
        public void Encode_ThenDecode_RoundTrip_ZeroKey()
        {
            byte[] original = { 0x00, 0x41, 0xFF, 0x80, 0x12, 0xAB, 0xCD };
            byte[] data = (byte[])original.Clone();

            CyclicEncoder.Encode(data, 0u);
            CyclicEncoder.Decode(data, 0u);

            CollectionAssert.AreEqual(original, data,
                "Encode then Decode must restore the original bytes (key=0).");
        }

        [TestMethod]
        public void Encode_ThenDecode_RoundTrip_NonZeroKey()
        {
            byte[] original = { 0x00, 0x41, 0xFF, 0x80, 0x12, 0xAB, 0xCD, 0x01 };
            byte[] data = (byte[])original.Clone();
            const uint key = 0x1234;

            CyclicEncoder.Encode(data, key);
            CyclicEncoder.Decode(data, key);

            CollectionAssert.AreEqual(original, data,
                "Encode then Decode must restore the original bytes (non-zero key).");
        }

        [TestMethod]
        public void Encode_ThenDecode_RoundTrip_AllByteValues()
        {
            // Exercises all 256 possible byte values through one encode-decode cycle.
            byte[] original = Enumerable.Range(0, 256).Select(i => (byte)i).ToArray();
            byte[] data = (byte[])original.Clone();
            const uint key = 0xDEAD;

            CyclicEncoder.Encode(data, key);
            CyclicEncoder.Decode(data, key);

            CollectionAssert.AreEqual(original, data,
                "Round-trip must work for all 256 possible byte values.");
        }

        [TestMethod]
        public void Encode_DifferentKeys_ProduceDifferentOutput()
        {
            byte[] data1 = { 0x41 };
            byte[] data2 = { 0x41 };

            CyclicEncoder.Encode(data1, 1u);
            CyclicEncoder.Encode(data2, 2u);

            Assert.AreNotEqual(data1[0], data2[0],
                "Different BID keys must produce different ciphertext for the same plaintext.");
        }

        [TestMethod]
        public void Encode_ModifiesDataInPlace()
        {
            byte[] data = { 0x41 };
            byte before = data[0];

            CyclicEncoder.Encode(data, 1u);

            // The encoded byte must not equal the plaintext (key=1, byte 0x41 is not a fixed point)
            Assert.AreNotEqual(before, data[0],
                "Encode must modify the data in place; original and ciphertext must differ.");
        }

        [TestMethod]
        public void Encode_EmptyArray_DoesNotThrow()
        {
            byte[] data = new byte[0];
            CyclicEncoder.Encode(data, 0u);
            CyclicEncoder.Decode(data, 0u);
            Assert.AreEqual(0, data.Length);
        }

        [TestMethod]
        public void Encode_SingleByte_AllKeys_RoundTrip()
        {
            // Spot-check round-trip for a selection of keys.
            uint[] keys = { 0u, 1u, 0xFFFFu, 0x00010000u, 0xFFFFFFFFu };
            foreach (uint key in keys)
            {
                byte[] data = { 0x55 };
                CyclicEncoder.Encode(data, key);
                CyclicEncoder.Decode(data, key);
                Assert.AreEqual(0x55, data[0],
                    $"Round-trip failed for key=0x{key:X8}.");
            }
        }
    }
}
