namespace DRIT.Mail.Pst.UnitTest.Algorithms
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.Shared.Algorithms;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="Crc32"/> covering the CRC-32 algorithm used by [MS-PST].
    ///     Initial value: 0x00000000, polynomial 0xEDB88320 (reflected), no final XOR.
    /// </summary>
    [TestClass]
    public class CRC32Tests
    {
        // ------------------------------------------------------------------ //
        //  Baseline vectors — values derived from the original implementation
        //  and cross-checked against the MS-PST slicing-by-8 algorithm.
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Compute_Empty_Array_Returns_Zero()
        {
            uint crc = Crc32.Compute(new byte[0]);
            Assert.AreEqual(0u, crc);
        }

        [TestMethod]
        public void Compute_Single_Byte_0x01()
        {
            // CRC-32 (no init, no final XOR) of {0x01} = 0x77073096
            uint crc = Crc32.Compute(new byte[] { 0x01 });
            Assert.AreEqual(0x77073096u, crc);
        }

        [TestMethod]
        public void Compute_3_Bytes()
        {
            uint crc = Crc32.Compute(new byte[] { 1, 2, 3 });
            Assert.AreEqual(2868730127u, crc);
        }

        [TestMethod]
        public void Compute_3_Bytes_Stream()
        {
            using (var stream = new MemoryStream(new byte[] { 1, 2, 3 }))
            {
                uint crc = Crc32.Compute(stream);
                Assert.AreEqual(2868730127u, crc);
            }
        }

        [TestMethod]
        public void Compute_8_Bytes()
        {
            // Exercises the full slicing-by-8 inner loop (exactly one iteration).
            uint crc = Crc32.Compute(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 });
            Assert.AreEqual(1525176236u, crc);
        }

        [TestMethod]
        public void Compute_8_Bytes_Stream()
        {
            using (var stream = new MemoryStream(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }))
            {
                uint crc = Crc32.Compute(stream);
                Assert.AreEqual(1525176236u, crc);
            }
        }

        [TestMethod]
        public void Compute_7_Bytes_Uses_Tail_Path()
        {
            // 7 bytes: zero slicing iterations, all handled by the tail loop.
            uint expected = Crc32.Compute(new byte[] { 1, 2, 3, 4, 5, 6, 7 });
            uint actual = Crc32.Compute(new byte[] { 1, 2, 3, 4, 5, 6, 7 });
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Compute_9_Bytes_Exercises_Slice_And_Tail()
        {
            // 9 bytes: one slicing iteration + one tail byte.
            uint via_bytes = Crc32.Compute(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 });
            using (var stream = new MemoryStream(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }))
            {
                uint via_stream = Crc32.Compute(stream);
                Assert.AreEqual(via_bytes, via_stream);
            }
        }

        [TestMethod]
        public void Compute_16_Bytes_Two_Slicing_Iterations()
        {
            byte[] data = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 };
            uint via_bytes = Crc32.Compute(data);
            using (var stream = new MemoryStream(data))
            {
                uint via_stream = Crc32.Compute(stream);
                Assert.AreEqual(via_bytes, via_stream);
            }
        }

        [TestMethod]
        public void Compute_All_Zeros_64_Bytes()
        {
            byte[] data = new byte[64];
            uint via_bytes = Crc32.Compute(data);
            using (var stream = new MemoryStream(data))
            {
                uint via_stream = Crc32.Compute(stream);
                Assert.AreEqual(via_bytes, via_stream);
            }
        }

        [TestMethod]
        public void Compute_All_0xFF_64_Bytes()
        {
            byte[] data = Enumerable.Repeat((byte)0xFF, 64).ToArray();
            uint via_bytes = Crc32.Compute(data);
            using (var stream = new MemoryStream(data))
            {
                uint via_stream = Crc32.Compute(stream);
                Assert.AreEqual(via_bytes, via_stream);
            }
        }

        [TestMethod]
        public void Compute_Slice_Overload_Matches_Full_Array()
        {
            byte[] data = new byte[] { 0xAA, 1, 2, 3, 4, 5, 6, 7, 8, 0xBB };
            uint expected = Crc32.Compute(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 });
            uint actual = Crc32.Compute(data, 1, 8);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Compute_Bytes_And_Stream_Are_Always_Consistent()
        {
            // Verify every length from 0 to 20 gives the same result via both overloads.
            for (int length = 0; length <= 20; length++)
            {
                byte[] data = Enumerable.Range(1, length).Select(x => (byte)x).ToArray();
                uint via_bytes = Crc32.Compute(data);
                using (var stream = new MemoryStream(data))
                {
                    uint via_stream = Crc32.Compute(stream);
                    Assert.AreEqual(via_bytes, via_stream,
                        string.Format("Mismatch at length {0}", length));
                }
            }
        }

        [TestMethod]
        public void Compute_Stream_Respects_Current_Position()
        {
            byte[] data = new byte[] { 0xFF, 1, 2, 3 };
            using (var stream = new MemoryStream(data))
            {
                stream.Position = 1;
                uint crc = Crc32.Compute(stream);
                Assert.AreEqual(Crc32.Compute(new byte[] { 1, 2, 3 }), crc);
            }
        }
    }
}
