using System;
using System.IO;
using DRIT.Mail.Mapi.Property;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    /// <summary>
    ///     The TCOLDESC structure describes a single column in the TC, 
    ///     which includes metadata about the size of the data associated with this column, 
    ///     as well as whether a column exists, and how to locate the column data from the Row Matrix.
    /// </summary>
    //[DebuggerDisplay("{PropertyIdentifier.ToString}")]
    internal class TCOLDESC
    {
        public TCOLDESC()
        {
            
        }

        public ushort PropertyIdentifier;
        

        public PropertyType PropertyType;
        
        /// <summary>
        ///     Data Offset. This field indicates the offset from the beginning of the row data (in the Row Matrix) where the data for this column can be retrieved. 
        ///     Because each data row is laid out the same way in the Row Matrix, the Column data for each row can be found at the same offset.
        /// </summary>
        public ushort ibData;

        /// <summary>
        ///     Data size. This field specifies the size of the data associated with this column (that is, "width" of the column), in bytes per row. 
        ///     However, in the case of variable-sized data, this value is set to the size of an HNID instead.
        /// </summary>
        public byte cbData;

        /// <summary>
        ///     Cell Existence Bitmap Index. This value is the 0-based index into the CEB bit that corresponds to this Column.
        /// </summary>
        public byte iBit;

        public void Read(BinaryReader reader)
        {
            var tag = reader.ReadBytes(4);
            PropertyIdentifier = BitConverter.ToUInt16(new byte[] { tag[2], tag[3] }, 0);
            PropertyType = (PropertyType)BitConverter.ToUInt16(new byte[] { tag[0], tag[1] }, 0);
            
            ibData = reader.ReadUInt16();
            cbData = reader.ReadByte();
            iBit = reader.ReadByte();
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write((ushort)PropertyType);
            writer.Write(PropertyIdentifier);     
            writer.Write(ibData);
            writer.Write(cbData);
            writer.Write(iBit);
        }

        public override string ToString()
        {
            return PropertyIdentifier.ToString("X4");
        }
    }
}
