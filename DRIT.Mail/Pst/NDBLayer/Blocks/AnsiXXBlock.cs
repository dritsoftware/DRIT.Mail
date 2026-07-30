namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System;
    using System.IO;

    /// <summary>     
    ///     The XXBLOCK further expands the data that is associated with a node by using an array of BIDs that 
    ///     reference XBLOCKs. A BLOCKTRAILER is present at the end of an XXBLOCK, and the end of the 
    ///     BLOCKTRAILER MUST be aligned on a 64-byte boundary.
    /// </summary>
    /// <remarks>
    ///     MS-PST 2.2.2.8.3.2.2 XXBLOCK
    /// </remarks>
    internal class AnsiXXBlock : AbstractXXBlock,IXXBlock
    {
        public AnsiXXBlock()
            : base(new AnsiBlockTrailer(), NdbConfiguration.AnsiUnicodeBlockSizeIncrement, 4)
        {
        }

        public void Read(BinaryReader reader)
        {
            this.btype = reader.ReadByte();
            this.cLevel = reader.ReadByte();
            this.cEnt = reader.ReadUInt16();
            this.lcbTotal = reader.ReadUInt32();
            for (int i = 0; i < this.cEnt; i++)
            {
                this.rgbid.Add(reader.ReadUInt32()); 
            }
            
            reader.BaseStream.Seek(this.GetPaddingSize(), SeekOrigin.Current);
            this.BlockTrailer.Read(reader);
        }

        public void Write(BinaryWriter writer)
        {
            this.WriteData(writer);
            this.WriteTrailer(writer);
        }

        public void WriteData(BinaryWriter writer)
        {
            writer.Write(this.btype);
            writer.Write(this.cLevel);
            writer.Write(this.cEnt);
            writer.Write(this.lcbTotal);
            for (int i = 0; i < this.cEnt; i++)
            {
                writer.Write(Convert.ToUInt32(this.rgbid[i]));
            }

            writer.BaseStream.Seek(this.GetPaddingSize(), SeekOrigin.Current);
        }
    }
}
