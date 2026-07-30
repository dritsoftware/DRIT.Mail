namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.Collections;
    using System.IO;
    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.Shared.Bytes;

    internal class UnicodeFPMapPage : AbstractFPMapPage
    {
        public UnicodePageTrailer Trailer;

        public UnicodeFPMapPage()
        {

            Trailer = new UnicodePageTrailer();
            Trailer.ptype = PageType.ptypeFPMap;
            Trailer.ptypeRepeat = PageType.ptypeFPMap;
        }

        public override void Read(BinaryReader reader)
        {
            rgbFPMapBits = new BitArray(reader.ReadBytes(PageDataSize));
            Trailer.Read(reader);
        }

        public override void Write(BinaryWriter writer)
        {
            writer.Write(rgbFPMapBits.GetByteArray());
            Trailer.Write(writer);
        }
    }
}
