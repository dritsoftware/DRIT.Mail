namespace DRIT.Mail.Pst.UnitTest.BTree
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using DRIT.Mail.Pst.BTree;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class BTreeSearchTests
    {
        [TestMethod]
        public void BinarySearch_FoundKey_ReturnsIndex()
        {
            var keys = new List<int> { 10, 20, 30, 40, 50 };

            int result = BTreeSearch.BinarySearch(keys, 30);

            Assert.AreEqual(2, result);
        }

        [TestMethod]
        public void BinarySearch_NotFoundKey_ReturnsBitwiseComplement()
        {
            var keys = new List<int> { 10, 20, 30, 40, 50 };

            int result = BTreeSearch.BinarySearch(keys, 25);

            Assert.AreEqual(~2, result);
        }

        [TestMethod]
        public void BinarySearch_FirstKey_ReturnsZero()
        {
            var keys = new List<int> { 10, 20, 30 };

            int result = BTreeSearch.BinarySearch(keys, 10);

            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void BinarySearch_LastKey_ReturnsLastIndex()
        {
            var keys = new List<int> { 10, 20, 30 };

            int result = BTreeSearch.BinarySearch(keys, 30);

            Assert.AreEqual(2, result);
        }

        [TestMethod]
        public void BinarySearch_KeyBeforeAll_ReturnsBitwiseComplementZero()
        {
            var keys = new List<int> { 10, 20, 30 };

            int result = BTreeSearch.BinarySearch(keys, 5);

            Assert.AreEqual(~0, result);
        }

        [TestMethod]
        public void BinarySearch_KeyAfterAll_ReturnsBitwiseComplementCount()
        {
            var keys = new List<int> { 10, 20, 30 };

            int result = BTreeSearch.BinarySearch(keys, 40);

            Assert.AreEqual(~3, result);
        }

        [TestMethod]
        public void BinarySearch_EmptyList_ReturnsBitwiseComplementZero()
        {
            var keys = new List<int>();

            int result = BTreeSearch.BinarySearch(keys, 10);

            Assert.AreEqual(~0, result);
        }

        [TestMethod]
        public void FindChildIndex_KeyMatchesSeparator_ReturnsNextChild()
        {
            var keys = new List<int> { 20, 40, 60 };

            int childIndex = BTreeSearch.FindChildIndex(keys, 40);

            Assert.AreEqual(2, childIndex);
        }

        [TestMethod]
        public void FindChildIndex_KeyBetweenSeparators_ReturnsCorrectChild()
        {
            var keys = new List<int> { 20, 40, 60 };

            int childIndex = BTreeSearch.FindChildIndex(keys, 30);

            Assert.AreEqual(1, childIndex);
        }

        [TestMethod]
        public void FindChildIndex_KeyBeforeAll_ReturnsFirstChild()
        {
            var keys = new List<int> { 20, 40, 60 };

            int childIndex = BTreeSearch.FindChildIndex(keys, 10);

            Assert.AreEqual(0, childIndex);
        }

        [TestMethod]
        public void FindChildIndex_KeyAfterAll_ReturnsLastChild()
        {
            var keys = new List<int> { 20, 40, 60 };

            int childIndex = BTreeSearch.FindChildIndex(keys, 70);

            Assert.AreEqual(3, childIndex);
        }

        [TestMethod]
        public void FindChildIndex_EmptyKeys_ReturnsZero()
        {
            var keys = new List<int>();

            int childIndex = BTreeSearch.FindChildIndex(keys, 10);

            Assert.AreEqual(0, childIndex);
        }
    }

    [TestClass]
    public class BTreeLeafNodeTests
    {
        [TestMethod]
        public void Add_MaintainsSortedOrder()
        {
            var leaf = new BTreeLeafNode<int, string>();

            leaf.Add(30, "thirty");
            leaf.Add(10, "ten");
            leaf.Add(20, "twenty");

            Assert.AreEqual(10, leaf.GetKey(0));
            Assert.AreEqual(20, leaf.GetKey(1));
            Assert.AreEqual(30, leaf.GetKey(2));
        }

        [TestMethod]
        public void Lookup_ExistingKey_ReturnsValue()
        {
            var leaf = new BTreeLeafNode<int, string>();
            leaf.Add(10, "ten");
            leaf.Add(20, "twenty");

            string result = leaf.Lookup(20);

            Assert.AreEqual("twenty", result);
        }

        [TestMethod]
        public void Lookup_MissingKey_ReturnsDefault()
        {
            var leaf = new BTreeLeafNode<int, string>();
            leaf.Add(10, "ten");

            string result = leaf.Lookup(99);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void TryLookup_ExistingKey_ReturnsTrue()
        {
            var leaf = new BTreeLeafNode<int, string>();
            leaf.Add(10, "ten");

            bool found = leaf.TryLookup(10, out string value);

            Assert.IsTrue(found);
            Assert.AreEqual("ten", value);
        }

        [TestMethod]
        public void TryLookup_MissingKey_ReturnsFalse()
        {
            var leaf = new BTreeLeafNode<int, string>();
            leaf.Add(10, "ten");

            bool found = leaf.TryLookup(99, out string value);

            Assert.IsFalse(found);
            Assert.IsNull(value);
        }

        [TestMethod]
        public void Remove_ExistingKey_RemovesAndReturnsTrue()
        {
            var leaf = new BTreeLeafNode<int, string>();
            leaf.Add(10, "ten");
            leaf.Add(20, "twenty");

            bool result = leaf.Remove(10);

            Assert.IsTrue(result);
            Assert.AreEqual(1u, leaf.NumValues);
            Assert.AreEqual(20, leaf.GetKey(0));
        }

        [TestMethod]
        public void Remove_MissingKey_ReturnsFalse()
        {
            var leaf = new BTreeLeafNode<int, string>();
            leaf.Add(10, "ten");

            bool result = leaf.Remove(99);

            Assert.IsFalse(result);
            Assert.AreEqual(1u, leaf.NumValues);
        }

        [TestMethod]
        public void Set_NewKey_AddsEntry()
        {
            var leaf = new BTreeLeafNode<int, string>();

            leaf.Set(10, "ten");

            Assert.AreEqual("ten", leaf.Lookup(10));
        }

        [TestMethod]
        public void Set_ExistingKey_ReplacesValue()
        {
            var leaf = new BTreeLeafNode<int, string>();
            leaf.Add(10, "ten");

            leaf.Set(10, "TEN");

            Assert.AreEqual("TEN", leaf.Lookup(10));
            Assert.AreEqual(1u, leaf.NumValues);
        }

        [TestMethod]
        public void Values_ReturnsAllValuesInOrder()
        {
            var leaf = new BTreeLeafNode<int, string>();
            leaf.Add(30, "thirty");
            leaf.Add(10, "ten");
            leaf.Add(20, "twenty");

            var values = leaf.Values.ToList();

            CollectionAssert.AreEqual(new[] { "ten", "twenty", "thirty" }, values);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Add_DuplicateKey_Throws()
        {
            var leaf = new BTreeLeafNode<int, string>();
            leaf.Add(10, "ten");

            leaf.Add(10, "ten again");
        }
    }

    [TestClass]
    public class BTreeNonLeafNodeTests
    {
        [TestMethod]
        public void Lookup_DescendsToCorrectChild()
        {
            var leftLeaf = new BTreeLeafNode<int, string>();
            leftLeaf.Add(10, "ten");
            leftLeaf.Add(20, "twenty");

            var rightLeaf = new BTreeLeafNode<int, string>();
            rightLeaf.Add(30, "thirty");
            rightLeaf.Add(40, "forty");

            var root = new BTreeNonLeafNode<int, string>();
            root.SetFirstChild(leftLeaf);
            root.AddChild(25, rightLeaf);

            Assert.AreEqual("ten", root.Lookup(10));
            Assert.AreEqual("twenty", root.Lookup(20));
            Assert.AreEqual("thirty", root.Lookup(30));
            Assert.AreEqual("forty", root.Lookup(40));
        }

        [TestMethod]
        public void Lookup_MissingKey_ReturnsDefault()
        {
            var leftLeaf = new BTreeLeafNode<int, string>();
            leftLeaf.Add(10, "ten");

            var rightLeaf = new BTreeLeafNode<int, string>();
            rightLeaf.Add(30, "thirty");

            var root = new BTreeNonLeafNode<int, string>();
            root.SetFirstChild(leftLeaf);
            root.AddChild(25, rightLeaf);

            Assert.IsNull(root.Lookup(99));
        }

        [TestMethod]
        public void Values_FlattensAllChildren()
        {
            var leftLeaf = new BTreeLeafNode<int, string>();
            leftLeaf.Add(10, "ten");
            leftLeaf.Add(20, "twenty");

            var rightLeaf = new BTreeLeafNode<int, string>();
            rightLeaf.Add(30, "thirty");

            var root = new BTreeNonLeafNode<int, string>();
            root.SetFirstChild(leftLeaf);
            root.AddChild(25, rightLeaf);

            var values = root.Values.ToList();

            CollectionAssert.AreEqual(new[] { "ten", "twenty", "thirty" }, values);
        }
    }

    [TestClass]
    public class BTreeTraversalTests
    {
        [TestMethod]
        public void EnumerateAllValues_SingleLeaf_ReturnsAllValues()
        {
            var leaf = new BTreeLeafNode<int, string>();
            leaf.Add(10, "ten");
            leaf.Add(20, "twenty");

            var values = BTreeTraversal.EnumerateAllValues(leaf).ToList();

            CollectionAssert.AreEqual(new[] { "ten", "twenty" }, values);
        }

        [TestMethod]
        public void EnumerateAllValues_MultiLevelTree_ReturnsAllValuesInOrder()
        {
            var leaf1 = new BTreeLeafNode<int, string>();
            leaf1.Add(10, "ten");
            leaf1.Add(20, "twenty");

            var leaf2 = new BTreeLeafNode<int, string>();
            leaf2.Add(30, "thirty");
            leaf2.Add(40, "forty");

            var leaf3 = new BTreeLeafNode<int, string>();
            leaf3.Add(50, "fifty");
            leaf3.Add(60, "sixty");

            var midNode = new BTreeNonLeafNode<int, string>();
            midNode.SetFirstChild(leaf1);
            midNode.AddChild(25, leaf2);

            var root = new BTreeNonLeafNode<int, string>();
            root.SetFirstChild(midNode);
            root.AddChild(45, leaf3);

            var values = BTreeTraversal.EnumerateAllValues(root).ToList();

            CollectionAssert.AreEqual(
                new[] { "ten", "twenty", "thirty", "forty", "fifty", "sixty" },
                values);
        }

        [TestMethod]
        public void EnumerateAllValues_NullRoot_ReturnsEmpty()
        {
            var values = BTreeTraversal.EnumerateAllValues<int, string>(null).ToList();

            Assert.AreEqual(0, values.Count);
        }

        [TestMethod]
        public void Lookup_MultiLevelTree_FindsValue()
        {
            var leaf1 = new BTreeLeafNode<int, string>();
            leaf1.Add(10, "ten");

            var leaf2 = new BTreeLeafNode<int, string>();
            leaf2.Add(30, "thirty");

            var root = new BTreeNonLeafNode<int, string>();
            root.SetFirstChild(leaf1);
            root.AddChild(25, leaf2);

            string result = BTreeTraversal.Lookup(root, 30);

            Assert.AreEqual("thirty", result);
        }
    }

    [TestClass]
    public class ByteArrayKeyTests
    {
        [TestMethod]
        public void CompareTo_SameBytes_ReturnsZero()
        {
            var a = new ByteArrayKey(new byte[] { 1, 2, 3 });
            var b = new ByteArrayKey(new byte[] { 1, 2, 3 });

            Assert.AreEqual(0, a.CompareTo(b));
        }

        [TestMethod]
        public void CompareTo_SmallerBytes_ReturnsNegative()
        {
            var a = new ByteArrayKey(new byte[] { 1, 2, 3 });
            var b = new ByteArrayKey(new byte[] { 1, 2, 4 });

            Assert.IsTrue(a.CompareTo(b) < 0);
        }

        [TestMethod]
        public void CompareTo_LargerBytes_ReturnsPositive()
        {
            var a = new ByteArrayKey(new byte[] { 1, 2, 4 });
            var b = new ByteArrayKey(new byte[] { 1, 2, 3 });

            Assert.IsTrue(a.CompareTo(b) > 0);
        }

        [TestMethod]
        public void CompareTo_DifferentLength_ShorterIsSmaller()
        {
            var a = new ByteArrayKey(new byte[] { 1, 2 });
            var b = new ByteArrayKey(new byte[] { 1, 2, 3 });

            Assert.IsTrue(a.CompareTo(b) < 0);
        }

        [TestMethod]
        public void Equals_SameBytes_ReturnsTrue()
        {
            var a = new ByteArrayKey(new byte[] { 1, 2, 3 });
            var b = new ByteArrayKey(new byte[] { 1, 2, 3 });

            Assert.IsTrue(a.Equals(b));
        }

        [TestMethod]
        public void Equals_DifferentBytes_ReturnsFalse()
        {
            var a = new ByteArrayKey(new byte[] { 1, 2, 3 });
            var b = new ByteArrayKey(new byte[] { 1, 2, 4 });

            Assert.IsFalse(a.Equals(b));
        }

        [TestMethod]
        public void GetHashCode_SameBytes_ReturnsSameHash()
        {
            var a = new ByteArrayKey(new byte[] { 1, 2, 3 });
            var b = new ByteArrayKey(new byte[] { 1, 2, 3 });

            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
        }

        [TestMethod]
        public void BTreeLeafNode_WithByteArrayKeys_WorksCorrectly()
        {
            var leaf = new BTreeLeafNode<ByteArrayKey, string>();
            leaf.Add(new ByteArrayKey(new byte[] { 0x03, 0x00 }), "three");
            leaf.Add(new ByteArrayKey(new byte[] { 0x01, 0x00 }), "one");
            leaf.Add(new ByteArrayKey(new byte[] { 0x02, 0x00 }), "two");

            Assert.AreEqual("one", leaf.Lookup(new ByteArrayKey(new byte[] { 0x01, 0x00 })));
            Assert.AreEqual("two", leaf.Lookup(new ByteArrayKey(new byte[] { 0x02, 0x00 })));
            Assert.AreEqual("three", leaf.Lookup(new ByteArrayKey(new byte[] { 0x03, 0x00 })));
        }
    }
}