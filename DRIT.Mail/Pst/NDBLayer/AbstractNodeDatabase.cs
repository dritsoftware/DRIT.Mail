using System;
using System.Collections.Generic;
using System.Linq;

namespace DRIT.Mail.Pst.NDBLayer
{
    using System.IO;
    using DRIT.Mail.Pst.Algorithms;
    using DRIT.Mail.Pst.Shared.Algorithms;
    using DRIT.Mail.Pst.NDBLayer.Blocks;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.PhysicalLayout.Header;
    using DRIT.Mail.Pst.Validation;
    using DRIT.Mail.Pst.Shared;
    using DRIT.Mail.Pst.Shared.Bytes;
    using DRIT.Mail.Pst.Shared.Collections;
    using DRIT.Mail.Pst.Shared.IO;
    using DRIT.Mail.Pst.Shared.Linq;

    internal abstract class AbstractNodeDatabase 
    {
        private AbstractPstFile _file;

        protected Stream _stream;

        protected IHeader _header;

        internal IAllocator _allocator;

        protected readonly Dictionary<long, INbtEntry> _nodes;

        protected readonly SortedDictionary<long, IBBTEntry> _blocks;

        private readonly Map<long, long> _blockIdsByCrc;

        /// <summary>
        ///     The X, XX, SL and SI blocks of an opened file whose entries are not parsed yet (see
        ///     <see cref="EnsureInternalBlocksLoaded" />).
        /// </summary>
        private readonly List<IBBTEntry> _pendingInternalBlocks = new List<IBBTEntry>();

        /// <summary>
        ///     The internal blocks that could not be parsed: the file is damaged there.
        /// </summary>
        private readonly HashSet<long> _unreadableInternalBlocks = new HashSet<long>();

        /// <summary>
        ///  Stores node id references of a specific block id.
        /// </summary>
        private Dictionary<long, List<long>> _nodeReferencesByBlockId;

        /// <summary>
        ///     Secondary index of NBT entries keyed by NID index (the upper 27 bits of the NID),
        ///     enabling O(1) lookup by <see cref="GetNodeEntryByIndex"/> instead of an O(n) scan.
        ///     Lazily built on first use and invalidated whenever <see cref="_nodes"/> changes.
        /// </summary>
        private Dictionary<uint, List<INbtEntry>> _nodesByIndex;

        private bool _nodesByIndexDirty = true;

        private SubNodeBlocks _subNodeBlocks;

        private LargeBlocks _largeBlocks;

        protected int _blockTrailerSize;

        protected int _xBlockMaximumCapacityInBytes;

        protected NdbConfiguration _ndbConfiguration;

        protected long _lastAllocatedBid;

        private NodeDatabaseValidator _validator;

        /// <summary>
        ///     Reusable <see cref="BinaryReader"/> wrapping <see cref="_stream"/>, avoiding a
        ///     per-call allocation in the hot block-read paths (<see cref="GetDataBlockBids"/>,
        ///     <see cref="GetSubSLBlocks"/>, <see cref="GetBlockTrailer"/>). The reader is a thin
        ///     wrapper — all callers set <c>_stream.Position</c> before reading, so reuse is safe.
        /// </summary>
        private BinaryReader _streamReader;

        /// <summary>
        ///     Gets the reusable <see cref="BinaryReader"/> for the underlying stream, shared with
        ///     <see cref="BtPagesManager"/> to avoid per-page allocations during B-tree load.
        /// </summary>
        internal BinaryReader StreamReader
        {
            get { return this._streamReader; }
        }

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     The first LTP subnode has the node index of 1025 in PST files.
        /// </remarks>
        protected int _internalNodeIndex = 1025;

        protected AbstractNodeDatabase()
        {
            this._nodes = new Dictionary<long, INbtEntry>();
            this._blocks = new SortedDictionary<long, IBBTEntry>();
            this._blockIdsByCrc = new Map<long, long>();
            this._nodeReferencesByBlockId = new Dictionary<long, List<long>>();
            this._subNodeBlocks = new SubNodeBlocks();
            this._largeBlocks = new LargeBlocks();
            this._validator = new NodeDatabaseValidator(this);
            
        }

        internal AbstractNodeDatabase(AbstractPstFile file, Stream stream, IHeader header, IAllocator allocator)
            : this()
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));

            this._file = file;
            _validator.SetValidationResults(file.ValidationResults);
            this.BtPagesManager = new BtPagesManager(file,this);
            this._stream = stream; // validated above
            this._streamReader = new BinaryReader(this._stream);
            this._header = header;
            this._allocator = allocator;
            this.Initialize();
        }

        protected void Initialize()
        {
            this._header.NextPageId = this.GetBidForBidIndex(1);
            this._header.NextBlockId = this.GetBidForBidIndex(2);
        }

        

        /// <summary>
        ///     Gets a NodeID based dictionary of NbtEntries.
        /// </summary>
        public Dictionary<long, INbtEntry> Nodes
        {
            get
            {
                return this._nodes;
            }
        }

        /// <summary>
        ///     Gets a BlockID based dictionary of BBTEntries.
        /// </summary>
        public SortedDictionary<long, IBBTEntry> Blocks
        {
            get
            {
                return this._blocks;
            }
        }

        public NdbConfiguration NdbConfiguration
        {
            get
            {
                return this._ndbConfiguration;
            }
        }

        internal void AddNbtEntry(IBtEntry btEntry, INbtEntry nbtEntry)
        {

            this._nodes.Add(nbtEntry.Nid, nbtEntry);
            this.InvalidateNodesByIndex();
        }

        /// <summary>
        /// </summary>
        /// <param name="btEntry"></param>
        /// <param name="bbtEntry"></param>
        /// <remarks>
        ///     Assign IB to the entry.
        /// </remarks>
        internal void AddBbtEntry(IBtEntry btEntry, IBBTEntry bbtEntry)
        {

            this._blocks.Add(bbtEntry.BlockReference.BlockIdValue, bbtEntry);

            var allocation = this._allocator.Allocate(bbtEntry.UnalignedBlockSize);

            bbtEntry.BlockReference.Position = allocation.AbsoluteOffset.Minimum;
        }

        /// <summary>
        ///     Adds a node to the NDB with the specified NidType, without allocating a data block to it.
        /// </summary>
        /// <param name="nidType"></param>
        /// <returns></returns>
        public Node AddNode(NidType nidType)
        {
            NodeID nodeID = this.AllocateNextNodeId(nidType);

            return this.AddNode(nodeID);
        }

        public Node AddNode(NodeID nodeId)
        {
            return this.AddNode(nodeId, 0);
        }

        public Node AddNode(NodeID nodeId, NodeID parentNodeId)
        {
            var nodeEntry = this.CreateNbtEntry();

            nodeEntry.Nid = nodeId;
            nodeEntry.ParentNid = parentNodeId;
            this.SetHeaderNodeIdCounter(nodeId);
            

            if (!this.Nodes.ContainsKey(nodeId))
            {
                this.Nodes.Add(nodeId, nodeEntry);
                this.InvalidateNodesByIndex();
            }
            

            var node = new Node(nodeEntry);

            return node;
        }

        public Node AddNodeWithData(NidType nidType, byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                return this.AddNodeWithData(nidType, stream,value.Length);
            }
        }
        /// <summary>
        /// </summary>
        /// <param name="nidType"></param>
        /// <param name="value"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public Node AddNodeWithData(NidType nidType, Stream value, long length)
        {
            NodeID nodeId = this.AllocateNextNodeId(nidType);

            return this.AddNodeWithData(nodeId, value, length);
        }

        public Node AddNodeWithData(NodeID nodeId, byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                return this.AddNodeWithData(nodeId, stream, value.Length);
            }
        }

        public Node AddNodeWithData(NodeID nodeId, Stream value, long length)
        {
            var nodeEntry = this.CreateNbtEntry();

            var blockEntry = this.WriteBlockData(value, length,false);

            nodeEntry.Nid = nodeId;
            nodeEntry.BlockIdValue = blockEntry.BlockReference.BlockIdValue;
            this.SetBlockReferenceCountForNode(nodeEntry.BlockIdValue, nodeEntry.Nid);
            this.Nodes.Add(nodeId, nodeEntry);
            this.InvalidateNodesByIndex();

            var node = new Node(nodeEntry);
            node.Block = blockEntry;
            return node;
        }

        /// <summary>
        ///     Adds a subnode with the given NID to a node or subnode, and writes its data. The block that lists the
        ///     subnodes of the parent is written by <see cref="UpdateNodeSubNodes"/>.
        /// </summary>
        /// <returns>The subnode; the existing one when the parent already has a subnode with the NID.</returns>
        internal Subnode AddSubnodeWithNid(INode parent, long nid, byte[] data)
        {
            Subnode subNode;
            if (!parent.SubNodes.TryGetValue(Convert.ToUInt32(nid), out subNode))
            {
                var slEntry = this.CreateSLEntry();
                slEntry.NidValue = nid;
                subNode = new Subnode(slEntry, parent);
                parent.SubNodes.Add(Convert.ToUInt32(nid), subNode);
                this.SetHeaderNodeIdCounter(new NodeID { Value = Convert.ToUInt32(nid) });
            }

            if (data != null)
            {
                this.SetNodeData(subNode, data);
            }

            return subNode;
        }

        /// <summary>
        ///     Copies every block of another node database of the same format into this one, to the same position, with
        ///     the same ID and the same bytes, including the padding and the trailer.
        /// </summary>
        /// <param name="source">The database to copy from.</param>
        /// <param name="registerInModel">
        ///     Whether to enter the blocks into the model (the block index, and the subnode and large data blocks). It
        ///     is not wanted when the B-tree pages are read afterwards: reading them does it, and only the bytes and
        ///     the allocation are needed.
        /// </param>
        internal void CopyBlocksExactlyFrom(AbstractNodeDatabase source, bool registerInModel)
        {
            foreach (var sourceEntry in source.Blocks.Values.OrderBy(x => x.GetBlockStartPosition()).ToArray())
            {
                this.CopyBlockExactly(source, sourceEntry, registerInModel);
            }
        }

        private void CopyBlockExactly(AbstractNodeDatabase source, IBBTEntry sourceEntry, bool registerInModel)
        {
            long blockId = sourceEntry.BlockReference.BlockIdValue;
            if (registerInModel && this._blocks.ContainsKey(blockId))
            {
                return;
            }

            long position = sourceEntry.GetBlockStartPosition();
            int alignedSize = sourceEntry.AlignedBlockSize;

            var raw = new byte[alignedSize];
            source._stream.Position = position;
            int read = 0;
            while (read < alignedSize)
            {
                int count = source._stream.Read(raw, read, alignedSize - read);
                if (count == 0)
                {
                    throw new EndOfStreamException(
                        string.Format("Block 0x{0:X} lies beyond the end of the file that is cloned.", blockId));
                }

                read += count;
            }

            this._allocator.Allocate(alignedSize, position);

            var entry = this.CreateBBTEntry(blockId, position, sourceEntry.UnalignedBlockSize);
            entry.UnalignedBlockSize = sourceEntry.UnalignedBlockSize;
            entry.ReferenceCount = sourceEntry.ReferenceCount;

            // The bytes are copied as they are, so a block that is stored compressed stays compressed.
            var sourceEntry4k = sourceEntry as Unicode4kBBTEntry;
            var entry4k = entry as Unicode4kBBTEntry;
            if (sourceEntry4k != null && entry4k != null)
            {
                entry4k.InflatedSize = sourceEntry4k.InflatedSize;
                entry4k.ExtraFlags = sourceEntry4k.ExtraFlags;
            }

            this._stream.Position = position;
            this._stream.Write(raw, 0, raw.Length);

            if (!registerInModel)
            {
                return;
            }

            this._blocks.Add(blockId, entry);

            if (entry.BlockReference.IsInternal)
            {
                var internalBlockType = this.GetInternalBlockType(entry);
                if (internalBlockType.btype == 1 && internalBlockType.cLevel == 1)
                {
                    this._largeBlocks.XBlocks.Add(blockId, this.GetXBlock(blockId));
                }
                else if (internalBlockType.btype == 1 && internalBlockType.cLevel == 2)
                {
                    this._largeBlocks.XxBlocks.Add(blockId, this.GetXXBlock(blockId));
                }
                else if (internalBlockType.btype == 2 && internalBlockType.cLevel == 0)
                {
                    this._subNodeBlocks.SlBlocks.Add(blockId, this.GetSLBlock(blockId));
                }
                else if (internalBlockType.btype == 2 && internalBlockType.cLevel == 1)
                {
                    this._subNodeBlocks.SiBlocks.Add(blockId, this.GetSIBlock(blockId));
                }
            }
        }

        /// <summary>
        ///     Copies the node entries (NID, data block, subnode block and parent) of another node database of the same
        ///     format into this one, and records the blocks nothing refers to as the source did.
        /// </summary>
        internal void CopyNodeEntriesExactlyFrom(AbstractNodeDatabase source)
        {
            foreach (var sourceEntry in source.Nodes.Values)
            {
                if (this.Nodes.ContainsKey(sourceEntry.Nid))
                {
                    continue;
                }

                var entry = this.CreateNbtEntry();
                entry.Nid = new NodeID { Value = sourceEntry.Nid.Value };
                entry.BlockIdValue = sourceEntry.BlockIdValue;
                entry.SubNodeBlockIdValue = sourceEntry.SubNodeBlockIdValue;
                entry.ParentNid = new NodeID { Value = sourceEntry.ParentNid.Value };

                this.SetHeaderNodeIdCounter(entry.Nid);
                this.Nodes.Add(entry.Nid, entry);
            }

            this.InvalidateNodesByIndex();
            this.RecordBlocksWithUnknownReferences();
        }

        internal void SetNodeData(INode node, byte[] data)
        {
            using (var stream = new MemoryStream(data))
            {
                this.SetNodeData(node,stream);
            }
        }

        internal void SetNodeData(INode node, Stream stream)
        {
            this.SetNodeData(node,new Stream[]{stream});
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="streams"></param>
        /// <remarks>
        ///     Keep track of node - block references.
        ///     If the node already has data set, the old block should be freed and the reference to that block needs to be removed
        /// </remarks>
        public void SetNodeData(INode node, IEnumerable<Stream> streams)
        {
            this.SetNodeData(node, streams, true);
        }

        /// <param name="padBlocks">
        ///     Whether every block is filled with zeros up to the full block size (what the heap writer wants); when false
        ///     every block has exactly the bytes of its stream (a copy of data that is already in blocks).
        /// </param>
        internal void SetNodeData(INode node, IEnumerable<Stream> streams, bool padBlocks)
        {
            bool isSubnode = node is Subnode;

            var blockEntry = this.WriteBlockData(streams, isSubnode, padBlocks);

            //If the node already has data and it is not the same block id
            if (node.BlockIdValue != 0 && node.BlockIdValue != blockEntry.BlockReference.BlockIdValue)
            {
                // The references of a subnode are counted in the block (see below); those of nodes are listed by block
                // and added when the counts are set, so the block of a node keeps its count here.
                if (node is Subnode && this.Blocks.ContainsKey(node.BlockIdValue))
                {
                    var oldBlockEntry = this.Blocks[node.BlockIdValue];

                    oldBlockEntry.ReferenceCount--;
                }

                // Nodes can share a block (the same empty table is stored once): the block is only released when no other
                // node refers to it.
                bool referencedByOtherNodes = false;
                if (this.NodeReferencesByBlockId.ContainsKey(node.BlockIdValue))
                {
                    var nodeReferences = this.NodeReferencesByBlockId[node.BlockIdValue];
                    if (node is Node)
                    {
                        if (nodeReferences.Contains(((Node)node).NbtEntry.Nid))
                        {
                            nodeReferences.Remove(((Node)node).NbtEntry.Nid);
                        }
                    }

                    referencedByOtherNodes = nodeReferences.Count > 0;
                }

                // In a file that was opened the blocks that nothing refers to any more are freed when it is written, with
                // the reference counts calculated again.
                if (!referencedByOtherNodes && !this.BtPagesManager.HasPages)
                {
                    this.FreeBlock(node.BlockIdValue);
                }
            }
            node.BlockIdValue = blockEntry.BlockReference.BlockIdValue;

            if (node is Node)
            {
                this.SetBlockReferenceCountForNode(node.BlockIdValue,((Node)node).NbtEntry.Nid);
            }
            else if(node is Subnode)
            {
                blockEntry.ReferenceCount++;
            }
            
            node.Block = blockEntry;
        }

        public void SetNodeData(INode node, byte[] data, long blockIdValue, long position)
        {
            byte[] blockData = (byte[])data.Clone();

            // The data is encoded the way the header of the file says: not at all (0), permuted (1) or cyclic (2).
            if (this._header.CryptMethod == 1)
            {
                blockData = CompressibleEncoder.Encode(blockData);
            }
            else if (this._header.CryptMethod == 2)
            {
                CyclicEncoder.Encode(blockData, (uint)blockIdValue);
            }

            long crc = Convert.ToInt64(Crc32.Compute(blockData));

            var blockEntry = this.WriteSingleBlockData(blockData, blockData.Length, blockIdValue, position, crc);

            node.Block = blockEntry;
            node.BlockIdValue = blockIdValue;

            if (node is Node)
            {
                this.SetBlockReferenceCountForNode(node.BlockIdValue, ((Node)node).NbtEntry.Nid);
            }
            else if (node is Subnode)
            {
                blockEntry.ReferenceCount++;
            }

            
        }

        /// <summary>
        ///     Collects and sets the node references for the given block id.
        /// </summary>
        /// <param name="blockId"></param>
        /// <param name="nid"></param>
        /// <remarks>
        ///     
        /// </remarks>
        internal void SetBlockReferenceCountForNode(long blockId, long nid)
        {
           
            if (!this.NodeReferencesByBlockId.ContainsKey(blockId))
            {
                this.NodeReferencesByBlockId.Add(blockId,new List<long>());
            }

            var nodeReferences = this.NodeReferencesByBlockId[blockId];
            if (!nodeReferences.Contains(nid))
            {
                nodeReferences.Add(nid);
            }
        }

        
        /// <summary>
        ///     
        /// </summary>
        /// <param name="value"></param>
        /// <param name="length"></param>
        /// <param name="subNodeDataArguments"></param>
        /// <param name="nidType">The nid type used by the operation.</param>
        /// <remarks>
        ///     Add the sub node data first, then create the SL or SI blocks.
        /// </remarks>
        public Node AddNodeAndSubnodesWithData(NidType nidType, Stream value, long length, NodeCreationArguments subNodeDataArguments)
        {
            var parentNode = this.AddNodeWithData(nidType, value, length);
            this.AddSubnodesToNode(parentNode,subNodeDataArguments);
            return parentNode;
        }

        /// <summary>
        ///     Creates a subnode of a node, or of a subnode (the attachment of a message has the embedded message as its
        ///     subnode, and the embedded message has its own recipient table, attachment table and attachments).
        /// </summary>
        internal Subnode CreateSubnodeOnNode(INode parentNode, NidType nidType)
        {
            var nodeID = this.AssignSubNodeID(nidType);
            var slEntry = this.CreateSLEntry();
            slEntry.NidValue = nodeID;
            var subNode = new Subnode(slEntry, parentNode);
            parentNode.SubNodes.Add(nodeID.Value,subNode);
            return subNode;
        }

        /// <summary>
        ///     Adds subnodes to a node with the specified arguments including data.
        /// </summary>
        /// <param name="parentNode"></param>
        /// <param name="subNodeDataArguments">Contains the subnodetypes and data.</param>
        /// <returns></returns>
        internal Subnode[] AddSubnodesToNode(Node parentNode, NodeCreationArguments subNodeDataArguments)
        {
            var result = new List<Subnode>();
            var subNodesWithData = new Dictionary<NodeID, IBBTEntry>();
            var slEntries = new List<ISLEntry>();

            //Creates the new SLEntries and write the subnode data to blocks
            this.CreateSLEntriesAndWriteSubnodeBlockData(subNodeDataArguments.NidTypeDataPairs, slEntries, subNodesWithData);

            // The node's existing subnodes stay; the old subnode block (SL, or SI with its SL blocks) is replaced by one that
            // lists the old and the new entries.
            long oldSubNodeBlockId = parentNode.NbtEntry.SubNodeBlockIdValue;
            var allEntries = this.ReadSubNodeEntriesOfBlock(oldSubNodeBlockId);
            allEntries.AddRange(slEntries);

            var subNodeBlockEntry = this.WriteSubNodeBlocks(allEntries);
            this.RemoveSubNodeBlocks(oldSubNodeBlockId);
            parentNode.NbtEntry.SubNodeBlockIdValue = subNodeBlockEntry.BlockReference.BlockIdValue;

            //Add the new SLEntries as subnodes to maintain consistency
            foreach (var slEntry in slEntries)
            {
                var subNode = new Subnode(slEntry, parentNode);
                //Update the node item
                subNode.Block = subNodesWithData[Convert.ToUInt32(slEntry.NidValue)];
                parentNode.SubNodes.Add(Convert.ToUInt32(slEntry.NidValue), subNode);

                result.Add(subNode);
            }

            return result.ToArray();
        }

        internal Subnode[] AddSubnodesToSubnode(Subnode parentNode, NodeCreationArguments subNodeDataArguments)
        {
            var result = new List<Subnode>();
            var subNodesWithData = new Dictionary<NodeID, IBBTEntry>();
            var slEntries = new List<ISLEntry>();

            this.CreateSLEntriesAndWriteSubnodeBlockData(subNodeDataArguments.NidTypeDataPairs, slEntries, subNodesWithData);

            var slBlockEntry = this.CreateAndWriteSLBlock(slEntries);

            parentNode.SlEntry.SubNodeBlockIdValue = slBlockEntry.BlockReference.BlockIdValue;

            foreach (var slEntry in slEntries)
            {
                var subNode = new Subnode(slEntry, parentNode);
                
                subNode.Block = subNodesWithData[Convert.ToUInt32(slEntry.NidValue)];
                parentNode.SubNodes.Add(Convert.ToUInt32(slEntry.NidValue), subNode);

                result.Add(subNode);
            }

            return result.ToArray();
        }

        /// <summary>
        ///     Writes data to subnode blocks and creates the corresponding SLEntries.
        /// </summary>
        /// <param name="nidTypeDataPairs"></param>
        /// <param name="slEntries">An empty list of SLEntries to be filled.</param>
        /// <param name="subNodesWithData"></param>
        private void CreateSLEntriesAndWriteSubnodeBlockData(List<NidTypeDataPair> nidTypeDataPairs, List<ISLEntry>  slEntries, Dictionary<NodeID, IBBTEntry> subNodesWithData)
        {
            foreach (var nidTypeDataPair in nidTypeDataPairs)
            {
                var slEntry = this.CreateSLEntry();
                NodeID nodeId = this.AssignSubNodeID(nidTypeDataPair.NidType);
                
                var blockEntry = this.WriteBlockData(nidTypeDataPair.Data,true);
                blockEntry.ReferenceCount++;
                subNodesWithData.Add(nodeId, blockEntry);

                slEntry.NidValue = nodeId.Value;
                slEntry.BlockIdValue = blockEntry.BlockReference.BlockIdValue;
                slEntry.SubNodeBlockIdValue = 0;

                slEntries.Add(slEntry);

                this._subNodeBlocks.SlEntryReferencesByBlockId.Add(blockEntry.BlockReference.BlockIdValue, slEntry);
            }
        }

        /// <summary>
        ///     Gets a subnode ID for the specified Nid Type, and increments the internal subnode index counter.
        /// </summary>
        /// <param name="nidType">The nid type used by the operation.</param>
        /// <returns></returns>
        internal NodeID AssignSubNodeID(NidType nidType)
        {
            NodeID nodeId;
            if (this.IsSpecialInternalNid(nidType))
            {
                nodeId = new NodeID();
                if (nidType == NidType.NID_TYPE_ATTACHMENT_TABLE)
                {
                    nodeId.Value = (uint)SpecialInternalNid.NID_ATTACHMENT_TABLE;
                }
                else if (nidType == NidType.NID_TYPE_RECIPIENT_TABLE)
                {
                    nodeId.Value = (uint)SpecialInternalNid.NID_RECIPIENT_TABLE;
                }
                else
                {
                    throw new ArgumentException(string.Format("Invalid Special Internal Nid {0} for subnode.", nidType));
                }
            }
            else
            {
                nodeId = this.AllocateNextNodeId(nidType);
                //nodeId.NidType = nidType;
                //nodeId.NidIndex = Convert.ToUInt32(this._internalNodeIndex);
                //this._internalNodeIndex++;
            }
            return nodeId;
        }

        private IBBTEntry CreateAndWriteSIBlock(List<ISLEntry> slEntries, int maximumNumberOfEntries)
        {
            var siEntries = new List<ISIEntry>();
            foreach (var slEntryBatch in slEntries.OrderBy(x => x.NidValue).GroupEveryShrinkLastAsArrays(maximumNumberOfEntries))
            {
                var batch = slEntryBatch.ToList();
                IBBTEntry slBlockBBTEntry = this.CreateAndWriteSLBlock(batch);

                ISIEntry siEntry = this.CreateSIEntry();
                // The key is the smallest NID of the SL block the entry points to.
                siEntry.Nid = batch[0].NidValue;
                siEntry.DataBid = slBlockBBTEntry.BlockReference.BlockIdValue;
                siEntries.Add(siEntry);
            }
            IBBTEntry siBlockBBTEntry = this.CreateAndWriteSIBlock(siEntries);
            return siBlockBBTEntry;
        }

        /// <summary>
        ///     Writes the blocks that list the subnodes of a node: one SL block when the entries fit into it, otherwise
        ///     SL blocks under an SI block.
        /// </summary>
        /// <returns>The entry of the block the node refers to.</returns>
        private IBBTEntry WriteSubNodeBlocks(List<ISLEntry> entries)
        {
            int entriesPerSlBlock = this.CreateSLBlock().MaximumNumberOfEntries;
            if (entries.Count <= entriesPerSlBlock)
            {
                return this.CreateAndWriteSLBlock(entries);
            }

            int entriesPerSiBlock = this.CreateSIBlock().MaximumNumberOfEntries;
            if (entries.Count > (long)entriesPerSlBlock * entriesPerSiBlock)
            {
                throw new InvalidOperationException(
                    string.Format("A node cannot have more than {0} subnodes.", (long)entriesPerSlBlock * entriesPerSiBlock));
            }

            return this.CreateAndWriteSIBlock(entries, entriesPerSlBlock);
        }

        /// <summary>
        ///     Gets the entries of the subnode block (SL, or SI with its SL blocks); an empty list for block 0.
        /// </summary>
        /// <remarks>
        ///     The entries are the objects the node's subnodes use, so they show the current state in memory.
        /// </remarks>
        private List<ISLEntry> ReadSubNodeEntriesOfBlock(long subNodeBlockId)
        {
            var entries = new List<ISLEntry>();
            if (subNodeBlockId != 0)
            {
                foreach (var slBlock in this.GetSubSLBlocks(subNodeBlockId))
                {
                    entries.AddRange(slBlock.Entries);
                }
            }

            return entries;
        }

        /// <summary>
        ///     Reads the entries of the subnode block (SL, or SI with its SL blocks) as they are stored in the file; an
        ///     empty list for block 0.
        /// </summary>
        private List<ISLEntry> ReadStoredSubNodeEntries(long subNodeBlockId)
        {
            var entries = new List<ISLEntry>();
            if (subNodeBlockId == 0)
            {
                return entries;
            }

            if (this._subNodeBlocks.SiBlocks.ContainsKey(subNodeBlockId))
            {
                foreach (var siEntry in this.GetSIBlock(subNodeBlockId).Entries)
                {
                    entries.AddRange(this.GetSLBlock(siEntry.DataBid).Entries);
                }
            }
            else
            {
                entries.AddRange(this.GetSLBlock(subNodeBlockId).Entries);
            }

            return entries;
        }

        /// <summary>
        ///     Frees the subnode block of a node: the SL block, or the SI block and the SL blocks it points to. The blocks
        ///     of the subnodes themselves stay.
        /// </summary>
        private void RemoveSubNodeBlocks(long subNodeBlockId)
        {
            if (subNodeBlockId == 0)
            {
                return;
            }

            ISIBlock siBlock;
            if (this._subNodeBlocks.SiBlocks.TryGetValue(subNodeBlockId, out siBlock))
            {
                foreach (var siEntry in siBlock.Entries.ToList())
                {
                    this.RemoveSingleBlock(siEntry.DataBid);
                }
            }

            this.RemoveSingleBlock(subNodeBlockId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="slEntries"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Entries should be written in ascending NID order.
        /// </remarks>
        private IBBTEntry CreateAndWriteSLBlock(List<ISLEntry> slEntries)
        {

            var slBlock = this.CreateSLBlock();
            int maximumNumberOfEntries = slBlock.MaximumNumberOfEntries;

            if (slEntries.Count > maximumNumberOfEntries)
            {
                throw new ArgumentException("Number of SL entries exceeds maximum supported by the SL block.", nameof(slEntries));
            }

            slBlock.EntryCount = slEntries.Count;
            slBlock.Entries.AddRange(slEntries.OrderBy(x=>x.NidValue));

            var blockIdValue = this.AllocateNextBlockId(true);
            
            //TODO Should this be TotalSize?
            ushort slBlockSize = Convert.ToUInt16(slBlock.TotalSize);

            var allocation = this._allocator.Allocate(slBlock.TotalSize);

            long ib = allocation.AbsoluteOffset.Minimum;

            var entry = this.CreateBBTEntry(blockIdValue, ib, slBlockSize);
            entry.UnalignedBlockSize = slBlockSize - slBlock.BlockTrailer.Size;
            entry.ReferenceCount = 2;
       
            slBlock.BlockTrailer.BlockId.BlockIdValue = blockIdValue;
            slBlock.BlockTrailer.BlockDataSize = slBlockSize - slBlock.BlockTrailer.Size;
            slBlock.BlockTrailer.BlockSignature = BlockSignature.ComputeSignature(entry.BlockReference);

            using (var slblockDataStream = new MemoryStream())
            {
                slBlock.WriteData(new BinaryWriter(slblockDataStream));
                slblockDataStream.Position = 0;
                slBlock.BlockTrailer.Crc = Convert.ToInt64(Crc32.Compute(slblockDataStream));
            }

            this._stream.Position = allocation.AbsoluteOffset.Minimum;

            slBlock.Write(new BinaryWriter(this._stream));

            this._blocks.Add(entry.BlockReference.BlockIdValue, entry);

            this._subNodeBlocks.SlBlocks.Add(blockIdValue, slBlock);
            return entry;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="node"></param>
        /// <remarks>
        ///     First we update the possible subnodes.
        ///     TODO: Unit Test with creating sub-sub node with two LTPs. In these scenario the block id reference was not updated when adding the second LTP.
        /// </remarks>
        internal void UpdateNodeSubNodes(INode node)
        {
            foreach (var subNode in node.SubNodes.Values)
            {
                if (subNode.SubNodes.Count > 0)
                {
                    this.UpdateNodeSubNodes(subNode);
                }
            }
            long subNodeBlockId = node.NodeEntry.SubNodeBlockIdValue;
            var existingEntries = new Dictionary<long, ISLEntry>();
            foreach (var existing in this.ReadStoredSubNodeEntries(subNodeBlockId))
            {
                existingEntries[existing.NidValue] = existing;
            }

            // What the node's subnodes are now, against what the subnode block lists.
            var desiredEntries = new List<ISLEntry>();
            bool changed = node.SubNodes.Count != existingEntries.Count;
            foreach (var subNode in node.SubNodes.Values)
            {
                var slEntry = this.CreateSLEntry();
                slEntry.NidValue = subNode.Nid;
                slEntry.BlockIdValue = subNode.BlockIdValue;
                slEntry.SubNodeBlockIdValue = subNode.SlEntry.SubNodeBlockIdValue;
                desiredEntries.Add(slEntry);

                ISLEntry listed;
                if (!existingEntries.TryGetValue(slEntry.NidValue, out listed)
                    || listed.BlockIdValue != slEntry.BlockIdValue
                    || listed.SubNodeBlockIdValue != slEntry.SubNodeBlockIdValue)
                {
                    changed = true;
                }
            }

            if (changed && (desiredEntries.Count > 0 || subNodeBlockId != 0))
            {
                if (desiredEntries.Count > 0)
                {
                    var subNodeBlockEntry = this.WriteSubNodeBlocks(desiredEntries);
                    node.NodeEntry.SubNodeBlockIdValue = subNodeBlockEntry.BlockReference.BlockIdValue;
                }
                else
                {
                    node.NodeEntry.SubNodeBlockIdValue = 0;
                }

                this.RemoveSubNodeBlocks(subNodeBlockId);
            }
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="slEntries"></param>
        /// <param name="subNodeBlockIdValue"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Read the existing SIBlock.
        ///     Collect the existing and the new slEntries.
        ///     Create a new SIBlock.
        /// </remarks>
        private IBBTEntry UpdateAndWriteSLBlock(List<ISLEntry> slEntries, long subNodeBlockIdValue)
        {
            var slBlock = this.GetSLBlock(subNodeBlockIdValue);
            var allEntries = new List<ISLEntry>();
            //TODO This should be check on upper to method to determine whether to create SIBlock
            if (slBlock.EntryCount + slEntries.Count > slBlock.MaximumNumberOfEntries)
            {
                throw new InvalidOperationException("Combined SL entries exceed maximum for SL block.");
            }
            allEntries.AddRange(slBlock.Entries);
            allEntries.AddRange(slEntries);

            return this.CreateAndWriteSLBlock(allEntries);
        }

        internal ISLBlock GetSLBlock(long blockIdValue)
        {
            if (!this.CreateBlockId(blockIdValue).IsInternal)
            {
                throw new InvalidOperationException("Expected internal block id when retrieving SL Block.");
            }
            var slBlock = this.CreateSLBlock();
            var stream = this.GetSingleBlockStream(this.File.Stream,
                this.GetBlockEntryByBID(blockIdValue).Value);
            var reader = new BinaryReader(stream);
            slBlock.Read(reader);
            return slBlock;
        }

        internal ISIBlock GetSIBlock(long blockIdValue)
        {
            if (!this.CreateBlockId(blockIdValue).IsInternal)
            {
                throw new InvalidOperationException("Expected internal block id when retrieving SI Block.");
            }
            var slBlock = this.CreateSIBlock();
            var stream = this.GetSingleBlockStream(this.File.Stream,
                this.GetBlockEntryByBID(blockIdValue).Value);
            var reader = new BinaryReader(stream);
            slBlock.Read(reader);
            return slBlock;
        }

        internal IXBlock GetXBlock(long blockIdValue)
        {
            if (!this.CreateBlockId(blockIdValue).IsInternal)
            {
                throw new InvalidOperationException("Expected internal block id when retrieving X Block.");
            }
            var xBlock = this.CreateXBlock();
            var stream = this.GetSingleBlockStream(this.File.Stream,
                this.GetBlockEntryByBID(blockIdValue).Value);
            var reader = new BinaryReader(stream);
            xBlock.Read(reader, this._validator.Results);
            return xBlock;
        }

        internal IXXBlock GetXXBlock(long blockIdValue)
        {
            if (!this.CreateBlockId(blockIdValue).IsInternal)
            {
                throw new InvalidOperationException("Expected internal block id when retrieving XX Block.");
            }
            var xxBlock = this.CreateXXBlock();
            var stream = this.GetSingleBlockStream(this.File.Stream,
                this.GetBlockEntryByBID(blockIdValue).Value);
            var reader = new BinaryReader(stream);
            xxBlock.Read(reader, this._validator.Results);
            return xxBlock;
        }


        private IBBTEntry CreateAndWriteSIBlock(List<ISIEntry> siEntries)
        {
            var siBlock = this.CreateSIBlock();
            int maximumNumberOfEntries = siBlock.MaximumNumberOfEntries;

            if (siEntries.Count > maximumNumberOfEntries)
            {
                throw new ArgumentException("Number of SI entries exceeds maximum supported by the SI block.", nameof(siEntries));
            }

            siBlock.EntryCount = siEntries.Count;
            siBlock.Entries.AddRange(siEntries);

            var blockIdValue = this.AllocateNextBlockId(true);
            int dataSize = siBlock.Size - siBlock.BlockTrailer.Size;

            var allocation = this._allocator.Allocate(siBlock.Size);

            long ib = allocation.AbsoluteOffset.Minimum;

            var entry = this.CreateBBTEntry(blockIdValue, ib, dataSize);
            entry.ReferenceCount = 2;
            entry.UnalignedBlockSize = dataSize;
            siBlock.BlockTrailer.BlockId.BlockIdValue = blockIdValue;
            siBlock.BlockTrailer.BlockDataSize = dataSize;
            siBlock.BlockTrailer.BlockSignature = BlockSignature.ComputeSignature(entry.BlockReference);

            using (var siBlockDataStream = new MemoryStream())
            {
                siBlock.WriteData(new BinaryWriter(siBlockDataStream));
                siBlockDataStream.Position = 0;
                siBlock.BlockTrailer.Crc = Convert.ToInt64(Crc32.Compute(siBlockDataStream));
            }

            this._stream.Position = allocation.AbsoluteOffset.Minimum;

            siBlock.Write(new BinaryWriter(this._stream));

            this._blocks.Add(entry.BlockReference.BlockIdValue, entry);

            this._subNodeBlocks.SiBlocks.Add(blockIdValue, siBlock);

            return entry;
        }

        /// <summary>
        ///     Returns whether the given NID type is a special internal NID.
        /// </summary>
        /// <param name="nidType"></param>
        /// <returns></returns>
        /// <remarks>
        ///     NID_TYPE_ATTACHMENT_TABLE and NID_TYPE_RECIPIENT_TABLE are considered as special internal NIDs.
        /// </remarks>
        private bool IsSpecialInternalNid(NidType nidType)
        {
            if (nidType == NidType.NID_TYPE_ATTACHMENT_TABLE)
            {
                return true;
            }
            else if (nidType == NidType.NID_TYPE_RECIPIENT_TABLE)
            {
                return true;
            }
            return false;
        }

        public Node AddOrGetNode(NodeID nodeId)
        {
            var foundNodeEntry = this.GetNodeEntryByNID(nodeId);
            if (!foundNodeEntry.IsFound)
            {
                return this.AddNode(nodeId);
            }
            return this.GetNode(foundNodeEntry.Value);
        }

        internal long AllocateNextBlockId()
        {
            return this.AllocateNextBlockId(false);
        }

        internal long AllocateNextBlockId(bool isInternal)
        {
            var result = this.PeekNextBlockId();
            this._lastAllocatedBid = result;
            this._header.NextBlockId = this.GetIncrementedNextBid(Math.Max(this._lastAllocatedBid, this._header.NextPageId), false);
            var nextPageId = this._lastAllocatedBid + 1;
            this._header.NextPageId = nextPageId;
            if (isInternal)
            {
                result = BitManipulation.SetBit(result, 1, true);
            }
            return result;
        }

        private NodeID AllocateNextNodeId(NidType nidType)
        {
            var result = this.PeekNextNodeId(nidType);

            this._header.NodeIdCounters[(int)nidType] = this._header.NodeIdCounters[(int)nidType] + 1;
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nodeId"></param>
        /// <remarks>
        ///     Allocated NodeIDs start from 0x8000. Should store only NodeIDs higher than that.
        /// </remarks>
        internal void SetHeaderNodeIdCounter(NodeID nodeId)
        {
            var currentCounter = this._header.NodeIdCounters[(int)nodeId.NidType];


            if (currentCounter<nodeId.NidIndex)
            {
                this._header.NodeIdCounters[(int)nodeId.NidType] = nodeId.NidIndex;
            }
            
        }


        

        /// <summary>
        ///     Sets the reference count of the block based on the actual number of references.
        /// </summary>
        /// <param name="bbtEntries"></param>
        internal void SetBBtEntryReferenceCounts(IEnumerable<IBBTEntry> bbtEntries)
        {
            var bbtEntryArray = bbtEntries.ToArray();
            foreach (var bbtEntry in bbtEntryArray)
            {
                int nodeReferenceCount = 0;
                if(this.NodeReferencesByBlockId.ContainsKey(bbtEntry.BlockReference.BlockIdValue))
                {
                    nodeReferenceCount = this.NodeReferencesByBlockId[bbtEntry.BlockReference.BlockIdValue].Count;
                }
                
                bbtEntry.ReferenceCount += Convert.ToUInt16(nodeReferenceCount);

                if (bbtEntry.ReferenceCount == 1)
                {
                    //TODO Why there are unreferenced blocks?
                    this.RemoveSingleBlock(bbtEntry.BlockReference.BlockIdValue);
                }
            }
        }

        /// <summary>
        ///     Sets the reference count of every block entry from the references that exist, before the B-tree pages are
        ///     built again.
        /// </summary>
        /// <remarks>
        ///     A referenced block gets the number of its references plus one, as in a file written by Outlook. A block
        ///     nothing references is freed. The exception are the blocks that nothing referenced, as far as this model
        ///     can tell, when the file was opened, although their stored count said they were referenced: the file
        ///     knows something the model does not, and freeing such a block would lose data.
        /// </remarks>
        internal void ReconcileBlockReferenceCounts()
        {
            // Freeing a block that refers to others (an X block, a subnode block) takes away their references, so the
            // counts are calculated again until no block is freed.
            bool freedAny;
            Dictionary<long, int> references;
            do
            {
                freedAny = false;
                references = this.GetBlockReferenceCounts();
                foreach (var entry in this.Blocks.Values.ToArray())
                {
                    long blockId = entry.BlockReference.BlockIdValue;
                    if (!references.ContainsKey(blockId) && !this._blocksWithUnknownReferences.Contains(blockId))
                    {
                        this.RemoveSingleBlock(blockId);
                        freedAny = true;
                    }
                }
            }
            while (freedAny);

            foreach (var entry in this.Blocks.Values)
            {
                int referenceCount;
                if (references.TryGetValue(entry.BlockReference.BlockIdValue, out referenceCount))
                {
                    entry.ReferenceCount = Convert.ToUInt16(referenceCount + 1);
                }
            }
        }

        /// <summary>
        ///     Remembers the blocks that the file says are referenced, but that this model finds no reference to.
        /// </summary>
        internal void RecordBlocksWithUnknownReferences()
        {
            var references = this.GetBlockReferenceCounts();
            foreach (var entry in this.Blocks.Values)
            {
                if (entry.ReferenceCount > 1 && !references.ContainsKey(entry.BlockReference.BlockIdValue))
                {
                    this._blocksWithUnknownReferences.Add(entry.BlockReference.BlockIdValue);
                }
            }
        }

        private readonly HashSet<long> _blocksWithUnknownReferences = new HashSet<long>();

        internal IBlockReference CreateAndAllocatePage()
        {
            var result = this.CreateBlockReference();
            result.Position = this._allocator.AllocatePage();
            result.BlockIdValue = this._header.NextPageId;
            this._lastAllocatedBid = result.BlockIdValue;

            this._header.NextBlockId = this.GetIncrementedNextBid(Math.Max(this._lastAllocatedBid, this._header.NextPageId), false);
            var nextPageId = this._lastAllocatedBid + 1;
            this._header.NextPageId = nextPageId;
            return result;
        }

        //internal bool IsExistingBid(long bid)
        //{
        //    if (this._blocks.ContainsKey(bid))
        //    {
                
        //    }
        //}

        internal abstract IBlockId CreateBlockId();

        internal abstract IBlockId CreateBlockId(long blockIdValue);

        internal abstract IBlockReference CreateBlockReference();

        internal abstract IIntermediateBTPage CreateIntermediateBtPage();

        internal abstract INBTPage CreateNbtPage();

        internal abstract IBbtPage CreateBbtPage();

        internal abstract IBtEntry CreateBtEntry();

        internal abstract IBBTEntry CreateBBTEntry(long bid, long ib, int size);

        internal abstract INbtEntry CreateNbtEntry();

        internal abstract IBlockTrailer CreateBlockTrailer();

        internal abstract IPageTrailer CreatePageTrailer();

        internal abstract ISIBlock CreateSIBlock();

        internal abstract ISIEntry CreateSIEntry();

        internal abstract ISLBlock CreateSLBlock();

        internal abstract ISLEntry CreateSLEntry();

        internal abstract IXBlock CreateXBlock();

        internal abstract IXXBlock CreateXXBlock();

        internal abstract long GetIncrementedNextBid(long nextBid, bool isInternal);

        /// <summary>
        ///     Gets a class represententing the internal block type stored on the block specified by the entry.
        /// </summary>
        /// <param name="bbtEntry"></param>
        /// <returns></returns>
        internal InternalBlockType GetInternalBlockType(IBBTEntry bbtEntry)
        {
            var stream = this.GetSingleBlockDataStream(File.Stream, bbtEntry);
            var reader = new BinaryReader(stream);

            var result = new InternalBlockType();
            result.Read(reader);
            return result;
        }

        internal abstract long GetBidForBidIndex(long bidIndex);
        
       

        public void FillSubnodesAndBlocks(Subnode node, Node rootNode)
        {
            foreach (ISLEntry subNodeEntry in this.GetSubNodeEntries(node.SlEntry))
            {
                var subNode = new Subnode(subNodeEntry, rootNode);

                subNode.Block = this.GetBlockEntryByBID(subNodeEntry.BlockIdValue).Value;
                
                node.SubNodes.Add(Convert.ToUInt32(subNodeEntry.NidValue), subNode);

                this.FillSubnodesAndBlocks(subNode, rootNode);
            }
        }

        /// <summary>
        ///     Frees the block specified by the BID.
        /// </summary>
        /// <param name="blockId">The block id identifier.</param>
        /// <remarks>
        ///     If the block referred by the BID is a X or XX Block, then all underlying blocks are deleted.
        /// </remarks>
        public void FreeBlock(long blockId)
        {
            this.GetDataBlockBids(blockId).ForEach(x=> this.FreeSingleBlock(x));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="blockId"></param>
        /// <remarks>
        ///     If a Byte value is 0, decreasing it will set it to 65536
        /// </remarks>
        private void FreeSingleBlock(long blockId)
        {
          
            var entry = this.Blocks[blockId];
            if (entry.ReferenceCount > 0)
            {
                entry.ReferenceCount--;
            }
            
            if (entry.ReferenceCount == 0)
            {
                this.RemoveSingleBlock(blockId);
            }
        }

        /// <summary>
        ///     Deletes a node from the node database.
        /// </summary>
        /// <param name="nid">The nid identifier.</param>
        /// <remarks>
        ///     Enumerate all blocks of the node in case it is an X or XX block.
        ///     Reference MS-PST 2.6.1.2.7 Deleting a Node
        /// </remarks>
        public void RemoveNode(long nid)
        {
            if (!this.Nodes.ContainsKey(nid))
            {
                throw new ArgumentException(string.Format("Node with Id: {0} not found.", nid));
            }

            var entry = this.Nodes[nid];
            var node = this.GetNode(entry);

            node.SubNodes.Values.ForEach(x => this.RemoveSubnode(x));

            // Another node can share the data block (the same data is stored once): it is only released with the last node.
            List<long> referencingNodes;
            bool sharedWithOtherNodes = false;
            if (node.BlockIdValue != 0 && this.NodeReferencesByBlockId.TryGetValue(node.BlockIdValue, out referencingNodes))
            {
                referencingNodes.Remove(nid);
                sharedWithOtherNodes = referencingNodes.Count > 0;
            }

            if (!sharedWithOtherNodes)
            {
                foreach (var blockId in this.GetDataBlockBids(node.BlockIdValue))
                {
                    var blockEntry = this.GetBlockEntryByBID(blockId).Value;
                    this.ReleaseBlockOfRemovedItem(blockEntry);
                }
            }

            this.Nodes.Remove(nid);
            this.InvalidateNodesByIndex();
        }

        /// <summary>
        ///     Deletes the specified subnode.
        /// </summary>
        /// <param name="subnode"></param>
        /// <remarks>
        ///     Iteratively delete all subnodes in the subtree (instead of recursing) to avoid
        ///     stack overflows on deeply nested or cyclic subnode trees in crafted PST files.
        ///     Free the blocks of each subnode.
        /// </remarks>
        private void RemoveSubnode(Subnode subnode)
        {
            const int MaxDepth = 500;

            var visited = new HashSet<long>();
            var stack = new Stack<Subnode>();
            stack.Push(subnode);

            while (stack.Count > 0)
            {
                if (stack.Count > MaxDepth)
                {
                    break;
                }

                var current = stack.Pop();

                if (!visited.Add(current.Nid))
                {
                    continue;
                }

                foreach (var child in current.SubNodes.Values)
                {
                    stack.Push(child);
                }

                foreach (var blockId in this.GetDataBlockBids(current.BlockIdValue))
                {
                    var blockEntry = this.GetBlockEntryByBID(blockId).Value;
                    if (blockEntry == null)
                    {
                        continue;
                    }
                    this.ReleaseBlockOfRemovedItem(blockEntry);
                }
            }
        }

        /// <summary>
        ///     Frees a block of a node or subnode that was removed.
        /// </summary>
        /// <remarks>
        ///     Once the B-trees have been built, or read, the blocks that nothing refers to any more are freed when the
        ///     file is written, from the references that exist then. Freeing the block here would also free a block
        ///     that another node shares with the removed one: identical blocks are stored once.
        /// </remarks>
        private void ReleaseBlockOfRemovedItem(IBBTEntry blockEntry)
        {
            if (this.BtPagesManager.HasPages)
            {
                return;
            }

            this.RemoveSingleBlock(blockEntry.BlockReference.BlockIdValue);
        }

        /// <summary>
        ///     Removes a single subnode (and its subtree) from a parent node,
        ///     freeing all associated blocks and removing the dictionary entry.
        /// </summary>
        /// <param name="parentNode">The node that owns the subnode.</param>
        /// <param name="subnodeNid">The NID of the subnode to remove.</param>
        internal void RemoveSubnodeFromNode(INode parentNode, uint subnodeNid)
        {
            if (!parentNode.SubNodes.ContainsKey(subnodeNid))
            {
                return;
            }
            var subnode = parentNode.SubNodes[subnodeNid];
            RemoveSubnode(subnode);
            parentNode.SubNodes.Remove(subnodeNid);
        }

        private void RemoveSingleBlock(long blockId)
        {
            if (this.Blocks.ContainsKey(blockId))
            {
                var entry = this.Blocks[blockId];
                this.Blocks.Remove(blockId);

                this._allocator.Free(entry.GetBlockStartPosition(), entry.AlignedBlockSize);
            }

            this._subNodeBlocks.SlBlocks.Remove(blockId);
            this._subNodeBlocks.SiBlocks.Remove(blockId);
            this._largeBlocks.XBlocks.Remove(blockId);
            this._largeBlocks.XxBlocks.Remove(blockId);

            if (this._blockIdsByCrc.Reverse.ContainsKey(blockId))
            {
                this._blockIdsByCrc.RemoveByReverseKey(blockId);
            }
            
        }

        private void RemoveSLBlock(long blockId)
        {
            
        }

        public byte[] GetBlockData(INode node)
        {
            using (var stream = new MemoryStream())
            {
                var blockStream = this.GetBlockStream(node);
                blockStream.CopyTo(stream);
                return stream.ToArray();
            }
        }

        /// <summary>
        /// </summary>
        /// <param name="blockId">The block id identifier.</param>
        /// <returns></returns>
        public Found<IBBTEntry> GetBlockEntryByBID(long blockId)
        {
            if (this._blocks.ContainsKey(blockId))
            {
                return new Found<IBBTEntry>(true, this.Blocks[blockId]);
            }

            // Bit 0 of a BID is not part of the block's identity (see BlockIdNormalizer). References read
            // through the SL/SI/X/XX entry classes are already normalised; this covers any other caller.
            long normalizedBlockId = BlockIdNormalizer.ClearReservedBit(blockId);
            if (normalizedBlockId != blockId && this._blocks.ContainsKey(normalizedBlockId))
            {
                return new Found<IBBTEntry>(true, this.Blocks[normalizedBlockId]);
            }

            return new Found<IBBTEntry>(false);
        }

        /// <summary>
        ///     Gets the stream of data for the specified node.
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        /// <remarks>
        ///     If the block data is encrypted, then a decrypted stream is created.
        ///     If the block is X or XX block then a chained stream is created with all the data.
        /// </remarks>
        public Stream GetBlockStream(INode node)
        {
            var dataBlockStream = this.File.GetDataBlockStream();

            if (!this.CreateBlockId(node.BlockIdValue).IsInternal)
            {
                return this.GetSingleBlockDataStream(dataBlockStream, node.Block);
            }

            var chainedStream = new ChainedStream();

            foreach (var blockId in this.GetDataBlockBids(node.BlockIdValue))
            {
                var blockEntry = this.GetBlockEntryByBID(blockId).Value;
                chainedStream.Add(this.GetSingleBlockDataStream(dataBlockStream, blockEntry));
            }

            return chainedStream;
        }

        public IBlockTrailer GetBlockTrailer(IBBTEntry bbtEntry)
        {
            var trailer = this.CreateBlockTrailer();
            using (var stream = this.GetSingleBlockStream(this._stream, bbtEntry))
            {
                stream.Position += bbtEntry.AlignedBlockSize - trailer.Size;

                var reader = new BinaryReader(stream);
                trailer.Read(reader);
            }
            return trailer;
        }

        /// <summary>
        ///     Gets data block bids for the specified bid.
        /// </summary>
        /// <param name="bid"></param>
        /// <returns></returns>
        /// <remarks>
        ///     If the block specified by the bid is a data block only that bid is returned.
        ///     If the block is an XBLOCK the sub block Bids are returned.
        /// </remarks>
        public IEnumerable<long> GetDataBlockBids(long bid)
        {
            var found = this.GetBlockEntryByBID(bid);
            if (!found.IsFound)
            {
                yield break;
            }
            var blockEntry = found.Value;

            // Only an internal block can be an X or XX block. The first bytes of a data block are its (encoded) content,
            // and can look like the header of an X block by chance.
            if (!blockEntry.BlockReference.IsInternal)
            {
                yield return bid;
                yield break;
            }

            long blockStartPosition = Convert.ToInt64(blockEntry.GetBlockStartPosition());
            this._stream.Position = blockStartPosition;
            var btype = (byte)this._stream.ReadByte();
            var cLevel = (byte)this._stream.ReadByte();
            this._stream.Position -= 2;
            if (btype == 1 && (cLevel == 1 || cLevel == 2))
            {
                if (cLevel == 1) //XBLOCK
                {
                    var xBlock = this.CreateXBlock();
                    xBlock.Read(this._streamReader);

                    foreach (long blockId in xBlock.ReferenceDataBlocks)
                    {
                        yield return blockId;
                    }
                }

                if (cLevel == 2) //XXBLOCK
                {
                    var xxBlock = this.CreateXXBlock();
                    xxBlock.Read(this._streamReader);
                    foreach (long xBlockId in xxBlock.ReferenceDataBlocks)
                    {
                        foreach (var blockId in this.GetDataBlockBids(xBlockId))
                        {
                            yield return blockId;
                        }
                    }
                }
            }
            else
            {
                yield return bid;
            }
        }

        private IEnumerable<ISLBlock> GetSubSLBlocks(NodeID nodeId)
        {
            var foundNodeEntry = this.GetNodeEntryByNID(nodeId);

            if (foundNodeEntry.Value.SubNodeBlockIdValue != 0)
            {
                return this.GetSubSLBlocks(foundNodeEntry.Value.SubNodeBlockIdValue);
            }

            return new ISLBlock[] { };
        }

        private IEnumerable<ISLBlock> GetSubSLBlocks(ISLEntry entry)
        {
            if (entry.SubNodeBlockIdValue != 0)
            {
                return this.GetSubSLBlocks(entry.SubNodeBlockIdValue);
            }

            return new ISLBlock[] { };
        }

        private IEnumerable<ISLBlock> GetSubSLBlocks(long blockId)
        {
            ISLBlock cachedSlBlock;
            if (this._subNodeBlocks.SlBlocks.TryGetValue(blockId, out cachedSlBlock))
            {
                yield return cachedSlBlock;
                yield break;
            }

            ISIBlock cachedSiBlock;
            if (this._subNodeBlocks.SiBlocks.TryGetValue(blockId, out cachedSiBlock))
            {
                foreach (var siEntry in cachedSiBlock.Entries)
                {
                    foreach (var slBlock in this.GetSubSLBlocks(siEntry.DataBid))
                    {
                        yield return slBlock;
                    }
                }
                yield break;
            }

            var foundSubNodesDataBlock = this.GetBlockEntryByBID(blockId);
            if (!foundSubNodesDataBlock.IsFound)
            {
                this._validator.Results.AddError("NDB", "AbstractNodeDatabase",
                    string.Format("SLBLock with BID 0x{0:X} not found", blockId));
                yield break;
            }
            var blockEntry = foundSubNodesDataBlock.Value;
            long blockStartPosition = Convert.ToInt64(blockEntry.BlockReference.Position);
            this._stream.Position = blockStartPosition;
            var btype = (byte)this._stream.ReadByte();
            var cLevel = (byte)this._stream.ReadByte();
            this._stream.Position -= 2;

            if (btype == 2)
            {
                if (cLevel == 0) //SLBLOCK
                {
                    var slBlock = this.CreateSLBlock();
                    slBlock.Read(this._streamReader);
                    yield return slBlock;
                }
                if (cLevel == 1) //SIBLOCK
                {
                    var siBlock = this.CreateSIBlock();
                    siBlock.Read(this._streamReader);
                    foreach (var siEntry in siBlock.Entries)
                    {
                        foreach (var slBlock in this.GetSubSLBlocks(siEntry.DataBid))
                        {
                            yield return slBlock;
                        }
                    }
                }
            }
        }

        internal byte[] GetSingleBlockData(IBBTEntry bbtEntry)
        {
            using (var stream = this.GetSingleBlockDataStream(this.File.GetDataBlockStream(), bbtEntry))
            {
                int length = Convert.ToInt32(stream.Length);
                var buffer = new byte[length];
                int totalRead = 0;
                while (totalRead < length)
                {
                    int read = stream.Read(buffer, totalRead, length - totalRead);
                    if (read == 0) break;
                    totalRead += read;
                }
                return buffer;
            }
        }

        /// <summary>
        ///     Gets the data portion as stream from a single block.
        /// </summary>
        /// <param name="baseStream"></param>
        /// <param name="bbtEntry"></param>
        /// <returns></returns>
        internal Stream GetSingleBlockDataStream(Stream baseStream, IBBTEntry bbtEntry)
        {
            // NDB_CRYPT_CYCLIC encodes the data blocks only; the X, XX, SL and SI blocks are stored as they are.
            if (this._header.CryptMethod == 2 && !bbtEntry.BlockReference.IsInternal)
            {
                // Decode the raw block bytes using the block's BID as the key.
                long startBoundary = Convert.ToInt64(bbtEntry.GetBlockStartPosition());
                this._stream.Position = startBoundary;
                byte[] rawBytes = new byte[bbtEntry.UnalignedBlockSize];
                int read = 0;
                while (read < rawBytes.Length)
                {
                    int count = this._stream.Read(rawBytes, read, rawBytes.Length - read);
                    if (count == 0)
                    {
                        throw new EndOfStreamException(string.Format("Block 0x{0:X} lies beyond the end of the file.", bbtEntry.BlockReference.BlockIdValue));
                    }

                    read += count;
                }

                CyclicEncoder.Decode(rawBytes, (uint)bbtEntry.BlockReference.BlockIdValue);
                if (bbtEntry.IsCompressed)
                {
                    return InflateBlock(new MemoryStream(rawBytes, false), bbtEntry);
                }

                return new MemoryStream(rawBytes, false);
            }

            long start = Convert.ToInt64(bbtEntry.GetBlockStartPosition());
            long end = start + bbtEntry.UnalignedBlockSize;

            if (!bbtEntry.BlockReference.IsInternal && bbtEntry.IsCompressed)
            {
                return InflateBlock(new BoundStream(baseStream, start, end, true), bbtEntry);
            }

            return new BoundStream(baseStream, start, end, true);
        }

        /// <summary>
        ///     Inflates the data of a block of a Unicode 4K file that is stored compressed: a zlib stream (a two byte header
        ///     and the deflate data) whose inflated size is in the block entry.
        /// </summary>
        private static Stream InflateBlock(Stream compressed, IBBTEntry bbtEntry)
        {
            using (compressed)
            {
                var header = new byte[2];
                if (compressed.Read(header, 0, 2) != 2 || (header[0] & 0x0F) != 8)
                {
                    throw new InvalidDataException(
                        string.Format("Block 0x{0:X} is stored compressed, but does not start like a zlib stream.", bbtEntry.BlockReference.BlockIdValue));
                }

                var inflated = new MemoryStream(bbtEntry.InflatedBlockSize);
                using (var deflate = new System.IO.Compression.DeflateStream(compressed, System.IO.Compression.CompressionMode.Decompress))
                {
                    deflate.CopyTo(inflated);
                }

                if (inflated.Length != bbtEntry.InflatedBlockSize)
                {
                    throw new InvalidDataException(
                        string.Format("Block 0x{0:X} inflates to {1} bytes, its entry says {2}.", bbtEntry.BlockReference.BlockIdValue, inflated.Length, bbtEntry.InflatedBlockSize));
                }

                inflated.Position = 0;
                return inflated;
            }
        }

        /// <summary>
        ///     Gets all bytes as stream from a single block.
        /// </summary>
        /// <param name="baseStream"></param>
        /// <param name="bbtEntry"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Includes unused space and block trailer.
        /// </remarks>
        internal Stream GetSingleBlockStream(Stream baseStream, IBBTEntry bbtEntry)
        {
            long startBoundary = Convert.ToInt64(bbtEntry.GetBlockStartPosition());
            long endBoundary = startBoundary + bbtEntry.AlignedBlockSize;
            return new BoundStream(baseStream, startBoundary, endBoundary, true);
        }

        /// <summary>
        ///     Create a Node based on the specified nodeId.
        /// </summary>
        /// <param name="nodeId"></param>
        /// <returns></returns>
        /// <exception cref="ApplicationException">If the node with nodeId is not found.</exception>
        public Found<Node> GetNode(NodeID nodeId)
        {
            var foundNodeEntry = this.GetNodeEntryByNID(nodeId);
            if (!foundNodeEntry.IsFound)
            {
                return new Found<Node>(false);
            }

            return new Found<Node>(true,this.GetNode(foundNodeEntry.Value));
        }

        /// <summary>
        ///     Resolves multiple nodes by their NIDs in a single batch, avoiding the
        ///     per-node overhead of repeated <see cref="GetNode(NodeID)"/> calls.
        ///     Subnode blocks are served from the in-memory cache populated during
        ///     B-tree load, so each node is resolved via O(1) dictionary lookups
        ///     rather than independent stream reads.
        /// </summary>
        /// <param name="nodeIds">The node IDs to resolve.</param>
        /// <returns>
        ///     The found nodes, in the same order as <paramref name="nodeIds"/>.
        ///     Nodes that are not found are omitted.
        /// </returns>
        public IEnumerable<Node> GetNodes(IEnumerable<NodeID> nodeIds)
        {
            foreach (var nodeId in nodeIds)
            {
                var found = this.GetNode(nodeId);
                if (found.IsFound)
                {
                    yield return found.Value;
                }
            }
        }

        /// <summary>
        ///     Create a Node based on the specified node entry.
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Enumerate sub nodes. Enumerate all data blocks for sub nodes.
        ///     Enumerate all data blocks.
        /// </remarks>
        public Node GetNode(INbtEntry entry)
        {
            var node = new Node(entry);

            foreach (ISLEntry subNodeEntry in this.GetSubNodeEntries(node.NbtEntry.Nid))
            {
                var subNode = new Subnode(subNodeEntry, node);

                subNode.Block = this.GetBlockEntryByBID(subNodeEntry.BlockIdValue).Value;
                

                node.SubNodes.Add((uint)subNodeEntry.NidValue, subNode);
                this.FillSubnodesAndBlocks(subNode, node);
            }

            node.Block = this.GetBlockEntryByBID(entry.BlockIdValue).Value;
            
            return node;
        }

        public Found<INbtEntry> GetNodeEntryByNID(NodeID nodeId)
        {
            if (this._nodes.ContainsKey(nodeId))
            {
                return new Found<INbtEntry>(true, this._nodes[nodeId]);
            }
            return new Found<INbtEntry>(false);
        }

        public IEnumerable<INbtEntry> GetNodeEntryByIndex(uint index)
        {
            this.EnsureNodesByIndex();

            List<INbtEntry> entries;
            if (this._nodesByIndex.TryGetValue(index, out entries))
            {
                foreach (var entry in entries)
                {
                    yield return entry;
                }
            }
        }

        /// <summary>
        ///     Rebuilds the <see cref="_nodesByIndex"/> lookup if it has been invalidated
        ///     since the last build. The index maps each NID index to the list of NBT
        ///     entries sharing that index, turning <see cref="GetNodeEntryByIndex"/> from
        ///     an O(n) linear scan into an O(1) dictionary lookup.
        /// </summary>
        private void EnsureNodesByIndex()
        {
            if (!this._nodesByIndexDirty && this._nodesByIndex != null)
            {
                return;
            }

            this._nodesByIndex = new Dictionary<uint, List<INbtEntry>>();
            foreach (var entry in this._nodes.Values)
            {
                this.AddNodeToIndex(entry);
            }
            this._nodesByIndexDirty = false;
        }

        private void AddNodeToIndex(INbtEntry entry)
        {
            var index = entry.Nid.NidIndex;
            List<INbtEntry> list;
            if (!this._nodesByIndex.TryGetValue(index, out list))
            {
                list = new List<INbtEntry>();
                this._nodesByIndex[index] = list;
            }
            list.Add(entry);
        }

        /// <summary>
        ///     Marks the <see cref="_nodesByIndex"/> lookup as stale so it is rebuilt on
        ///     the next <see cref="GetNodeEntryByIndex"/> call. Must be called whenever an
        ///     entry is added to or removed from <see cref="_nodes"/>.
        /// </summary>
        internal void InvalidateNodesByIndex()
        {
            this._nodesByIndexDirty = true;
        }

        public IEnumerable<INbtEntry> GetNodeEntryByType(NidType nidType)
        {
            foreach (NodeID key in this.Nodes.Keys)
            {
                if (key.NidType == nidType)
                {
                    yield return this.Nodes[key];
                }
            }
        }


        private IEnumerable<ISLEntry> GetSubnodeEntriesFromSLBlocks(IEnumerable<ISLBlock> slBlocks)
        {
            foreach (ISLBlock slBlock in slBlocks)
            {
                foreach (ISLEntry entry in slBlock.Entries)
                {
                    yield return entry;
                }
            }
        }

        private IEnumerable<long> GetNidsFromSLBlocks(IEnumerable<ISLBlock> slBlocks)
        {
            foreach (ISLBlock slBlock in slBlocks)
            {
                foreach (ISLEntry entry in slBlock.Entries)
                {
                    yield return entry.NidValue;
                }
            }
        }



        private IEnumerable<long> GetBidsFromSLBlocks(IEnumerable<ISLBlock> slBlocks, NidType nidType)
        {
            foreach (ISLBlock slBlock in slBlocks)
            {
                foreach (ISLEntry entry in slBlock.Entries)
                {
                    if (NodeID.GetNidType((uint)entry.NidValue) == nidType)
                    {
                        yield return entry.BlockIdValue;
                    }
                }
            }
        }
        /// <summary>
        /// </summary>
        /// <param name="nodeId">The node id identifier.</param>
        /// <returns></returns>
        public IEnumerable<ISLEntry> GetSubNodeEntries(NodeID nodeId)
        {
            return this.GetSubnodeEntriesFromSLBlocks(this.GetSubSLBlocks(nodeId));
        }

        public IEnumerable<ISLEntry> GetSubNodeEntries(ISLEntry entry)
        {
            return this.GetSubnodeEntriesFromSLBlocks(this.GetSubSLBlocks(entry));
        }

        public IEnumerable<long> GetSubNodeNids(NodeID nodeId)
        {
            return this.GetNidsFromSLBlocks(this.GetSubSLBlocks(nodeId));
        }

        public IEnumerable<long> GetSubNodeBidsByType(NodeID nodeId, NidType nidType)
        {
            return this.GetBidsFromSLBlocks(this.GetSubSLBlocks(nodeId), nidType);
        }

        /// <summary>
        ///     Counts, for every block, how many times it is referenced.
        /// </summary>
        /// <returns>The number of references by block ID; blocks that nothing references are not in the result.</returns>
        /// <remarks>
        ///     A reference is a node's data block or subnode block, an SL entry's data block or subnode block, an SI
        ///     entry, or an entry of an X or XX block. In files written by Outlook the reference count stored in
        ///     every BBT entry equals this count plus one.
        /// </remarks>
        internal Dictionary<long, int> GetBlockReferenceCounts()
        {
            var counts = new Dictionary<long, int>();
            Action<long> addReference = blockId =>
            {
                if (blockId == 0)
                {
                    return;
                }

                blockId = BlockIdNormalizer.ClearReservedBit(blockId);
                int current;
                counts.TryGetValue(blockId, out current);
                counts[blockId] = current + 1;
            };

            foreach (var node in this._nodes.Values)
            {
                addReference(node.BlockIdValue);
                addReference(node.SubNodeBlockIdValue);
            }

            foreach (var slBlock in this.SubNodeBlocks.SlBlocks.Values)
            {
                foreach (var slEntry in slBlock.Entries)
                {
                    addReference(slEntry.BlockIdValue);
                    addReference(slEntry.SubNodeBlockIdValue);
                }
            }

            foreach (var siBlock in this.SubNodeBlocks.SiBlocks.Values)
            {
                foreach (var siEntry in siBlock.Entries)
                {
                    addReference(siEntry.DataBid);
                }
            }

            foreach (var xBlock in this.LargeBlocks.XBlocks.Values)
            {
                foreach (var referencedBlockId in xBlock.ReferenceDataBlocks)
                {
                    addReference(referencedBlockId);
                }
            }

            foreach (var xxBlock in this.LargeBlocks.XxBlocks.Values)
            {
                foreach (var referencedBlockId in xxBlock.ReferenceDataBlocks)
                {
                    addReference(referencedBlockId);
                }
            }

            return counts;
        }

        /// <summary>
        ///     Gets the next available Block ID without using it.
        /// </summary>
        /// <returns></returns>
        internal long PeekNextBlockId()
        {
            return this._header.NextBlockId;
        }



        internal NodeID PeekNextNodeId(NidType nidType)
        {


            return NodeID.Create(nidType, this._header.NodeIdCounters[(int)nidType]+1);
        }

        /// <summary>
        ///     Gets or sets the BTPage readed for the nodes.
        /// </summary>
        public BtPagesManager BtPagesManager { get; set; }

       

        public AbstractPstFile File
        {
            get
            {
                return this._file;
            }
        }

        internal Map<long, long> BlockIdsByCrc
        {
            get
            {
                return this._blockIdsByCrc;
            }
        }

        internal NodeDatabaseValidator Validator
        {
            get { return _validator; }
        }

        /// <summary>
        ///     Gets the validation results shared with the owning PST file.
        ///     Issues recorded during read operations are collected here for later reporting.
        /// </summary>
        public ValidationResults ValidationResults
        {
            get { return _validator.Results; }
        }

        /// <summary>
        ///     Stores node id references of a specific block id.
        /// </summary>
        /// <remarks>
        ///     It stores only the top level block reference only. 
        ///     It stores both Data BID and Subnode BID references.
        /// </remarks>
        internal Dictionary<long, List<long>> NodeReferencesByBlockId
        {
            get { return _nodeReferencesByBlockId; }
        }

        public SubNodeBlocks SubNodeBlocks
        {
            get
            {
                this.EnsureInternalBlocksLoaded();
                return _subNodeBlocks;
            }
        }

        public LargeBlocks LargeBlocks
        {
            get
            {
                this.EnsureInternalBlocksLoaded();
                return _largeBlocks;
            }
        }

        /// <summary>
        ///     Gets the identifiers of the internal blocks (X, XX, SL, SI) that could not be parsed.
        /// </summary>
        internal IEnumerable<long> UnreadableInternalBlocks
        {
            get
            {
                this.EnsureInternalBlocksLoaded();
                return this._unreadableInternalBlocks;
            }
        }

        /// <summary>
        ///     Notes an internal block of the block B-tree that is parsed when the lists of blocks are first needed.
        /// </summary>
        /// <remarks>
        ///     A file that is only read is not parsed at all up front: an item reads the blocks it needs from the stream.
        ///     Parsing every internal block at open made a single damaged one fail the whole file.
        /// </remarks>
        internal void RegisterInternalBlockForLoading(IBBTEntry entry)
        {
            this._pendingInternalBlocks.Add(entry);
        }

        /// <summary>
        ///     Parses the internal blocks that were noted at open. A block that cannot be parsed is recorded as an error and
        ///     left out, so it fails the items that use it and nothing else.
        /// </summary>
        internal void EnsureInternalBlocksLoaded()
        {
            if (this._pendingInternalBlocks.Count == 0)
            {
                return;
            }

            var pending = this._pendingInternalBlocks.ToArray();
            this._pendingInternalBlocks.Clear();
            foreach (var entry in pending)
            {
                long blockId = entry.BlockReference.BlockIdValue;
                try
                {
                    var internalBlockType = this.GetInternalBlockType(entry);
                    if (internalBlockType.btype == 1 && internalBlockType.cLevel == 1)
                    {
                        this._largeBlocks.XBlocks[blockId] = this.GetXBlock(blockId);
                    }
                    else if (internalBlockType.btype == 1 && internalBlockType.cLevel == 2)
                    {
                        this._largeBlocks.XxBlocks[blockId] = this.GetXXBlock(blockId);
                    }
                    else if (internalBlockType.btype == 2 && internalBlockType.cLevel == 0)
                    {
                        this._subNodeBlocks.SlBlocks[blockId] = this.GetSLBlock(blockId);
                    }
                    else if (internalBlockType.btype == 2 && internalBlockType.cLevel == 1)
                    {
                        this._subNodeBlocks.SiBlocks[blockId] = this.GetSIBlock(blockId);
                    }
                }
                catch (Exception ex) when (PstCorruption.IsCorruption(ex) || ex is IOException)
                {
                    this._unreadableInternalBlocks.Add(blockId);
                    this._validator.Results.AddError(
                        "NDB",
                        "AbstractNodeDatabase",
                        string.Format("The internal block 0x{0:X} cannot be read: {1}: {2}", blockId, ex.GetType().Name, ex.Message));
                }
            }
        }

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     Read the block trailers for non internal data blocks.
        ///     Build up a Crc - Block Id map, to be able to correctly handle reference counts for blocks,
        ///     referenced by more nodes.
        /// </remarks>
        public void Read()
        {
            this.BtPagesManager.Read();

            // A file that can only be read needs neither the map of checksums (it is for sharing blocks when writing) nor
            // the parsed internal blocks up front: they are read when an item needs them.
            if (!this._file.Stream.CanWrite)
            {
                return;
            }

            this.EnsureInternalBlocksLoaded();

            foreach (var entry in this.Blocks.Values)
            {
                if (!entry.BlockReference.IsInternal)
                {
                    long crc;
                    try
                    {
                        crc = this.GetBlockTrailer(entry).Crc;
                    }
                    catch (Exception ex) when (PstCorruption.IsCorruption(ex) || ex is IOException)
                    {
                        // The block is not offered for sharing; reading it fails for the item that uses it.
                        this._validator.Results.AddError(
                            "NDB",
                            "AbstractNodeDatabase",
                            string.Format("The trailer of block 0x{0:X} cannot be read: {1}: {2}", entry.BlockReference.BlockIdValue, ex.GetType().Name, ex.Message));
                        continue;
                    }

                    if (!this._blockIdsByCrc.Forward.ContainsKey(crc))
                    {
                        this._blockIdsByCrc.Add(crc,entry.BlockReference.BlockIdValue);
                    }
                }

            }

            this.RecordBlocksWithUnknownReferences();
        }

        public void Write()
        {
            this.EnsureInternalBlocksLoaded();
            if (this._unreadableInternalBlocks.Count > 0)
            {
                // The blocks that an unreadable block refers to would look unused and be freed.
                throw new InvalidOperationException(
                    string.Format(
                        "The file cannot be changed: {0} of its internal blocks are damaged (first: 0x{1:X}).",
                        this._unreadableInternalBlocks.Count,
                        this._unreadableInternalBlocks.First()));
            }

            this.BtPagesManager.Write();
        }

        internal IBBTEntry WriteSingleBlockData(Stream stream, long length)
        {
            return this.WriteSingleBlockData(stream, length,false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="length"></param>
        /// <param name="useDifferentBlockForSameContent">Whether to create a new block if a block already exists with the same content (CRC matches)</param>
        /// <returns></returns>
        /// <remarks>
        ///     If a block already exists with the same data content, its reference count is increased,
        ///     and the existing BBTEntry is returned.
        ///     The equality is determined by calculating its CRC.
        ///     If its a new data content a new entry is created, the trailer is initialized and the input stream is copied into the file's stream.
        /// </remarks>
        internal IBBTEntry WriteSingleBlockData(Stream stream, long length, bool useDifferentBlockForSameContent)
        {
            stream.Position = 0;
            byte[] blockData = new byte[length];
            stream.Read(blockData, 0, Convert.ToInt32(length));

            // A block of a Unicode 4K file is stored compressed when that saves at least one allocation unit (Outlook does
            // the same). Only files without encoding are compressed: that is what the files of Outlook that were seen have,
            // and libpff does not read a compressed block that is also encoded (in whichever order it is done here).
            int inflatedLength = blockData.Length;
            if (this._compressDataBlocks && this._header.CryptMethod == 0)
            {
                blockData = this.CompressIfItSavesSpace(blockData);
            }

            if (this._header.CryptMethod == 2)
            {
                // NDB_CRYPT_CYCLIC: the BID must be allocated first because it is the encoding key.
                long cyclicBlockIdValue = this.AllocateNextBlockId();
                CyclicEncoder.Encode(blockData, (uint)cyclicBlockIdValue);
                long cyclicCrc = Convert.ToInt64(Crc32.Compute(blockData));
                stream.Position = 0;
                return this.WriteSingleBlockDataCore(blockData, inflatedLength, cyclicBlockIdValue, cyclicCrc, useDifferentBlockForSameContent);
            }

            // A file with a bCryptMethod of 0 stores the data as it is.
            if (this._header.CryptMethod == 1)
            {
                blockData = CompressibleEncoder.Encode(blockData);
            }

            long crc = Convert.ToInt64(Crc32.Compute(blockData));
            stream.Position = 0;

            long blockIdValue;
            if (!useDifferentBlockForSameContent && this._blockIdsByCrc.Forward.ContainsKey(crc))
            {
                // The same CRC does not mean the same content (a 32 bit CRC repeats for different data about once in four
                // billion blocks): the block is only shared when its bytes are the same.
                IBBTEntry existingEntry;
                if (this.Blocks.TryGetValue(this._blockIdsByCrc.Forward[crc], out existingEntry)
                    && this.IsStoredAs(existingEntry, blockData))
                {
                    return existingEntry;
                }
            }

            blockIdValue = this.AllocateNextBlockId();

            return this.WriteSingleBlockDataCore(blockData, inflatedLength, blockIdValue, crc, useDifferentBlockForSameContent);
        }

        /// <summary>
        ///     Gets whether the bytes stored for the block are exactly these bytes.
        /// </summary>
        private bool IsStoredAs(IBBTEntry entry, byte[] storedBytes)
        {
            if (entry.UnalignedBlockSize != storedBytes.Length)
            {
                return false;
            }

            var existing = new byte[storedBytes.Length];
            this._stream.Position = entry.GetBlockStartPosition();
            int read = 0;
            while (read < existing.Length)
            {
                int count = this._stream.Read(existing, read, existing.Length - read);
                if (count == 0)
                {
                    return false;
                }

                read += count;
            }

            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i] != storedBytes[i])
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        ///     Gets whether the data blocks of this format are compressed when that saves space (Unicode 4K).
        /// </summary>
        protected bool _compressDataBlocks;

        /// <summary>
        ///     Returns the zlib compressed form of the data when it needs at least one allocation unit less than the data
        ///     (the rule Outlook follows: in its files every block that is stored compressed saves a unit or more, and no
        ///     block that is stored as it is would); otherwise the data itself.
        /// </summary>
        private byte[] CompressIfItSavesSpace(byte[] data)
        {
            int unit = this._allocator.AllocationUnitSize;
            var compressed = ZlibCodec.Compress(data);
            if (BlockAllocationDefinition.CalculateBlockSize(compressed.Length + this._blockTrailerSize, unit)
                < BlockAllocationDefinition.CalculateBlockSize(data.Length + this._blockTrailerSize, unit))
            {
                return compressed;
            }

            return data;
        }

        internal IBBTEntry WriteSingleBlockData(byte[] blockData, long length, long blockIdValue, long crc, bool useDifferentBlockForSameContent)
        {
            return this.WriteSingleBlockDataCore(blockData, Convert.ToInt32(length), blockIdValue, crc, useDifferentBlockForSameContent);
        }

        /// <param name="blockData">The bytes as they are stored (compressed and encoded).</param>
        /// <param name="inflatedLength">The size of the data before it was compressed; the length of the bytes when it is not compressed.</param>
        private IBBTEntry WriteSingleBlockDataCore(byte[] blockData, int inflatedLength, long blockIdValue, long crc, bool useDifferentBlockForSameContent)
        {
            IBBTEntry entry = null;
            long length = blockData.Length;

            var allocation = this._allocator.Allocate(Convert.ToInt32(length + this._blockTrailerSize));


            long ib = allocation.AbsoluteOffset.Minimum;

            ushort size = Convert.ToUInt16(length);
            entry = this.CreateBBTEntry(blockIdValue, ib, size);
            entry.ReferenceCount = 1;
            entry.UnalignedBlockSize = size;

            var trailer = this.CreateBlockTrailer();
            trailer.BlockId.BlockIdValue = blockIdValue;
            trailer.BlockDataSize = size;
            trailer.BlockSignature = BlockSignature.ComputeSignature(entry.BlockReference);
            trailer.Crc = crc;

            if (inflatedLength != length)
            {
                var entry4k = entry as Unicode4kBBTEntry;
                var trailer4k = trailer as Unicode4kBlockTrailer;
                entry4k.InflatedSize = Convert.ToUInt16(inflatedLength);
                trailer4k.UncompressedBlockDataSize = Convert.ToUInt16(inflatedLength);
            }


            this.Blocks.Add(blockIdValue, entry);

            // The first block with a CRC is the one that is looked up; another block with the same CRC (and other bytes)
            // is not shared.
            if (!useDifferentBlockForSameContent && !this._blockIdsByCrc.Forward.ContainsKey(crc))
            {
                this._blockIdsByCrc.Add(crc, blockIdValue);
            }
            

            var writer = new BinaryWriter(this._stream);

            this._stream.Position = allocation.AbsoluteOffset.Minimum;

            writer.Write(blockData);


            this._stream.Position = allocation.AbsoluteOffset.Maximum - this._blockTrailerSize;
            trailer.Write(writer);
            return entry;
        }

        internal IBBTEntry WriteSingleBlockData(byte[] blockData, long length, long blockIdValue, long position, long crc)
        {
            IBBTEntry entry = null;

            var allocation = this._allocator.Allocate(Convert.ToInt32(length + this._blockTrailerSize),position);


            long ib = allocation.AbsoluteOffset.Minimum;

            ushort size = Convert.ToUInt16(length);
            entry = this.CreateBBTEntry(blockIdValue, ib, size);
            entry.ReferenceCount = 1;
            entry.UnalignedBlockSize = size;

            var trailer = this.CreateBlockTrailer();
            trailer.BlockId.BlockIdValue = blockIdValue;
            trailer.BlockDataSize = size;
            trailer.BlockSignature = BlockSignature.ComputeSignature(entry.BlockReference);
            trailer.Crc = crc;

            if (!this.Blocks.ContainsKey(blockIdValue))
            {
                this.Blocks.Add(blockIdValue, entry);
                
            }

            // A block written to a given position (a copy of another file) is not used for sharing.
            

            var writer = new BinaryWriter(this._stream);

            this._stream.Position = allocation.AbsoluteOffset.Minimum;

            writer.Write(blockData);

            this._stream.Position = allocation.AbsoluteOffset.Maximum + 1 - this._blockTrailerSize;
            trailer.Write(writer);
            return entry;
        }

        public IBBTEntry WriteBlockData(byte[] data, bool useDifferentBlockForSameContent)
        {
            using (var stream = new MemoryStream(data))
            {
                return this.WriteBlockData(stream, data.Length, useDifferentBlockForSameContent);
            }
        }

        /// <summary>
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="length"></param>
        /// <param name="useDifferentBlockForSameContent">Whether to create a new block if a block already exists with the same content (CRC matches)</param>
        /// <returns></returns>
        /// <remarks>
        ///     Depending on the length, it writes the data into single data block, XBlock or XXBlock.
        /// </remarks>
        public IBBTEntry WriteBlockData(Stream stream, long length, bool useDifferentBlockForSameContent)
        {
            if (length <= NdbConfiguration.MaximumBlockSize - this._blockTrailerSize)
            {
                return this.WriteSingleBlockData(stream, length, useDifferentBlockForSameContent);
            }

            if ((length > NdbConfiguration.MaximumBlockSize - this._blockTrailerSize)
                && (length <= this._xBlockMaximumCapacityInBytes))
            {
                return this.WriteXBlockData(stream, length);
            }

            return this.WriteXXBlockData(stream, length);
        }

        internal IBBTEntry WriteSingleBlockData(byte[] value)
        {
            return this.WriteSingleBlockData(value, false);
        }

        internal IBBTEntry WriteSingleBlockData(byte[] value,bool useDifferentBlockForSameContent)
        {
            using (var stream = new MemoryStream(value))
            {
                return this.WriteSingleBlockData(stream, value.Length, useDifferentBlockForSameContent);
            }
        }

        internal IBBTEntry WriteXBlockData(Stream stream)
        {
            return this.WriteXBlockData(stream, stream.Length);
        }

        /// <summary>
        ///     Creates and writes an XBlock to the specified stream.
        /// </summary>
        /// <param name="stream">The stream to write to.</param>
        /// <param name="length">The length of the data to write.</param>
        /// <returns>A BBTEntry referencing the XBlock.</returns>
        /// <remarks>
        ///     Writes the data split into single data blocks to the stream.
        ///     Creates the XBLock set the entry references to the data blocks and
        ///     write it to the stream.
        /// </remarks>
        internal IBBTEntry WriteXBlockData(Stream stream, long length)
        {
            int requiredDataBlockCount =
                Convert.ToInt32(length/(NdbConfiguration.MaximumBlockSize - _blockTrailerSize));

            if (length%(NdbConfiguration.MaximumBlockSize - _blockTrailerSize) > 0)
            {
                requiredDataBlockCount++;
            }


            var entries = new List<IBBTEntry>();
            for (int i = 0; i < requiredDataBlockCount; i++)
            {
                int singleBlockLength = NdbConfiguration.MaximumBlockSize - _blockTrailerSize;
                long startBoundary = i*singleBlockLength;
                long endBoundary = startBoundary + singleBlockLength;
                //The last page
                if (endBoundary > length)
                {
                    endBoundary = length;
                }
                var boundStream = new BoundStream(stream, startBoundary, endBoundary, true);
                var singleBlockEntry = WriteSingleBlockData(boundStream, boundStream.Length, true);
                singleBlockEntry.ReferenceCount++;
                entries.Add(singleBlockEntry);
            }

            return CreateWriteXBlock(entries, length);
        }

        internal IBBTEntry WriteBlockData(IEnumerable<Stream> streams, bool useDifferentBlockForSameContent)
        {
            return this.WriteBlockData(streams, useDifferentBlockForSameContent, true);
        }

        internal IBBTEntry WriteBlockData(IEnumerable<Stream> streams, bool useDifferentBlockForSameContent, bool padBlocks)
        {
            int count = streams.Count();

            if (count == 1)
            {
                var stream = streams.First();
                return this.WriteBlockData(stream, stream.Length, useDifferentBlockForSameContent);
            }

            if (count <= this.NdbConfiguration.MaximumNumberOfXBlockEntries)
            {
                long xBlockLength;
                return this.WriteXBlockData(streams, out xBlockLength, padBlocks);
            }

            return this.WriteXXBlockData(streams, padBlocks);
        }

        /// <summary>
        ///     Creates and writes an XBlock from the specified streams.
        /// </summary>
        /// <param name="streams"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Even if the streams parameter has one element only it creates an XBlock.
        ///     If the number of stream exceeds the maximum number of entries supported by the XBlock then an Exception is thrown.
        ///     If the non last streams does not fill the maximum block size, the data has to be extended with 0s. 
        /// </remarks>
        internal IBBTEntry WriteXBlockData(IEnumerable<Stream> streams)
        {
            long length;
            return this.WriteXBlockData(streams, out length);
        }

        /// <summary>
        ///     Writes an XBlock from the streams and returns the number of bytes it covers (including the zero padding
        ///     of streams shorter than a block), which an XXBlock above it needs for its own total.
        /// </summary>
        private IBBTEntry WriteXBlockData(IEnumerable<Stream> streams, out long length, bool padBlocks = true)
        {
            length = 0;
            var entries = new List<IBBTEntry>();

            foreach (Stream stream in streams)
            {

                length += stream.Length;
                int singleBlockLength = NdbConfiguration.MaximumBlockSize - _blockTrailerSize;
                if (padBlocks && stream.Length != singleBlockLength)
                {
                    var emptyStream = new MemoryStream();

                    for (int i = 0; i < singleBlockLength - stream.Length; i++)
                    {
                        emptyStream.WriteByte(0);
                    }
                    var chainedStream = new ChainedStream();
                    stream.Position = 0;
                    emptyStream.Position = 0;
                    chainedStream.Add(stream);
                    chainedStream.Add(emptyStream);
                    length += emptyStream.Length;
                    IBBTEntry entry = WriteSingleBlockData(chainedStream, chainedStream.Length, true);
                    entry.ReferenceCount++;
                    entries.Add(entry);
                }
                else
                {
                    IBBTEntry entry = WriteSingleBlockData(stream, stream.Length, true);
                    entry.ReferenceCount++;
                    entries.Add(entry);
                }
            }

            return CreateWriteXBlock(entries, length);
        }



        private IBBTEntry CreateWriteXBlock(List<IBBTEntry> entries, long length)
        {
            var xBlock = this.CreateXBlock();
            xBlock.BlockType = 0x01;
            xBlock.Level = 0x01;

            xBlock.EntryCount = Convert.ToUInt16(entries.Count);
            xBlock.TotalBytes = Convert.ToUInt32(length);
            xBlock.AddReferenceDataBlockRange(entries.Select(x => x.BlockReference.BlockIdValue).ToArray());

            var blockIdValue = this.AllocateNextBlockId(true);
            ushort xBlockSize = Convert.ToUInt16(xBlock.DataSize);

            //Allocation should use TotalSize
            var allocation = this._allocator.Allocate(xBlock.TotalSize);

            long ib = allocation.AbsoluteOffset.Minimum;

            var entry = this.CreateBBTEntry(blockIdValue, ib, xBlockSize);
            entry.ReferenceCount = 1;
            entry.UnalignedBlockSize = xBlockSize;

            xBlock.BlockTrailer.BlockId.BlockIdValue = blockIdValue;
            xBlock.BlockTrailer.BlockDataSize = xBlockSize;
            xBlock.BlockTrailer.BlockSignature = BlockSignature.ComputeSignature(entry.BlockReference);

            using (var xblockDataStream = new MemoryStream())
            {
                xBlock.WriteData(new BinaryWriter(xblockDataStream));
                xblockDataStream.Position = 0;
                var dataArray = xblockDataStream.ToArray();
                xBlock.BlockTrailer.Crc = Crc32.Compute(dataArray);
            }

            this._stream.Position = allocation.AbsoluteOffset.Minimum;

            xBlock.Write(new BinaryWriter(this._stream));

            this.Blocks.Add(blockIdValue, entry);
            this._largeBlocks.XBlocks[blockIdValue] = xBlock;
            return entry;
        }

        /// <summary>
        ///     Creates and writes an XXBlock from the specified streams.
        /// </summary>
        /// <param name="streams"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Even if the streams parameter has one element only it creates an XXBlock.
        ///     If the number of stream exceeds the maximum number of entries supported by the XXBlock then an Exception is thrown.
        /// </remarks>
        internal IBBTEntry WriteXXBlockData(IEnumerable<Stream> streams)
        {
            return this.WriteXXBlockData(streams, true);
        }

        internal IBBTEntry WriteXXBlockData(IEnumerable<Stream> streams, bool padBlocks)
        {
            long length = 0;
            var entries = new List<IBBTEntry>();

            foreach (var xBlockStreamBatch in streams.GroupEveryShrinkLast(this.NdbConfiguration.MaximumNumberOfXBlockEntries))
            {
                long xBlockLength;
                entries.Add(this.WriteXBlockData(xBlockStreamBatch, out xBlockLength, padBlocks));
                length += xBlockLength;
            }

            return this.CreateWriteXXBlock(entries, length);
        }

        internal IBBTEntry WriteXXBlockData(Stream stream, long length)
        {
            int requiredXBlockCount = Convert.ToInt32(length / this._xBlockMaximumCapacityInBytes);

            if (length % this._xBlockMaximumCapacityInBytes > 0)
            {
                requiredXBlockCount++;
            }

            

            var entries = new List<IBBTEntry>();
            for (int i = 0; i < requiredXBlockCount; i++)
            {
                // The last X block covers only the bytes that are left. Giving it the full capacity pads the item with
                // zeros up to a multiple of the capacity and records a wrong total.
                long startBoundary = i * (long)this._xBlockMaximumCapacityInBytes;
                long xBlockLength = Math.Min(this._xBlockMaximumCapacityInBytes, length - startBoundary);
                long endBoundary = startBoundary + xBlockLength;
                entries.Add(
                    this.WriteXBlockData(
                        new BoundStream(stream, startBoundary, endBoundary, true),
                        xBlockLength));
            }

            return this.CreateWriteXXBlock(entries, length);
        }

        private IBBTEntry CreateWriteXXBlock(List<IBBTEntry> entries, long length)
        {
            var xxBlock = this.CreateXXBlock();
            xxBlock.BlockType = 0x01;
            xxBlock.Level = 0x02;

            xxBlock.EntryCount = Convert.ToUInt16(entries.Count);
            xxBlock.TotalBytes = Convert.ToUInt32(length);
            xxBlock.AddReferenceDataBlockRange(entries.Select(x => x.BlockReference.BlockIdValue));

            // The XX block references each child X block, exactly as an X block references each of its data blocks:
            // without this the children keep a reference count of one, which marks them as unreferenced, and they
            // are dropped from the block B-tree when the file is written.
            foreach (var childEntry in entries)
            {
                childEntry.ReferenceCount++;
            }

            var blockIdValue = this.AllocateNextBlockId(true);
            ushort xxBlockSize = Convert.ToUInt16(xxBlock.DataSize);

            // Allocate the whole block (data, padding and trailer), as the X block does.
            var allocation = this._allocator.Allocate(xxBlock.TotalSize);

            long ib = allocation.AbsoluteOffset.Minimum;

            var xxBlockEntry = this.CreateBBTEntry(blockIdValue, ib, xxBlockSize);
            xxBlockEntry.ReferenceCount = 1;
            xxBlockEntry.UnalignedBlockSize = xxBlockSize;

            xxBlock.BlockTrailer.BlockId.BlockIdValue = blockIdValue;
            xxBlock.BlockTrailer.BlockDataSize = xxBlockSize;
            xxBlock.BlockTrailer.BlockSignature = BlockSignature.ComputeSignature(xxBlockEntry.BlockReference);

            using (var xxblockDataStream = new MemoryStream())
            {
                xxBlock.WriteData(new BinaryWriter(xxblockDataStream));
                xxblockDataStream.Position = 0;
                xxBlock.BlockTrailer.Crc = Convert.ToInt64(Crc32.Compute(xxblockDataStream));
            }

            this._stream.Position = allocation.AbsoluteOffset.Minimum;

            xxBlock.Write(new BinaryWriter(this._stream));

            this.Blocks.Add(blockIdValue, xxBlockEntry);
            this._largeBlocks.XxBlocks[blockIdValue] = xxBlock;
            return xxBlockEntry;
        }
    }
}
