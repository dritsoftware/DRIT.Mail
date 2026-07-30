namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    using System;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    /// <summary>
    /// 
    /// </summary>
    internal struct HeapNodeID
    {
        public uint Value { get; set; }

        public static implicit operator HeapNodeID(uint value)
        {
            return new HeapNodeID { Value = value };
        }

        public static implicit operator uint(HeapNodeID value)
        {
            return value.Value;
        }

        // no struct inheritance... -th

        public static implicit operator HeapNodeID(NodeID value)
        {
            return new HeapNodeID { Value = value };
        }

        public static implicit operator NodeID(HeapNodeID value)
        {
            return value.Value;
        }

        /// <summary>
        /// Inspects a heapnode_id (also known as a HNID) to determine if
        /// it is a heap_id (HID), [MS-PST] 2.3.3.2
        /// </summary>
        /// <param name="id">The heapnode_id</param>
        /// <returns>true if this is a heap_id</returns>
        public static bool IsHeapId(HeapNodeID id)
        {
            return NodeID.GetNidType(id) == NidType.NID_TYPE_HID;
        }

        /// <summary>
        ///  Inspects a heapnode_id (also known as a HNID) to determine if
        ///  it is a node_id (NID), [MS-PST] 2.3.3.2
        /// </summary>
        /// <param name="id">The heapnode_id</param>
        /// <returns>true if this is a node_id of a subnode</returns>
        public static bool IsSubnodeId(HeapNodeID id)
        {
            return NodeID.GetNidType(id) != NidType.NID_TYPE_HID;
        }
    }
}
