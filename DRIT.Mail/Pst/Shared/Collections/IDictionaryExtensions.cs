using System.Collections.Generic;

namespace DRIT.Mail.Pst.Shared.Collections
{
    /// <summary>
    /// Provides idictionary extensions functionality.
    /// </summary>
    internal static class IDictionaryExtensions
    {
        /// <summary>
        /// The AddIfNotContains&lt;TKey, TValue&gt; method.
        /// </summary>
        /// <param name="dictionary">Specifies the dictionary value.</param>
        /// <param name="key">The key value used for the lookup.</param>
        /// <param name="value">The value to process.</param>
        public static void AddIfNotContains<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue value)
        {
            if (!dictionary.ContainsKey(key))
                dictionary.Add(key, value);
        }
    }
}
