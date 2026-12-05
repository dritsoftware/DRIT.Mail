namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.Validation;
    using DRIT.Mail.Pst.Shared;

    internal abstract class AbstractHeapOnNodeReaderWriter
    {
        protected List<HeapOnNodeBlock> _heapOnNodeBlocks;

        private HeapOnNodeValidator _validator;

        protected NdbConfiguration _ndbConfiguration;

        private HeapOnNodeConfiguration _heapOnNodeConfiguration;

        internal protected AbstractHeapOnNodeReaderWriter(NdbConfiguration ndbConfiguration)
        {
            _heapOnNodeBlocks = new List<HeapOnNodeBlock>();
            HeapIds = new List<HeapID>();
            _ndbConfiguration = ndbConfiguration;
            _heapOnNodeConfiguration = new HeapOnNodeConfiguration();
            _validator = new HeapOnNodeValidator(this);
        }

        public List<HeapOnNodeBlock> HeapOnNodeBlocks
        {
            get
            {
                return _heapOnNodeBlocks;
            }
        }

        public HeapOnNodeHeader HeapOnNodeHeader
        {
            get
            {
                return HeapOnNodeBlocks[0].HeapOnNodeHeader;
            }
        }

        /// <summary>
        ///     Sets Heap item values from another Heap-On_Node
        /// </summary>
        /// <param name="heapOnNode">The heap on node used by the operation.</param>
        public void From(AbstractHeapOnNodeReaderWriter heapOnNode)
        {
            foreach (var otherHeapOnNodeBlock in heapOnNode.HeapOnNodeBlocks)
            {
                foreach (var heapId in otherHeapOnNodeBlock.GetHeapIds())
                {
                    var value = heapOnNode.GetData(heapId);
                    Allocate(heapId, value.Length);
                    WriteData(heapId, value);
                }
            }
        }
        public List<HeapID> HeapIds { get; private set; }

        public HeapOnNodeValidator Validator
        {
            get { return _validator; }
        }

        /// <summary>
        ///     Gets the validation results, shared from the owning PST file via the
        ///     node database. Issues recorded during heap reads are collected here.
        /// </summary>
        public ValidationResults ValidationResults
        {
            get { return _validator.ValidationResults; }
        }

        /// <summary>
        ///     Replaces the validator's ValidationResults with a shared instance
        ///     (typically the file-level ValidationResults).
        /// </summary>
        /// <param name="results">Specifies the results value.</param>
        internal void SetValidationResults(ValidationResults results)
        {
            if (results != null)
            {
                _validator.SetValidationResults(results);
            }
        }

        public HeapOnNodeConfiguration HeapOnNodeConfiguration
        {
            get { return _heapOnNodeConfiguration; }
        }


        /// <summary>
        ///     
        /// </summary>
        /// <param name="size"></param>
        /// <remarks>
        ///     Check existing heap-on-node blocks and try to allocate the size.
        ///     If it cannot be allocated from existing blocks then create a new block.
        ///     Depending on the block number the block should be created with the appropriate header.
        /// 
        ///     The generated HeapID contains the block index so it cannot be created beforehand.
        ///     
        ///     Update rgbFillLevel on the appropriate block. 
        /// </remarks>
        internal HeapID Allocate(int size)
        {
            if (size > _heapOnNodeConfiguration.MaximumAllocationSize)
            {
                throw new Exception(string.Format("Maximum HN allocation is {0}", _heapOnNodeConfiguration.MaximumAllocationSize));
            }

            int allocationHidBlockIndex = -1;

            bool freeBlockFound = false;
            for (int hidBlockIndex = 0; hidBlockIndex < _heapOnNodeBlocks.Count; hidBlockIndex++)
            {
                if (HeapOnNodeBlocks[hidBlockIndex].HeapItemsBytesFree >= size && HeapOnNodeBlocks[hidBlockIndex].CanAllocateAnother)
                {
                    allocationHidBlockIndex = hidBlockIndex;
                    freeBlockFound = true;
                    break;
                }
            }

            if (!freeBlockFound)
            {
                int newBlockNumber = _heapOnNodeBlocks.Count + 1;

                allocationHidBlockIndex = HeapOnNodeBlocks.Count;
                if (allocationHidBlockIndex == 0)
                {
                    HeapOnNodeBlocks.Add(new HeapOnNodeBlock(new MemoryStream(), HeapOnNodeDataBlockType.Header, allocationHidBlockIndex, _validator, _ndbConfiguration));
                }
                else if (allocationHidBlockIndex == 8 || allocationHidBlockIndex % 128 == 8)
                {
                    HeapOnNodeBlocks.Add(new HeapOnNodeBlock(new MemoryStream(), HeapOnNodeDataBlockType.BitmapHeader, allocationHidBlockIndex, _validator, _ndbConfiguration));
                }
                else
                {
                    HeapOnNodeBlocks.Add(new HeapOnNodeBlock(new MemoryStream(), HeapOnNodeDataBlockType.PageHeader, allocationHidBlockIndex, _validator, _ndbConfiguration));
                }

                
            }



            var allocationBlock = _heapOnNodeBlocks[allocationHidBlockIndex];
            var heapID = new HeapID(0, Convert.ToUInt32(allocationHidBlockIndex));
            heapID = allocationBlock.Allocate(heapID, size);

            if (allocationHidBlockIndex < 8)
            {
                HeapOnNodeBlocks[0].HeapOnNodeHeader.SetHeapFillLevel(allocationBlock.GetHeapFillLevel(), allocationHidBlockIndex);
            }
            else
            {
                
                int bitMapHeaderIndex = allocationHidBlockIndex / 128 * 128 + 8;
                int relativeBlockIndex = allocationHidBlockIndex / 128 + allocationHidBlockIndex % 128;
                HeapOnNodeBlocks[bitMapHeaderIndex].HeapOnNodeBitmapHeader.SetHeapFillLevel(allocationBlock.GetHeapFillLevel(), relativeBlockIndex);
            }

            HeapIds.Add(heapID);
            return heapID;
        }

        internal void Allocate(HeapID hid, int size)
        {
            HeapOnNodeBlocks[Convert.ToInt32(HeapID.GetHeapBlockIndex(hid))].Allocate(hid,size);
        }

        internal void FreeAllocation(HeapID hid)
        {
            HeapOnNodeBlocks[Convert.ToInt32(HeapID.GetHeapBlockIndex(hid))].FreeAllocation(hid);
        }

        public abstract void Read(Stream stream);

        public abstract void Write();

        public Range<long> GetRange(int heapBlockIndex,
            uint heapIndex)
        {
            return HeapOnNodeBlocks[heapBlockIndex].GetRange(heapIndex);
        }

        public Range<long> GetRange(HeapID hid)
        {
            return HeapOnNodeBlocks[Convert.ToInt32(HeapID.GetHeapBlockIndex(hid))].GetRange(HeapID.GetHeapIndex(hid));
        }

        public byte[] GetData(HeapID hid)
        {
            int heapBlockIndex = Convert.ToInt32(HeapID.GetHeapBlockIndex(hid));
            uint heapIndex = HeapID.GetHeapIndex(hid);

            return HeapOnNodeBlocks[heapBlockIndex].GetData(heapIndex);
        }

        public Stream GetStream(HeapID hid)
        {
            return HeapOnNodeBlocks[Convert.ToInt32(HeapID.GetHeapBlockIndex(hid))].GetHeapIndexStream(HeapID.GetHeapIndex(hid));
        }

        /// <summary>
        ///     Writes the data to the block to the next available heap allocation.
        /// </summary>
        /// <param name="value"></param>
        /// <returns>The new Heap ID.</returns>
        public HeapID WriteData(byte[] value)
        {
            if (value.Length > _heapOnNodeConfiguration.MaximumAllocationSize)
            {
                return new HeapID() { Value = WriteDataToSubnode(value) };
            }
            else
            {
                var hid = Allocate(value.Length);
                WriteData(hid, value);
                return hid;
            }
            
        }

        /// <summary>
        ///     Write the data to the specified HeapId.
        /// </summary>
        /// <param name="hid"></param>
        /// <param name="value"></param>
        /// <remarks>
        ///     Calculate the block index and the heap index from the HeapID.
        /// </remarks>
        public void WriteData(HeapID hid, byte[] value)
        {
            int heapBlockIndex = Convert.ToInt32(HeapID.GetHeapBlockIndex(hid));
            uint heapIndex = HeapID.GetHeapIndex(hid);
            HeapOnNodeBlocks[heapBlockIndex].WriteData(heapIndex, value);
        }

        public abstract HeapNodeID WriteDataToSubnode(byte[] value);

    }
}
