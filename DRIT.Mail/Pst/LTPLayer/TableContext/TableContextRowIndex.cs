using DRIT.Mail.Pst.LTPLayer.BTreeOnHeap;
using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
using DRIT.Mail.Pst.Shared.Collections;
using System;
using System.IO;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    internal class TableContextRowIndex
    {
        private readonly ITableContextStorage _tableContextStorage;

        public TableContextRowIndex(ITableContextStorage tableContextStorage)
        {
            _tableContextStorage = tableContextStorage;
            RowIndexIdMap = new Map<int,uint>();
        }

        public BTreeOnHeapReaderWriter RowIndexBTreeOnHeap { get; private set; }

        public Map<int, uint> RowIndexIdMap;


        

        /// <summary>
        ///     Gets the size of the table row index.
        /// </summary>
        /// <remarks>
        ///     Summary of the BTH header and the entries.
        /// </remarks>
        /// <returns></returns>
        public int GetSize()
        {
            return BTHHeader.Size + RowIndexIdMap.Count * (4 + 4);
        }

        internal HeapID BTHHeaderHeapId { get; set; }

        internal HeapID RowIndexHeapId { get; set; }

        public void ReadRowIndex(HeapID heapId)
        {        
            _tableContextStorage.ReadRowIndex(heapId);
        }

        /// <summary>
        ///     Writes the RowIndex BTH to the stream.
        /// </summary>
        /// <remarks>
        ///     The BTH Header is written to a separate HeapID.
        /// </remarks>
        public void WriteRowIndex()
        {
            _tableContextStorage.WriteRowIndex();
            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal byte[] GetEntriesAsBytes()
        {
            using (var entriesStream = new MemoryStream())
            {
                var writer = new BinaryWriter(entriesStream);

                foreach (var rowIndex in RowIndexIdMap.Forward.Keys)
                {
                    writer.Write(RowIndexIdMap.Forward[rowIndex]);
                    writer.Write(Convert.ToUInt32(rowIndex));       
                }

                return entriesStream.ToArray();
            }
        }

        internal void BuildEntries(BTreeOnHeapReaderWriter bTreeOnHeap)
        {
            foreach (var rowIndex in RowIndexIdMap.Forward.Keys)
            {
                byte[] key = BitConverter.GetBytes(RowIndexIdMap.Forward[rowIndex]);
                byte[] data = BitConverter.GetBytes(Convert.ToUInt32(rowIndex));
                var entry = new LeafBTHDataItem(key,data);

                bTreeOnHeap.DataEntries.Add(entry.Key,entry);
            }
        }

    }
}
