using System.Collections.Generic;
using DRIT.Mail.Pst.NDBLayer.Blocks;

namespace DRIT.Mail.Pst.NDBLayer
{
    internal class LargeBlocks
    {
        private Dictionary<long, IXBlock> _xBlocks;

        private Dictionary<long, IXXBlock> _xxBlocks;

        private Dictionary<long, long> _xBlockReferencesByBlockId;

        public LargeBlocks()
        {
            this._xBlocks = new Dictionary<long, IXBlock>();
            this._xxBlocks = new Dictionary<long, IXXBlock>();
            this._xBlockReferencesByBlockId = new Dictionary<long, long>();
        }

        public Dictionary<long, IXBlock> XBlocks
        {
            get { return _xBlocks; }
        }

        public Dictionary<long, IXXBlock> XxBlocks
        {
            get { return _xxBlocks; }
        }

        public Dictionary<long, long> XBlockReferencesByBlockId
        {
            get { return _xBlockReferencesByBlockId; }
        }

        internal void FillEntryReferencesByBlockId()
        {
            if (this._xBlockReferencesByBlockId.Count > 0)
            {
                return;
            }

            foreach (var xBlockBid in this._xBlocks.Keys)
            {
                var xBlock = this._xBlocks[xBlockBid];
                foreach (var referencedBlockId in xBlock.ReferenceDataBlocks)
                {
                    this._xBlockReferencesByBlockId.Add(referencedBlockId, xBlockBid);
                }
            }

            //TODO XXBlock
        }
        internal bool HasNodeReferences(long blockIdValue)
        {
            if (this.XBlocks.ContainsKey(blockIdValue))
            {
                return true;
            }

            if (this.XBlockReferencesByBlockId.ContainsKey(blockIdValue))
            {
                return true;
            }

            return false;
        }
    }
}
