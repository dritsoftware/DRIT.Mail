using System.Text;

namespace DRIT.Mail.Msg
{
    using System;
    using System.Collections;
    using System.Collections.Generic;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    ///     Represents a list of embedded messages in a MSG message.
    /// </summary>
    /// <remarks>
    ///     The corresponding attachment object storage entries and Attachment objects and embedded messages are stored in lists, where items have the same index.
    ///     <para>
    ///         The .msg File Format defines separate storage semantics for Embedded Message objects. First, as for any other Attachment object, an Attachment object storage is created for them. Any properties on the Attachment object are stored under the Attachment object storage, as would be done for a regular Attachment object.
    ///     </para>
    ///     <para>
    ///         Then within that Attachment object storage, a substorage with the name "__substg1.0_3701000D" MUST be created. All properties of the Embedded Message object are contained inside this storage and follow the regular property storage semantics.
    ///     </para>
    ///     <para>
    ///         2.2.2.1 Embedded Message Object Storage
    ///     </para>
    /// </remarks>
    public class MsgEmbeddedMessageList : IList<MsgMapiMessage>
    {
        private MsgFile _msgFile;

        /// <summary>
        /// The _compoundFile method.
        /// </summary>
        internal ICompoundFile _compoundFile;

        /// <summary>
        /// The _storage method.
        /// </summary>
        internal ICompoundStorage _storage;

        /// <summary>
        /// Initializes a new instance of the <see cref="MsgEmbeddedMessageList"/> class.
        /// </summary>
        internal MsgEmbeddedMessageList(MsgFile msgFile, ICompoundFile compoundFile, ICompoundStorage rootEntry)
        {
            this._msgFile = msgFile;
            this._compoundFile = compoundFile;
            this._storage = rootEntry;
            this._documentEntries = new List<MsgCompoundDocumentEntry>();
            this._attachments = new List<MapiAttachment>();
            this._embeddedMessages = new List<MsgMapiMessage>();
            this.Initialize();
        }

        private List<MsgCompoundDocumentEntry> _documentEntries;

        private List<MapiAttachment> _attachments;

        private List<MsgMapiMessage> _embeddedMessages; 

        private void Initialize()
        {
            //this._compoundDocument.DirectoryEntries.Values
            foreach (var storageName in this._storage.GetStorageNames())
            {
                if (storageName.StartsWith(MsgConstants.AttachmentStoragePrefix))
                {
                    var storage = this._storage.GetStorage(storageName);
                    var attachmentEntry = this.GetAttachmentEntry(storage);
                    var attachment = new MapiAttachment(attachmentEntry);
                    if (attachment.AttachMethod == MsgConstants.ATTACH_EMBEDDED_MSG)
                    {
                        var msgCompoundDocument = new MsgFile(this._msgFile,this._compoundFile, storage.GetStorage("__substg1.0_3701000D"), new EmbeddedMessagePropertyStream(),Encoding.Unicode);
                        var message = new MsgMapiMessage(msgCompoundDocument);
                        this._documentEntries.Add(attachmentEntry);
                        this._attachments.Add(attachment);
                        this._embeddedMessages.Add(message);
                    }
                }
            }
        }

        /// <summary>
        ///     Loads the attachment data out of the specified storage.
        /// </summary>
        /// <param name="storage">The attachment storage.</param>
        /// <remarks>
        ///     If attachment is a embeded MSG handle differently than an normal attachment
        /// </remarks>
        private MsgCompoundDocumentEntry GetAttachmentEntry(ICompoundStorage storage)
        {
            var attachmentEntry = new MsgCompoundDocumentEntry(this._msgFile,this._compoundFile, storage, new AttachmentAndRecipientPropertyStream());
            attachmentEntry.Load();
            return attachmentEntry;
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerator<MsgMapiMessage> GetEnumerator()
        {
            return this._embeddedMessages.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        /// <summary>
        /// Adds the specified item.
        /// </summary>
        public void Add(MsgMapiMessage item)
        {
            var entryName = MsgAttachmentList.BuildAttachmentEntryName(this._attachments.Count);
            var attachmentStorage = this._storage.CreateStorage(entryName);
            var attachmentEntry = new MsgCompoundDocumentEntry(this._msgFile, this._compoundFile, attachmentStorage, new AttachmentAndRecipientPropertyStream());
            var attachment = new MapiAttachment(attachmentEntry);
            attachment.AttachMethod = MsgConstants.ATTACH_EMBEDDED_MSG;
            attachment.EmbeddedMessage = item;

            var embeddedStorage = attachmentStorage.EnsureStorage(MsgConstants.EmbeddedMessageStorageName);
            var embeddedMsgFile = new MsgFile(this._msgFile, this._compoundFile, embeddedStorage, new EmbeddedMessagePropertyStream(), Encoding.Unicode);
            var embeddedMessage = new MsgMapiMessage(embeddedMsgFile);
            embeddedMessage.From(item);
            attachment.EmbeddedMessage = embeddedMessage;

            this._documentEntries.Add(attachmentEntry);
            this._attachments.Add(attachment);
            this._embeddedMessages.Add(embeddedMessage);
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
        public bool Contains(MsgMapiMessage item)
        {
            return this._embeddedMessages.Contains(item);
        }

        /// <summary>
        /// The CopyTo method.
        /// </summary>
        public void CopyTo(MsgMapiMessage[] array, int arrayIndex)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        public bool Remove(MsgMapiMessage item)
        {
            int indexof = this._embeddedMessages.IndexOf(item);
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
                return this._embeddedMessages.Count;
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
        /// The IndexOf method.
        /// </summary>
        public int IndexOf(MsgMapiMessage item)
        {
            return this._embeddedMessages.IndexOf(item);
        }

        /// <summary>
        /// The Insert method.
        /// </summary>
        public void Insert(int index, MsgMapiMessage item)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        public void RemoveAt(int index)
        {
            var name = this._documentEntries[index].Storage.Name;
            this._storage.RemoveStorage(name);
            this._attachments.RemoveAt(index);
            this._documentEntries.RemoveAt(index);
            this._embeddedMessages.RemoveAt(index);
        }

        /// <summary>
        /// The this[int] method.
        /// </summary>
        public MsgMapiMessage this[int index]
        {
            get
            {
                return this._embeddedMessages[index];
            }

            set
            {
                this._embeddedMessages[index] = value;
            }
        }
    }
}
