namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    internal class Unicode4kNBTPage : AbstractUnicode4kBTPageTEntry<INbtEntry>, INBTPage
    {
        public Unicode4kNBTPage()
            : base()
        {
        }

        public Unicode4kNBTPage(Unicode4kPageTrailer pageTrailer)
            : base(pageTrailer)
        {
        }

        public SortedDictionary<long,INbtEntry> NbtEntries
        {
            get
            {
                return this.Entries;
            }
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
                reader.ReadUInt32();
                this.Entries.Add(entry.NidValue, entry);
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
            }
        }
    }
}
