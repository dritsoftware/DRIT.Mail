namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    internal class AnsiNBTPage : AbstractAnsiBTPageTEntry<INbtEntry>, INBTPage
    {
        public AnsiNBTPage()
            : base()
        {
        }

        public AnsiNBTPage(AnsiPageTrailer pageTrailer)
            : base(pageTrailer)
        {
        }

        protected override void ReadEntries(BinaryReader reader)
        {
            for (int entryIndex = 0; entryIndex < this.cEnt; entryIndex++)
            {
                var entry = new AnsiNbtEntry();
                entry.Nid = reader.ReadUInt32();
                entry.BlockIdValue = reader.ReadUInt32();
                entry.SubNodeBlockIdValue = reader.ReadUInt32();
                entry.ParentNid = reader.ReadUInt32();
                this.Entries.Add(entry.Nid,entry);
            }
        }

        protected override void WriteEntries(BinaryWriter writer)
        {
            foreach (var entry in this.Entries.Values)
            {
                writer.Write(Convert.ToUInt32(entry.Nid));
                writer.Write(Convert.ToUInt32(entry.BlockIdValue));
                writer.Write(Convert.ToUInt32(entry.SubNodeBlockIdValue));
                writer.Write(entry.ParentNid);
            }
        }

        public void AddEntries(INbtEntry[] entries)
        {
            foreach (var entry in entries)
            {
                this.Entries.Add(entry.Nid, entry);
            }
            
        }

        public SortedDictionary<long,INbtEntry> NbtEntries
        {
            get
            {
                return this.Entries;
            }
        }
    }
}
