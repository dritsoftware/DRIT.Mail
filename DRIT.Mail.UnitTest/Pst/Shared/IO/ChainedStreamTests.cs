namespace DRIT.Mail.Pst.UnitTest.Shared.IO
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.Shared.IO;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="ChainedStream"/> covering read across multiple
    ///     streams, guard conditions, and aggregate-length / position tracking.
    /// </summary>
    [TestClass]
    public class ChainedStreamTests
    {
        // ------------------------------------------------------------------ //
        //  Length and Position
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Length_SumOfAllStreams()
        {
            var chained = new ChainedStream();
            chained.Add(new MemoryStream(new byte[3]));
            chained.Add(new MemoryStream(new byte[5]));

            Assert.AreEqual(8L, chained.Length);
        }

        [TestMethod]
        public void Position_InitiallyZero()
        {
            var chained = new ChainedStream();
            chained.Add(new MemoryStream(new byte[4]));
            Assert.AreEqual(0L, chained.Position);
        }

        [TestMethod]
        public void Position_AfterRead_AdvancesCorrectly()
        {
            var chained = new ChainedStream();
            chained.Add(new MemoryStream(new byte[] { 1, 2, 3 }));

            chained.Read(new byte[2], 0, 2);

            Assert.AreEqual(2L, chained.Position);
        }

        // ------------------------------------------------------------------ //
        //  Read — normal paths
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Read_ExactlyOneStream_ReturnsCorrectBytes()
        {
            var chained = new ChainedStream();
            chained.Add(new MemoryStream(new byte[] { 10, 20, 30 }));

            var buf = new byte[3];
            int n = chained.Read(buf, 0, 3);

            Assert.AreEqual(3, n);
            CollectionAssert.AreEqual(new byte[] { 10, 20, 30 }, buf);
        }

        [TestMethod]
        public void Read_SpansTwoStreams_ReturnsCorrectBytes()
        {
            var chained = new ChainedStream();
            chained.Add(new MemoryStream(new byte[] { 1, 2, 3 }));
            chained.Add(new MemoryStream(new byte[] { 4, 5, 6 }));

            var buf = new byte[6];
            int n = chained.Read(buf, 0, 6);

            Assert.AreEqual(6, n);
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3, 4, 5, 6 }, buf);
        }

        [TestMethod]
        public void Read_WithNonZeroOffset_FillsBufferAtCorrectPosition()
        {
            var chained = new ChainedStream();
            chained.Add(new MemoryStream(new byte[] { 0xAA, 0xBB }));

            var buf = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF };
            chained.Read(buf, 1, 2);

            Assert.AreEqual(0xFF, buf[0], "bytes before offset must be untouched");
            Assert.AreEqual(0xAA, buf[1]);
            Assert.AreEqual(0xBB, buf[2]);
            Assert.AreEqual(0xFF, buf[3], "bytes after count must be untouched");
        }

        [TestMethod]
        public void Read_ZeroCount_ReturnsZero()
        {
            var chained = new ChainedStream();
            chained.Add(new MemoryStream(new byte[] { 1, 2, 3 }));

            int n = chained.Read(new byte[3], 0, 0);

            Assert.AreEqual(0, n);
        }

        // ------------------------------------------------------------------ //
        //  Read — guard conditions
        // ------------------------------------------------------------------ //

        [TestMethod]
        [ExpectedException(typeof(ObjectDisposedException))]
        public void Read_AfterDispose_ThrowsObjectDisposed()
        {
            var chained = new ChainedStream();
            chained.Add(new MemoryStream(new byte[] { 1, 2, 3 }));
            chained.Dispose();

            chained.Read(new byte[1], 0, 1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Read_NullBuffer_ThrowsArgumentNull()
        {
            var chained = new ChainedStream();
            chained.Add(new MemoryStream(new byte[] { 1 }));

            chained.Read(null, 0, 1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Read_NegativeOffset_ThrowsArgumentOutOfRange()
        {
            var chained = new ChainedStream();
            chained.Add(new MemoryStream(new byte[] { 1, 2, 3 }));

            chained.Read(new byte[3], -1, 1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Read_CountExceedsBuffer_ThrowsArgumentOutOfRange()
        {
            var chained = new ChainedStream();
            chained.Add(new MemoryStream(new byte[] { 1, 2, 3 }));

            chained.Read(new byte[2], 0, 10);
        }
    }
}
