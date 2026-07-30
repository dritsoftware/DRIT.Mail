namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    internal abstract class AbstractAnsiBTPage : AbstractBTPage, IBTPage
    {
        public AbstractAnsiBTPage()
        {
            this.AnsiPageTrailer = new AnsiPageTrailer();
            this.ShouldReadTrailer = true;
        }

        public AbstractAnsiBTPage(AnsiPageTrailer pageTrailer)
        {
            this.ShouldReadTrailer = false;
            this.AnsiPageTrailer = pageTrailer;
        }

        public bool ShouldReadTrailer { get; set; }

        

        public byte[] _ignore { get; protected set; }

        /// <summary>
        /// The page trailer
        /// </summary>
        internal AnsiPageTrailer AnsiPageTrailer;

        public IPageTrailer PageTrailer
        {
            get
            {
                return this.AnsiPageTrailer;
            }
        }

        public List<IBTPage> SubPages { get; protected set; }

        public const int DataSize = 496;

        public const int EntriesEndOffset = 496;

        public const int PageTrailerOffset = 500;

        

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
            long originalPosition = reader.BaseStream.Position;

            reader.BaseStream.Position = originalPosition + EntriesEndOffset;

            this.cEnt = reader.ReadByte();
            this.cEntMax = reader.ReadByte();
            this.cbEnt = reader.ReadByte();
            this.cLevel = reader.ReadByte();

            if (this.ShouldReadTrailer)
            {
                this.AnsiPageTrailer.Read(reader);
            }

            reader.BaseStream.Position = originalPosition;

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
        }

        internal void WriteTrailer(BinaryWriter writer)
        {
            this.AnsiPageTrailer.Write(writer);
        }

        protected abstract void WriteEntries(BinaryWriter writer);
    }
}
