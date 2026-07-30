namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    internal class Unicode4kBBTPage : AbstractUnicode4kBTPageTEntry<IBBTEntry>, IBbtPage
    {
        public Unicode4kBBTPage()
            : base()
        {
        }

        public Unicode4kBBTPage(Unicode4kPageTrailer pageTrailer)
            : base(pageTrailer)
        {
        }

        public SortedDictionary<long,IBBTEntry> BbtEntries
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
                var entry = new Unicode4kBBTEntry();
                entry.@ref.bid.Value = reader.ReadUInt64();
                entry.@ref.ib = Convert.ToInt64(reader.ReadUInt64());
                entry.Size = reader.ReadUInt16();

                entry.ReferenceCount = reader.ReadUInt16();
                //dwPadding
                reader.ReadUInt32();
                this.Entries.Add(entry.BlockReference.BlockIdValue,entry);
            }
            
        }


        protected override void WriteEntries(BinaryWriter writer)
        {
            foreach (var entry in this.Entries.Values)
            {
                writer.Write(Convert.ToUInt64(entry.BlockReference.BlockIdValue));
                writer.Write(Convert.ToUInt64(entry.BlockReference.Position));
                writer.Write(Convert.ToUInt16(entry.Size));
                writer.Write(Convert.ToUInt16(entry.ReferenceCount));

                var dwPadding = new byte[] { 0, 0, 0, 0 };
                writer.Write(dwPadding);
            }
        }
    }
}
