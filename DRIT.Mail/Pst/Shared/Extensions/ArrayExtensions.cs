using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Extensions
{
    /// <summary>
    /// Provides array extensions functionality.
    /// </summary>
    internal static class ArrayExtensions
    {
        /// <summary>
        /// The Create&lt;T&gt; method.
        /// </summary>
        /// <param name="length">The length value.</param>
        /// <param name="value">The value to process.</param>
        public static T[] Create<T>(int length, T value)
        {
            T[] result = new T[length];

            for (int i = 0; i < length; i++)
            {
                result[i] = value;
            }
            return result;
        }
       
        /// <summary>
        /// The Merge&lt;T&gt; method.
        /// </summary>
        /// <param name="array1">Specifies the array1 value.</param>
        /// <param name="array2">Specifies the array2 value.</param>
        public static T[] Merge<T>(this T[] array1, T[] array2)
        {
            T[] newArray = new T[array1.Length + array2.Length];
            Array.Copy(array1, newArray, array1.Length);
            Array.Copy(array2, 0, newArray, array1.Length, array2.Length);
            return newArray;
        }
    }
}
