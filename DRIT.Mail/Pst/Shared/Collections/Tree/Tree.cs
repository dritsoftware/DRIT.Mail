using DRIT.Mail.Pst.Shared.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Collections.Tree
{
    /// <summary>
    /// Represents the Tree<T> class.
    /// </summary>
    internal class Tree<T>
    {
        /// <summary>
        /// The Tree method.
        /// </summary>
        public Tree()
        {
            this.nodes = new List<TreeNode<T>>();
        }

        /// <summary>
        /// The Tree method.
        /// </summary>
        public Tree(IEnumerable<TreeNode<T>> nodes)
        {
            this.nodes = new List<TreeNode<T>>(nodes);
        }

        private readonly List<TreeNode<T>> nodes;

        /// <summary>
        /// The Nodes method.
        /// </summary>
        public IEnumerable<TreeNode<T>> Nodes
        {
            get { return this.nodes; }
        }

        /// <summary>
        /// Adds the specified item.
        /// </summary>
        public void Add(TreeNode<T> treeNode)
        {
            this.nodes.Add(treeNode);
        }

        /// <summary>
        /// The Clear method.
        /// </summary>
        public void Clear()
        {
            this.nodes.Clear();
        }


        /// <summary>
        /// Gets a value for the specified property.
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
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerable<TreeNode<T>> GetNodesExcludeBranch(TreeNode<T> treeNode)
        {
            return this.GetNodes().Except(treeNode.GetNodesOnBranch());
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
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
