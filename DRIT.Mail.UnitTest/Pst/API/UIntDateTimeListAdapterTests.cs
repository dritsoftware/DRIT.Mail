namespace DRIT.Mail.Pst.UnitTest.API
{
    using System;
    using System.Collections.Generic;

    using DRIT.Mail.Mapi.API;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UIntDateTimeListAdapterTests
    {
        private List<uint> _innerList;

        private uint _count;

        private UIntDateTimeListAdapter _adapter;

        [TestInitialize]
        public void TestInitialize()
        {
            this._innerList = new List<uint>();
            this._count = 0;
            this._adapter = new UIntDateTimeListAdapter(this._innerList, v => this._count = v);
        }

        [TestMethod]
        public void Add_DateTime_IncreasesCount()
        {
            this._adapter.Add(new DateTime(2010, 6, 15, 12, 0, 0));

            Assert.AreEqual(1, this._adapter.Count);
        }

        [TestMethod]
        public void Add_DateTime_UpdatesCountDelegate()
        {
            this._adapter.Add(new DateTime(2010, 6, 15, 12, 0, 0));

            Assert.AreEqual(1U, this._count);
        }

        [TestMethod]
        public void Add_ThenGetByIndex_RoundTripsDateTime()
        {
            var dateTime = new DateTime(2010, 6, 15, 12, 0, 0);

            this._adapter.Add(dateTime);

            Assert.AreEqual(dateTime, this._adapter[0]);
        }

        [TestMethod]
        public void Contains_ExistingItem_ReturnsTrue()
        {
            var dateTime = new DateTime(2010, 6, 15, 12, 0, 0);
            this._adapter.Add(dateTime);

            Assert.IsTrue(this._adapter.Contains(dateTime));
        }

        [TestMethod]
        public void Contains_NonExistingItem_ReturnsFalse()
        {
            this._adapter.Add(new DateTime(2010, 6, 15, 12, 0, 0));

            Assert.IsFalse(this._adapter.Contains(new DateTime(2011, 1, 1, 0, 0, 0)));
        }

        [TestMethod]
        public void Remove_ExistingItem_ReturnsTrueAndDecreasesCount()
        {
            var dateTime = new DateTime(2010, 6, 15, 12, 0, 0);
            this._adapter.Add(dateTime);

            bool removed = this._adapter.Remove(dateTime);

            Assert.IsTrue(removed);
            Assert.AreEqual(0, this._adapter.Count);
        }

        [TestMethod]
        public void Remove_NonExistingItem_ReturnsFalse()
        {
            bool removed = this._adapter.Remove(new DateTime(2010, 6, 15, 12, 0, 0));

            Assert.IsFalse(removed);
        }

        [TestMethod]
        public void Clear_RemovesAllItems()
        {
            this._adapter.Add(new DateTime(2010, 6, 15, 12, 0, 0));
            this._adapter.Add(new DateTime(2011, 1, 1, 0, 0, 0));

            this._adapter.Clear();

            Assert.AreEqual(0, this._adapter.Count);
        }

        [TestMethod]
        public void Clear_UpdatesCountDelegate()
        {
            this._adapter.Add(new DateTime(2010, 6, 15, 12, 0, 0));

            this._adapter.Clear();

            Assert.AreEqual(0U, this._count);
        }

        [TestMethod]
        public void IndexOf_ExistingItem_ReturnsCorrectIndex()
        {
            var dateTime = new DateTime(2010, 6, 15, 12, 0, 0);
            this._adapter.Add(dateTime);

            int index = this._adapter.IndexOf(dateTime);

            Assert.AreEqual(0, index);
        }

        [TestMethod]
        public void IndexOf_NonExistingItem_ReturnsMinusOne()
        {
            int index = this._adapter.IndexOf(new DateTime(2010, 6, 15, 12, 0, 0));

            Assert.AreEqual(-1, index);
        }

        [TestMethod]
        public void Insert_AtIndex_InsertsAtCorrectPosition()
        {
            var first = new DateTime(2010, 6, 15, 12, 0, 0);
            var second = new DateTime(2011, 1, 1, 0, 0, 0);
            this._adapter.Add(first);

            this._adapter.Insert(0, second);

            Assert.AreEqual(second, this._adapter[0]);
            Assert.AreEqual(first, this._adapter[1]);
        }

        [TestMethod]
        public void Insert_UpdatesCountDelegate()
        {
            this._adapter.Insert(0, new DateTime(2010, 6, 15, 12, 0, 0));

            Assert.AreEqual(1U, this._count);
        }

        [TestMethod]
        public void RemoveAt_RemovesItemAtIndex()
        {
            var first = new DateTime(2010, 6, 15, 12, 0, 0);
            var second = new DateTime(2011, 1, 1, 0, 0, 0);
            this._adapter.Add(first);
            this._adapter.Add(second);

            this._adapter.RemoveAt(0);

            Assert.AreEqual(1, this._adapter.Count);
            Assert.AreEqual(second, this._adapter[0]);
        }

        [TestMethod]
        public void RemoveAt_UpdatesCountDelegate()
        {
            this._adapter.Add(new DateTime(2010, 6, 15, 12, 0, 0));

            this._adapter.RemoveAt(0);

            Assert.AreEqual(0U, this._count);
        }

        [TestMethod]
        public void Indexer_Set_UpdatesValue()
        {
            var original = new DateTime(2010, 6, 15, 12, 0, 0);
            var replacement = new DateTime(2012, 3, 20, 8, 0, 0);
            this._adapter.Add(original);

            this._adapter[0] = replacement;

            Assert.AreEqual(replacement, this._adapter[0]);
        }

        [TestMethod]
        public void IsReadOnly_ReturnsFalse()
        {
            Assert.IsFalse(this._adapter.IsReadOnly);
        }

        [TestMethod]
        public void GetEnumerator_IteratesAllItems()
        {
            var first = new DateTime(2010, 6, 15, 12, 0, 0);
            var second = new DateTime(2011, 1, 1, 0, 0, 0);
            this._adapter.Add(first);
            this._adapter.Add(second);

            var items = new List<DateTime>();
            foreach (var item in this._adapter)
            {
                items.Add(item);
            }

            Assert.AreEqual(2, items.Count);
            Assert.AreEqual(first, items[0]);
            Assert.AreEqual(second, items[1]);
        }
    }
}
