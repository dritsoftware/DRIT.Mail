namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;

    internal class UnicodeFMapPage : AbstractFMapPage
    {
        public UnicodePageTrailer Trailer;

        public UnicodeFMapPage()
        {

            Trailer = new UnicodePageTrailer();
            Trailer.ptype = PageType.ptypeFMap;
            Trailer.ptypeRepeat = PageType.ptypeFMap;
        }

        public override void Read(BinaryReader reader)
        {
            rgbFMapBits = reader.ReadBytes(PageDataSize);
            Trailer.Read(reader);
        }

        public override void Write(BinaryWriter writer)
        {
            writer.Write(rgbFMapBits);
            Trailer.Write(writer);
        }
    }
}
