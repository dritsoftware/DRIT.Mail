using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Collections
{
    /// <summary>
    /// Represents the Map&lt;T1, T2&gt; class.
    /// </summary>
    /// <typeparam name="T1">The T1 type parameter.</typeparam>
    /// <typeparam name="T2">The T2 type parameter.</typeparam>
    internal class Map<T1, T2>
    {
        private Dictionary<T1, T2> _forward = new Dictionary<T1, T2>();

        private Dictionary<T2, T1> _reverse = new Dictionary<T2, T1>();

        /// <summary>
        /// Processes the map data.
        /// </summary>
        public Map()
        {
            this.Forward = new ReadOnlyMapDictionaryAdapter<T1, T2>(this._forward);
            this.Reverse = new ReadOnlyMapDictionaryAdapter<T2, T1>(this._reverse);
        }

        /// <summary>
        /// Processes the map data.
        /// </summary>
        /// <param name="keyValuePairs">The key value pairs used by the operation.</param>
        public Map(List<KeyValuePair<T1, T2>> keyValuePairs) : this()
        {
            foreach (var keyValuePair in keyValuePairs)
            {
                if (!this.Forward.ContainsKey(keyValuePair.Key))
                {
                    this.Add(keyValuePair.Key, keyValuePair.Value);
                }
            }
        }

        /// <summary>
        /// Represents the Map&lt;T1, T2&gt; class.
        /// </summary>
/// <typeparam name="T3">The T3 type parameter.</typeparam>
/// <typeparam name="T4">The T4 type parameter.</typeparam>
        internal class ReadOnlyMapDictionaryAdapter<T3, T4>
        {
            private readonly Dictionary<T3, T4> _dictionary;

            /// <summary>
            /// The ReadOnlyMapDictionaryAdapter&lt;T3, T4&gt; method.
            /// </summary>
            /// <param name="dictionary">Specifies the dictionary value.</param>
            public ReadOnlyMapDictionaryAdapter(Dictionary<T3, T4> dictionary)
            {
                this._dictionary = dictionary;
            }

            /// <summary>
            /// The ReadOnlyMapDictionaryAdapter&lt;T3, T4&gt; method.
            /// </summary>
            public T4 this[T3 index]
            {
                get { return this._dictionary[index]; }
                set { this._dictionary[index] = value; }
            }

            /// <summary>
            /// The ReadOnlyMapDictionaryAdapter&lt;T3, T4&gt; method.
            /// </summary>
            /// <param name="key">The key value used for the lookup.</param>
            public bool ContainsKey(T3 key)
            {
                return this._dictionary.ContainsKey(key);
            }

            /// <summary>
            /// The ReadOnlyMapDictionaryAdapter&lt;T3, T4&gt; method.
            /// </summary>
            public Dictionary<T3, T4>.KeyCollection Keys
            {
                get { return this._dictionary.Keys; }
            }

            /// <summary>
            /// The ReadOnlyMapDictionaryAdapter&lt;T3, T4&gt; method.
            /// </summary>
            public Dictionary<T3, T4>.ValueCollection Values
            {
                get { return this._dictionary.Values; }
            }
        }

        /// <summary>
        /// Adds the specified item.
        /// </summary>
        /// <param name="t1">Specifies the t1 value.</param>
        /// <param name="t2">Specifies the t2 value.</param>
        public void Add(T1 t1, T2 t2)
        {
            // Both sides are checked first, so a failing call leaves the map as it was.
            if (this._forward.ContainsKey(t1))
            {
                throw new ArgumentException("An item with the same key has already been added.", "t1");
            }

            if (this._reverse.ContainsKey(t2))
            {
                throw new ArgumentException("An item with the same value has already been added.", "t2");
            }

            this._forward.Add(t1, t2);
            this._reverse.Add(t2, t1);
        }

        /// <summary>
        /// Adds the pair unless the key or the value is already in the map.
        /// </summary>
        /// <param name="t1">Specifies the t1 value.</param>
        /// <param name="t2">Specifies the t2 value.</param>
        /// <returns><c>true</c> if the pair was added.</returns>
        public bool TryAdd(T1 t1, T2 t2)
        {
            if (this._forward.ContainsKey(t1) || this._reverse.ContainsKey(t2))
            {
                return false;
            }

            this._forward.Add(t1, t2);
            this._reverse.Add(t2, t1);
            return true;
        }

        /// <summary>
        /// Processes the clear data.
        /// </summary>
        public void Clear()
        {
            this._forward.Clear();
            this._reverse.Clear();
        }

        /// <summary>
        /// Gets or sets the count value.
        /// </summary>
        public int Count
        {
            get { return this._forward.Count; }
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        /// <param name="t1">Specifies the t1 value.</param>
        public void RemoveByForwardKey(T1 t1)
        {
            this._reverse.Remove(this._forward[t1]);
            this._forward.Remove(t1);
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        /// <param name="t2">Specifies the t2 value.</param>
        public void RemoveByReverseKey(T2 t2)
        {
            this._forward.Remove(this._reverse[t2]);
            this._reverse.Remove(t2);
        }

        /// <summary>
        /// Gets or sets the forward value.
        /// </summary>
        public ReadOnlyMapDictionaryAdapter<T1, T2> Forward { get; private set; }

        /// <summary>
        /// Gets or sets the reverse value.
        /// </summary>
        public ReadOnlyMapDictionaryAdapter<T2, T1> Reverse { get; private set; }
    }
}
