using System.Collections.Generic;
using DRIT.Mail.Pst.NDBLayer.Blocks;

namespace DRIT.Mail.Pst.NDBLayer
{
    internal class LargeBlocks
    {
        private Dictionary<long, IXBlock> _xBlocks;

        private Dictionary<long, IXXBlock> _xxBlocks;

        public LargeBlocks()
        {
            this._xBlocks = new Dictionary<long, IXBlock>();
            this._xxBlocks = new Dictionary<long, IXXBlock>();
        }

        public Dictionary<long, IXBlock> XBlocks
        {
            get { return _xBlocks; }
        }

        public Dictionary<long, IXXBlock> XxBlocks
        {
            get { return _xxBlocks; }
        }
    }
}
