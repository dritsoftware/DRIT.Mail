using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Linq
{
    /// <summary>
    /// Provides ienumerator extensions functionality.
    /// </summary>
    internal static class IEnumeratorExtensions
    {
        /// <summary>
        /// The ToArray&lt;T&gt; method.
        /// </summary>
        /// <param name="enumerator">Specifies the enumerator value.</param>
        public static T[] ToArray<T>(this IEnumerator<T> enumerator)
        {
            return enumerator.ToIEnumerable().ToArray();
        }

        /// <summary>
        /// The ToIEnumerable&lt;T&gt; method.
        /// </summary>
        /// <param name="enumerator">Specifies the enumerator value.</param>
        public static IEnumerable<T> ToIEnumerable<T>(this IEnumerator<T> enumerator)
        {
            while (enumerator.MoveNext())
            {
                yield return enumerator.Current;
            }
            yield break;
        }
    }
}
