using System;
using System.Collections.Generic;
using System.Text;

namespace DRIT.Mail.Msg
{
    using System.Collections;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    ///     Represents a list of recipients in a MSG message.
    /// </summary>
    /// <remarks>
    ///     The Recipient object storage representing the first Recipient object is named "__recip_version1.0_#00000000"; the
    ///     digit suffix is in hexadecimal. A .msg file can have a maximum of 2048 Recipient object storages (MS-OXMSG 2.2.1).
    ///     <para>
    ///         The list is a complete <see cref="IList{T}"/>: items can be added, inserted, replaced and removed, and the list
    ///         can be copied (so LINQ works on it).
    ///     </para>
    /// </remarks>
    public class MsgRecipientList : IList<IMapiRecipient>
    {
        /// <summary>
        /// Stores the msg file value used by this type.
        /// </summary>
        protected MsgFile _msgFile;

        /// <summary>
        /// Stores the compound file value used by this type.
        /// </summary>
        internal ICompoundFile _compoundFile;

        /// <summary>
        /// Stores the storage value used by this type.
        /// </summary>
        internal ICompoundStorage _storage;

        private readonly MsgObjectStorageSet<IMapiRecipient> _set;

        internal MsgRecipientList(MsgFile msgFile, ICompoundFile compoundFile, ICompoundStorage storage)
        {
            this._msgFile = msgFile;
            this._compoundFile = compoundFile;
            this._storage = storage;
            this._set = new MsgObjectStorageSet<IMapiRecipient>(
                MsgConstants.RecipientStoragePrefix,
                "recipient",
                storage,
                msgFile.RootEntry.GetNextObjectNumbers().Key,
                this.LoadRecipient,
                this.CreateRecipient);
        }

        internal static string BuildRecipientEntryName(int index)
        {
            return string.Format("__recip_version1.0_#{0}", index.ToString("X8"));
        }

        private KeyValuePair<MsgCompoundDocumentEntry, IMapiRecipient> LoadRecipient(ICompoundStorage storage)
        {
            var recipientEntry = new MsgCompoundDocumentEntry(this._msgFile, this._compoundFile, storage, new AttachmentAndRecipientPropertyStream());
            recipientEntry.Load();
            return new KeyValuePair<MsgCompoundDocumentEntry, IMapiRecipient>(recipientEntry, new MapiRecipient(recipientEntry));
        }

        private KeyValuePair<MsgCompoundDocumentEntry, IMapiRecipient> CreateRecipient(ICompoundStorage storage, IMapiRecipient item)
        {
            var recipientEntry = new MsgCompoundDocumentEntry(this._msgFile, this._compoundFile, storage, new AttachmentAndRecipientPropertyStream());
            var recipient = new MapiRecipient(recipientEntry);
            recipient.From(item);
            return new KeyValuePair<MsgCompoundDocumentEntry, IMapiRecipient>(recipientEntry, recipient);
        }

        /// <summary>
        /// Gets the enumerator.
        /// </summary>
        public IEnumerator<IMapiRecipient> GetEnumerator()
        {
            return this._set.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        /// <summary>
        /// Adds a copy of the recipient.
        /// </summary>
        /// <param name="item">The recipient.</param>
        /// <exception cref="InvalidOperationException">The message has 2048 recipients.</exception>
        public void Add(IMapiRecipient item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            this._set.Add(item);
        }

        /// <summary>
        /// Removes all the recipients.
        /// </summary>
        public void Clear()
        {
            this._set.Clear();
        }

        /// <summary>
        /// Processes the contains data.
        /// </summary>
        /// <param name="item">The item to process.</param>
        public bool Contains(IMapiRecipient item)
        {
            return this._set.Contains(item);
        }

        /// <summary>
        /// Copies the recipients to an array.
        /// </summary>
        /// <param name="array">The array.</param>
        /// <param name="arrayIndex">The index in the array that the first recipient goes to.</param>
        public void CopyTo(IMapiRecipient[] array, int arrayIndex)
        {
            if (array == null)
            {
                throw new ArgumentNullException(nameof(array));
            }

            if (arrayIndex < 0 || arrayIndex > array.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(arrayIndex));
            }

            if (array.Length - arrayIndex < this.Count)
            {
                throw new ArgumentException("The array is too small for the recipients.", nameof(array));
            }

            this._set.CopyTo(array, arrayIndex);
        }

        /// <summary>
        /// Removes the recipient.
        /// </summary>
        /// <param name="item">The recipient.</param>
        /// <returns><see langword="false"/> when the list does not have the item.</returns>
        public bool Remove(IMapiRecipient item)
        {
            int index = this._set.IndexOf(item);
            if (index < 0)
            {
                return false;
            }

            this._set.RemoveAt(index);
            return true;
        }

        /// <summary>
        /// Gets the number of recipients.
        /// </summary>
        public int Count
        {
            get
            {
                return this._set.Count;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this object is read only.
        /// </summary>
        public bool IsReadOnly
        {
            get
            {
                return false;
            }
        }

        internal List<MsgCompoundDocumentEntry> RecipientDocumentEntries
        {
            get
            {
                return this._set.Entries;
            }
        }

        /// <summary>
        ///     The number that the next recipient gets (for the header of the property stream).
        /// </summary>
        internal int NextNumber
        {
            get
            {
                return this._set.NextNumber;
            }
        }

        /// <summary>
        /// Gets the index of a recipient.
        /// </summary>
        /// <param name="item">The recipient.</param>
        public int IndexOf(IMapiRecipient item)
        {
            return this._set.IndexOf(item);
        }

        /// <summary>
        /// Inserts a copy of a recipient at a place.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="item">The recipient.</param>
        public void Insert(int index, IMapiRecipient item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            this._set.Insert(index, item);
        }

        /// <summary>
        /// Removes the recipient at an index.
        /// </summary>
        /// <param name="index">The index.</param>
        public void RemoveAt(int index)
        {
            this._set.RemoveAt(index);
        }

        /// <summary>
        /// Gets a recipient; setting replaces it with a copy of the item.
        /// </summary>
        public IMapiRecipient this[int index]
        {
            get
            {
                return this._set[index];
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                this._set.Set(index, value);
            }
        }
    }
}
