using System.Collections.Generic;

namespace DRIT.Mail.Pst.Shared.Collections
{
    /// <summary>
    /// Represents the IDictionaryExtensions class.
    /// </summary>
    internal static class IDictionaryExtensions
    {
        /// <summary>
        /// The AddIfNotContains<TKey, TValue> method.
        /// </summary>
        public static void AddIfNotContains<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue value)
        {
            if (!dictionary.ContainsKey(key))
                dictionary.Add(key, value);
        }
    }
}
