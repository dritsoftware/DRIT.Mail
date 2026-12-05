namespace DRIT.Mail.Pst.NDBLayer
{
    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    /// <summary>
    ///     Operations that a node and a subnode have in common.
    /// </summary>
    internal static class SubnodeExtensions
    {
        /// <summary>
        ///     Gets the first subnode of the node or subnode that has the specified type, or <c>null</c>.
        /// </summary>
        public static Subnode GetFirstSubnodeByType(this INode node, NidType nidType)
        {
            foreach (var subNode in node.SubNodes.Values)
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
