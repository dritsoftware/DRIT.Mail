using System.Collections.Generic;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System;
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
    internal class AnsiDensityList : AbstractDensityList, IDensityList
    {


        public static int ExtraSpace = AnsiPageTrailer.AnsiPageTrailerSize - 8;

        /// <summary>
        /// Maximum number of entries in the dlist page
        /// </summary>
        public static int MaximumNumberOfEntries = ExtraSpace / sizeof(uint);

        public AnsiDensityList()
        {

            Ignore = new byte[ExtraSpace];
            AnsiPageTrailer = new AnsiPageTrailer();
            AnsiPageTrailer.ptype = PageType.ptypeDL;
            AnsiPageTrailer.ptypeRepeat = PageType.ptypeDL;
        }

        /// <summary>
        /// The page trailer for this page
        /// </summary>
        public AnsiPageTrailer AnsiPageTrailer;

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
                return AnsiPageTrailer;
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

            reader.BaseStream.Seek(480 - cEntDList * 4, SeekOrigin.Current);
            AnsiPageTrailer.Read(reader);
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

            writer.Seek(480 - cEntDList * 4, SeekOrigin.Current);
            AnsiPageTrailer.Write(writer);
        }
    }
}
