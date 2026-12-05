namespace DRIT.Mail.Pst.NDBLayer.DataStructures
{
    using DRIT.Mail.Pst.Shared.Bytes;
    using DRIT.Mail.Pst.Shared.Encodings;
    using System;

    /// <summary>
    ///     Nodes provide the primary abstraction used to reference data stored in the PST file that is not 
    ///     interpreted by the NDB layer. Each node is identified using its NID. Each NID is unique within the 
    ///     namespace in which it is used. Each node referenced by the NBT MUST have a unique NID. 
    ///     However, two subnodes of two different nodes can have identical NIDs, but two subnodes of the 
    ///     same node MUST have different NIDs.
    /// </summary>
    /// <remarks>
    ///     2.2.2.1 NID (Node ID)
    ///     NodeID has the same structure in both ANSI and Unicode.
    /// </remarks>
    internal struct NodeID : IComparable<NodeID>
    {
        /// <summary>
        ///     The portion of a node_id reserved for the type
        ///     [MS-PST] 2.2.2.1/nidType
        /// </summary>
        public const UInt32 NidTypeMask = (UInt32)0x1FL;

        public UInt32 Value { get; set; }

        public static implicit operator NodeID(UInt32 value)
        {
            return new NodeID { Value = value };
        }

        public static implicit operator UInt32(NodeID value)
        {
            return value.Value;
        }

        public static implicit operator NodeID(SpecialInternalNid value)
        {
            return new NodeID { Value = (uint)value };
        }

        public static implicit operator SpecialInternalNid(NodeID value)
        {
            return (SpecialInternalNid)value.Value;
        }

        /// <summary>
        ///     Construct a node_id (NID) from a node type and index
        ///     [MS-PST] 2.2.2.1
        /// </summary>
        /// <param name="nidType">The nid type used by the operation.</param>
        /// <param name="nidIndex">The nid index.</param>
        public static NodeID Create(NidType nidType, uint nidIndex)
        {
            return new NodeID(){NidType = nidType,NidIndex = nidIndex};
        }

        ///// <summary>
        /////     Construct a folders node_id for an OST file
        ///// </summary>
        ///// <param name="nid_index"></param>
        ///// <returns></returns>
        //public static NodeID MakePrvPubNid(NodeID nid_index)
        //{
        //    return CreateNid(NidType.NID_TYPE_NORMAL_FOLDER, ((UInt32)NidType.NID_INDEX_PRV_PUB_BASE) + nid_index);
        //}

        public NidType NidType
        {
            get
            {
                return GetNidType(this.Value);
            }

            set
            {
                this.Value = SetNidType(this.Value, value);
            }
        }

        public uint NidIndex
        {
            get
            {
                return GetNidIndex(this.Value);
            }

            set
            {
                this.Value = SetNidIndex(this.Value, value);
            }
        }

        /// <summary>
        ///     Get a node type from a node id, [MS-PST] 2.2.2.1/nidType
        /// </summary>
        /// <param name="id">The node id</param>
        /// <returns>The node type</returns>
        public static NidType GetNidType(NodeID id)
        {
            return (NidType)BitManipulation.GetBits(id, 0, 5);
        }

        public static uint SetNidType(NodeID id, NidType nidType)
        {
            return BitManipulation.SetBits(id, (uint)nidType, 0, 5);
        }

        /// <summary>
        ///     Get a node index from a node id, [MS-PST] 2.2.2.1/nidIndex
        /// </summary>
        /// <param name="id">The node id</param>
        /// <returns>The node index</returns>
        public static uint GetNidIndex(NodeID id)
        {
            return BitManipulation.GetBits(id, 5, 27);
        }

        public static uint SetNidIndex(NodeID id, uint nidIndex)
        {
            return BitManipulation.SetBits(id, nidIndex, 5, 27);
        }

        public bool IsTable()
        {
            return IsTable(this.NidType);
        }

        public static bool IsTable(NidType nidType)
        {
            if (nidType.ToString().EndsWith("TABLE"))
            {
                return true;
            }
            return false;
        }

        public int CompareTo(NodeID other)
        {
            return this.Value.CompareTo(other.Value);
        }

        public override string ToString()
        {
            string nidTypeString = GetNidType(this).ToString().ToUpper();
            return string.Format("NID: {0} ({1})", this.Value.ToHexString0x(), nidTypeString);
        }

        
    }
}
