using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Collections
{
    /// <summary>
    /// Provides array extensions functionality.
    /// </summary>
    internal static class ArrayExtensions
    {
        /// <summary>
        ///     Returns a block of items from an array
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="index"></param>
        /// <param name="length"></param>
        /// <param name="this">Specifies the this value.</param>
        /// <returns></returns>
        public static T[] BlockCopy<T>(this T[] @this, int index, int length)
        {
            return BlockCopy(@this, index, length, false);
        }

        /// <summary>
        ///     Returns a block of items from an array
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="index"></param>
        /// <param name="length"></param>
        /// <param name="padToLength"></param>
/// <param name="this">Specifies the this value.</param>
        /// <returns></returns>
        public static T[] BlockCopy<T>(this T[] @this, int index, int length, bool padToLength)
        {
            int n = length;
            T[] b = null;

            if (@this.Length < index + length)
            {
                n = @this.Length - index;
                if (padToLength)
                {
                    b = new T[length];
                }
            }

            if (b == null)
            {
                b = new T[n];
            }
            Array.Copy(@this, index, b, 0, n);
            return b;
        }

        /// <summary>
        ///     Joins two arrays into one.
        /// </summary>
        /// <typeparam name="T">Type of Array</typeparam>
        /// <param name="combineWith">Base array in which arrayToCombine will add.</param>
        /// <param name="arrayToCombine">Array to combine with Base array.</param>
        /// <returns></returns>
        /// <example>
        ///     <code>
        /// 		int[] arrayOne = new[] { 1, 2, 3, 4 };
        /// 		int[] arrayTwo = new[] { 5, 6, 7, 8 };
        /// 		Array joinedArray = arrayOne.Join&lt;int&gt;(arrayTwo);
        /// 	</code>
        /// </example>
        public static T[] Join<T>(this T[] combineWith, T[] arrayToCombine)
        {
            if (combineWith != default(T[]) && arrayToCombine != default(T[]))
            {
                int initialSize = combineWith.Length;
                Array.Resize(ref combineWith, initialSize + arrayToCombine.Length);
                Array.Copy(
                    arrayToCombine, arrayToCombine.GetLowerBound(0), combineWith, initialSize, arrayToCombine.Length);
            }
            return combineWith;
        }
    }
}
