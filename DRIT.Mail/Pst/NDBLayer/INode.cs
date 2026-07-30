namespace DRIT.Mail.Pst.NDBLayer
{
    using System.Collections.Generic;

    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    internal interface INode
    {
        IBBTEntry Block { get; set; }

        long BlockIdValue { get; set; }

        long Nid { get; }

        INodeEntry NodeEntry { get; }

        INode ParentNode { get; }

        Dictionary<uint, Subnode> SubNodes { get; }
    }
}
