namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    using System;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;
    using DRIT.Mail.Pst.PhysicalLayout.Header;
    using DRIT.Mail.Pst.Shared.IO;

    /// <summary>
    ///     2.3.1 HN (Heap-on-Node)
    ///     The Heap-on-Node defines a standard heap over a node's data stream. Taking advantage of the 
    ///     flexible structure of the node, the organization of the heap data can take on several forms, 
    ///     depending on how much data is stored in the heap.
    /// </summary>
    /// <remarks>
    ///     For heaps whose size exceed the amount of data that can fit in one data block, the first data block in 
    ///     the HN contains a full header record and a trailer record. With the exception of blocks that require 
    ///     an HNBITMAPHDR structure, subsequent data blocks only have an abridged header and a trailer. 
    ///     This is explained in more detail in the following sections. Because the heap is a structure that is 
    ///     defined at a higher layer than the NDB, the heap structures are written to the external data sections 
    ///     of data blocks and do not use any information from the data block's NDB structure.
    /// </remarks>
    internal class HeapOnNodeReaderWriter : AbstractHeapOnNodeReaderWriter
    {
        private INode _node;

        protected AbstractNodeDatabase _nodeDatabase;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nodeDatabase"></param>
        /// <param name="node"></param>
        /// <param name="pstFileStream"></param>
        /// <remarks>
        ///     node can be Node or UnicodeSubNode
        /// </remarks>
        public HeapOnNodeReaderWriter(AbstractNodeDatabase nodeDatabase, INode node)
            : base(nodeDatabase.NdbConfiguration)
        {
            _node = node;
            _nodeDatabase = nodeDatabase;
            SetValidationResults(nodeDatabase.ValidationResults);
        }

        internal INode Node
        {
            get
            {
                return _node;
            }
        }

        public AbstractNodeDatabase NodeDatabase
        {
            get
            {
                return _nodeDatabase;
            }
        }

        public static HeapOnNodeReaderWriter CreatePropertyContextHeapOnNode(AbstractNodeDatabase nodeDatabase, INode node)
        {
            var heapOnNode = new HeapOnNodeReaderWriter(nodeDatabase,node);
            heapOnNode.HeapOnNodeBlocks.Add(HeapOnNodeBlock.CreatePropertyContextHeapOnNodeBlock(heapOnNode.HeapOnNodeBlocks.Count, heapOnNode.Validator, nodeDatabase.NdbConfiguration));
            return heapOnNode;
        }

        public static HeapOnNodeReaderWriter CreateTableContextHeapOnNode(AbstractNodeDatabase nodeDatabase, INode node)
        {
            var heapOnNode = new HeapOnNodeReaderWriter(nodeDatabase, node);
            heapOnNode.HeapOnNodeBlocks.Add(HeapOnNodeBlock.CreateTableContextHeapOnNodeBlock(heapOnNode.HeapOnNodeBlocks.Count,heapOnNode.Validator, nodeDatabase.NdbConfiguration));
            return heapOnNode;
        }

        public static HeapOnNodeReaderWriter CreateHeapOnNode(AbstractNodeDatabase nodeDatabase, INode node, HeapClientSignature bClientSig)
        {
            var heapOnNode = new HeapOnNodeReaderWriter(nodeDatabase, node);
            heapOnNode.HeapOnNodeBlocks.Add(HeapOnNodeBlock.CreateHeapOnNodeBlock(heapOnNode.HeapOnNodeBlocks.Count, heapOnNode.Validator, nodeDatabase.NdbConfiguration, bClientSig));
            return heapOnNode;
        }

        public void Create()
        {
            HeapOnNodeBlocks.Add(new HeapOnNodeBlock(new MemoryStream(), HeapOnNodeDataBlockType.Header, HeapOnNodeBlocks.Count, Validator, _nodeDatabase.NdbConfiguration));


        }

        public override void Read(Stream stream)
        {
            if (Node.Block == null)
            {
                Validator.ValidationResults.AddError("LTP", "HeapOnNodeReaderWriter",
                    "Nothing to read. The Node has no data blocks.");
                return;
            }

            var blockIds = _nodeDatabase.GetDataBlockBids(Node.BlockIdValue).ToArray();
            for (int blockIndex = 0; blockIndex < blockIds.Length; blockIndex++)
            {
                var block = _nodeDatabase.GetBlockEntryByBID(blockIds[blockIndex]).Value;
                HeapOnNodeBlock heapOnNodeBlock = null;
                if (blockIndex == 0)
                {
                    heapOnNodeBlock = new HeapOnNodeBlock(GetBlockStream(block, stream), HeapOnNodeDataBlockType.Header,blockIndex, Validator, _nodeDatabase.NdbConfiguration);
                    heapOnNodeBlock.Read();
                }
                else if (blockIndex % 128 == 8)
                {
                    heapOnNodeBlock = new HeapOnNodeBlock(GetBlockStream(block, stream), HeapOnNodeDataBlockType.BitmapHeader,blockIndex, Validator, _nodeDatabase.NdbConfiguration);
                    heapOnNodeBlock.Read();
                }
                else
                {
                    heapOnNodeBlock = new HeapOnNodeBlock(GetBlockStream(block, stream), HeapOnNodeDataBlockType.PageHeader,blockIndex, Validator, _nodeDatabase.NdbConfiguration);
                    heapOnNodeBlock.Read();
                }
                heapOnNodeBlock.BlockIdValue = block.BlockReference.BlockIdValue;

                HeapOnNodeBlocks.Add(heapOnNodeBlock);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="block"></param>
        /// <param name="baseStream"></param>
        /// <returns></returns>
        /// <remarks>
        ///     
        /// </remarks>
        private Stream GetBlockStream(IBBTEntry block,Stream baseStream)
        {
            long startBoundary = Convert.ToInt64(block.BlockReference.Position);
            long endBoundary = startBoundary + block.AlignedBlockSize;

            Stream stream = new BoundStream(baseStream, startBoundary, endBoundary, false);

            if (IsBlockDataZLibCompressed(stream))
            {
               return new DeflateStream(stream, CompressionMode.Decompress);
            }
            stream.Position = 0;
            
            return stream;
        }

        /// <summary>
        ///     Determines whether the given stream in the current PST file is ZLib compressed.
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Compressed blocks are only available in Outlook 2013 OST files.
        /// </remarks>
        private bool IsBlockDataZLibCompressed(Stream stream)
        {
            if (_nodeDatabase.File.Header.ClientSignatureType == ClientSignatureType.Ost
                && _nodeDatabase.File.Header.NdbVersion==NdbVersion.Unicode4k )
            {
                int first = stream.ReadByte();
                int second = stream.ReadByte();

                if (first == 120 && second == 156)
                {
                    return true;
                }
            }
            return false;
        }

        internal void WriteHeader()
        {
            var stream = HeapOnNodeBlocks[0].GetBlockStream();
            stream.Position = 0;
            HeapOnNodeHeader.Write(new BinaryWriter(stream));
        }

        /// <summary>
        ///     Writes Heap-on-Node to the PST file.
        /// </summary>
        public override void Write()
        {
            HeapOnNodeBlocks.ForEach(x=>x.WriteHeaderAndPageMap());
            _nodeDatabase.SetNodeData(_node, HeapOnNodeBlocks.Select(x => x.GetBlockStream()));
        }

        public override HeapNodeID WriteDataToSubnode(byte[] value)
        {
            Subnode[] subnodes = null;

            if (Node is Node)
            {
                subnodes = NodeDatabase.AddSubnodesToNode(
                (Node)Node,
                new NodeCreationArguments(new NidTypeDataPair(NidType.NID_TYPE_LTP, value)));
            }
            else
            {
                subnodes = NodeDatabase.AddSubnodesToSubnode(
                (Subnode)Node,
                new NodeCreationArguments(new NidTypeDataPair(NidType.NID_TYPE_LTP, value)));
            }
            

            return new HeapNodeID() { Value = Convert.ToUInt32(subnodes[0].SlEntry.NidValue) };
        }
    }
}
