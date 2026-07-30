namespace DRIT.Mail.Pst.UnitTest.Shared.IO
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.Shared.IO;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="BoundStream"/> covering read, write, seek and
    ///     property accessors on a bounded sub-region of a MemoryStream.
    /// </summary>
    [TestClass]
    public class BoundStreamTests
    {
        // ------------------------------------------------------------------ //
        //  Properties
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void CanRead_ReturnsTrue()
        {
            var base_ = new MemoryStream(new byte[10]);
            var bound = new BoundStream(base_, 0, 10, false);
            Assert.IsTrue(bound.CanRead);
        }

        [TestMethod]
        public void CanWrite_ReturnsTrue()
        {
            var base_ = new MemoryStream(new byte[10]);
            var bound = new BoundStream(base_, 0, 10, false);
            Assert.IsTrue(bound.CanWrite);
        }

        [TestMethod]
        public void CanSeek_ReturnsTrue()
        {
            var base_ = new MemoryStream(new byte[10]);
            var bound = new BoundStream(base_, 0, 10, false);
            Assert.IsTrue(bound.CanSeek);
        }

        [TestMethod]
        public void Length_ReturnsEndMinusStart()
        {
            var base_ = new MemoryStream(new byte[20]);
            var bound = new BoundStream(base_, 5, 15, false);
            Assert.AreEqual(10L, bound.Length);
        }

        [TestMethod]
        public void Position_InitiallyZero()
        {
            var base_ = new MemoryStream(new byte[10]);
            var bound = new BoundStream(base_, 0, 10, false);
            Assert.AreEqual(0L, bound.Position);
        }

        // ------------------------------------------------------------------ //
        //  Constructor guard
        // ------------------------------------------------------------------ //

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Constructor_NullBaseStream_Throws()
        {
            new BoundStream(null, 0, 10, false);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Constructor_NegativeStart_Throws()
        {
            new BoundStream(new MemoryStream(), -1, 10, false);
        }

        // ------------------------------------------------------------------ //
        //  Read
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Read_WithinBounds_ReturnsCorrectBytes()
        {
            var data = new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            var base_ = new MemoryStream(data);
            var bound = new BoundStream(base_, 2, 6, false); // bytes 2,3,4,5

            var buffer = new byte[4];
            int n = bound.Read(buffer, 0, 4);

            Assert.AreEqual(4, n);
            CollectionAssert.AreEqual(new byte[] { 2, 3, 4, 5 }, buffer);
        }

        [TestMethod]
        public void Read_PartialRequest_ClampsToBoundary()
        {
            var data = new byte[] { 10, 20, 30, 40, 50 };
            var base_ = new MemoryStream(data);
            var bound = new BoundStream(base_, 1, 3, false); // bytes 20, 30

            var buffer = new byte[10];
            int n = bound.Read(buffer, 0, 10);

            Assert.AreEqual(2, n);
            Assert.AreEqual(20, buffer[0]);
            Assert.AreEqual(30, buffer[1]);
        }

        [TestMethod]
        public void Read_AtEndBoundary_ReturnsZero()
        {
            var base_ = new MemoryStream(new byte[] { 1, 2, 3 });
            var bound = new BoundStream(base_, 0, 2, false);
            var buf = new byte[2];
            bound.Read(buf, 0, 2);

            int n = bound.Read(buf, 0, 1);

            Assert.AreEqual(0, n);
        }

        [TestMethod]
        public void Read_UnboundedEnd_ReadsToBaseStreamEnd()
        {
            var data = new byte[] { 5, 6, 7 };
            var base_ = new MemoryStream(data);
            var bound = new BoundStream(base_, 0, -1, false);

            var buffer = new byte[3];
            int n = bound.Read(buffer, 0, 3);

            Assert.AreEqual(3, n);
            CollectionAssert.AreEqual(data, buffer);
        }

        // ------------------------------------------------------------------ //
        //  Write
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Write_WithinBounds_WritesAtCorrectOffset()
        {
            var base_ = new MemoryStream(new byte[10]);
            var bound = new BoundStream(base_, 3, 8, false);

            bound.Write(new byte[] { 0xAA, 0xBB }, 0, 2);

            var result = base_.ToArray();
            Assert.AreEqual(0xAA, result[3]);
            Assert.AreEqual(0xBB, result[4]);
        }

        [TestMethod]
        [ExpectedException(typeof(IOException))]
        public void Write_PastEndBoundary_ThrowsIOException()
        {
            var base_ = new MemoryStream(new byte[10]);
            var bound = new BoundStream(base_, 0, 2, false);

            bound.Write(new byte[] { 1, 2, 3 }, 0, 3);
        }

        // ------------------------------------------------------------------ //
        //  Seek
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Seek_FromBegin_SetsPositionCorrectly()
        {
            var base_ = new MemoryStream(new byte[10]);
            var bound = new BoundStream(base_, 0, 10, false);

            bound.Seek(5, SeekOrigin.Begin);

            Assert.AreEqual(5L, bound.Position);
        }

        [TestMethod]
        public void Seek_FromCurrent_OffsetsByCurrentPosition()
        {
            var base_ = new MemoryStream(new byte[10]);
            var bound = new BoundStream(base_, 0, 10, false);
            bound.Seek(2, SeekOrigin.Begin);

            bound.Seek(3, SeekOrigin.Current);

            Assert.AreEqual(5L, bound.Position);
        }

        [TestMethod]
        public void Seek_FromEnd_WithBoundedStream_SeeksBackwards()
        {
            var base_ = new MemoryStream(new byte[10]);
            var bound = new BoundStream(base_, 0, 8, false);

            long pos = bound.Seek(-2, SeekOrigin.End);

            Assert.AreEqual(6L, pos);
        }

        // ------------------------------------------------------------------ //
        //  Dispose behaviour (ObjectDisposedException)
        // ------------------------------------------------------------------ //

        [TestMethod]
        [ExpectedException(typeof(ObjectDisposedException))]
        public void Read_AfterDispose_ThrowsObjectDisposedException()
        {
            var base_ = new MemoryStream(new byte[10]);
            var bound = new BoundStream(base_, 0, 10, false);
            bound.Dispose();

            bound.Read(new byte[1], 0, 1);
        }
    }
}
