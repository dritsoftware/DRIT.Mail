using System;
using System.Collections.Generic;

namespace DRIT.Mail.Msg
{
    using System.Collections;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    ///     Represents a list of recipients in a MSG messages
    /// </summary>
    /// <remarks>
    ///     The corresponding recipient object storage entries and Recipient objects are stored in lists, where items have the same index.
    ///     <para>
    ///         The Recipient object storage representing the first Recipient object is named "__recip_version1.0_#00000000". 
    ///         The storage representing the second is named "__recip_version1.0_#00000001" and so on. The digit suffix is in hexadecimal. For example, the storage name for the eleventh Recipient object is "__recip_version1.0_#0000000A".
    ///     </para>
    ///     <para>
    ///         A .msg file can have a maximum of 2048 Recipient object storages.
    ///     </para>
    ///     <para>
    ///         MS-OXMSG 2.2.1 Recipient Object Storage
    ///     </para>
    /// </remarks>
    public class MsgRecipientList : IList<IMapiRecipient>
    {

        /// <summary>
        /// The _msgFile method.
        /// </summary>
        protected MsgFile _msgFile;

        /// <summary>
        /// The _compoundFile method.
        /// </summary>
        internal ICompoundFile _compoundFile;

        /// <summary>
        /// The _storage method.
        /// </summary>
        internal ICompoundStorage _storage;

        /// <summary>
        /// Initializes a new instance of the <see cref="MsgRecipientList"/> class.
        /// </summary>
        internal MsgRecipientList(MsgFile msgFile, ICompoundFile compoundFile, ICompoundStorage storage)
        {
            this._msgFile = msgFile;
            this._compoundFile = compoundFile;
            this._storage = storage;
            this._recipientDocumentEntries = new List<MsgCompoundDocumentEntry>();
            this._recipients = new List<IMapiRecipient>();
            this.Initialize();
        }

        private List<MsgCompoundDocumentEntry> _recipientDocumentEntries;

        private List<IMapiRecipient> _recipients;

        /// <summary>
        ///     Enumerates and stores all recipient object storages.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         MS-OXMSG 2.2.1 Recipient Object Storage
        ///     </para>
        /// </remarks>
        private void Initialize()
        {
            foreach (var storageName in this._storage.GetStorageNames())
            {
                if (storageName.StartsWith(MsgConstants.RecipientStoragePrefix))
                {
                    var recipientEntry = this.GetRecipientEntry(this._storage.GetStorage(storageName));
                    var recipient = new MapiRecipient(recipientEntry);
                    this.RecipientDocumentEntries.Add(recipientEntry);
                    this._recipients.Add(recipient);
                }
            }
        }

        internal static string BuildRecipientEntryName(int index)
        {
            return string.Format("__recip_version1.0_#{0}", index.ToString("X8"));
        }
        /// <summary>
        ///     Loads the attachment data out of the specified storage.
        /// </summary>
        /// <param name="storage">The attachment storage.</param>
        /// <remarks>
        ///     If attachment is a embeded MSG handle differently than an normal attachment
        /// </remarks>
        private MsgCompoundDocumentEntry GetRecipientEntry(ICompoundStorage compoundStorage)
        {
            var recipientEntry = new MsgCompoundDocumentEntry(this._msgFile,this._compoundFile, compoundStorage, new AttachmentAndRecipientPropertyStream());
            recipientEntry.Load();
            return recipientEntry;
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerator<IMapiRecipient> GetEnumerator()
        {
            return this._recipients.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        /// <summary>
        /// Adds the specified item.
        /// </summary>
        public void Add(IMapiRecipient item)
        {
            var entryName = BuildRecipientEntryName(this.Count);
            var entry = this._storage.CreateStorage(entryName);

            var recipientEntry = new MsgCompoundDocumentEntry(this._msgFile, this._compoundFile, entry, new AttachmentAndRecipientPropertyStream());

            var recipient = new MapiRecipient(recipientEntry);
            recipient.From(item);

            this._recipientDocumentEntries.Add(recipientEntry);
            this._recipients.Add(recipient);
        }

        /// <summary>
        /// The Clear method.
        /// </summary>
        public void Clear()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The Contains method.
        /// </summary>
        public bool Contains(IMapiRecipient item)
        {
            return this._recipients.Contains(item);
        }

        /// <summary>
        /// The CopyTo method.
        /// </summary>
        public void CopyTo(IMapiRecipient[] array, int arrayIndex)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        public bool Remove(IMapiRecipient item)
        {
            int indexof = this._recipients.IndexOf(item);
            this.RemoveAt(indexof);
            return true;
        }

        /// <summary>
        /// The Count method.
        /// </summary>
        public int Count
        {
            get
            {
                return this._recipients.Count;
            }
        }

        /// <summary>
        /// The IsReadOnly method.
        /// </summary>
        public bool IsReadOnly
        {
            get
            {
                return false;
            }
        }

        /// <summary>
        /// The RecipientDocumentEntries method.
        /// </summary>
        internal List<MsgCompoundDocumentEntry> RecipientDocumentEntries
        {
            get
            {
                return this._recipientDocumentEntries;
            }
        }

        /// <summary>
        /// The IndexOf method.
        /// </summary>
        public int IndexOf(IMapiRecipient item)
        {
            return this._recipients.IndexOf(item);
        }

        /// <summary>
        /// The Insert method.
        /// </summary>
        public void Insert(int index, IMapiRecipient item)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        public void RemoveAt(int index)
        {
            this._compoundFile.GetRootStorage().RemoveStorage(this.RecipientDocumentEntries[index].Storage.Name);
            this._recipients.RemoveAt(index);
            this.RecipientDocumentEntries.RemoveAt(index);
        }

        /// <summary>
        /// The this[int] method.
        /// </summary>
        public IMapiRecipient this[int index]
        {
            get
            {
                return this._recipients[index];
            }

            set
            {
                this._recipients[index] = value;
            }
        }
    }
}
