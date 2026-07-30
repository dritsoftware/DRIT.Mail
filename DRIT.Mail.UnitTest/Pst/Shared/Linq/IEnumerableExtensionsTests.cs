namespace DRIT.Mail.Pst.UnitTest.Shared.Linq
{
    using System;
    using System.Collections.Generic;

    using DRIT.Mail.Pst.Shared.Linq;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for the <c>In</c> extension methods on <see cref="IEnumerableExtensions"/>.
    /// </summary>
    [TestClass]
    public class IEnumerableExtensionsTests
    {
        // ------------------------------------------------------------------ //
        //  In<T>(T, params T[]) — params array overload
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void In_ValueInParamsArray_ReturnsTrue()
        {
            Assert.IsTrue(3.In(1, 2, 3));
        }

        [TestMethod]
        public void In_ValueNotInParamsArray_ReturnsFalse()
        {
            Assert.IsFalse(4.In(1, 2, 3));
        }

        [TestMethod]
        public void In_SingleElementArray_MatchFound_ReturnsTrue()
        {
            Assert.IsTrue(42.In(42));
        }

        [TestMethod]
        public void In_SingleElementArray_NoMatch_ReturnsFalse()
        {
            Assert.IsFalse(0.In(1));
        }

        [TestMethod]
        public void In_LargerParamsArray_MatchInMiddle_ReturnsTrue()
        {
            Assert.IsTrue(5.In(1, 3, 5, 7, 9));
        }

        [TestMethod]
        public void In_LargerParamsArray_NoMatch_ReturnsFalse()
        {
            Assert.IsFalse(6.In(1, 3, 5, 7, 9));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void In_NullParamsArray_ThrowsArgumentNull()
        {
            3.In((int[])null);
        }

        // ------------------------------------------------------------------ //
        //  In<T>(T, IEnumerable<T>) — IEnumerable overload
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void In_ValueInEnumerable_ReturnsTrue()
        {
            var list = new List<int> { 10, 20, 30 };
            Assert.IsTrue(20.In(list));
        }

        [TestMethod]
        public void In_ValueNotInEnumerable_ReturnsFalse()
        {
            var list = new List<int> { 10, 20, 30 };
            Assert.IsFalse(99.In(list));
        }

        [TestMethod]
        public void In_EmptyEnumerable_ReturnsFalse()
        {
            Assert.IsFalse(1.In(new List<int>()));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void In_NullEnumerable_ThrowsArgumentNull()
        {
            3.In((IEnumerable<int>)null);
        }

        [TestMethod]
        public void In_DefaultValueInEnumerable_ReturnsTrue()
        {
            // default(int) == 0; verify the default-equality branch is exercised
            Assert.IsTrue(0.In(new List<int> { 0, 1, 2 }));
        }
    }
}
