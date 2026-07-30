namespace DRIT.Mail.Pst.UnitTest.Shared.Collections
{
    using DRIT.Mail.Pst.Shared.Collections;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="ArrayExtensions"/>.
    /// </summary>
    [TestClass]
    public class ArrayExtensionsTests
    {
        // ------------------------------------------------------------------ //
        //  BlockCopy<T>(T[], int, int) — simple slice, no padding
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void BlockCopy_ValidRange_ReturnsCopiedSlice()
        {
            var src = new byte[] { 10, 20, 30, 40, 50 };

            byte[] result = src.BlockCopy(1, 3);

            CollectionAssert.AreEqual(new byte[] { 20, 30, 40 }, result);
        }

        [TestMethod]
        public void BlockCopy_ZeroLength_ReturnsEmptyArray()
        {
            var src = new int[] { 1, 2, 3 };

            int[] result = src.BlockCopy(0, 0);

            Assert.AreEqual(0, result.Length);
        }

        [TestMethod]
        public void BlockCopy_FullArray_ReturnsCopyOfAll()
        {
            var src = new byte[] { 1, 2, 3 };

            byte[] result = src.BlockCopy(0, 3);

            CollectionAssert.AreEqual(src, result);
            Assert.AreNotSame(src, result, "must return a new array, not the same reference");
        }

        [TestMethod]
        public void BlockCopy_StartAtEnd_ReturnsEmptyArray()
        {
            var src = new byte[] { 1, 2, 3 };

            byte[] result = src.BlockCopy(3, 0);

            Assert.AreEqual(0, result.Length);
        }

        // ------------------------------------------------------------------ //
        //  BlockCopy<T>(T[], int, int, bool padToLength)
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void BlockCopy_PadToLengthFalse_ClampsToArrayEnd()
        {
            var src = new byte[] { 1, 2, 3 };

            // Request 10 bytes from index 1; only 2 bytes available
            byte[] result = src.BlockCopy(1, 10, false);

            Assert.AreEqual(2, result.Length);
            Assert.AreEqual(2, result[0]);
            Assert.AreEqual(3, result[1]);
        }

        [TestMethod]
        public void BlockCopy_PadToLengthTrue_PadsWithDefaultValues()
        {
            var src = new byte[] { 1, 2, 3 };

            // Request 10 bytes from index 1; only 2 available; pad the rest with 0
            byte[] result = src.BlockCopy(1, 10, true);

            Assert.AreEqual(10, result.Length);
            Assert.AreEqual(2, result[0]);
            Assert.AreEqual(3, result[1]);
            for (int i = 2; i < 10; i++)
            {
                Assert.AreEqual(0, result[i], $"result[{i}] should be zero (default padding)");
            }
        }

        [TestMethod]
        public void BlockCopy_PadToLengthTrue_NoOverflow_ReturnsExactSlice()
        {
            var src = new int[] { 10, 20, 30, 40 };

            int[] result = src.BlockCopy(1, 2, true);

            Assert.AreEqual(2, result.Length);
            Assert.AreEqual(20, result[0]);
            Assert.AreEqual(30, result[1]);
        }

        // ------------------------------------------------------------------ //
        //  Join
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Join_TwoArrays_CombinesInOrder()
        {
            var a = new byte[] { 1, 2 };
            var b = new byte[] { 3, 4 };

            byte[] result = a.Join(b);

            CollectionAssert.AreEqual(new byte[] { 1, 2, 3, 4 }, result);
        }

        [TestMethod]
        public void Join_EmptyWithNonEmpty_ReturnsNonEmpty()
        {
            var a = new byte[0];
            var b = new byte[] { 5, 6 };

            byte[] result = a.Join(b);

            CollectionAssert.AreEqual(b, result);
        }
    }
}
