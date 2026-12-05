using System;
using System.Collections.Generic;
using System.Text;

namespace DRIT.Mail.Msg
{
    using System.Collections;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    ///     Represents a list of attachments in a MSG message.
    /// </summary>
    /// <remarks>
    ///     The corresponding attachment object storage entries and Attachment objects are stored in lists, where items have the same index.
    ///     <para>
    ///         The Attachment object storage representing the first Attachment object is named "__attach_version1.0_#00000000".
    ///         The storage representing the second is named "__attach_version1.0_#00000001" and so on. The digit suffix is in hexadecimal. For example, the storage name for the eleventh Attachment object is "__attach_version1.0_#0000000A"
    ///     </para>
    ///     <para>
    ///         A .msg file can have a maximum of 2048 Attachment object storages.
    ///     </para>
    ///     <para>
    ///         2.2.2 Attachment Object Storage
    ///     </para>
    ///     <para>
    ///         The list is a complete <see cref="IList{T}"/>: items can be added, inserted, replaced and removed, and the
    ///         list can be copied (so LINQ works on it). A number that is given up is not used again by <c>Add</c>.
    ///     </para>
    /// </remarks>
    public class MsgAttachmentList :  IList<MapiAttachment>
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
        /// Stores the root storage value used by this type.
        /// </summary>
        internal ICompoundStorage _rootStorage;

        private readonly MsgObjectStorageSet<MapiAttachment> _set;

        /// <summary>
        /// Initializes a new instance of the <see cref="MsgAttachmentList"/> class.
        /// </summary>
        /// <param name="msgFile">The msg file used by the operation.</param>
        /// <param name="compoundFile">The compound file used by the operation.</param>
        /// <param name="rootStorage">The root storage used by the operation.</param>
        internal MsgAttachmentList(MsgFile msgFile, ICompoundFile compoundFile, ICompoundStorage rootStorage)
        {
            this._msgFile = msgFile;
            this._compoundFile = compoundFile;
            this._rootStorage = rootStorage;
            this._set = new MsgObjectStorageSet<MapiAttachment>(
                MsgConstants.AttachmentStoragePrefix,
                "attachment",
                rootStorage,
                msgFile.RootEntry.GetNextObjectNumbers().Value,
                this.LoadAttachment,
                this.CreateAttachment);
        }

        internal static string BuildAttachmentEntryName(int index)
        {
            return string.Format("__attach_version1.0_#{0}", index.ToString("X8"));
        }

        /// <summary>
        ///     Makes the attachment of a storage that is in the file.
        /// </summary>
        /// <remarks>
        ///     If attachment is a embeded MSG handle differently than an normal attachment
        /// </remarks>
        private KeyValuePair<MsgCompoundDocumentEntry, MapiAttachment> LoadAttachment(ICompoundStorage storage)
        {
            var attachmentEntry = new MsgCompoundDocumentEntry(this._msgFile, this._compoundFile, storage, new AttachmentAndRecipientPropertyStream());
            attachmentEntry.Load();

            var attachment = new MapiAttachment(attachmentEntry);
            if (attachment.IsEmbeddedMessage)
            {
                var embeddedStorage = storage.GetStorage(MsgConstants.EmbeddedMessageStorageName)
                    ?? throw new DRIT.Mail.Msg.Office.Compound.Core.CompoundException(
                        DRIT.Mail.Msg.Office.Compound.Core.CompoundErrorCode.EntryNotFound,
                        "The attachment is an embedded message but has no storage " + MsgConstants.EmbeddedMessageStorageName + ".");
                var embeddedMsgFile = new MsgFile(this._msgFile, this._compoundFile, embeddedStorage, new EmbeddedMessagePropertyStream(), this._msgFile.Encoding);
                attachment.EmbeddedMessage = new MsgMapiMessage(embeddedMsgFile);
            }

            return new KeyValuePair<MsgCompoundDocumentEntry, MapiAttachment>(attachmentEntry, attachment);
        }

        /// <summary>
        ///     Makes a new storage with a copy of an attachment.
        /// </summary>
        private KeyValuePair<MsgCompoundDocumentEntry, MapiAttachment> CreateAttachment(ICompoundStorage storage, MapiAttachment item)
        {
            var attachmentEntry = new MsgCompoundDocumentEntry(this._msgFile, this._compoundFile, storage, new AttachmentAndRecipientPropertyStream());
            var attachment = new MapiAttachment(attachmentEntry);
            attachment.From(item);

            if (item.IsEmbeddedMessage && item.EmbeddedMessage != null)
            {
                var embeddedStorage = storage.EnsureStorage(MsgConstants.EmbeddedMessageStorageName);
                var embeddedMsgFile = new MsgFile(this._msgFile, this._compoundFile, embeddedStorage, new EmbeddedMessagePropertyStream(), this._msgFile.Encoding);
                var embeddedMessage = new MsgMapiMessage(embeddedMsgFile);
                embeddedMessage.From(item.EmbeddedMessage);
                attachment.EmbeddedMessage = embeddedMessage;
            }

            return new KeyValuePair<MsgCompoundDocumentEntry, MapiAttachment>(attachmentEntry, attachment);
        }

        /// <summary>
        /// Gets the enumerator.
        /// </summary>
        public IEnumerator<MapiAttachment> GetEnumerator()
        {
            return this._set.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        /// <summary>
        /// Adds the specified item (a copy of it is made in the message).
        /// </summary>
        /// <param name="item">The item to process.</param>
        /// <exception cref="InvalidOperationException">The message has 2048 attachments.</exception>
        public void Add(MapiAttachment item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            this._set.Add(item);
        }

        /// <summary>
        /// Removes all the attachments.
        /// </summary>
        public void Clear()
        {
            this._set.Clear();
        }

        /// <summary>
        /// Processes the contains data.
        /// </summary>
        /// <param name="item">The item to process.</param>
        public bool Contains(MapiAttachment item)
        {
            return this._set.Contains(item);
        }

        /// <summary>
        /// Copies the attachments to an array.
        /// </summary>
        /// <param name="array">Specifies the array value.</param>
        /// <param name="arrayIndex">The array index.</param>
        public void CopyTo(MapiAttachment[] array, int arrayIndex)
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
                throw new ArgumentException("The array is too small for the attachments.", nameof(array));
            }

            this._set.CopyTo(array, arrayIndex);
        }

        /// <summary>
        /// Removes the specified attachment.
        /// </summary>
        /// <param name="item">The item to process.</param>
        /// <returns><see langword="false"/> when the list does not have the item.</returns>
        public bool Remove(MapiAttachment item)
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
        /// Gets or sets the count value.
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

        internal List<MsgCompoundDocumentEntry> AttachmentDocumentEntries
        {
            get
            {
                return this._set.Entries;
            }
        }

        /// <summary>
        ///     The number that the next attachment gets (for the header of the property stream).
        /// </summary>
        internal int NextNumber
        {
            get
            {
                return this._set.NextNumber;
            }
        }

        /// <summary>
        /// Processes the index of data.
        /// </summary>
        /// <param name="item">The item to process.</param>
        public int IndexOf(MapiAttachment item)
        {
            return this._set.IndexOf(item);
        }

        /// <summary>
        /// Inserts an attachment at a place (a copy of it is made in the message).
        /// </summary>
        /// <param name="index">The index within the data.</param>
        /// <param name="item">The item to process.</param>
        public void Insert(int index, MapiAttachment item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            this._set.Insert(index, item);
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        /// <param name="index">The index within the data.</param>
        public void RemoveAt(int index)
        {
            this._set.RemoveAt(index);
        }

        /// <summary>
        /// The this[int] method: setting replaces the attachment with a copy of the item.
        /// </summary>
        public MapiAttachment this[int index]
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
