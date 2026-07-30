using System.Diagnostics;

namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    [DebuggerDisplay("{DebuggerDisplay,nq}")]
    internal class UnicodeNBTPage : AbstractUnicodeBTPageTEntry<INbtEntry>, INBTPage
    {
        public UnicodeNBTPage():base()
        {       
        }

        public SortedDictionary<long,INbtEntry> NbtEntries
        {
            get
            {
                return this.Entries;
            }
        }

        private string DebuggerDisplay
        {
            get { return string.Format("Page BID = {0} CRC: {1}", this.PageTrailer.BlockIdValue.ToString("X"), this.PageTrailer.Crc.ToString("X")); }
        }

        protected override void ReadEntries(BinaryReader reader)
        {
            
            for (int entryIndex = 0; entryIndex < this.cEnt; entryIndex++)
            {
                var entry = new UnicodeNbtEntry();
                entry.NidValue = reader.ReadUInt32();
                reader.ReadUInt32();
                entry.BlockIdValue = Convert.ToInt64(reader.ReadUInt64());
                entry.SubNodeBlockIdValue = Convert.ToInt64(reader.ReadUInt64());
                entry.ParentNid = reader.ReadUInt32();
                entry.dwPadding = reader.ReadUInt32();
                this.Entries.Add(entry.NidValue,entry);
            }
            
        }

        internal void ReadEntries(byte[] entriesBuffer, byte cEnt)
        {
            using (var entriesStream = new MemoryStream(entriesBuffer))
            {
                this.ReadEntries(new BinaryReader(entriesStream));
            }
        }

        protected override void WriteEntries(BinaryWriter writer)
        {
            foreach (var entry in this.Entries.Values)
            {
                var dwPadding = new byte[] { 0, 0, 0, 0 };

                writer.Write(Convert.ToUInt32(entry.Nid));
                writer.Write(dwPadding);
                writer.Write(Convert.ToUInt64(entry.BlockIdValue));
                writer.Write(Convert.ToUInt64(entry.SubNodeBlockIdValue));
                writer.Write(entry.ParentNid);
                writer.Write(dwPadding);
                //writer.Write(((UnicodeNbtEntry)entry).dwPadding); //TODO Do not cast
            }
        }
    }
}
