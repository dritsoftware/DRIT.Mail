using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
using System.IO;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    internal interface ITableContextStorage
    {
        byte[] GetRowValue(TableRow row, ushort key);

        void SetRowValue(TableRow row, ushort propertyIdentifier, byte[] value);

        void ReadRowIndex(HeapID heapId);

        void Read(Stream stream);

        void Write();

        HeapID WriteLargerThanEightBytesVariableValue(TableRow row, TCOLDESC columnDescription); 

        void WriteRowIndex();
    }
}
