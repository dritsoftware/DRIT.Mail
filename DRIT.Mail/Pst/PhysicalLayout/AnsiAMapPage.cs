namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.Collections;
    using System.IO;
    using DRIT.Mail.Pst.NDBLayer.Pages;

    /// <summary>
    /// <para>The authoritative source of free space in the file</para>
    /// <para>
    /// Each bit in an AMap page refers to bytes_per_slot bytes of the file.
    /// If that bit is set, that indicates those bytes in the file are occupied.
    /// If the bit is not set, that indicates those bytes in the file are available
    /// for allocation. Note that each AMap page "maps" itself. Since an AMap page
    /// (like all pages) is page_size bytes (512), this means the first 8 bytes
    /// of an AMap page are by definition always 0xFF.</para>
    /// <para> [MS-PST] 2.2.2.7.2.1</para>
    /// </summary>
    internal class AnsiAMapPage : AbstractAMapPage
    {
        public uint dwPadding;

        public AnsiPageTrailer Trailer;

        public AnsiAMapPage()
            : base(new AMapPageConfiguration())
        {
            Trailer = new AnsiPageTrailer();
            Trailer.ptype = PageType.ptypeAMap;
            Trailer.ptypeRepeat = PageType.ptypeAMap;
        }

        public override IPageTrailer PageTrailer
        {
            get
            {
                return Trailer;
            }
        }

        public override void Read(BinaryReader reader)
        {
            dwPadding = reader.ReadUInt32();

            // The bits of each byte are stored in reverse order, as in a Unicode page; Write reverses them again.
            var value = reader.ReadBytes(_aMapPageConfiguration.PageDataSize);
            Reverse(value);
            rgbAMapBits = new BitArray(value);
            Trailer.Read(reader);
            base.Read(reader);
        }


        public override void Write(BinaryWriter writer)
        {
            writer.Write(dwPadding);
            writer.Write(GetPageDataToWrite());
            Trailer.Write(writer);
        }
    }
}
