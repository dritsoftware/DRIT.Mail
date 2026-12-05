using DRIT.Mail.Pst.Shared.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Collections.Tree
{
    /// <summary>
    /// Represents the TreeNode&lt;T&gt; class.
    /// </summary>
    /// <typeparam name="T">The T type parameter.</typeparam>
    internal class TreeNode<T>
    {
        /// <summary>
        /// Processes the tree node data.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public TreeNode(T value)

        {
            this.Value = value;
        }

        /// <summary>
        /// Processes the tree node data.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="parentNode">The parent node used by the operation.</param>
        public TreeNode(T value, TreeNode<T> parentNode)
            : this(value)
        {
            this.Parent = parentNode;
        }

        private readonly List<TreeNode<T>> nodes = new List<TreeNode<T>>();

        /// <summary>
        /// Gets or sets the nodes value.
        /// </summary>
        public IEnumerable<TreeNode<T>> Nodes
        {
            get
            {
                return this.nodes;
            }
        }

        /// <summary>
        /// The this[int] method.
        /// </summary>
        public TreeNode<T> this[int index]
        {
            get
            {
                return this.nodes[index];
            }
        }

        /// <summary>
        /// Gets or sets the parent value.
        /// </summary>
        public TreeNode<T> Parent { get; set; }

        /// <summary>
        /// Gets or sets the value value.
        /// </summary>
        public T Value { get; set; }


        /// <summary>
        /// Adds the specified item.
        /// </summary>
        /// <param name="treeNode">The tree node used by the operation.</param>
        public void Add(TreeNode<T> treeNode)
        {
            treeNode.Parent = this;
            this.nodes.Add(treeNode);
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        /// <param name="treeNode">The tree node used by the operation.</param>
        public bool Remove(TreeNode<T> treeNode)
        {
            return this.nodes.Remove(treeNode);
        }

        /// <summary>
        /// Processes the clear data.
        /// </summary>
        public void Clear()
        {
            this.nodes.ForEach(x => x.Clear());
            this.nodes.Clear();
        }


        /// <summary>
        /// Gets the nodes by value.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public IEnumerable<TreeNode<T>> GetNodesByValue(T value)
        {
            return
                this.GetBreadthFirstChildrenEnumerator().ToIEnumerable().Where(
                    x => x.Value.Equals(value));
        }

        /// <summary>
        /// Gets the depth first children enumerator.
        /// </summary>
        public IEnumerator<TreeNode<T>> GetDepthFirstChildrenEnumerator()
        {
            yield return this;
            foreach (var childNode in this.Nodes)
            {
                IEnumerator<TreeNode<T>> childEnumerator = childNode.GetDepthFirstChildrenEnumerator();
                while (childEnumerator.MoveNext())
                    yield return childEnumerator.Current;
            }
        }

        /// <summary>
        /// Gets the breadth first children enumerator.
        /// </summary>
        public IEnumerator<TreeNode<T>> GetBreadthFirstChildrenEnumerator()
        {
            var todo = new Queue<TreeNode<T>>();
            todo.Enqueue(this);
            while (0 < todo.Count)
            {
                TreeNode<T> n = todo.Dequeue();
                foreach (TreeNode<T> childNode in n.Nodes)
                {
                    todo.Enqueue(childNode);
                }
                yield return n;
            }
        }

        /// <summary>
        ///     Return parent nodes.
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///     Nodes are returned in bottom up order.
        /// </remarks>
        public IEnumerable<TreeNode<T>> GetParents()
        {
            return this.GetParents(this);
        }

        private IEnumerable<TreeNode<T>> GetParents(TreeNode<T> treeNode)
        {
            var parentNode = treeNode.Parent;
            while (parentNode != null)
            {
                yield return parentNode;
                parentNode = parentNode.Parent;
            }
        }

        /// <summary>
        /// Gets the parents top down.
        /// </summary>
        public IEnumerable<TreeNode<T>> GetParentsTopDown()
        {
            return System.Linq.Enumerable.Reverse(this.GetParents());
        }

        /// <summary>
        /// Gets the root.
        /// </summary>
        public TreeNode<T> GetRoot()
        {
            var parentNode = this.Parent;
            while (parentNode.Parent != null)
                parentNode = parentNode.Parent;
            return parentNode;
        }

        /// <summary>
        ///     Return on the nodes on the given tree branch the current node resides.
        /// </summary>
        /// <remarks>
        ///     First the parent nodes are returned in top down order.
        ///     Than the current node.
        ///     Finally the child nodes in BreadthFirst enumeration order.
        /// </remarks>
        public IEnumerable<TreeNode<T>> GetNodesOnBranch()
        {
            return this.GetParentsTopDown().Union(this.GetBreadthFirstChildrenEnumerator().ToIEnumerable());
        }

        /// <summary>
        /// Processes the to string data.
        /// </summary>
        public override string ToString()
        {
            return this.Value.ToString();
        }
    }
}
