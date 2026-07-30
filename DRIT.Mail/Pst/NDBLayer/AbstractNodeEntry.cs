using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DRIT.Mail.Pst.NDBLayer.DataStructures;

namespace DRIT.Mail.Pst.NDBLayer
{
    internal abstract class AbstractNodeEntry
    {
        /// <summary>
        ///     Local NID of the subnode. This NID is guaranteed to be unique only within the parent node.
        /// </summary>
        protected NodeID _nid;

        /// <summary>
        ///     The BID of the data block associated with the subnode.
        /// </summary>
        protected long data;

        /// <summary>
        ///     If nonzero, the BID of the subnode of this subnode.
        /// </summary>
        protected long sub;

        public NodeID Nid
        {
            get { return this._nid; }
            set { this._nid = value; }
        }

        public long NidValue
        {
            get
            {
                return _nid;
            }

            set
            {
                this._nid.Value = Convert.ToUInt32(value);
            }
        }

        public long BlockIdValue
        {
            get
            {
                return this.data;
            }

            set
            {
                this.data = value;
            }
        }

        public long SubNodeBlockIdValue
        {
            get
            {
                return this.sub;
            }

            set
            {
                this.sub = value;
            }
        }
    }
}
