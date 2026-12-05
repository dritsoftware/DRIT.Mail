using System;
using System.Collections.Generic;
using System.Globalization;
using DRIT.Mail.Msg.Office.Compound;

namespace DRIT.Mail.Msg
{
    /// <summary>
    ///     The numbered object storages of a message (the attachments, named <c>__attach_version1.0_#00000000</c> and so on, and
    ///     the recipients, named <c>__recip_version1.0_#00000000</c>) and the objects that they hold, in the order of their numbers.
    /// </summary>
    /// <remarks>
    ///     The number of an object is the number in its name. A number that is given up stays free (the numbers need not be
    ///     one after the other, MS-OXMSG 2.4.1: the header has the next number), a new object gets a number that has not been
    ///     used. To put an object between two others, the numbers of the ones after it are made higher by renaming their
    ///     storages when there is no free number between them.
    /// </remarks>
    internal sealed class MsgObjectStorageSet<TItem> where TItem : class
    {
        /// <summary>The most objects of one kind that a message can have (MS-OXMSG 2.2.2, 2.2.1).</summary>
        internal const int MaximumCount = 2048;

        private readonly string _prefix;
        private readonly string _kind;
        private readonly ICompoundStorage _root;
        private readonly Func<ICompoundStorage, KeyValuePair<MsgCompoundDocumentEntry, TItem>> _load;
        private readonly Func<ICompoundStorage, TItem, KeyValuePair<MsgCompoundDocumentEntry, TItem>> _create;

        private readonly List<MsgCompoundDocumentEntry> _entries = new List<MsgCompoundDocumentEntry>();
        private readonly List<TItem> _items = new List<TItem>();
        private readonly List<int> _numbers = new List<int>();
        private int _nextNumber;

        /// <param name="prefix">The prefix of the names of the storages.</param>
        /// <param name="kind">What the objects are (for the messages of errors).</param>
        /// <param name="root">The storage that has them.</param>
        /// <param name="minimumNextNumber">The next number that the file has, if it is higher than the one that follows the highest.</param>
        /// <param name="load">Makes the object of a storage that is in the file.</param>
        /// <param name="create">Makes a new storage with a copy of an object.</param>
        internal MsgObjectStorageSet(
            string prefix,
            string kind,
            ICompoundStorage root,
            int minimumNextNumber,
            Func<ICompoundStorage, KeyValuePair<MsgCompoundDocumentEntry, TItem>> load,
            Func<ICompoundStorage, TItem, KeyValuePair<MsgCompoundDocumentEntry, TItem>> create)
        {
            this._prefix = prefix;
            this._kind = kind;
            this._root = root;
            this._load = load;
            this._create = create;

            var found = new List<int>();
            foreach (var storageName in root.GetStorageNames())
            {
                int number;
                if (TryParseNumber(storageName, prefix, out number))
                {
                    found.Add(number);
                }
            }

            found.Sort();
            foreach (int number in found)
            {
                var storage = root.GetStorage(this.NameOf(number))
                    ?? throw new DRIT.Mail.Msg.Office.Compound.Core.CompoundException(
                        DRIT.Mail.Msg.Office.Compound.Core.CompoundErrorCode.InvalidDirectoryTree,
                        "The storage " + this.NameOf(number) + " is in the list of the entries but cannot be found: the tree of the entries of the file is damaged.");
                var pair = load(storage);
                this._numbers.Add(number);
                this._entries.Add(pair.Key);
                this._items.Add(pair.Value);
            }

            this._nextNumber = Math.Max(found.Count == 0 ? 0 : found[found.Count - 1] + 1, minimumNextNumber);
        }

        internal List<MsgCompoundDocumentEntry> Entries
        {
            get { return this._entries; }
        }

        internal int Count
        {
            get { return this._items.Count; }
        }

        /// <summary>The number that the next object gets (the number for the header of the property stream).</summary>
        internal int NextNumber
        {
            get { return this._nextNumber; }
        }

        internal TItem this[int index]
        {
            get { return this._items[index]; }
        }

        internal IEnumerator<TItem> GetEnumerator()
        {
            return this._items.GetEnumerator();
        }

        internal bool Contains(TItem item)
        {
            return this._items.Contains(item);
        }

        internal int IndexOf(TItem item)
        {
            return this._items.IndexOf(item);
        }

        internal void CopyTo(TItem[] array, int arrayIndex)
        {
            this._items.CopyTo(array, arrayIndex);
        }

        internal void Add(TItem item)
        {
            this.AddWithNumber(this._items.Count, this.TakeNextNumber(), item);
        }

        internal void Insert(int index, TItem item)
        {
            if (index < 0 || index > this._items.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            if (index == this._items.Count)
            {
                this.Add(item);
                return;
            }

            this.CheckCount();

            // A number between the one before and the one after; if there is none, the ones from here on are made higher.
            int number = index == 0 ? 0 : this._numbers[index - 1] + 1;
            if (number >= this._numbers[index])
            {
                if (this._numbers[this._items.Count - 1] == int.MaxValue)
                {
                    throw new InvalidOperationException("There is no number left for another " + this._kind + ".");
                }

                for (int i = this._items.Count - 1; i >= index; i--)
                {
                    this._root.RenameChild(this.NameOf(this._numbers[i]), this.NameOf(this._numbers[i] + 1));
                    this._numbers[i]++;
                }

                this._nextNumber = Math.Max(this._nextNumber, this._numbers[this._items.Count - 1] + 1);
            }

            this.AddWithNumber(index, number, item);
        }

        internal void RemoveAt(int index)
        {
            if (index < 0 || index >= this._items.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            this._root.RemoveStorage(this.NameOf(this._numbers[index]));
            this._items.RemoveAt(index);
            this._entries.RemoveAt(index);
            this._numbers.RemoveAt(index);
        }

        internal void Clear()
        {
            while (this._items.Count > 0)
            {
                this.RemoveAt(this._items.Count - 1);
            }
        }

        /// <summary>Replaces the object at a place: the new one has the number of the old one.</summary>
        internal void Set(int index, TItem item)
        {
            if (index < 0 || index >= this._items.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            int number = this._numbers[index];
            this.RemoveAt(index);
            this.AddWithNumber(index, number, item);
        }

        private int TakeNextNumber()
        {
            if (this._nextNumber == int.MaxValue)
            {
                throw new InvalidOperationException("There is no number left for another " + this._kind + ".");
            }

            return this._nextNumber++;
        }

        private void CheckCount()
        {
            if (this._items.Count >= MaximumCount)
            {
                throw new InvalidOperationException("A message can have " + MaximumCount + " " + this._kind + "s at most.");
            }
        }

        private void AddWithNumber(int index, int number, TItem item)
        {
            this.CheckCount();

            var storage = this._root.CreateStorage(this.NameOf(number));
            var pair = this._create(storage, item);
            this._entries.Insert(index, pair.Key);
            this._items.Insert(index, pair.Value);
            this._numbers.Insert(index, number);
            if (number >= this._nextNumber)
            {
                this._nextNumber = number + 1;
            }
        }

        private string NameOf(int number)
        {
            return this._prefix + number.ToString("X8", CultureInfo.InvariantCulture);
        }

        private static bool TryParseNumber(string storageName, string prefix, out int number)
        {
            number = 0;
            if (storageName.Length != prefix.Length + 8 || !storageName.StartsWith(prefix, StringComparison.Ordinal))
            {
                return false;
            }

            return int.TryParse(storageName.Substring(prefix.Length), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out number)
                   && number >= 0;
        }
    }
}
