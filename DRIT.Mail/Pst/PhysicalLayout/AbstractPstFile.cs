using DRIT.Mail.Pst.NDBLayer.DataStructures;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.Algorithms;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.NamePropertyLookup;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;
    using DRIT.Mail.Pst.Shared.IO;
    using DRIT.Mail.Pst.Validation;
    using DRIT.Mail.Pst.PhysicalLayout.Header;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;

    /// <summary>
    /// Provides abstract pst file functionality.
    /// </summary>
    public abstract class AbstractPstFile : IDisposable
    {
        internal IHeader _header;

        internal IAllocator _allocator;

        internal AbstractNodeDatabase _nodeDatabase;

        /// <summary>
        /// Stores the message store value used by this type.
        /// </summary>
        protected MessageStore _messageStore;

        /// <summary>
        /// Stores the default encoding value used by this type.
        /// </summary>
        protected Encoding _defaultEncoding = Encoding.Unicode;

        internal IPstFactory _pstFactory;

        /// <summary>
        /// Stores the dispose stream value used by this type.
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
                try
                {
                    _wasReadFromExistingFile = true;
                    ReadExisting();
                }
                catch (Exception ex) when (PstCorruption.IsCorruption(ex))
                {
                    // The file cannot be used, and it is not handed to the caller, so release it here.
                    _stream.Dispose();
                    throw PstCorruption.ToFormatException(ex, "the file could not be read");
                }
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

            // A stream that can be read, written and sought can be rolled back when a write fails.
            _stream = stream.CanRead && stream.CanWrite && stream.CanSeek ? new JournalingStream(stream) : stream;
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
        /// Gets or sets the validation results value.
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

            // The structural findings are collected by the validator in its own results, and the read-time
            // findings in this file's results: return both, without changing either (so repeated calls do not
            // accumulate duplicates).
            var combined = new ValidationResults();
            combined.Issues.AddRange(ValidationResults.Issues);
            combined.Issues.AddRange(validator.Results.Issues);
            return combined;
        }

        internal AllocatorConfiguration AllocatorConfiguration { get; set; }

        /// <summary>
        /// Gets or sets the pst settings value.
        /// </summary>
        public PstSettings PstSettings { get; set; }

        /// <summary>
        /// Stores the stream value used by this type.
        /// </summary>
        protected Stream _stream;

        /// <summary>
        /// Gets or sets the stream value.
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
        ///     Gets the message store of the file: the display name, the entry IDs of the special folders and the other
        ///     store properties.
        /// </summary>
        /// <remarks>
        ///     A file that was opened, rather than created, loads its store the first time this is read, from the
        ///     file's message store node. It is <c>null</c> only when the file has no such node. Before this was
        ///     loaded on demand the property was always <c>null</c> for an opened file.
        /// </remarks>
        public MessageStore MessageStore
        {
            get
            {
                if (_messageStore == null
                    && _nodeDatabase != null
                    && _nodeDatabase.Nodes.ContainsKey((long)SpecialInternalNid.NID_MESSAGE_STORE))
                {
                    _messageStore = new MessageStore(new PstMessageStore(this));
                }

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
        /// <param name="arguments">Specifies the arguments value.</param>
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
        /// Creates the new.
        /// </summary>
        /// <param name="createArguments">The create arguments used by the operation.</param>
        protected void CreateNew(PstCreateArguments createArguments)
        {
            Header.ClientSignatureType = createArguments.ClientSignatureType;
            Header.NdbVersion = createArguments.NdbVersion;
            Header.CryptMethod = (byte)(createArguments.Encryption
                ?? (createArguments.NdbVersion == NdbVersion.Unicode4k ? PstEncryption.None : PstEncryption.Permutative));

            if (!createArguments.Empty)
            {
                Build();
            }
        }

        /// <summary>
        /// Processes the dispose data.
        /// </summary>
        public void Dispose()
        {
            if (_wasReadFromExistingFile)
            {
                // Changes that were not written with Write() must not stay in a file that was opened from disk: the
                // blocks of added items are written when they are added, but nothing refers to them yet.
                var journal = _stream as JournalingStream;
                if (journal != null && journal.InTransaction)
                {
                    try
                    {
                        journal.Rollback();
                    }
                    catch (Exception)
                    {
                        // Disposing must not throw. The blocks that were not removed are in space that the file's
                        // allocation maps still report as free.
                    }
                }
            }

            if (_disposeStream)
            {
                _stream.Dispose();
            }
            
        }

        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        /// <param name="file">The file or path to process.</param>
        public void From(AbstractPstFile file)
        {
            From(file, new PstCloneOptions());
        }

        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        /// <param name="file">The file or path to process.</param>
        /// <param name="options">The options controlling the operation.</param>
        public void From(AbstractPstFile file, PstCloneOptions options)
        {
            if (options.CloneNodesWithExactBlockData)
            {
                var cloner = new NdbLayerPstCloner(file, this, options);
                cloner.Clone();

                // The clone holds the nodes and blocks only; the folders, the message store and the name map of this
                // object are not filled in, so writing it must not write them (it would write empty ones). Write it,
                // then open the file to work with it.
                _exactCloneWriteOptions = new PstCloneOptions
                {
                    CloneNodesWithExactBlockData = true,
                    CloneBlockIdsAndPositions = options.CloneBlockIdsAndPositions,
                    CloneBTPages = cloner.ClonedBTPages
                };
            }
            else
            {
                Build(FolderHierarchyCreationArguments.CreateOutlookDataFileArguments());
                new MessageAndFolderLevelPstCloner(file, this).Clone();
            }
        }

        /// <summary>
        ///     How the next write has to treat an object that was filled by an exact clone; null for every other object.
        /// </summary>
        private PstCloneOptions _exactCloneWriteOptions;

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
            if (_stream.CanWrite)
            {
                // Changing the file frees and allocates space on any allocation map page, not just the first one.
                Allocator.ReadAllPagesAfterFirst();
            }

            NodeDatabase.Read();

            if (_stream.CanWrite)
            {
                // What the file looked like before it is changed, to tell damage done by a write from damage that was
                // there already.
                _structuralErrorsAtOpen = CountErrors(CheckStructure());
            }

            ReadNamePropertyLookupMap();
            Folders = new FolderHierarchy(this);

            

            try
            {
                Folders.SetExistingRoot();
            }
            catch (Exception ex)
            {
                // The file opens, but its folder hierarchy cannot be read (Folders.Top stays null).
                // Record why, so the caller can tell a damaged hierarchy from an empty one.
                ValidationResults.AddError("PhysicalLayout", "AbstractPstFile",
                    "The folder hierarchy could not be read: " + ex.Message, ex);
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
            var options = _exactCloneWriteOptions ?? new PstCloneOptions();
            Write(options);
            if (options == _exactCloneWriteOptions)
            {
                // What the clone put there is written; from now on the object is written like any other.
                _exactCloneWriteOptions = null;
            }
        }

        internal void Write(PstCloneOptions cloneOptions)
        {
            if (!_stream.CanWrite)
            {
                throw new InvalidOperationException(
                    "The PST file was opened read-only and cannot be changed. Open it with write access to modify it.");
            }

            if (_writeFailed)
            {
                throw new InvalidOperationException(
                    "An earlier write failed and was rolled back. The file on disk is unchanged, but this object no longer " +
                    "matches it. Dispose it and open the file again.");
            }

            var journal = _stream as JournalingStream;
            if (journal == null)
            {
                WriteChanges(cloneOptions);
                return;
            }

            int errorsBefore = CountErrors(ValidationResults);

            // The transaction already started with the first change made after the file was opened or last written:
            // the data blocks of an item are written when the item is added.
            journal.BeginTransaction();
            try
            {
                WriteChanges(cloneOptions);

                // A file that was opened from existing content is checked by reading it back, because changing it in
                // place is the case where a flaw in the writer damages data that was good. A file created in this
                // session is not checked: there is nothing to lose.
                if (_wasReadFromExistingFile && journal.OriginalLength > 0)
                {
                    VerifyWrittenFile(errorsBefore);
                }

                journal.Commit();
            }
            catch (Exception ex)
            {
                _writeFailed = true;
                try
                {
                    journal.Rollback();
                }
                catch (Exception rollbackException)
                {
                    throw new IOException(
                        "Writing the PST file failed (" + ex.Message + ") and the original content could not be restored: " +
                        rollbackException.Message,
                        ex);
                }

                throw;
            }
        }

        private bool _writeFailed;

        private bool _wasReadFromExistingFile;

        private int _structuralErrorsAtOpen;

        private static int CountErrors(ValidationResults results)
        {
            int count = 0;
            foreach (var issue in results.Issues)
            {
                if (issue.Severity == ValidationSeverity.Error)
                {
                    count++;
                }
            }

            return count;
        }

        private void WriteChanges(PstCloneOptions cloneOptions)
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
            _stream.Flush();
        }

        /// <summary>
        ///     Opens the written file again, independently of this object, and compares what it contains with what was
        ///     written.
        /// </summary>
        /// <param name="errorsBefore">The number of errors this object had recorded before the write began.</param>
        /// <exception cref="PstFormatException">The written file does not match.</exception>
        private void VerifyWrittenFile(int errorsBefore)
        {
            using (var written = new PstFile(new ReadOnlyViewStream(_stream)))
            {
                int errors = CountErrors(written.ValidationResults);
                if (errors > errorsBefore)
                {
                    var first = written.ValidationResults.Issues.First(i => i.Severity == ValidationSeverity.Error);
                    throw new PstFormatException(
                        "The written file did not pass verification: reading it back reports " + errors +
                        " errors where the file had " + errorsBefore + " before. First: " + first.Message);
                }

                var structure = written.CheckStructure();
                int structuralErrors = CountErrors(structure);
                if (structuralErrors > _structuralErrorsAtOpen)
                {
                    var first = structure.Issues.First(i => i.Severity == ValidationSeverity.Error);
                    throw new PstFormatException(
                        "The written file did not pass verification: its allocation maps, block references or B-trees have " +
                        structuralErrors + " errors where the file had " + _structuralErrorsAtOpen + " when it was opened. First: " +
                        first.Message);
                }

                if (written.NodeDatabase.Nodes.Count != NodeDatabase.Nodes.Count)
                {
                    throw new PstFormatException(
                        "The written file did not pass verification: it has " + written.NodeDatabase.Nodes.Count +
                        " nodes, " + NodeDatabase.Nodes.Count + " were written.");
                }

                if (written.NodeDatabase.Blocks.Count != NodeDatabase.Blocks.Count)
                {
                    throw new PstFormatException(
                        "The written file did not pass verification: it has " + written.NodeDatabase.Blocks.Count +
                        " blocks, " + NodeDatabase.Blocks.Count + " were written.");
                }

                if (DescribeFolders(this) != DescribeFolders(written))
                {
                    throw new PstFormatException(
                        "The written file did not pass verification: its folders and message counts differ from what was written.");
                }
            }
        }

        /// <summary>
        ///     Checks what needs no data to be read: the allocation maps against the blocks and
        ///     pages, and the references of every block.
        /// </summary>
        private ValidationResults CheckStructure()
        {
            var results = new ValidationResults();
            var validators = new IValidator[]
            {
                new AllocationValidator(this, results),
                new NodeDatabaseValidator(NodeDatabase, results)
            };

            foreach (var validator in validators)
            {
                try
                {
                    validator.Validate();
                }
                catch (Exception ex)
                {
                    results.AddError("PhysicalLayout", "AbstractPstFile", validator.GetType().Name + " could not complete: " + ex.Message, ex);
                }
            }

            return results;
        }

        private static string DescribeFolders(AbstractPstFile file)
        {
            var description = new StringBuilder();
            if (file.Folders != null)
            {
                foreach (var folder in file.Folders.GetAllFoldersFlatDepthFirst())
                {
                    description.Append(folder.CompositeFolderNbtEntry.FolderNodeEntry.NidValue)
                        .Append(':')
                        .Append(folder.ContentsTable.GetMessages().Count())
                        .Append(';');
                }
            }

            return description.ToString();
        }
    }
}
