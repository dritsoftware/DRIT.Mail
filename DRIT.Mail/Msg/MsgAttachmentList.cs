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
    /// </remarks>
    public class MsgAttachmentList :  IList<MapiAttachment>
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
        /// The _rootStorage method.
        /// </summary>
        internal ICompoundStorage _rootStorage;

        /// <summary>
        /// Initializes a new instance of the <see cref="MsgAttachmentList"/> class.
        /// </summary>
        internal MsgAttachmentList(MsgFile msgFile, ICompoundFile compoundFile, ICompoundStorage rootStorage)
        {
            this._msgFile = msgFile;
            this._compoundFile = compoundFile;
            this._rootStorage = rootStorage;
            this._documentEntries = new List<MsgCompoundDocumentEntry>();
            this._attachments = new List<MapiAttachment>();
            this.Initialize();
        }

        private List<MsgCompoundDocumentEntry> _documentEntries;

        private List<MapiAttachment> _attachments;

        //private List<MsgMapiMessage> _embeddedMessages;

        private void Initialize()
        {
            foreach (var storageName in this._rootStorage.GetStorageNames())
            {
                if (storageName.StartsWith(MsgConstants.AttachmentStoragePrefix))
                {
                    var attachmentStorage = this.GetAttachmentStorage(this._rootStorage.GetStorage(storageName));
                    var attachment = new MapiAttachment(attachmentStorage);
                    if (attachment.IsEmbeddedMessage)
                    {
                        var embeddedStorage = this._rootStorage.GetStorage(storageName).GetStorage(MsgConstants.EmbeddedMessageStorageName);
                        var embeddedMsgFile = new MsgFile(this._msgFile, this._compoundFile, embeddedStorage, new EmbeddedMessagePropertyStream(), Encoding.Unicode);
                        var embeddedMessage = new MsgMapiMessage(embeddedMsgFile);
                        attachment.EmbeddedMessage = embeddedMessage;
                    }
                    this.AttachmentDocumentEntries.Add(attachmentStorage);
                    this._attachments.Add(attachment);
                }
            }
        }

        internal static string BuildAttachmentEntryName(int index)
        {
            return string.Format("__attach_version1.0_#{0}", index.ToString("X8"));
        }

        /// <summary>
        ///     Loads the attachment data out of the specified storage.
        /// </summary>
        /// <param name="storage">The attachment storage.</param>
        /// <remarks>
        ///     If attachment is a embeded MSG handle differently than an normal attachment
        /// </remarks>
        private MsgCompoundDocumentEntry GetAttachmentStorage(ICompoundStorage storage)
        {
            var attachmentEntry = new MsgCompoundDocumentEntry(this._msgFile,this._compoundFile, storage, new AttachmentAndRecipientPropertyStream());
            attachmentEntry.Load();
            return attachmentEntry;
        }


        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerator<MapiAttachment> GetEnumerator()
        {
            return this._attachments.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

/// <summary>
/// Adds the specified item.
/// </summary>
public void Add(MapiAttachment item)
        {
            var entryName = BuildAttachmentEntryName(this.Count);
            var storage = this._rootStorage.CreateStorage(entryName);
            
        
            var attachmentEntry = new MsgCompoundDocumentEntry(this._msgFile,this._compoundFile, storage, new AttachmentAndRecipientPropertyStream());
            
            var attachment = new MapiAttachment(attachmentEntry);
            attachment.From(item);

            if (item.IsEmbeddedMessage && item.EmbeddedMessage != null)
            {
                var embeddedStorage = storage.EnsureStorage(MsgConstants.EmbeddedMessageStorageName);
                var embeddedMsgFile = new MsgFile(this._msgFile, this._compoundFile, embeddedStorage, new EmbeddedMessagePropertyStream(), Encoding.Unicode);
                var embeddedMessage = new MsgMapiMessage(embeddedMsgFile);
                embeddedMessage.From(item.EmbeddedMessage);
                attachment.EmbeddedMessage = embeddedMessage;
            }

            this._documentEntries.Add(attachmentEntry);
            this._attachments.Add(attachment);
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
        public bool Contains(MapiAttachment item)
        {
            return this._attachments.Contains(item);
        }

        /// <summary>
        /// The CopyTo method.
        /// </summary>
        public void CopyTo(MapiAttachment[] array, int arrayIndex)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        public bool Remove(MapiAttachment item)
        {
            int indexof = this._attachments.IndexOf(item);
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
                return this._attachments.Count;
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

        internal List<MsgCompoundDocumentEntry> AttachmentDocumentEntries
        {
            get
            {
                return this._documentEntries;
            }
        }

        /// <summary>
        /// The IndexOf method.
        /// </summary>
        public int IndexOf(MapiAttachment item)
        {
            return this._attachments.IndexOf(item);
        }

        /// <summary>
        /// The Insert method.
        /// </summary>
        public void Insert(int index, MapiAttachment item)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        public void RemoveAt(int index)
        {
            var name = this.AttachmentDocumentEntries[index].Storage.Name;
            this._rootStorage.RemoveStorage(name);
            this._attachments.RemoveAt(index);
            this.AttachmentDocumentEntries.RemoveAt(index);
        }

        /// <summary>
        /// The this[int] method.
        /// </summary>
        public MapiAttachment this[int index]
        {
            get
            {
                return this._attachments[index];
            }

            set
            {
                this._attachments[index] = value;
            }
        }
    }
}
