namespace DRIT.Mail.Pst.UnitTest.Shared.Collections
{
    using System.Collections.Generic;
    using System.Linq;

    using DRIT.Mail.Pst.Shared.Collections.Tree;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="TreeNode{T}"/> and <see cref="Tree{T}"/>.
    /// </summary>
    [TestClass]
    public class TreeNodeTests
    {
        // ------------------------------------------------------------------ //
        //  TreeNode<T> — construction and basic properties
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Constructor_SingleValue_SetsValueAndNullParent()
        {
            var node = new TreeNode<int>(42);

            Assert.AreEqual(42, node.Value);
            Assert.IsNull(node.Parent);
            Assert.IsFalse(node.Nodes.Any());
        }

        [TestMethod]
        public void Constructor_WithParent_SetsParentReference()
        {
            var parent = new TreeNode<int>(1);
            var child = new TreeNode<int>(2, parent);

            Assert.AreEqual(parent, child.Parent);
        }

        // ------------------------------------------------------------------ //
        //  Add / Remove / Clear
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Add_ChildNode_AppearsInNodesAndParentIsSet()
        {
            var root = new TreeNode<int>(0);
            var child = new TreeNode<int>(1);

            root.Add(child);

            Assert.AreEqual(1, root.Nodes.Count());
            Assert.AreEqual(root, child.Parent);
        }

        [TestMethod]
        public void Remove_ExistingChild_ReturnsTrueAndNodeIsGone()
        {
            var root = new TreeNode<int>(0);
            var child = new TreeNode<int>(1);
            root.Add(child);

            bool removed = root.Remove(child);

            Assert.IsTrue(removed);
            Assert.IsFalse(root.Nodes.Any());
        }

        [TestMethod]
        public void Clear_WithChildren_RemovesAllDescendants()
        {
            var root = new TreeNode<int>(0);
            var child = new TreeNode<int>(1);
            var grandchild = new TreeNode<int>(2);
            child.Add(grandchild);
            root.Add(child);

            root.Clear();

            Assert.IsFalse(root.Nodes.Any());
        }

        // ------------------------------------------------------------------ //
        //  GetDepthFirstChildrenEnumerator
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetDepthFirstChildren_MultiLevel_ReturnsRootThenChildrenDepthFirst()
        {
            var root = new TreeNode<int>(1);
            var child1 = new TreeNode<int>(2);
            var child2 = new TreeNode<int>(3);
            var grandchild = new TreeNode<int>(4);
            root.Add(child1);
            root.Add(child2);
            child1.Add(grandchild);

            var enumerator = root.GetDepthFirstChildrenEnumerator();
            var result = new List<int>();
            while (enumerator.MoveNext())
                result.Add(enumerator.Current.Value);

            // DFS: root, child1, grandchild (under child1), child2
            CollectionAssert.AreEqual(new[] { 1, 2, 4, 3 }, result);
        }

        [TestMethod]
        public void GetDepthFirstChildren_LeafNode_ReturnsSelf()
        {
            var leaf = new TreeNode<string>("only");

            var enumerator = leaf.GetDepthFirstChildrenEnumerator();
            var result = new List<string>();
            while (enumerator.MoveNext())
                result.Add(enumerator.Current.Value);

            CollectionAssert.AreEqual(new[] { "only" }, result);
        }

        // ------------------------------------------------------------------ //
        //  GetBreadthFirstChildrenEnumerator
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetBreadthFirstChildren_MultiLevel_ReturnsNodesLevelByLevel()
        {
            var root = new TreeNode<int>(1);
            var child1 = new TreeNode<int>(2);
            var child2 = new TreeNode<int>(3);
            var grandchild1 = new TreeNode<int>(4);
            var grandchild2 = new TreeNode<int>(5);
            root.Add(child1);
            root.Add(child2);
            child1.Add(grandchild1);
            child2.Add(grandchild2);

            var enumerator = root.GetBreadthFirstChildrenEnumerator();
            var result = new List<int>();
            while (enumerator.MoveNext())
                result.Add(enumerator.Current.Value);

            // BFS: root=1, child1=2, child2=3, grandchild1=4, grandchild2=5
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, result);
        }

        // ------------------------------------------------------------------ //
        //  GetParents
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetParents_GrandchildNode_ReturnsParentsThenRoot_BottomUp()
        {
            var root = new TreeNode<int>(1);
            var child = new TreeNode<int>(2);
            var grandchild = new TreeNode<int>(3);
            root.Add(child);
            child.Add(grandchild);

            var parents = grandchild.GetParents().Select(n => n.Value).ToList();

            // Bottom-up: child first, then root
            CollectionAssert.AreEqual(new[] { 2, 1 }, parents);
        }

        [TestMethod]
        public void GetParents_RootNode_ReturnsEmpty()
        {
            var root = new TreeNode<int>(1);

            var parents = root.GetParents().ToList();

            Assert.AreEqual(0, parents.Count);
        }

        [TestMethod]
        public void GetParentsTopDown_GrandchildNode_ReturnsAncestorsTopDown()
        {
            var root = new TreeNode<int>(10);
            var child = new TreeNode<int>(20);
            var grandchild = new TreeNode<int>(30);
            root.Add(child);
            child.Add(grandchild);

            var topDown = grandchild.GetParentsTopDown().Select(n => n.Value).ToList();

            // Top-down: root first, then child
            CollectionAssert.AreEqual(new[] { 10, 20 }, topDown);
        }

        // ------------------------------------------------------------------ //
        //  GetNodesOnBranch
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetNodesOnBranch_MiddleNode_ReturnsEntireBranch()
        {
            var root = new TreeNode<int>(1);
            var child = new TreeNode<int>(2);
            var grandchild = new TreeNode<int>(3);
            root.Add(child);
            child.Add(grandchild);

            var branch = child.GetNodesOnBranch().Select(n => n.Value).ToList();

            // GetParentsTopDown (root=1) + BFS from child (child=2, grandchild=3)
            CollectionAssert.AreEquivalent(new[] { 1, 2, 3 }, branch);
        }

        // ------------------------------------------------------------------ //
        //  GetNodesByValue (on TreeNode<T>)
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetNodesByValue_ExistingValue_ReturnsMatchingNodes()
        {
            var root = new TreeNode<int>(1);
            var child1 = new TreeNode<int>(2);
            var child2 = new TreeNode<int>(2);
            root.Add(child1);
            root.Add(child2);

            var found = root.GetNodesByValue(2).ToList();

            Assert.AreEqual(2, found.Count);
        }

        // ------------------------------------------------------------------ //
        //  Tree<T> — construction
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Tree_DefaultConstructor_IsEmpty()
        {
            var tree = new Tree<int>();

            Assert.IsFalse(tree.Nodes.Any());
        }

        [TestMethod]
        public void Tree_FromCollection_ContainsAllRootNodes()
        {
            var node1 = new TreeNode<int>(1);
            var node2 = new TreeNode<int>(2);
            var node3 = new TreeNode<int>(3);

            var tree = new Tree<int>(new[] { node1, node2, node3 });

            CollectionAssert.AreEquivalent(
                new[] { node1, node2, node3 },
                tree.Nodes.ToList());
        }

        // ------------------------------------------------------------------ //
        //  Tree<T> — Add / Clear
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Tree_Add_NodeAppearsInNodes()
        {
            var tree = new Tree<int>();
            var node = new TreeNode<int>(99);

            tree.Add(node);

            Assert.AreEqual(1, tree.Nodes.Count());
            Assert.AreEqual(node, tree.Nodes.First());
        }

        [TestMethod]
        public void Tree_Clear_RemovesAllRootNodes()
        {
            var tree = new Tree<int>();
            tree.Add(new TreeNode<int>(1));
            tree.Add(new TreeNode<int>(2));

            tree.Clear();

            Assert.IsFalse(tree.Nodes.Any());
        }

        // ------------------------------------------------------------------ //
        //  Tree<T> — GetNodes
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetNodes_MultiLevelTree_ReturnsAllNodes()
        {
            var root = new TreeNode<int>(1);
            var child = new TreeNode<int>(2);
            var grandchild = new TreeNode<int>(3);
            child.Add(grandchild);
            root.Add(child);

            var tree = new Tree<int>();
            tree.Add(root);

            // Tree.GetNodes yields each root node then iterates its BFS enumerator
            // (which includes the root itself), so root appears twice in the output.
            var allValues = tree.GetNodes().Select(n => n.Value).ToList();

            CollectionAssert.AreEquivalent(new[] { 1, 1, 2, 3 }, allValues);
        }

        // ------------------------------------------------------------------ //
        //  Tree<T> — GetNodesExcludeBranch
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetNodesExcludeBranch_ExcludesTargetNodeAndItsDescendants()
        {
            var root = new TreeNode<int>(1);
            var child1 = new TreeNode<int>(2);
            var child2 = new TreeNode<int>(3);
            var grandchild = new TreeNode<int>(4);
            child1.Add(grandchild);
            root.Add(child1);
            root.Add(child2);

            var tree = new Tree<int>();
            tree.Add(root);

            // GetNodes() yields: root, root(again via BFS), child1, child2, grandchild
            // GetNodesOnBranch(child1) = { root, child1, grandchild }
            // Except removes ALL occurrences of each matching reference, leaving only child2.
            var remaining = tree.GetNodesExcludeBranch(child1).Select(n => n.Value).ToList();

            CollectionAssert.AreEquivalent(new[] { 3 }, remaining);
        }

        // ------------------------------------------------------------------ //
        //  Tree<T> — GetNodesByValue
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Tree_GetNodesByValue_FindsNodesAcrossRoots()
        {
            var root1 = new TreeNode<string>("a");
            var root2 = new TreeNode<string>("b");
            var child = new TreeNode<string>("a");
            root2.Add(child);

            var tree = new Tree<string>(new[] { root1, root2 });

            var found = tree.GetNodesByValue("a").ToList();

            Assert.AreEqual(2, found.Count);
        }
    }
}
