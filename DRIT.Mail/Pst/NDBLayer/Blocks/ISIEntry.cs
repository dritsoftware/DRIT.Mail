namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System.IO;

    internal interface ISIEntry
    {
        long Nid { get; set; }

        long DataBid { get; set; }

        void Read(BinaryReader reader);

        void Write(BinaryWriter writer);
    }
}
