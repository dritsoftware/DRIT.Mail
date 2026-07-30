using System;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    /// <summary>
    ///     The TCROWID structure is a manifestation of the BTH data record (section 2.3.2.3). 
    ///     The size of the TCROWID structure varies depending on the version of the PST. 
    ///     For the Unicode PST, each record in the BTH are 8 bytes in size, where cbKey is set to 4 and cEnt is set to 4. For an ANSI PST, 
    ///     each record is 6 bytes in size, where cbKey is set to 4 and cEnt is set to 2. The following is the binary layout of the TCROWID structure.
    /// </summary>
    internal struct TCROWID
    {
        public TCROWID(byte[] dwRowIDBytes, byte[] dwRowIndex)
        {
            dwRowID = BitConverter.ToUInt32(dwRowIDBytes, 0);
            if (dwRowIndex.Length == 2)
            {
                this.dwRowIndex = BitConverter.ToUInt16(dwRowIndex, 0);
            }
            else
            {
                this.dwRowIndex = BitConverter.ToUInt32(dwRowIndex, 0);
            }
            
        }

        /// <summary>
        ///     This is the 32-bit primary key value that uniquely identifies a row in the Row Matrix.
        /// </summary>
        public uint dwRowID;

        /// <summary>
        ///     The 0-based index to the corresponding row in the Row Matrix. Note that for ANSI PSTs, the maximum number of rows is 2^16.
        /// </summary>
        public uint dwRowIndex;


    }
}
