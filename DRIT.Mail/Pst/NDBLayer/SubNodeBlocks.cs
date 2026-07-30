using System.Collections.Generic;
using DRIT.Mail.Pst.NDBLayer.Blocks;

namespace DRIT.Mail.Pst.NDBLayer
{
    /// <summary>
    ///     Class for handling SL and SIBlocks.
    /// </summary>
    internal class SubNodeBlocks
    {
        private Dictionary<long, ISLBlock> _slBlocks;

        private Dictionary<long, ISIBlock> _siBlocks;

        private Dictionary<long, ISLEntry> _slEntryReferencesByBlockId;

        public SubNodeBlocks()
        {
            this._slBlocks = new Dictionary<long, ISLBlock>();
            this._siBlocks = new Dictionary<long, ISIBlock>();
            this._slEntryReferencesByBlockId = new Dictionary<long, ISLEntry>();
        }

        public Dictionary<long, ISLBlock> SlBlocks
        {
            get { return _slBlocks; }
        }

        public Dictionary<long, ISIBlock> SiBlocks
        {
            get { return _siBlocks; }
        }

        public Dictionary<long, ISLEntry> SlEntryReferencesByBlockId
        {
            get { return _slEntryReferencesByBlockId; }
        }

        internal void FillEntryReferencesByBlockId()
        {
            if (this._slEntryReferencesByBlockId.Count > 0)
            {
                return;
            }
            foreach (var slBlock in this._slBlocks.Values)
            {
                foreach (var slEntry in slBlock.Entries)
                {
                    this._slEntryReferencesByBlockId.Add(slEntry.BlockIdValue,slEntry);
                }
            }
            //TODO SiBlocks
        }

        internal bool HasNodeReferences(long blockIdValue)
        {
            if (this.SlBlocks.ContainsKey(blockIdValue))
            {
                return true;
            }

            if (this.SlEntryReferencesByBlockId.ContainsKey(blockIdValue))
            {
                return true;
            }

            return false;
        }
    }
}
