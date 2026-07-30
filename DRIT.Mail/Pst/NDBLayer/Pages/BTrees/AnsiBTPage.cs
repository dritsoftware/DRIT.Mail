namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    ///     BTPage with BTEntry entries. Where cLevel is greater than 0.
    /// </summary>
    internal class AnsiBTPage : AbstractAnsiBTPageTEntry<IBtEntry> , IIntermediateBTPage
    {
        public AnsiBTPage()
            : base()
        {
            this.SubPages = new List<IBTPage>();
        }

        public AnsiBTPage(AnsiPageTrailer pageTrailer)
            : base(pageTrailer)
        {
            this.SubPages = new List<IBTPage>();
        }

        public void AddEntries(IBtEntry[] entries)
        {
            foreach (var entry in entries)
            {
                this.Entries.Add(entry.BlockReference.BlockIdValue,entry);
            }
            
        }

        public SortedDictionary<long,IBtEntry> BtEntries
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
                var entry = new AnsiBTEntry();
                entry.key = Convert.ToInt64(reader.ReadUInt32());
                entry.@ref.bid = reader.ReadUInt32();
                entry.@ref.ib = reader.ReadUInt32();

                this.Entries.Add(entry.@ref.bid,entry);
            }
        }

        /// <summary>
        ///     Fills the entries of the BTPage from the entries buffer.
        /// </summary>
        /// <param name="entriesBuffer"></param>
        /// <param name="cEnt"></param>
        public void ReadEntries(byte[] entriesBuffer, byte cEnt)
        {
            using (var entriesStream = new MemoryStream(entriesBuffer))
            {
                this.ReadEntries(new BinaryReader(entriesStream));
            }
        }

        protected override void WriteEntries(BinaryWriter writer)
        {
            foreach (var entry in this.Entries)
            {
                writer.Write(Convert.ToUInt32(entry.Value.Key));
                writer.Write(Convert.ToUInt32(entry.Value.BlockReference.BlockIdValue));
                writer.Write(Convert.ToUInt32(entry.Value.BlockReference.Position));
            }
        }
    }
}
