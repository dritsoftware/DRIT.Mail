using System.Collections.Generic;

namespace DRIT.Mail.Pst.NDBLayer
{
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    internal class Node : INode
    {
        protected INbtEntry _nbtEntry;

        protected IBBTEntry _block;

        private Dictionary<uint, Subnode> _subNodes;

        public Node(INbtEntry nbtEntry)
        {
            this._nbtEntry = nbtEntry;
            
            this._subNodes = new Dictionary<uint, Subnode>();
        }

        public IBBTEntry Block
        {
            get
            {
                return this._block;
            }

            set { this._block = value; }
        }

        public long BlockIdValue
        {
            get
            {
                return this._nbtEntry.BlockIdValue;
            }
            set
            {
                this._nbtEntry.BlockIdValue = value;
            }
        }

        public long Nid
        {
            get { return this._nbtEntry.Nid; }
        }

        public INbtEntry NbtEntry
        {
            get
            {
                return this._nbtEntry;
            }
        }

        public INodeEntry NodeEntry
        {
            get { return this._nbtEntry; }
        }

        public INode ParentNode
        {
            get
            {
                return this;
            }
        }



        public Dictionary<uint, Subnode> SubNodes
        {
            get
            {
                return this._subNodes;
            }
        }

        //public IBBTEntry GetBlockEntry(long bid)
        //{
        //    foreach (var blockEntry in this.Blocks)
        //    {
        //        if (blockEntry.BlockReference.BlockIdValue == bid)
        //        {
        //            return blockEntry;
        //        }
        //    }

        //    foreach (var subNode in this.SubNodes.Values)
        //    {
        //        foreach (var blockEntry in subNode.Blocks)
        //        {
        //            if (blockEntry.BlockReference.BlockIdValue == bid)
        //            {
        //                return blockEntry;
        //            }
        //        }
        //    }

        //    throw new ApplicationException(string.Format("Data block (bid:{0}) not found in node.", bid));
        //}

        //public IEnumerable<IBBTEntry> GetAllBlocks()
        //{
        //    foreach (var blockEntry in this.Blocks)
        //    {
        //        yield return blockEntry;
        //    }

        //    foreach (var subNode in this.SubNodes.Values)
        //    {
        //        foreach (var blockEntry in subNode.Blocks)
        //        {
        //            yield return blockEntry;
        //        }
        //    }
        //}

        public Subnode GetFirstSubnodeByType(NidType nidType)
        {
            foreach (var subNode in this.SubNodes.Values)
            {
                if (NodeID.GetNidType((NodeID)subNode.SlEntry.NidValue) == nidType)
                {
                    return subNode;
                }
            }
            return null;
        }
    }
}
