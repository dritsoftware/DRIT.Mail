namespace DRIT.Mail.Pst.NDBLayer.Pages
{
    using System.IO;

    internal interface IPageTrailer
    {
        PageType PageType { get; set; }

        long BlockIdValue { get; set; }

        long Crc { get; set; }

        int Signature { get; set; }

        int Size();

        void Read(BinaryReader reader);

        void Write(BinaryWriter writer);
    }
}
