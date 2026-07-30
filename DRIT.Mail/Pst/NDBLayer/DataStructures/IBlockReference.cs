namespace DRIT.Mail.Pst.NDBLayer.DataStructures
{
    internal interface IBlockReference
    {
        long BlockIdValue { get; set; }

        bool IsInternal { get; }

        long Position { get; set; }

        void From(IBlockReference blockReference);
    }
}
