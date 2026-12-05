using DRIT.Mail.Pst.Shared.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Collections.Tree
{
    /// <summary>
    /// Represents the Tree&lt;T&gt; class.
    /// </summary>
    /// <typeparam name="T">The T type parameter.</typeparam>
    internal class Tree<T>
    {
        /// <summary>
        /// Processes the tree data.
        /// </summary>
        public Tree()
        {
            this.nodes = new List<TreeNode<T>>();
        }

        /// <summary>
        /// Processes the tree data.
        /// </summary>
        /// <param name="nodes">Specifies the nodes value.</param>
        public Tree(IEnumerable<TreeNode<T>> nodes)
        {
            this.nodes = new List<TreeNode<T>>(nodes);
        }

        private readonly List<TreeNode<T>> nodes;

        /// <summary>
        /// Gets or sets the nodes value.
        /// </summary>
        public IEnumerable<TreeNode<T>> Nodes
        {
            get { return this.nodes; }
        }

        /// <summary>
        /// Adds the specified item.
        /// </summary>
        /// <param name="treeNode">The tree node used by the operation.</param>
        public void Add(TreeNode<T> treeNode)
        {
            this.nodes.Add(treeNode);
        }

        /// <summary>
        /// Processes the clear data.
        /// </summary>
        public void Clear()
        {
            this.nodes.Clear();
        }


        /// <summary>
        /// Gets the nodes.
        /// </summary>
        public IEnumerable<TreeNode<T>> GetNodes()
        {
            foreach (var node in this.nodes)
            {
                yield return node;
                foreach (var childNode in node.GetBreadthFirstChildrenEnumerator().ToIEnumerable())
                {
                    yield return childNode;
                }
            }
        }

        /// <summary>
        /// Gets the nodes exclude branch.
        /// </summary>
        /// <param name="treeNode">The tree node used by the operation.</param>
        public IEnumerable<TreeNode<T>> GetNodesExcludeBranch(TreeNode<T> treeNode)
        {
            return this.GetNodes().Except(treeNode.GetNodesOnBranch());
        }

        /// <summary>
        /// Gets the nodes by value.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public IEnumerable<TreeNode<T>> GetNodesByValue(T value)
        {
            foreach (var node in this.nodes)
            {
                foreach (var foundNode in node.GetNodesByValue(value))
                {
                    yield return foundNode;
                }
            }
        }




    }
}
