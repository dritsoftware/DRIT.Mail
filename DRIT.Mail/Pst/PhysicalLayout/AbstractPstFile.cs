using DRIT.Mail.Pst.NDBLayer.DataStructures;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System;
    using System.IO;
    using System.Text;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.Algorithms;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.NamePropertyLookup;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;
    using DRIT.Mail.Pst.Validation;
    using DRIT.Mail.Pst.PhysicalLayout.Header;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;

    /// <summary>
    /// Represents the AbstractPstFile class.
    /// </summary>
    public abstract class AbstractPstFile : IDisposable
    {
        internal IHeader _header;

        internal IAllocator _allocator;

        internal AbstractNodeDatabase _nodeDatabase;

        /// <summary>
        /// The _messageStore method.
        /// </summary>
        protected MessageStore _messageStore;

        /// <summary>
        /// The _defaultEncoding method.
        /// </summary>
        protected Encoding _defaultEncoding = Encoding.Unicode;

        internal IPstFactory _pstFactory;

        /// <summary>
        /// The _disposeStream method.
        /// </summary>
        protected bool _disposeStream = true;

        internal AbstractPstFile(Stream stream, IPstFactory pstFactory)
        {
            Contruct(stream,pstFactory);

            if (_stream.Length == 0)
            {
                CreateNew(new PstCreateArguments(ClientSignatureType.Pst, NdbVersion.Unicode));
            }
            else
            {
                ReadExisting();
            }
        }

        internal AbstractPstFile(Stream stream, IPstFactory pstFactory, PstCreateArguments createArguments)
        {
            Contruct(stream, pstFactory);
            CreateNew(createArguments);
        }

        private void Contruct(Stream stream, IPstFactory pstFactory)
        {
            ValidationResults = new ValidationResults();
            _stream = stream;
            _stream.Position = 0;
            _pstFactory = pstFactory;
            AllocatorConfiguration = _pstFactory.CreateAllocatorConfiguration();

            _defaultEncoding = pstFactory.GetDefaultEncoding();
            _header = _pstFactory.CreateHeader();
            _allocator = _pstFactory.CreateAllocator(_stream, _header, AllocatorConfiguration);
            _nodeDatabase = _pstFactory.CreateNodeDatabase(this, _stream, _header, Allocator);
        }

        /// <summary>
        ///     Gets the folder hierarchy of the PST file.
        /// </summary>
        public FolderHierarchy Folders { get; private set; }

        internal IHeader Header
        {
            get
            {
                return _header;
            }
        }

        internal T GetHeader<T>() where T : IHeader
        {
            
            return (T)Header;
            
        }
        /// <summary>
        /// Gets or sets the ValidationResults.
        /// </summary>
        public ValidationResults ValidationResults { get; private set; }

        /// <summary>
        ///     Runs structural validation (header CRC, allocation map, block/page CRCs,
        ///     node database integrity, table templates) and returns the combined
        ///     validation results, including any issues collected lazily during read
        ///     operations.
        /// </summary>
        /// <returns>
        ///     The <see cref="ValidationResults"/> containing all issues found during
        ///     both structural validation and read operations. Inspect
        ///     <see cref="ValidationResults.Issues"/> for structured diagnostics, or
        ///     <see cref="ValidationResults.HasErrors"/> to check if any errors were found.
        /// </returns>
        /// <remarks>
        ///     <para>
        ///     Read operations (opening folders, reading messages, etc.) collect issues
        ///     lazily into <see cref="ValidationResults"/> as they encounter corruption.
        ///     This method runs the structural validators on top of those lazily-collected
        ///     issues, providing a complete corruption report in a single call.
        ///     </para>
        ///     <para>
        ///     Thrown exceptions indicate unrecoverable corruption where reading could
        ///     not continue. Collected issues indicate recoverable corruption where the
        ///     read continued with partial or default data.
        ///     </para>
        /// </remarks>
        public ValidationResults Validate()
        {
            var validator = new PstValidator(this);
            validator.Validate();
            return ValidationResults;
        }

        internal AllocatorConfiguration AllocatorConfiguration { get; set; }

        /// <summary>
        /// Gets or sets the PstSettings.
        /// </summary>
        public PstSettings PstSettings { get; set; }

        /// <summary>
        /// The _stream method.
        /// </summary>
        protected Stream _stream;

        /// <summary>
        /// The Stream method.
        /// </summary>
        public Stream Stream
        {
            get
            {
                return _stream;
            }

            internal set
            {
                _stream = value;
            }
        }

        /// <summary>
        ///     Gets the allocator of the PST file.
        /// </summary>
        internal IAllocator Allocator
        {
            get
            {
                return _allocator;
            }
        }

        /// <summary>
        ///     Gets the node database of the PST file.
        /// </summary>
        internal AbstractNodeDatabase NodeDatabase
        {
            get
            {
                return _nodeDatabase;
            }
        }

        /// <summary>
        /// The MessageStore method.
        /// </summary>
        public MessageStore MessageStore
        {
            get
            {
                return _messageStore;
            }

            internal set { _messageStore = value; }
        }

        /// <summary>
        ///     Gets the name property lookup map of the PST file.
        /// </summary>
        internal PstNamePropertyLookupMap NamePropertyLookupMap { get; set; }

        /// <summary>
        ///     Gets the default encoding of the PST file.
        /// </summary>
        public Encoding DefaultEncoding
        {
            get
            {
                return _defaultEncoding;
            }
        }

        /// <summary>
        ///     Add the minimum required nodes to the PST file.
        /// </summary>
        internal void AddMinimalNodes()
        {
            NodeDatabase.AddNode(SpecialInternalNid.NID_SEARCH_MANAGEMENT_QUEUE);
            NodeDatabase.AddNodeWithData(
                new NodeID(){Value = (uint)SpecialInternalNid.NID_SEARCH_ACTIVITY_LIST}, BitConverter.GetBytes(0x2223U));
            NodeDatabase.AddNode(SpecialInternalNid.NID_SEARCH_DOMAIN_OBJECT);
            //this.NodeDatabase.AddNode(new NodeID(){Value= 0x501});
            //Search folder update queue
            NodeDatabase.AddNode(new NodeID() { Value = 0xE41 });
            //this.NodeDatabase.AddNode(new NodeID() { Value = 0xEA1 });
            //this.NodeDatabase.AddNode(new NodeID() {Value = 0xEC1});

            CreateHstHmp();
        }

        private void CreateHstHmp()
        {
            var node = NodeDatabase.AddNode(new NodeID() { Value = 0xC01 });
            var heapOnNode = HeapOnNodeReaderWriter.CreateHeapOnNode(NodeDatabase, node,HeapClientSignature.Reserved3);
            heapOnNode.WriteData(BitConverter.GetBytes(64));
            heapOnNode.WriteData(BitConverter.GetBytes((long)266421));
            heapOnNode.Write();
        }
        /// <summary>
        ///     Adds the required table templates to the PST file.
        /// </summary>
        internal void AddTableTemplates()
        {
            FolderHierarchyTable.CreateTemplate(
                this,
                NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_HIERARCHY_TABLE_TEMPLATE)).Write();
            FolderContentsTable.CreateTemplate(this, NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_CONTENTS_TABLE_TEMPLATE)).Write();
            FolderAssociatedContentsTable.CreateTemplate(
                this,
                NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_ASSOCIATED_CONTENTS_TABLE_TEMPLATE)).Write();
            SearchFolderContentsTable.Create(
                this,
                NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_SEARCH_CONTENTS_TABLE_TEMPLATE)).Write();
            RecipientTable.CreateTemplate(this, NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_RECIPIENT_TABLE)).Write();
            AttachmentTable.Create(this, NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_ATTACHMENT_TABLE)).Write();
            var receiveFoldersTable = ReceiveFoldersTable.Create(this,
                NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_RECEIVE_FOLDERS));

            var row = receiveFoldersTable.AddRow(1);
            var receiveFoldersTableRow = new ReceiveFoldersTableContextRow(receiveFoldersTable, row);
            receiveFoldersTableRow.LtpRowVer = 2;
            receiveFoldersTableRow.ProfileTransportFlags = 290;
            receiveFoldersTableRow.SetValue(Constants.PidTagMessageClass, PropertyType.PtypString, null);
                receiveFoldersTable.Write();



            OutgoingQueueTable.Create(this, NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_OUTGOING_QUEUE)).Write();
            ChangeHistoryTable.Create(this, NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_CHANGE_HISTORY_TABLE)).Write();
            TombstoneTable.Create(this, NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_TOMBSTONE_TABLE)).Write();
            TombstoneDateTable.Create(this, NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_TOMBSTONE_DATE_TABLE)).Write();
        }

        internal void Build()
        {
            Build(new FolderHierarchyCreationArguments());
        }

        /// <summary>
        ///     Builds an initial PST file.
        /// </summary>
        internal void Build(FolderHierarchyCreationArguments arguments)
        {
            NamePropertyLookupMap = PstNamePropertyLookupMap.CreateNew(NodeDatabase);

            Folders = new FolderHierarchy(this);
            _messageStore = MessageStore.Create(PstMessageStore.Create(this));

            AddMinimalNodes();
            AddTableTemplates();
            Folders.CreateMinimalFolderHierarchy(arguments);
        }

        /// <summary>
        /// The CreateNew method.
        /// </summary>
        protected void CreateNew(PstCreateArguments createArguments)
        {
            Header.ClientSignatureType = createArguments.ClientSignatureType;
            Header.NdbVersion = createArguments.NdbVersion;

            if (!createArguments.Empty)
            {
                Build();
            }
        }

        /// <summary>
        /// The Dispose method.
        /// </summary>
        public void Dispose()
        {
            if (_disposeStream)
            {
                _stream.Dispose();
            }
            
        }

        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        public void From(AbstractPstFile file)
        {
            From(file, new PstCloneOptions());
        }

        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        public void From(AbstractPstFile file, PstCloneOptions options)
        {
            IPstCloner cloner = null;
            if (options.CloneNodesWithExactBlockData)
            {
                cloner = new NdbLayerPstCloner(file, this,options);
            }
            else
            {
                Build(FolderHierarchyCreationArguments.CreateOutlookDataFileArguments());
                cloner = new MessageAndFolderLevelPstCloner(file, this);
            }
            
            cloner.Clone();
        }

        internal byte[] GetBlockBytes(IBBTEntry bbtEntry, int size)
        {
            var stream = GetDataBlockStream();
            stream.Position = bbtEntry.BlockReference.BlockIdValue;
            byte[] buffer = new byte[size];
            stream.Read(buffer, 0, size);
            return buffer;
        }

        /// <summary>
        ///     Gets the stream used to read data block data.
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///     If CryptMethod is set in the header, create the appropriate stream upon the original PST stream.
        /// </remarks>
        public Stream GetDataBlockStream()
        {
            if (_header.CryptMethod == 0)
            {
                return _stream;
            }

            if (_header.CryptMethod == 1)
            {
                return new DecodingStream(_stream);
            }

            if (_header.CryptMethod == 2)
            {
                // NDB_CRYPT_CYCLIC: decoding is performed per-block in GetSingleBlockDataStream
                // because the key is derived from each block's BID.
                return _stream;
            }

            throw new NotSupportedException("bCryptMethod is not supported");
        }

        /// <summary>
        ///     Reads the contents of an existing PST file.
        /// </summary>
        /// <remarks>
        ///     Read the header.
        ///     Read the first AMap and PMap and other relevant allocator pages.
        ///     Read the node database.
        /// </remarks>
        protected void ReadExisting()
        {
            _header.Read(new BinaryReader(_stream));
            Allocator.ReadFirstPages();
            NodeDatabase.Read();

            ReadNamePropertyLookupMap();
            Folders = new FolderHierarchy(this);

            

            try
            {
                Folders.SetExistingRoot();
            }
            catch (Exception)
            {

            }


        }

        private void ReadNamePropertyLookupMap()
        {
            NamePropertyLookupMap = PstNamePropertyLookupMap.CreateForExistingNode(NodeDatabase);
            try
            {
                if (NamePropertyLookupMap != null)
                {
                    NamePropertyLookupMap.Read(GetDataBlockStream());
                }

            }
            catch (Exception ex)
            {
                ValidationResults.AddError("PhysicalLayout", "AbstractPstFile",
                    "Error reading Name Property Lookup Map: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        public void Write()
        {
            Write(new PstCloneOptions());
            
        }

        internal void Write(PstCloneOptions cloneOptions)
        {
            var writer = new BinaryWriter(_stream);

            if (!cloneOptions.CloneNodesWithExactBlockData)
            {
                if (MessageStore != null)
                {
                    MessageStore.Write();
                }

                if (NamePropertyLookupMap != null)
                {
                    NamePropertyLookupMap.Write(_stream);
                }

                if (Folders != null)
                {
                    Folders.Write();
                }
                
            }

            if (!cloneOptions.CloneBTPages)
            {
                NodeDatabase.BtPagesManager.BuildBTPages();
            }
            NodeDatabase.Write();

            _allocator.Write();
            _stream.Position = 0;
            _header.WriteWithCalculatingCrc(writer);
            _stream.SetLength(Convert.ToInt64(_header.Root.ibFileEof));
        }
    }
}
