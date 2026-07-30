namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;

    internal class AnsiFMapPage : AbstractFMapPage
    {
        public AnsiPageTrailer Trailer;

        public uint dwPadding;

        public AnsiFMapPage()
        {
            dwPadding = 0;
            Trailer = new AnsiPageTrailer();
            Trailer.ptype = PageType.ptypeFMap;
            Trailer.ptypeRepeat = PageType.ptypeFMap;
        }

        public override void Read(BinaryReader reader)
        {
            dwPadding = reader.ReadUInt32();
            rgbFMapBits = reader.ReadBytes(PageDataSize);
            Trailer.Read(reader);
        }

        public override void Write(BinaryWriter writer)
        {
            writer.Write(dwPadding);
            writer.Write(rgbFMapBits);
            Trailer.Write(writer);
        }
    }
}
