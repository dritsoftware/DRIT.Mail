using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Collections
{
    /// <summary>
    /// Represents the Map<T1, T2> class.
    /// </summary>
    internal class Map<T1, T2>
    {
        private Dictionary<T1, T2> _forward = new Dictionary<T1, T2>();

        private Dictionary<T2, T1> _reverse = new Dictionary<T2, T1>();

        /// <summary>
        /// The Map method.
        /// </summary>
        public Map()
        {
            this.Forward = new ReadOnlyMapDictionaryAdapter<T1, T2>(this._forward);
            this.Reverse = new ReadOnlyMapDictionaryAdapter<T2, T1>(this._reverse);
        }

        /// <summary>
        /// The Map method.
        /// </summary>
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
        /// Represents the Map<T1, T2> class.
        /// </summary>
        internal class ReadOnlyMapDictionaryAdapter<T3, T4>
        {
            private readonly Dictionary<T3, T4> _dictionary;

            /// <summary>
            /// The ReadOnlyMapDictionaryAdapter<T3, T4> method.
            /// </summary>
            public ReadOnlyMapDictionaryAdapter(Dictionary<T3, T4> dictionary)
            {
                this._dictionary = dictionary;
            }

            /// <summary>
            /// The ReadOnlyMapDictionaryAdapter<T3, T4> method.
            /// </summary>
            public T4 this[T3 index]
            {
                get { return this._dictionary[index]; }
                set { this._dictionary[index] = value; }
            }

            /// <summary>
            /// The ReadOnlyMapDictionaryAdapter<T3, T4> method.
            /// </summary>
            public bool ContainsKey(T3 key)
            {
                return this._dictionary.ContainsKey(key);
            }

            /// <summary>
            /// The ReadOnlyMapDictionaryAdapter<T3, T4> method.
            /// </summary>
            public Dictionary<T3, T4>.KeyCollection Keys
            {
                get { return this._dictionary.Keys; }
            }

            /// <summary>
            /// The ReadOnlyMapDictionaryAdapter<T3, T4> method.
            /// </summary>
            public Dictionary<T3, T4>.ValueCollection Values
            {
                get { return this._dictionary.Values; }
            }
        }

        /// <summary>
        /// Adds the specified item.
        /// </summary>
        public void Add(T1 t1, T2 t2)
        {
            this._forward.Add(t1, t2);
            this._reverse.Add(t2, t1);
        }

        /// <summary>
        /// The Clear method.
        /// </summary>
        public void Clear()
        {
            this._forward.Clear();
            this._reverse.Clear();
        }

        /// <summary>
        /// The Count method.
        /// </summary>
        public int Count
        {
            get { return this._forward.Count; }
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        public void RemoveByForwardKey(T1 t1)
        {
            this._reverse.Remove(this._forward[t1]);
            this._forward.Remove(t1);
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        public void RemoveByReverseKey(T2 t2)
        {
            this._forward.Remove(this._reverse[t2]);
            this._reverse.Remove(t2);
        }

        /// <summary>
        /// Gets or sets the Forward.
        /// </summary>
        public ReadOnlyMapDictionaryAdapter<T1, T2> Forward { get; private set; }

        /// <summary>
        /// Gets or sets the Reverse.
        /// </summary>
        public ReadOnlyMapDictionaryAdapter<T2, T1> Reverse { get; private set; }
    }
}
