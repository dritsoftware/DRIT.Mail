namespace DRIT.Mail.Pst.UnitTest.Validation
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Pst.Shared.IO;
    using DRIT.Mail.Pst.Validation;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Reading damaged data raises whatever the parser happens to trip over (an index out of range, a missing
    ///     dictionary key, a null). Callers get one error type for it, and genuine environment errors stay as they are.
    /// </summary>
    [TestClass]
    public class PstCorruptionTests
    {
        [TestMethod]
        public void IsCorruption_ExceptionsThatParsingDamagedDataRaises_AreCorruption()
        {
            var exceptions = new Exception[]
            {
                new NullReferenceException(),
                new IndexOutOfRangeException(),
                new ArgumentOutOfRangeException(),
                new ArgumentException(),
                new KeyNotFoundException(),
                new OverflowException(),
                new DivideByZeroException(),
                new EndOfStreamException(),
                new InvalidDataException(),
                new InvalidCastException(),
                new FormatException(),
                new InvalidOperationException()
            };

            foreach (var exception in exceptions)
            {
                Assert.IsTrue(PstCorruption.IsCorruption(exception), exception.GetType().Name);
            }
        }

        [TestMethod]
        public void IsCorruption_EnvironmentErrors_AreNotCorruption()
        {
            var exceptions = new Exception[]
            {
                new IOException("The disk is not ready."),
                new UnauthorizedAccessException(),
                new ObjectDisposedException("stream"),
                new OutOfMemoryException(),
                new NotSupportedException(),
                new PstFormatException("already typed")
            };

            foreach (var exception in exceptions)
            {
                Assert.IsFalse(PstCorruption.IsCorruption(exception), exception.GetType().Name);
            }
        }

        [TestMethod]
        public void Guard_Corruption_ThrowsPstFormatExceptionNamingTheOperationAndKeepingTheCause()
        {
            var cause = new IndexOutOfRangeException("Index was outside the bounds of the array.");

            var thrown = Assert.ThrowsException<PstFormatException>(
                () => PstCorruption.Guard<int>(() => { throw cause; }, "the properties of an item could not be read"));

            StringAssert.Contains(thrown.Message, "the properties of an item could not be read");
            StringAssert.Contains(thrown.Message, "IndexOutOfRangeException");
            Assert.AreSame(cause, thrown.InnerException);
        }

        [TestMethod]
        public void Guard_AlreadyTypedError_PassesThroughUnchanged()
        {
            var typed = new PstFormatException("the header is wrong");

            var thrown = Assert.ThrowsException<PstFormatException>(
                () => PstCorruption.Guard<int>(() => { throw typed; }, "something else"));

            Assert.AreSame(typed, thrown);
        }

        [TestMethod]
        public void Guard_PlainIoError_PassesThroughUnchanged()
        {
            var failure = new IOException("The disk is not ready.");

            var thrown = Assert.ThrowsException<IOException>(
                () => PstCorruption.Guard<int>(() => { throw failure; }, "something"));

            Assert.AreSame(failure, thrown);
        }

        [TestMethod]
        public void Guard_NoFailure_ReturnsTheValue()
        {
            Assert.AreEqual(42, PstCorruption.Guard(() => 42, "something"));
        }

        [TestMethod]
        public void BoundStreamSeek_OutsideTheBounds_IsEndOfStreamNotAPlainIoError()
        {
            var bound = new BoundStream(new MemoryStream(new byte[100]), 10, 20, false);

            var beyond = Assert.ThrowsException<EndOfStreamException>(() => bound.Seek(50, SeekOrigin.Begin));
            var before = Assert.ThrowsException<EndOfStreamException>(() => bound.Seek(-5, SeekOrigin.Begin));

            Assert.IsInstanceOfType(beyond, typeof(IOException), "Existing handlers of IOException still catch it.");
            Assert.IsInstanceOfType(before, typeof(IOException));
        }
    }
}
