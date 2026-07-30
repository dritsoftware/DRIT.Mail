using System.Diagnostics;

namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    ///     BTPage with BTEntry entries. Where cLevel is greater than 0.
    /// </summary>
    [DebuggerDisplay("{DebuggerDisplay,nq}")]
    internal class UnicodeBTPage : AbstractUnicodeBTPageTEntry<IBtEntry>, IIntermediateBTPage
        
    {
        public SortedDictionary<long,IBtEntry> BtEntries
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
                var entry = new UnicodeBTEntry();
                entry.key = Convert.ToInt64(reader.ReadUInt32());
                //NID is zero extended to 8 bytes
                var zeros = reader.ReadUInt32();
                entry.@ref.bid.Value = reader.ReadUInt64();
                entry.@ref.ib = Convert.ToInt64(reader.ReadUInt64());

                this.Entries.Add(entry.BlockReference.BlockIdValue,entry);
            }
        }

        protected override void WriteEntries(BinaryWriter writer)
        {
            foreach (var entry in this.Entries.Values)
            {
                writer.Write(Convert.ToUInt64(entry.Key));
                writer.Write(Convert.ToUInt64(entry.BlockReference.BlockIdValue));
                writer.Write(Convert.ToUInt64(entry.BlockReference.Position));
            }
        }

        public void AddEntries(IBtEntry[] entries)
        {
            foreach (var entry in entries)
            {
                this.Entries.Add(entry.BlockReference.BlockIdValue, entry);
            }
            
        }

        
    }
}
