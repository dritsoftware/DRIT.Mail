using DRIT.Mail.Pst.NDBLayer.DataStructures;
using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

namespace DRIT.Mail.Pst.NDBLayer
{
    internal interface INodeEntry : IEntry
    {
        NodeID Nid { get; set; }

        long NidValue { get; set; }

        long BlockIdValue { get; set; }

        long SubNodeBlockIdValue { get; set; }
    }
}
