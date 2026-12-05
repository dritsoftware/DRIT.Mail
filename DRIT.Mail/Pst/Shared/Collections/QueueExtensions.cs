using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Collections
{
    /// <summary>
    /// Provides queue extensions functionality.
    /// </summary>
    internal static class QueueExtensions
    {
        /// <summary>
        /// The EnqueueIfNotContains&lt;T&gt; method.
        /// </summary>
        /// <param name="queue">Specifies the queue value.</param>
        /// <param name="item">The item to process.</param>
        public static void EnqueueIfNotContains<T>(this Queue<T> queue, T item)
        {
            if (!queue.Contains(item))
            {
                queue.Enqueue(item);
            }
        }
    }
}
