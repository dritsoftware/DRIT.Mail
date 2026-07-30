namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    internal interface INbtEntry : INodeEntry
    {
        NodeID ParentNid { get; set; }
    }
}
