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
    internal class UnicodePMapPage : AbstractPMapPage
    { 
        public UnicodePageTrailer UnicodePageTrailer;

        public UnicodePMapPage()
        {
            rgbPMapBits = new BitArray(new byte[PageDataSize]);
            UnicodePageTrailer = new UnicodePageTrailer();
            UnicodePageTrailer.ptype = PageType.ptypePMap;
            UnicodePageTrailer.ptypeRepeat = PageType.ptypePMap;
        }

        internal static UnicodePMapPage CreateWith0xFF()
        {
            var page = new UnicodePMapPage();
            var value = new byte[PageDataSize];
            for(int i = 0;i<value.Length;i++)
            {
                value[i] = 0xFF;
            }

            page.rgbPMapBits = new BitArray(value);
            return page;
        }

        public override IPageTrailer PageTrailer
        {
            get
            {
                return UnicodePageTrailer;
            }
        }

        public override void Read(BinaryReader reader)
        {
            var value = reader.ReadBytes(PageDataSize);
            rgbPMapBits = new BitArray(value);
            UnicodePageTrailer.Read(reader);
        }

        public override void Write(BinaryWriter writer)
        {
            writer.Write(rgbPMapBits.GetByteArray());
            UnicodePageTrailer.Write(writer);
        }
    }
}
