using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Collections
{
    internal static class CollectionExtensions
    {
        /// <summary>
        /// 	Adds a value uniquely to to a collection and returns a value whether the value was added or not.
        /// </summary>
        /// <typeparam name="T">The type of item in the collection.</typeparam>
        /// <param name="collection">The collection to search and update.</param>
        /// <param name="value">The value to add when it is not already present.</param>
        /// <returns>Indicates whether the value was added or not</returns>
        /// <example>
        /// 	<code>
        /// 		list.AddIfNotContains(1); // returns true;
        /// 		list.AddIfNotContains(1); // returns false the second time;
        /// 	</code>
        /// </example>
        public static bool AddIfNotContains<T>(this ICollection<T> collection, T value)
        {
            var alreadyHas = collection.Contains(value);
            if (!alreadyHas)
            {
                collection.Add(value);
            }
            return alreadyHas;
        }
    }
}
