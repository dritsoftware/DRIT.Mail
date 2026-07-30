namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.Collections;
    using System.IO;
    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.Shared.Bytes;

    /// <summary>
    /// <para>An old allocation system optimized for pages</para>
    /// <para>
    /// Similar to an amap_page, except each bit refers to page_size bytes
    /// rather than bytes_per_slot bytes. This allocation scheme is no longer used
    /// as of Outlook 2007 SP2, however these pages are still created in the file
    /// for backwards compatability purposes.</para>
    /// <para> [MS-PST] 2.2.2.7.3.1</para>
    /// </summary>
    internal class AnsiPMapPage : AbstractPMapPage
    {

        public uint dwPadding;

        public AnsiPageTrailer AnsiPageTrailer;

        public AnsiPMapPage()
        {
            rgbPMapBits = new BitArray(new byte[PageDataSize]);
            AnsiPageTrailer = new AnsiPageTrailer();
            AnsiPageTrailer.ptype = PageType.ptypePMap;
            AnsiPageTrailer.ptypeRepeat = PageType.ptypePMap;
        }

        public override IPageTrailer PageTrailer
        {
            get
            {
                return AnsiPageTrailer;
            }
        }

        public override void Read(BinaryReader reader)
        {
            dwPadding = reader.ReadUInt32();
            rgbPMapBits = new BitArray(reader.ReadBytes(PageDataSize));
            AnsiPageTrailer.Read(reader);
        }

        public override void Write(BinaryWriter writer)
        {
            writer.Write(dwPadding);
            writer.Write(rgbPMapBits.GetByteArray());
            AnsiPageTrailer.Write(writer);
        }
    }
}
