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
    public class MsgFile : IDisposable
    {
        internal const ushort PidTagStoreSupportMask = 0x340D;

        internal const int STORE_UNICODE_OK = 0x00040000;

        private ICompoundFile _compoundFile;

        private MsgCompoundDocumentEntry _rootEntry;

        private readonly MsgAttachmentList _msgAttachmentList;

        private readonly MsgRecipientList _msgRecipientList;

        private readonly MsgEmbeddedMessageList _msgEmbeddedMessageList;

        private bool _isEmbedded;

        private Encoding _parentAnsiEncoding;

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
            this._rootEntry.DefaultStringEncoding = this.AnsiEncoding;
            EnsureNamedPropertyMappingStorage();
            _msgAttachmentList = new MsgAttachmentList(this, this.CompoundFile, this._rootEntry.Storage);
            _msgRecipientList = new MsgRecipientList(this, this.CompoundFile, this._rootEntry.Storage);
            _msgEmbeddedMessageList = new MsgEmbeddedMessageList(_msgAttachmentList);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MsgFile"/> class.
        /// </summary>
        /// <param name="compoundFile">The compound file used by the operation.</param>
        /// <param name="encoding">The encoding to use.</param>
        internal MsgFile(ICompoundFile compoundFile,Encoding encoding):this(compoundFile)
        {
            this.Encoding = encoding;
        }

internal MsgFile(MsgFile parentMsgFile,ICompoundFile compoundFile, ICompoundStorage storage,
            CachedPropertyStream propertyStream, Encoding encoding)
        {
            this._isEmbedded = true;
            this._parentAnsiEncoding = parentMsgFile.AnsiEncoding;
            this._compoundFile = compoundFile;
            this._rootEntry = new MsgCompoundDocumentEntry(this,this.CompoundFile, storage, propertyStream);
            this._rootEntry.Load();
            this.MsgNamePropertyLookupMap = parentMsgFile.MsgNamePropertyLookupMap;
            _msgAttachmentList = new MsgAttachmentList(this, this.CompoundFile, this._rootEntry.Storage);
            _msgRecipientList = new MsgRecipientList(this, this.CompoundFile, this._rootEntry.Storage);
            _msgEmbeddedMessageList = new MsgEmbeddedMessageList(_msgAttachmentList);

            Encoding = encoding;
            this._rootEntry.DefaultStringEncoding = this.AnsiEncoding;
        }

        /// <summary>
        /// Gets or sets the attachments value.
        /// </summary>
        public IList<MapiAttachment> Attachments
        {
            get { return MsgAttachmentList; }
        }

        /// <summary>
        /// Gets or sets the embedded messages value.
        /// </summary>
        public IList<MsgMapiMessage> EmbeddedMessages
        {
            get { return _msgEmbeddedMessageList; }
        }

        /// <summary>
        /// Gets or sets the recipients value.
        /// </summary>
        public IList<IMapiRecipient> Recipients
        {
            get { return _msgRecipientList; }
        }

        /// <summary>
        ///     Gets the encoding of the 8-bit text (PtypString8) of the message: the code page of the message
        ///     (PidTagMessageCodepage, or PidTagInternetCodepage), the one of the message that this one is embedded in, or
        ///     Windows-1252 when there is none.
        /// </summary>
        internal Encoding AnsiEncoding
        {
            get
            {
                int? codepage = this.RootEntry.GetNullableInteger32(DRIT.Mail.Mapi.Property.Constants.PidTagMessageCodepage)
                                ?? this.RootEntry.GetNullableInteger32(DRIT.Mail.Mapi.Property.Constants.PidTagInternetCodepage);

                if (codepage.HasValue && codepage.Value > 0)
                {
                    try
                    {
                        return TextEncodings.Get(codepage.Value);
                    }
                    catch (ArgumentException)
                    {
                        // A code page that this runtime does not have.
                    }
                    catch (NotSupportedException)
                    {
                    }
                }

                if (this._parentAnsiEncoding != null)
                {
                    return this._parentAnsiEncoding;
                }

                return TextEncodings.Get(1252);
            }
        }

        /// <summary>
        ///     Gets or sets the encoding of the text of the message: UTF-16 when the store support mask says that the strings are
        ///     Unicode, otherwise the code page of the message. Setting another encoding than UTF-16 sets the code page.
        /// </summary>
        public Encoding Encoding
        {
            get
            {
                int? value = this.RootEntry.GetNullableInteger32(PidTagStoreSupportMask);

                if (value.HasValue && (value.Value & STORE_UNICODE_OK) != 0)
                {
                    return Encoding.Unicode;
                }

                return this.AnsiEncoding;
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
                else if (value != null)
                {
                    this.RootEntry.SetInteger32(DRIT.Mail.Mapi.Property.Constants.PidTagMessageCodepage, value.CodePage);
                }

                this.RootEntry.DefaultStringEncoding = this.AnsiEncoding;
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
            bool isNew = !this._rootEntry.Storage.ContainsStorage(MsgConstants.NamedPropertyMappingStorageName);
            if (isNew)
            {
                CreateNamedPropertyMappingStorage();
                
            }
            LoadNamedPropertyMappingStorage(this._rootEntry.Storage.GetStorage(MsgConstants.NamedPropertyMappingStorageName), isNew);
        }

        /// <summary>
        ///     Creates the named property mapping storage.
        /// </summary>
        internal void CreateNamedPropertyMappingStorage()
        {
            var namedPropertyMappingStorageEntry =
                this.RootEntry.Storage.EnsureStorage(MsgConstants.NamedPropertyMappingStorageName);

        }

        private void LoadNamedPropertyMappingStorage(ICompoundStorage storage, bool isNew)
        {
            MsgNamePropertyLookupMap = new MsgNamePropertyLookupMap(this.CompoundFile,storage);
            this.NamePropertyLookupMap = this.MsgNamePropertyLookupMap;
            MsgNamePropertyLookupMap.EnsureChildEntries();
            MsgNamePropertyLookupMap.ReadValues();

            // The names that Outlook gives a new message; a message that was read is not given names that it did not have.
            if (isNew && this.MsgNamePropertyLookupMap.PropertyNameToPropertyIdMap.Count == 0)
            {
                this.MsgNamePropertyLookupMap.CreateDefaultOutlookItems();
            }
        }


        /// <summary>
        /// Gets or sets the msg name property lookup map value.
        /// </summary>
        internal MsgNamePropertyLookupMap MsgNamePropertyLookupMap { get; private set; }

        /// <summary>
        /// Gets or sets the name property lookup map value.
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
        ///     Closes the file. An embedded message does not have a file of its own: it is closed with the message that has it.
        /// </summary>
        public void Dispose()
        {
            if (!this._isEmbedded)
            {
                this._compoundFile.Dispose();
            }
        }

        /// <summary>
        /// Saves the data to the specified destination.
        /// </summary>
        public void Save()
        {
            this._rootEntry.SetObjectCounts(
                this._msgRecipientList.Count,
                this._msgAttachmentList.Count,
                this._msgRecipientList.NextNumber,
                this._msgAttachmentList.NextNumber);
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
