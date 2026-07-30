using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Extensions
{
    /// <summary>
    /// Represents the ArrayExtensions class.
    /// </summary>
    internal static class ArrayExtensions
    {
        /// <summary>
        /// The Create<T> method.
        /// </summary>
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
        /// The Merge<T> method.
        /// </summary>
        public static T[] Merge<T>(this T[] array1, T[] array2)
        {
            T[] newArray = new T[array1.Length + array2.Length];
            Array.Copy(array1, newArray, array1.Length);
            Array.Copy(array2, 0, newArray, array1.Length, array2.Length);
            return newArray;
        }
    }
}
