namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    internal abstract class AbstractUnicode4kBTPage :  IBTPage
    {
        public AbstractUnicode4kBTPage()
        {
            this.Unicode4kPageTrailer = new Unicode4kPageTrailer();
            this.ShouldReadTrailer = true;
            this.SubPages = new List<IBTPage>();
            this.HasChanged = false;
        }

        public AbstractUnicode4kBTPage(Unicode4kPageTrailer pageTrailer)
        {
            this.Unicode4kPageTrailer = pageTrailer;
            this.ShouldReadTrailer = false;
            this.SubPages = new List<IBTPage>();
            this.HasChanged = false;
        }


        public List<IBTPage> SubPages { get; private set; }

        public bool ShouldReadTrailer { get; set; }

        /// <summary>
        /// Number of entries on this page
        /// </summary>
        public ushort cEnt;

        /// <summary>
        /// Maximum number of entries on this page
        /// </summary>
        public ushort cEntMax;

        /// <summary>
        /// The size of each IEntry
        /// </summary>
        public byte cbEnt;

        /// <summary>
        /// The level of this page. A level of zero indicates a leaf.
        /// </summary>
        public byte cLevel;

        public byte[] _ignore { get; protected set; }

        public const int DataSize = 4056;

        public const int EntriesEndOffset = 4056;

        public const int PageTrailerOffset = 4072;

        /// <summary>
        /// The page trailer
        /// </summary>
        internal Unicode4kPageTrailer Unicode4kPageTrailer;

        public IPageTrailer PageTrailer
        {
            get
            {
                return this.Unicode4kPageTrailer;
            }
        }

        public int NumberOfEntries
        {
            get
            {
                return this.cEnt;
            }

            set
            {
                this.cEnt = Convert.ToUInt16(value);
            }
        }

        public int MaximumNumberOfEntries
        {
            get
            {
                return this.cEntMax;
            }

            set
            {
                this.cEntMax = Convert.ToUInt16(value);
            }
        }

        public byte EntrySize
        {
            get
            {
                return this.cbEnt;
            }

            set
            {
                this.cbEnt = value;
            }
        }

        public bool HasChanged { get; set; }

        public byte Level
        {
            get
            {
                return this.cLevel;
            }

            set
            {
                this.cLevel = value;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <remarks>
        ///     Read the common values first. 
        ///     Set the stream to the beginning of the page specific entries.
        /// </remarks>
        public void Read(BinaryReader reader)
        {
            var absoluteStart = reader.BaseStream.Position;

            reader.BaseStream.Position = absoluteStart + EntriesEndOffset;

            this.cEnt = reader.ReadUInt16();
            this.cEntMax = reader.ReadUInt16();
            this.cbEnt = reader.ReadByte();
            this.cLevel = reader.ReadByte();

            var dwPadding = new byte[10];
            reader.Read(dwPadding, 0, dwPadding.Length);

            if (this.ShouldReadTrailer)
            {
                this.Unicode4kPageTrailer.Read(reader);
            }

            reader.BaseStream.Position = absoluteStart;

            this.ReadEntries(reader);
        }

        protected abstract void ReadEntries(BinaryReader reader);

        public void Write(BinaryWriter writer)
        {
            this.WritePage(writer);
            this.WriteTrailer(writer);
        }

        public void WritePage(BinaryWriter writer)
        {
            long originalPosition = writer.BaseStream.Position;

            this.WriteEntries(writer);

            writer.BaseStream.Position = originalPosition + EntriesEndOffset;

            writer.Write(this.cEnt);
            writer.Write(this.cEntMax);
            writer.Write(this.cbEnt);
            writer.Write(this.cLevel);
            var dwPadding = new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            writer.Write(dwPadding);
        }

        internal void WriteTrailer(BinaryWriter writer)
        {
            this.Unicode4kPageTrailer.Write(writer);
        }

        protected abstract void WriteEntries(BinaryWriter writer);
    }
}
