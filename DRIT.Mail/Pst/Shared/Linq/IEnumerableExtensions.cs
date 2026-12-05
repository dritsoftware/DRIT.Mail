using System;
using System.Collections.Generic;

namespace DRIT.Mail.Pst.Shared.Linq
{
    /// <summary>
    /// Provides ienumerable extensions functionality.
    /// </summary>
    internal static class IEnumerableExtensions
    {
        /// <summary>
        /// The ForEach&lt;T&gt; method.
        /// </summary>
        /// <param name="enumeration">Specifies the enumeration value.</param>
        /// <param name="action">Specifies the action value.</param>
        public static void ForEach<T>(this IEnumerable<T> enumeration, Action<T> action)
        {
            foreach (var item in enumeration)
                action(item);
        }

        /// <summary>
        /// The GroupEveryShrinkLast&lt;T&gt; method.
        /// </summary>
        /// <param name="enumeration">Specifies the enumeration value.</param>
        /// <param name="count">The count value.</param>
        public static IEnumerable<IEnumerable<T>> GroupEveryShrinkLast<T>(this IEnumerable<T> enumeration, int count)
        {
            if (enumeration == null) throw new ArgumentNullException(nameof(enumeration));

            if (count <= 0)
            {
                throw new ArgumentOutOfRangeException("count");
            }

            int current = 0;
            var split = new List<T>();

            foreach (var item in enumeration)
            {
                split.Add(item);
                current++;

                if (current == count)
                {
                    yield return split.ToArray();
                    current = 0;
                    split = new List<T>();
                }
            }

            if (current != 0)
            {
                yield return split.ToArray();
            }
        }

        /// <summary>
        /// The GroupEveryShrinkLastAsArrays&lt;T&gt; method.
        /// </summary>
        /// <param name="enumeration">Specifies the enumeration value.</param>
        /// <param name="count">The count value.</param>
        public static IEnumerable<T[]> GroupEveryShrinkLastAsArrays<T>(this IEnumerable<T> enumeration, int count)
        {
            if (enumeration == null)
            {
                throw new ArgumentNullException("enumeration");
            }

            if (count <= 0)
            {
                throw new ArgumentOutOfRangeException("count");
            }

            int current = 0;
            var split = new List<T>();

            foreach (var item in enumeration)
            {
                split.Add(item);
                current++;

                if (current == count)
                {
                    yield return split.ToArray();
                    current = 0;
                    split = new List<T>();
                }
            }

            if (current != 0)
            {
                yield return split.ToArray();
            }
        }
        /// <summary>
        /// Checks whether the source is in a list.
        /// </summary>
        /// <typeparam name="T">The type of node being traversed by the query.</typeparam>
        /// <param name="source">The item to check.</param>
        /// <param name="values">The values to check against.</param>
        /// <returns>true if the item is in the list; otherwise, false.</returns>
        public static bool In<T>(this T source, params T[] values) where T : IEquatable<T>
        {
            if (values == null) throw new ArgumentNullException(nameof(values));

            return In(source, ((IEnumerable<T>)values));
        }

        /// <summary>
        /// Checks whether the source is in a subquery.
        /// </summary>
        /// <typeparam name="T">The type of node being traversed by the query.</typeparam>
        /// <param name="source">The item to check.</param>
        /// <param name="values">The resultset from the subquery to check against.</param>
        /// <returns>true if the item is in the subquery's result; otherwise, false.</returns>
        public static bool In<T>(this T source, IEnumerable<T> values) where T : IEquatable<T>
        {
            if (values == null) throw new ArgumentNullException(nameof(values));

            foreach (T listValue in values)
            {
                if ((default(T).Equals(source) && default(T).Equals(listValue)) ||
                    (!default(T).Equals(source) && source.Equals(listValue)))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
