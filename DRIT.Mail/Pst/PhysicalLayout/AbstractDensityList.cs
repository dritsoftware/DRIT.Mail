using System;
using System.Collections.Generic;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal abstract class AbstractDensityList
    {
        public AbstractDensityList()
        {
            bFlags = 0;
            rgDListPageEnt = new List<DensityListPageEntry>();
            wPadding = 0;
        }

        /// <summary>
        /// Flags indicating the state of the dlist page
        /// </summary>
        public byte bFlags;

        /// <summary>
        /// Number of entries in the entries array
        /// </summary>
        public byte cEntDList;


        public ushort wPadding;

        /// <summary>
        /// The current AMap page used for allocations
        /// </summary>
        public uint ulCurrentPage { get; internal set; }

        /// <summary>
        /// Each entry has bits for the amap page (ordinal) and free space (slots)
        /// </summary>
        public List<DensityListPageEntry> rgDListPageEnt { get; private set; }

        public void AddEntry(DensityListPageEntry entry)
        {
            rgDListPageEnt.Add(entry);
            cEntDList++;
        }

        public byte[] Ignore { get; protected set; }
    }
}
