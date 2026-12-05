namespace DRIT.Mail.Pst.UnitTest.Shared.IO
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.Shared.IO;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class JournalingStreamTests
    {
        private static byte[] Content(int length)
        {
            var bytes = new byte[length];
            new Random(7).NextBytes(bytes);
            return bytes;
        }

        private static MemoryStream Open(byte[] content)
        {
            var stream = new MemoryStream();
            stream.Write(content, 0, content.Length);
            stream.Position = 0;
            return stream;
        }

        [TestMethod]
        public void Rollback_RestoresOverwrittenContentAndLength()
        {
            var original = Content(20000);
            var inner = Open(original);
            var journal = new JournalingStream(inner);

            journal.BeginTransaction();
            journal.Position = 100;
            journal.Write(new byte[9000], 0, 9000);
            journal.Position = 19990;
            journal.Write(new byte[5000], 0, 5000);
            journal.SetLength(30000);
            journal.Rollback();

            CollectionAssert.AreEqual(original, inner.ToArray());
        }

        [TestMethod]
        public void Rollback_AfterTruncation_RestoresTheCutOffEnd()
        {
            var original = Content(20000);
            var inner = Open(original);
            var journal = new JournalingStream(inner);

            journal.BeginTransaction();
            journal.SetLength(5000);
            journal.Rollback();

            CollectionAssert.AreEqual(original, inner.ToArray());
        }

        [TestMethod]
        public void Rollback_AfterSingleByteWrites_RestoresThem()
        {
            var original = Content(5000);
            var inner = Open(original);
            var journal = new JournalingStream(inner);

            journal.BeginTransaction();
            journal.Position = 4097;
            journal.WriteByte(0);
            journal.Position = 3;
            journal.WriteByte(0xFF);
            journal.Rollback();

            CollectionAssert.AreEqual(original, inner.ToArray());
        }

        [TestMethod]
        public void Commit_KeepsTheChanges()
        {
            var inner = Open(Content(10000));
            var journal = new JournalingStream(inner);

            journal.BeginTransaction();
            journal.Position = 10;
            journal.Write(new byte[] { 1, 2, 3 }, 0, 3);
            journal.Commit();

            var result = inner.ToArray();
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, result.Skip(10).Take(3).ToArray());
            Assert.IsFalse(journal.InTransaction);
        }

        [TestMethod]
        public void Write_WithoutAnOpenTransaction_StartsOne()
        {
            var original = Content(1000);
            var inner = Open(original);
            var journal = new JournalingStream(inner);

            Assert.IsFalse(journal.InTransaction);
            journal.Position = 0;
            journal.Write(new byte[10], 0, 10);

            Assert.IsTrue(journal.InTransaction);
            journal.Rollback();
            CollectionAssert.AreEqual(original, inner.ToArray());
        }

        [TestMethod]
        public void Rollback_WithoutAnOpenTransaction_Throws()
        {
            var journal = new JournalingStream(Open(Content(10)));

            Assert.ThrowsException<InvalidOperationException>(() => journal.Rollback());
        }

        [TestMethod]
        public void Commit_ThenWrite_StartsANewTransactionThatDoesNotUndoTheCommittedChange()
        {
            var original = Content(10000);
            var inner = Open(original);
            var journal = new JournalingStream(inner);

            journal.Position = 0;
            journal.Write(new byte[] { 9, 9, 9 }, 0, 3);
            journal.Commit();
            journal.Position = 5000;
            journal.Write(new byte[] { 7, 7 }, 0, 2);
            journal.Rollback();

            var result = inner.ToArray();
            CollectionAssert.AreEqual(new byte[] { 9, 9, 9 }, result.Take(3).ToArray());
            CollectionAssert.AreEqual(original.Skip(5000).Take(2).ToArray(), result.Skip(5000).Take(2).ToArray());
        }

        [TestMethod]
        public void Rollback_OnlyKeepsCopiesOfTheExistingPartOfTheFile()
        {
            var original = Content(100);
            var inner = Open(original);
            var journal = new JournalingStream(inner);

            journal.BeginTransaction();
            journal.Position = 100;
            journal.Write(new byte[1000000], 0, 1000000);
            journal.Rollback();

            Assert.AreEqual(100, inner.Length);
            CollectionAssert.AreEqual(original, inner.ToArray());
        }

        [TestMethod]
        public void Constructor_StreamThatCannotBeWritten_IsRejected()
        {
            var readOnly = new MemoryStream(new byte[10], false);

            Assert.ThrowsException<ArgumentException>(() => new JournalingStream(readOnly));
        }
    }
}
