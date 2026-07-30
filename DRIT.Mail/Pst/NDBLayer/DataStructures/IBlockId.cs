namespace DRIT.Mail.Pst.NDBLayer.DataStructures
{
    internal interface IBlockId
    {
        long BlockIdValue { get; set; }

        bool IsInternal { get; set; }

        long BidIndex { get; set; }
    }
}
