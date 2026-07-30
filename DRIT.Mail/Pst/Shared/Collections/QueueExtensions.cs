using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Collections
{
    /// <summary>
    /// Represents the QueueExtensions class.
    /// </summary>
    internal static class QueueExtensions
    {
        /// <summary>
        /// The EnqueueIfNotContains<T> method.
        /// </summary>
        public static void EnqueueIfNotContains<T>(this Queue<T> queue, T item)
        {
            if (!queue.Contains(item))
            {
                queue.Enqueue(item);
            }
        }
    }
}
