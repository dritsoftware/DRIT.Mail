using DRIT.Mail.Pst.Shared.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Collections.Tree
{
    /// <summary>
    /// Represents the TreeNode<T> class.
    /// </summary>
    internal class TreeNode<T>
    {
        /// <summary>
        /// The TreeNode method.
        /// </summary>
        public TreeNode(T value)

        {
            this.Value = value;
        }

        /// <summary>
        /// The TreeNode method.
        /// </summary>
        public TreeNode(T value, TreeNode<T> parentNode)
            : this(value)
        {
            this.Parent = parentNode;
        }

        private readonly List<TreeNode<T>> nodes = new List<TreeNode<T>>();

        /// <summary>
        /// The Nodes method.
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
        /// Gets or sets the Parent.
        /// </summary>
        public TreeNode<T> Parent { get; set; }

        /// <summary>
        /// Gets or sets the Value.
        /// </summary>
        public T Value { get; set; }


        /// <summary>
        /// Adds the specified item.
        /// </summary>
        public void Add(TreeNode<T> treeNode)
        {
            treeNode.Parent = this;
            this.nodes.Add(treeNode);
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        public bool Remove(TreeNode<T> treeNode)
        {
            return this.nodes.Remove(treeNode);
        }

        /// <summary>
        /// The Clear method.
        /// </summary>
        public void Clear()
        {
            this.nodes.ForEach(x => x.Clear());
            this.nodes.Clear();
        }


        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerable<TreeNode<T>> GetNodesByValue(T value)
        {
            return
                this.GetBreadthFirstChildrenEnumerator().ToIEnumerable().Where(
                    x => x.Value.Equals(value));
        }

        /// <summary>
        /// Gets a value for the specified property.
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
        /// Gets a value for the specified property.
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
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerable<TreeNode<T>> GetParentsTopDown()
        {
            return this.GetParents().ToArray().Reverse();
        }

        /// <summary>
        /// Gets a value for the specified property.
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
        /// The ToString method.
        /// </summary>
        public override string ToString()
        {
            return this.Value.ToString();
        }
    }
}
