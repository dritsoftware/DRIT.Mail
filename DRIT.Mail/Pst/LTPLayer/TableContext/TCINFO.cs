using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
using DRIT.Mail.Mapi.Structures;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    /// <summary>
    ///     TCINFO is the header structure for the TC. 
    ///     The TCINFO is accessed using the hidUserRoot field in the HNHDR structure of the containing HN.
    ///     The header contains the column definitions and other relevant data.      
    /// </summary>
    /// <remarks>
    ///     Reference: 2.3.4.1 TCINFO   MS-PST Page 64
    /// </remarks>
    internal class TCINFO
    {
        public TCINFO()
        {
            bType = (byte)HeapClientSignature.TableContext;
            rgib = new ushort[4];
            rgTCOLDESC = new Dictionary<ushort, TCOLDESC>();
            Columns = new List<TCOLDESC>();
        }
        /// <summary>
        ///     TC signature; MUST be set to bTypeTC.
        /// </summary>
        public byte bType;

        /// <summary>
        ///     Column count. This specifies the number of columns in the TC.
        /// </summary>
        public byte cCols;

        /// <summary>
        ///     This is an array of 4 16-bit values that specify the offsets of various groups of data in the actual row data. 
        ///     The application of this array is specified in section 2.3.4.4, which covers the data layout of the Row Matrix.
        /// </summary>
        public ushort[] rgib;

        public ushort CellExistenceBlockEndOffset
        {
            get
            {
                return rgib[(int)TCIOffset.TCI_bm];
            }

            set
            {
                rgib[(int)TCIOffset.TCI_bm] = value;
            }
        }

        public int GetNumberOfCellExistenceBlockBytes()
        {
            return Convert.ToInt32(Math.Ceiling((double)cCols / 8));
        }

        public int RowSize
        {
            get
            {
                return rgib[Convert.ToInt32(TCIOffset.TCI_bm)];
            }
        }

        /// <summary>
        ///     HID to the Row ID BTH. The Row ID BTH contains (RowID, RowIndex) value pairs that correspond to each row of the TC. 
        ///     The RowID is a value that is associated with the row identified by the RowIndex, whose meaning depends on the higher level
        ///     structure that implements this TC. The RowIndex is the zero-based index to a particular row in the Row Matrix.
        /// </summary>
        public HeapID hidRowIndex;

        /// <summary>
        ///     HNID to the Row Matrix (that is, actual table data). This value is set to zero if the TC contains no rows.
        /// </summary>
        public HeapNodeID hnidRows;

        /// <summary>
        ///     Deprecated. Implementations SHOULD ignore this value, and creators of a new PST MUST set this value to zero.
        /// </summary>
        public HeapID hidIndex;

        /// <summary>
        ///     Array of Column Descriptors. This array contains cCol entries of type TCOLDESC structures that define each TC column.
        /// </summary>
        public Dictionary<ushort,TCOLDESC> rgTCOLDESC;

        /// <summary>
        ///     Gets every column descriptor, in the order the file lists them.
        /// </summary>
        /// <remarks>
        ///     A column is identified by its property ID <b>and</b> type: a table can hold the same property ID twice
        ///     with different types (a named property as an integer and as a boolean, for example). The dictionary by
        ///     property ID holds the first column of each ID and serves lookups by ID; the row layout, the column
        ///     count and writing the table back need all the columns, which are in this list.
        /// </remarks>
        public List<TCOLDESC> Columns { get; private set; }


        /// <summary>
        ///     Reads TCINFO from the specified stream.
        /// </summary>
        /// <param name="reader"></param>
        public void Read(BinaryReader reader)
        {
            bType = reader.ReadByte();
            cCols = reader.ReadByte();
            

            for (int i = 0; i < 4; i++)
            {
                rgib[i] = reader.ReadUInt16();
            }
            hidRowIndex = reader.ReadUInt32();
            hnidRows = reader.ReadUInt32();
            hidIndex = reader.ReadUInt32();

            for (int i = 0; i < cCols; i++)
            {
                var colDesc = new TCOLDESC();
                colDesc.Read(reader);
                this.Columns.Add(colDesc);
                if (!rgTCOLDESC.ContainsKey(colDesc.PropertyIdentifier))
                {
                    rgTCOLDESC.Add(colDesc.PropertyIdentifier, colDesc);
                }
            }
            
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="writer"></param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(bType);
            writer.Write(cCols);
            
            for (int i = 0; i < 4; i++)
            {
                writer.Write(rgib[i]);
            }

            writer.Write(hidRowIndex);
            writer.Write(hnidRows);
            writer.Write(hidIndex);

            // The column descriptors are sorted by tag: property ID, then type.
            foreach (var column in this.Columns.OrderBy(x => x.PropertyIdentifier).ThenBy(x => (ushort)x.PropertyType))
            {
                column.Write(writer);
            }
        }

        internal byte[] ToBytes()
        {
            using (var stream = new MemoryStream())
            {
                Write(new BinaryWriter(stream));
                return stream.ToArray();
            }
        }
    }
}
