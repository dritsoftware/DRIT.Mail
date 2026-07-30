using System;
using System.Collections.Generic;
using System.Text;
using DRIT.Mail.Mapi;
using DRIT.Mail.Mapi.NamePropertyLookup;
using DRIT.Mail.Msg.Office.Compound;

namespace DRIT.Mail.Msg
{
    /// <summary>
    ///     Represents an MSG OLE Compound document.
    /// </summary>
    public class MsgFile
    {
        internal const ushort PidTagStoreSupportMask = 0x340D;

        internal const int STORE_UNICODE_OK = 0x00040000;

        private ICompoundFile _compoundFile;

        private MsgCompoundDocumentEntry _rootEntry;

        private readonly MsgAttachmentList _msgAttachmentList;

        private readonly MsgRecipientList _msgRecipientList;

        private readonly MsgEmbeddedMessageList _msgEmbeddedMessageList;

        private bool _isEmbedded;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="compoundFile"></param>
        /// <remarks>
        ///     Reads the encoding used in the MSG file.
        /// </remarks>
        internal MsgFile(ICompoundFile compoundFile)
        {
            this._compoundFile = compoundFile;
            this._rootEntry = new MsgCompoundDocumentEntry(this, this.CompoundFile, this.CompoundFile.GetRootStorage(), new TopLevelPropertyStream());
            this._rootEntry.Load();
            this._rootEntry.DefaultStringEncoding = this.Encoding;
            EnsureNamedPropertyMappingStorage();
            _msgAttachmentList = new MsgAttachmentList(this, this.CompoundFile, this._rootEntry.Storage);
            _msgRecipientList = new MsgRecipientList(this, this.CompoundFile, this._rootEntry.Storage);
            _msgEmbeddedMessageList = new MsgEmbeddedMessageList(this, this.CompoundFile, this._rootEntry.Storage);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MsgFile"/> class.
        /// </summary>
        internal MsgFile(ICompoundFile compoundFile,Encoding encoding):this(compoundFile)
        {
            this.Encoding = encoding;
            this._rootEntry.DefaultStringEncoding = encoding;
        }

internal MsgFile(MsgFile parentMsgFile,ICompoundFile compoundFile, ICompoundStorage storage,
            CachedPropertyStream propertyStream, Encoding encoding)
        {
            this._isEmbedded = true;
            this._compoundFile = compoundFile;
            this._rootEntry = new MsgCompoundDocumentEntry(this,this.CompoundFile, storage, propertyStream);
            this._rootEntry.Load();
            this.MsgNamePropertyLookupMap = parentMsgFile.MsgNamePropertyLookupMap;
            _msgAttachmentList = new MsgAttachmentList(this, this.CompoundFile, this._rootEntry.Storage);
            _msgRecipientList = new MsgRecipientList(this, this.CompoundFile, this._rootEntry.Storage);
            _msgEmbeddedMessageList = new MsgEmbeddedMessageList(this,this.CompoundFile, this._rootEntry.Storage);

            Encoding = encoding;
        }

        /// <summary>
        /// The Attachments method.
        /// </summary>
        public IList<MapiAttachment> Attachments
        {
            get { return MsgAttachmentList; }
        }

        /// <summary>
        /// The EmbeddedMessages method.
        /// </summary>
        public IList<MsgMapiMessage> EmbeddedMessages
        {
            get { return _msgEmbeddedMessageList; }
        }

        /// <summary>
        /// The Recipients method.
        /// </summary>
        public IList<IMapiRecipient> Recipients
        {
            get { return _msgRecipientList; }
        }

        /// <summary>
        /// The Encoding method.
        /// </summary>
        public Encoding Encoding
        {
            get
            {
                int? value = this.RootEntry.GetNullableInteger32(PidTagStoreSupportMask);

                if (!value.HasValue)
                {
                    return Encoding.ASCII;
                }

                if ((value.Value & STORE_UNICODE_OK) != 0)
                {
                    return Encoding.Unicode;
                }
                return Encoding.ASCII;
            }

            set
            {
                if (value.Equals(Encoding.Unicode))
                {
                    int? storeSupportMaskValue = this.RootEntry.GetNullableInteger32(PidTagStoreSupportMask);
                    int storeSupportMask = 0;
                    if (storeSupportMaskValue.HasValue)
                    {
                        storeSupportMask = storeSupportMaskValue.Value;
                    }
                    storeSupportMask |= STORE_UNICODE_OK;
                    this.RootEntry.SetInteger32(PidTagStoreSupportMask, storeSupportMask);
                }
            }
        }

        /// <summary>
        ///     Ensures that the named property mapping storage exists and that is loaded.
        /// </summary>
        /// <remarks>
        ///     If it does not exists, the create it.
        ///     Load it.
        /// </remarks>
        private void EnsureNamedPropertyMappingStorage()
        {
            if (!this._rootEntry.Storage.ContainsStorage(MsgConstants.NamedPropertyMappingStorageName))
            {
                CreateNamedPropertyMappingStorage();
                
            }
            LoadNamedPropertyMappingStorage(this._rootEntry.Storage.GetStorage(MsgConstants.NamedPropertyMappingStorageName));
        }

        /// <summary>
        ///     Creates the named property mapping storage.
        /// </summary>
        internal void CreateNamedPropertyMappingStorage()
        {
            var namedPropertyMappingStorageEntry =
                this.RootEntry.Storage.CreateStorage(MsgConstants.NamedPropertyMappingStorageName);

        }

        private void LoadNamedPropertyMappingStorage(ICompoundStorage storage)
        {
            MsgNamePropertyLookupMap = new MsgNamePropertyLookupMap(this.CompoundFile,storage);
            this.NamePropertyLookupMap = this.MsgNamePropertyLookupMap;
            MsgNamePropertyLookupMap.EnsureChildEntries();
            MsgNamePropertyLookupMap.ReadValues();

            if (this.MsgNamePropertyLookupMap.PropertyNameToPropertyIdMap.Count == 0)
            {
                this.MsgNamePropertyLookupMap.CreateDefaultOutlookItems();
            }
        }


        /// <summary>
        /// Gets or sets the MsgNamePropertyLookupMap.
        /// </summary>
        internal MsgNamePropertyLookupMap MsgNamePropertyLookupMap { get; private set; }

        /// <summary>
        /// The NamePropertyLookupMap method.
        /// </summary>
        internal AbstractNamePropertyLookupMap NamePropertyLookupMap
        {
            get { return MsgNamePropertyLookupMap; }
            set { MsgNamePropertyLookupMap = (MsgNamePropertyLookupMap) value; }
        }

        internal MsgAttachmentList MsgAttachmentList
        {
            get { return _msgAttachmentList; }
        }

        internal MsgCompoundDocumentEntry RootEntry
        {
            get { return _rootEntry; }
        }

        internal ICompoundFile CompoundFile
        {
            get { return _compoundFile; }
        }

        /// <summary>
        /// Saves the data to the specified destination.
        /// </summary>
        public void Save()
        {
            this._rootEntry.Save();
            MsgAttachmentList.AttachmentDocumentEntries.ForEach(x => x.Save());
            _msgRecipientList.RecipientDocumentEntries.ForEach(x => x.Save());
            foreach (MapiAttachment attachment in _msgAttachmentList)
            {
                if (attachment.EmbeddedMessage is MsgMapiMessage embeddedMsg)
                {
                    embeddedMsg.Save();
                }
            }

            if (!_isEmbedded)
            {
                MsgNamePropertyLookupMap.Write();
                this.CompoundFile.Save();
            }
        }
    }
}
