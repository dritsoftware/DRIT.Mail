namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;

    /// <summary>
    /// <para>A metapage holding information about AMap pages</para>
    /// <para>The Density List page contains a list of AMap pages in the file, in ascending
    /// order of density. That is to say, the "emptiest" page is at the top. This is the
    /// data backing the new allocation scheme which replaced the old pmap/fmap/fpmap
    /// scheme, starting in Outlook 2007 SP2.</para>
    /// <para>[MS-PST] 2.2.2.7.4.2</para>
    /// </summary>
    internal class UnicodeDensityList : AbstractDensityList, IDensityList
    {
        

        public static int ExtraSpace = UnicodePageTrailer.UnicodePageTrailerSize - 8;

        /// <summary>
        /// Maximum number of entries in the dlist page
        /// </summary>
        public static int MaximumNumberOfEntries = ExtraSpace / sizeof(uint);

        public UnicodeDensityList()
        {

            Ignore = new byte[ExtraSpace];
            UnicodePageTrailer = new UnicodePageTrailer();
            UnicodePageTrailer.ptype = PageType.ptypeDL;
            UnicodePageTrailer.ptypeRepeat = PageType.ptypeDL;
        }

        /// <summary>
        /// The page trailer for this page
        /// </summary>
        public UnicodePageTrailer UnicodePageTrailer;

        public byte NumberOfEntries
        {
            get
            {
                return cEntDList;
            }

            set
            {
                cEntDList = value;
            }
        }

        public List<DensityListPageEntry> PageEntries
        {
            get
            {
                return rgDListPageEnt;
            }
        }

        public IPageTrailer PageTrailer
        {
            get
            {
                return UnicodePageTrailer;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void Read(BinaryReader reader)
        {
            bFlags = reader.ReadByte();
            cEntDList = reader.ReadByte();
            wPadding = reader.ReadUInt16();
            ulCurrentPage = reader.ReadUInt32();
            
            for (int i = 0; i < cEntDList; i++)
            {
                rgDListPageEnt.Add(new DensityListPageEntry(reader.ReadUInt32()));
            }
            reader.BaseStream.Seek(488 - cEntDList * 4, SeekOrigin.Current);
            UnicodePageTrailer.Read(reader);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(bFlags);
            writer.Write(cEntDList);
            writer.Write(wPadding);
            writer.Write(ulCurrentPage);
            for (int i = 0; i < cEntDList; i++)
            {
                writer.Write(rgDListPageEnt[i].Value);
            }
            writer.Seek(488 - cEntDList * 4, SeekOrigin.Current);
            UnicodePageTrailer.Write(writer);
        }
    }
}
