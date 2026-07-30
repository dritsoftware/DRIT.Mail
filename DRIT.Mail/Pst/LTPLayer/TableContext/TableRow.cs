using System.Collections.Generic;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.Shared.Bytes;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    internal class TableRow
    {
        private TCINFO _tcInfo;

        public TableRow(TCINFO tcInfo)
        {
            _tcInfo = tcInfo;
            _rowValues = new Dictionary<ushort, byte[]>();
            _heapOrSubnodeValues = new Dictionary<ushort, byte[]>();
            rgbCEB = new byte[tcInfo.GetNumberOfCellExistenceBlockBytes()];
            SetCellExists((ushort)PstPropertyTag.PidTagLtpRowId,true);
            SetCellExists((ushort)PstPropertyTag.PidTagLtpRowVer, true);
        }

        public TableRow(TCINFO tcInfo, byte[] rgbCEB, TCROWID rowID)
        {
            _tcInfo = tcInfo;
            this.rgbCEB = rgbCEB;
            TCROWID = rowID;
            _rowValues = new Dictionary<ushort, byte[]>();
            _heapOrSubnodeValues = new Dictionary<ushort, byte[]>();
        }

        public TCROWID TCROWID;

        private Dictionary<ushort, byte[]> _rowValues;

        private Dictionary<ushort, byte[]> _heapOrSubnodeValues;

        /// <summary>
        ///     
        /// </summary>
        internal byte[] rgbCEB;

        /// <summary>
        ///     Determines if the cell with the specified property ID exists in the row.
        /// </summary>
        /// <param name="propertyIdentifier"></param>
        /// <remarks>The cell existence bit is used.</remarks>
        /// <returns></returns>
        public bool GetCellExists(ushort propertyIdentifier)
        {
            byte iBit = _tcInfo.rgTCOLDESC[propertyIdentifier].iBit;
            int byteIndex = iBit / 8;
            int bitIndex = iBit % 8;
            return BitManipulation.GetBit(BitManipulation.ReverseBits(rgbCEB[byteIndex]), bitIndex);
        }

        public void SetCellExists(ushort propertyIdentifier,bool value)
        {
            byte iBit = _tcInfo.rgTCOLDESC[propertyIdentifier].iBit;
            int byteIndex = iBit / 8;
            int bitIndex = iBit % 8;

            byte byteToSet = BitManipulation.ReverseBits(rgbCEB[byteIndex]);
            byte byteSet = BitManipulation.SetBit(byteToSet, bitIndex, value);

            rgbCEB[byteIndex] = BitManipulation.ReverseBits(byteSet);
        }

        //public ushort RowMatrixSize()
        //{
        //    ushort size = 0;

        //    foreach (var value in this.RowValues.Values)
        //    {
        //        if (value.Length >= 4)
        //        {
        //            size += 4;
        //        }
        //        else
        //        {
        //            size += Convert.ToUInt16(value.Length);
        //        }
        //    }

        //    return size;
        //}

        public Dictionary<ushort, byte[]> RowValues
        {
            get
            {
                return _rowValues;
            }
        }

        public Dictionary<ushort, byte[]> HeapOrSubnodeValues
        {
            get
            {
                return _heapOrSubnodeValues;
            }
        }
    }
}
