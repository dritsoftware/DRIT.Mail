using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
using System.IO;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    internal class StubTableContextStorage : ITableContextStorage
    {
        private TableContextReaderWriter _tableContext;

        public StubTableContextStorage(TableContextReaderWriter tableContext)
        {
            _tableContext = tableContext;
        }

        public TableContextReaderWriter TableContext
        {
            get { return _tableContext; }
        }

        public virtual byte[] GetRowValue(TableRow row, ushort key)
        {
            throw new System.NotImplementedException();
        }

        public virtual void SetRowValue(TableRow row, ushort propertyIdentifier, byte[] value)
        {
            throw new System.NotImplementedException();
        }

        public virtual void ReadRowIndex(HeapID heapId)
        {
           
        }

        public virtual void Read(Stream stream)
        {
            
        }

        public virtual void Write()
        {
            
        }

        public virtual HeapID WriteLargerThanEightBytesVariableValue(TableRow row, TCOLDESC columnDescription)
        {
            throw new System.NotImplementedException();
        }

        public virtual void WriteRowIndex()
        {
            
        }
    }
}
