namespace DRIT.Mail.Pst.NDBLayer
{
    using System.Collections.Generic;

    using DRIT.Mail.Pst.NDBLayer.Blocks;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    internal class Subnode : INode
    {
        protected ISLEntry _slEntry;

        protected IBBTEntry _block;

        protected Dictionary<uint, Subnode> _subNodes;

        public Subnode(ISLEntry slEntry, INode parentNode)
        {
            this._slEntry = slEntry;
            this.ParentNode = parentNode;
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
                return this._slEntry.BlockIdValue;
            }

            set
            {
                this._slEntry.BlockIdValue = value;
            }
        }

        public ISLEntry SlEntry
        {
            get
            {
                return this._slEntry;
            }
        }

        public long Nid
        {
            get { return this._slEntry.NidValue; }
        }

        public INodeEntry NodeEntry
        {
            get { return this._slEntry; }
        }

        public INode ParentNode { get; private set; }

        public Dictionary<uint, Subnode> SubNodes
        {
            get
            {
                return this._subNodes;
            }
        }
    }
}
