using System;
using System.Collections.Generic;

namespace DRIT.Mail.Msg.Office.Compound.Read
{
    /// <summary>
    /// Compares directory entry names using the MS-CFB case-insensitive
    /// uppercase comparison rules (red-black tree ordering).
    /// 
    /// Rules per spec:
    /// 1. Shorter name is less than longer name.
    /// 2. For same length, compare each UTF-16 code point after converting
    ///    to uppercase via Unicode simple case folding.
    /// 3. Names must be unique within a storage (case-insensitively).
    /// </summary>
    internal sealed class NameComparer : IComparer<string>, IEqualityComparer<string>
    {
        /// <summary>
        /// Singleton instance.
        /// </summary>
        internal static readonly NameComparer Instance = new NameComparer();

        /// <summary>
        /// Compares two directory entry names per MS-CFB red-black tree rules.
        /// Returns -1 if x &lt; y, 0 if x == y, 1 if x &gt; y.
        /// </summary>
        /// <param name="x">Specifies the x value.</param>
        /// <param name="y">Specifies the y value.</param>
        public int Compare(string? x, string? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            // Rule 1: Shorter name is less
            if (x.Length != y.Length)
                return x.Length.CompareTo(y.Length);

            // Rule 2: Compare code-point by code-point after uppercase conversion
            for (int i = 0; i < x.Length; i++)
            {
                char cx = ToUpperInvariant(x[i]);
                char cy = ToUpperInvariant(y[i]);

                if (cx != cy)
                    return cx.CompareTo(cy);
            }

            return 0;
        }

        /// <summary>
        /// Compares two directory entry names for equality (case-insensitive).
        /// </summary>
        /// <param name="x">Specifies the x value.</param>
        /// <param name="y">Specifies the y value.</param>
        internal static bool AreEqual(string? x, string? y)
        {
            return Instance.Compare(x, y) == 0;
        }

        /// <summary>
        /// Implements <see cref="IEqualityComparer{T}.Equals"/> using case-insensitive comparison.
        /// </summary>
        /// <param name="x">Specifies the x value.</param>
        /// <param name="y">Specifies the y value.</param>
        public bool Equals(string? x, string? y)
        {
            return Compare(x, y) == 0;
        }

        /// <summary>
        /// Implements <see cref="IEqualityComparer{T}.GetHashCode"/> using the uppercase
        /// representation to match the case-insensitive comparison.
        /// </summary>
        /// <param name="obj">Specifies the obj value.</param>
        public int GetHashCode(string obj)
        {
            if (obj == null) return 0;
            // Use the uppercase string's hash code for case-insensitive matching
            return ToUpperInvariantString(obj).GetHashCode();
        }

        private static string ToUpperInvariantString(string s)
        {
            char[] chars = new char[s.Length];
            for (int i = 0; i < s.Length; i++)
                chars[i] = ToUpperInvariant(s[i]);
            return new string(chars);
        }

        /// <summary>
        /// Converts a UTF-16 code point to uppercase using invariant culture.
        /// This implements the Unicode simple case folding required by MS-CFB.
        /// </summary>
        /// <param name="c">Specifies the c value.</param>
        private static char ToUpperInvariant(char c)
        {
            if (c >= 'a' && c <= 'z')
                return (char)(c - 0x20);

            return char.ToUpperInvariant(c);
        }
    }
}
