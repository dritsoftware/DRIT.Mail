namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    internal class AnsiBBTPage : AbstractAnsiBTPageTEntry<IBBTEntry>, IBbtPage
    {
        public AnsiBBTPage()
            : base()
        {
        }

        public AnsiBBTPage(AnsiPageTrailer pageTrailer)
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
                var entry = new AnsiBBTEntry();
                entry.@ref.bid = reader.ReadUInt32();
                entry.@ref.ib = reader.ReadUInt32();
                entry.Size = reader.ReadUInt16();
                entry.ReferenceCount = reader.ReadUInt16();
                this.Entries.Add(entry.@ref.bid,entry);
            }
            
        }

        protected override void WriteEntries(BinaryWriter writer)
        {
            foreach (var entry in this.Entries.Values)
            {
                writer.Write(Convert.ToUInt32(entry.BlockReference.BlockIdValue));
                writer.Write(Convert.ToUInt32(entry.BlockReference.Position));
                writer.Write(Convert.ToUInt16(entry.Size));
                writer.Write(Convert.ToUInt16(entry.ReferenceCount));
            }
        }

        public void ReadEntries(byte[] entriesBuffer, byte cEnt)
        {
            using (var entriesStream = new MemoryStream(entriesBuffer))
            {
                this.ReadEntries(new BinaryReader(entriesStream));
            }
        }
    }
}
