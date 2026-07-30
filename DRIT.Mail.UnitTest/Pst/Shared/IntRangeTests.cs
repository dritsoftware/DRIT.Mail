namespace DRIT.Mail.Pst.UnitTest.Shared
{
    using System.Linq;

    using DRIT.Mail.Pst.Shared;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="IntRange"/>.
    /// </summary>
    [TestClass]
    public class IntRangeTests
    {
        // ------------------------------------------------------------------ //
        //  Constructor and basic properties
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Constructor_SetsMinimumAndMaximum()
        {
            var range = new IntRange(3, 7);
            Assert.AreEqual(3, range.Minimum);
            Assert.AreEqual(7, range.Maximum);
        }

        [TestMethod]
        public void Count_ValidRange_ReturnsMaxMinusMiNPlusOne()
        {
            var range = new IntRange(2, 5);
            Assert.AreEqual(4, range.Count);
        }

        [TestMethod]
        public void Count_SingleElement_ReturnsOne()
        {
            var range = new IntRange(4, 4);
            Assert.AreEqual(1, range.Count);
        }

        // ------------------------------------------------------------------ //
        //  GetItems
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetItems_ValidRange_ReturnsAllIntegers()
        {
            var range = new IntRange(1, 5);

            int[] items = range.GetItems().ToArray();

            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, items);
        }

        [TestMethod]
        public void GetItems_SingleElement_YieldsOneItem()
        {
            var range = new IntRange(7, 7);

            int[] items = range.GetItems().ToArray();

            Assert.AreEqual(1, items.Length);
            Assert.AreEqual(7, items[0]);
        }

        [TestMethod]
        public void GetItems_LargeRange_YieldsCorrectCount()
        {
            var range = new IntRange(0, 99);
            Assert.AreEqual(100, range.GetItems().Count());
        }

        // ------------------------------------------------------------------ //
        //  Overlaps
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Overlaps_OverlappingRanges_ReturnsTrue()
        {
            var a = new IntRange(1, 5);
            var b = new IntRange(4, 8);
            Assert.IsTrue(a.Overlaps(b));
        }

        [TestMethod]
        public void Overlaps_NonOverlappingRanges_ReturnsFalse()
        {
            var a = new IntRange(1, 3);
            var b = new IntRange(5, 8);
            Assert.IsFalse(a.Overlaps(b));
        }

        [TestMethod]
        public void Overlaps_AdjacentRanges_DoNotOverlap()
        {
            var a = new IntRange(1, 3);
            var b = new IntRange(4, 6);
            Assert.IsFalse(a.Overlaps(b));
        }

        [TestMethod]
        public void Overlaps_ContainedRange_ReturnsTrue()
        {
            var outer = new IntRange(0, 10);
            var inner = new IntRange(3, 6);
            Assert.IsTrue(outer.Overlaps(inner));
            Assert.IsTrue(inner.Overlaps(outer));
        }

        [TestMethod]
        public void Overlaps_SameRange_ReturnsTrue()
        {
            var a = new IntRange(2, 4);
            var b = new IntRange(2, 4);
            Assert.IsTrue(a.Overlaps(b));
        }

        // ------------------------------------------------------------------ //
        //  Copy constructor
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void CopyConstructor_PreservesMinimumAndMaximum()
        {
            var original = new IntRange(5, 10);
            var copy = new IntRange(original);
            Assert.AreEqual(original.Minimum, copy.Minimum);
            Assert.AreEqual(original.Maximum, copy.Maximum);
        }
    }
}
