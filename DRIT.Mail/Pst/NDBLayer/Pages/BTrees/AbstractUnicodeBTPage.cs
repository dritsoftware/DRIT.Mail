namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using DRIT.Mail.Pst.Shared.Extensions;
    using System;
    using System.Collections.Generic;
    using System.IO;

    internal abstract class AbstractUnicodeBTPage : AbstractBTPage, IBTPage
    {
        public AbstractUnicodeBTPage()
        {
            this.UnicodePageTrailer = new UnicodePageTrailer();
            this.SubPages = new List<IBTPage>();
        }


        public List<IBTPage> SubPages { get; private set; }

        

        //public byte[] _ignore { get; protected set; }

        public const int DataSize = 488;

        public const int EntriesEndOffset = 488;

        public const int PageTrailerOffset = 496;

        /// <summary>
        /// The page trailer
        /// </summary>
        internal UnicodePageTrailer UnicodePageTrailer;

        public IPageTrailer PageTrailer
        {
            get
            {
                return this.UnicodePageTrailer;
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

            this.cEnt = reader.ReadByte();
            this.cEntMax = reader.ReadByte();
            this.cbEnt = reader.ReadByte();
            this.cLevel = reader.ReadByte();

            var dwPadding = new byte[4];
            reader.Read(dwPadding, 0, dwPadding.Length);

            this.UnicodePageTrailer.Read(reader);
            
            reader.BaseStream.Position = absoluteStart;

            this.ReadEntries(reader);
        }

        protected abstract void ReadEntries(BinaryReader reader);

        public void Write(BinaryWriter writer)
        {
            this.WritePage(writer);
            this.WriteTrailer(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <remarks>
        ///     Empty space is filled with zeros in order to get a proper CRC.
        /// </remarks>
        public void WritePage(BinaryWriter writer)
        {
            long originalPosition = writer.BaseStream.Position;

            this.WriteEntries(writer);

            var emptySpaceLength = Convert.ToInt32((originalPosition + EntriesEndOffset) - writer.BaseStream.Position);

            writer.Write(ArrayExtensions.Create<byte>(emptySpaceLength,0));
            //writer.BaseStream.Position = originalPosition + EntriesEndOffset;

            writer.Write(this.cEnt);
            writer.Write(this.cEntMax);
            writer.Write(this.cbEnt);
            writer.Write(this.cLevel);
            var dwPadding = new byte[] { 0, 0, 0, 0 };
            writer.Write(dwPadding);
        }

        internal void WriteTrailer(BinaryWriter writer)
        {
            this.UnicodePageTrailer.Write(writer);
        }

        protected abstract void WriteEntries(BinaryWriter writer);
    }
}
