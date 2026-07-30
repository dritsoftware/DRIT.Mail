namespace DRIT.Mail.Pst.UnitTest.Algorithms
{
    using System;
    using System.IO;

    using DRIT.Mail.Mapi.Algorithms;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="CLZF"/> covering CRC32, helper accessors, and RTF decompression.
    /// </summary>
    [TestClass]
    public class CLZFTests
    {
        // ------------------------------------------------------------------ //
        //  Helpers
        // ------------------------------------------------------------------ //

        private static void WriteUInt32LE(byte[] buf, int offset, uint value)
        {
            buf[offset]     = (byte)(value & 0xFF);
            buf[offset + 1] = (byte)((value >> 8) & 0xFF);
            buf[offset + 2] = (byte)((value >> 16) & 0xFF);
            buf[offset + 3] = (byte)((value >> 24) & 0xFF);
        }

        /// <summary>
        ///     Builds a valid uncompressed-RTF blob (magic = 0x414c454d).
        ///     The decompressed output will equal <paramref name="data"/>.
        /// </summary>
        private static byte[] BuildUncompressedRtf(byte[] data)
        {
            int dataLen = data.Length;
            byte[] src = new byte[16 + dataLen];

            // compressedSize = src.Length - 4 (size field excluded)
            WriteUInt32LE(src, 0, (uint)(12 + dataLen));
            // uncompressedSize
            WriteUInt32LE(src, 4, (uint)dataLen);
            // magic: MELA = uncompressed
            WriteUInt32LE(src, 8, 0x414c454d);
            // copy data before CRC so we can compute the CRC over it
            Array.Copy(data, 0, src, 16, dataLen);
            // crc32 covers src[16..end]
            int crc = CLZF.CalculateCrc32(src, 16, dataLen);
            WriteUInt32LE(src, 12, (uint)crc);

            return src;
        }

        // ------------------------------------------------------------------ //
        //  CalculateCrc32
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void CalculateCrc32_EmptyBuffer_ReturnsZero()
        {
            int crc = CLZF.CalculateCrc32(new byte[0], 0, 0);
            Assert.AreEqual(0, crc);
        }

        [TestMethod]
        public void CalculateCrc32_SingleByte_ReturnsDeterministicValue()
        {
            int crc1 = CLZF.CalculateCrc32(new byte[] { 0x01 }, 0, 1);
            int crc2 = CLZF.CalculateCrc32(new byte[] { 0x01 }, 0, 1);
            Assert.AreEqual(crc1, crc2);
        }

        [TestMethod]
        public void CalculateCrc32_DifferentBuffers_ProduceDifferentValues()
        {
            int crc1 = CLZF.CalculateCrc32(new byte[] { 0x01 }, 0, 1);
            int crc2 = CLZF.CalculateCrc32(new byte[] { 0x02 }, 0, 1);
            Assert.AreNotEqual(crc1, crc2);
        }

        [TestMethod]
        public void CalculateCrc32_OffsetAndLength_OnlyCoversRange()
        {
            var buffer = new byte[] { 0xFF, 0x01, 0xFF };
            int crcSlice  = CLZF.CalculateCrc32(buffer, 1, 1);
            int crcDirect = CLZF.CalculateCrc32(new byte[] { 0x01 }, 0, 1);
            Assert.AreEqual(crcDirect, crcSlice);
        }

        // ------------------------------------------------------------------ //
        //  GetUInt32
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetUInt32_LittleEndianBytes_ReturnsCorrectValue()
        {
            // {0x01, 0x00, 0x00, 0x00} = 1 in little-endian
            var buf = new byte[] { 0x01, 0x00, 0x00, 0x00 };
            long result = CLZF.GetUInt32(buf, 0);
            Assert.AreEqual(1L, result);
        }

        [TestMethod]
        public void GetUInt32_KnownPattern_ReturnsExpectedValue()
        {
            // {0x78, 0x56, 0x34, 0x12} = 0x12345678 in little-endian
            var buf = new byte[] { 0x78, 0x56, 0x34, 0x12 };
            long result = CLZF.GetUInt32(buf, 0);
            Assert.AreEqual(0x12345678L, result);
        }

        [TestMethod]
        public void GetUInt32_WithOffset_ReadsFromCorrectPosition()
        {
            var buf = new byte[] { 0xFF, 0x01, 0x00, 0x00, 0x00 };
            long result = CLZF.GetUInt32(buf, 1);
            Assert.AreEqual(1L, result);
        }

        // ------------------------------------------------------------------ //
        //  GetUInt8
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetUInt8_ReturnsUnsignedByteValue()
        {
            var buf = new byte[] { 0xFF };
            int result = CLZF.GetUInt8(buf, 0);
            Assert.AreEqual(255, result);
        }

        [TestMethod]
        public void GetUInt8_WithOffset_ReadsFromCorrectPosition()
        {
            var buf = new byte[] { 0x00, 0x2A };
            int result = CLZF.GetUInt8(buf, 1);
            Assert.AreEqual(42, result);
        }

        // ------------------------------------------------------------------ //
        //  DecompressRTF — uncompressed path
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void DecompressRTF_UncompressedMagic_ReturnsOriginalBytes()
        {
            byte[] data = System.Text.Encoding.ASCII.GetBytes("Hello");
            byte[] rtf = BuildUncompressedRtf(data);

            byte[] result = CLZF.DecompressRTF(rtf);

            CollectionAssert.AreEqual(data, result);
        }

        [TestMethod]
        public void DecompressRTF_EmptyPayload_ReturnsEmptyArray()
        {
            byte[] rtf = BuildUncompressedRtf(new byte[0]);

            byte[] result = CLZF.DecompressRTF(rtf);

            Assert.AreEqual(0, result.Length);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void DecompressRTF_NullInput_Throws()
        {
            CLZF.DecompressRTF(null);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void DecompressRTF_TooShortInput_Throws()
        {
            CLZF.DecompressRTF(new byte[4]);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void DecompressRTF_SizeMismatch_Throws()
        {
            byte[] rtf = BuildUncompressedRtf(new byte[] { 1, 2, 3 });
            // corrupt the compressedSize field so it no longer matches src.Length - 4
            rtf[0] = 0xFF;
            CLZF.DecompressRTF(rtf);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void DecompressRTF_BadCrc_Throws()
        {
            byte[] rtf = BuildUncompressedRtf(new byte[] { 1, 2, 3 });
            // flip one bit in the CRC field
            rtf[12] ^= 0xFF;
            CLZF.DecompressRTF(rtf);
        }
    }
}
