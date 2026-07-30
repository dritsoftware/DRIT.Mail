using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Linq
{
    /// <summary>
    /// Represents the IEnumeratorExtensions class.
    /// </summary>
    internal static class IEnumeratorExtensions
    {
        /// <summary>
        /// The ToArray<T> method.
        /// </summary>
        public static T[] ToArray<T>(this IEnumerator<T> enumerator)
        {
            return enumerator.ToIEnumerable().ToArray();
        }

        /// <summary>
        /// The ToIEnumerable<T> method.
        /// </summary>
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
