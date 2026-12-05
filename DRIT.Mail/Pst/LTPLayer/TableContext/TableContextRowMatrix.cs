using System;
using System.IO;
using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    internal class TableContextRowMatrix
    {
        private TableContextReaderWriter _tableContext;

        private ValidationResults _validationResults;

        
        
        public TableContextRowMatrix(TableContextReaderWriter tableContext):this(tableContext, new ValidationResults())
        {
            
        }

        public TableContextRowMatrix(TableContextReaderWriter tableContext, ValidationResults validationResults)
        {

            _tableContext = tableContext;
            _validationResults = new ValidationResults();
            //this.AlwaysReadCellValue = true;
        }

        internal int GetNumberOfRowsInStream(Stream stream)
        { 
            var numberOfBytes = stream.Length;

            return Convert.ToInt32(numberOfBytes / _tableContext.TCINFO.RowSize);
        }

        public bool AlwaysReadCellValue { get; set; }

        /// <summary>
        ///     Stores the size of a storage block. If a row would be split between storage blocks,
        ///     a free space is left, and the next row continues on the following block.
        /// </summary>
        /// <remarks>
        ///     If not set the row matrix rows are written one oafter the other. 
        /// </remarks>
        internal long? BlockSize { get; set; }

        private bool ToReadCell(TableRow tableRow, TCOLDESC column)
        {
            return tableRow.GetCellExists(column.PropertyIdentifier) || AlwaysReadCellValue;
        }

        public int GetSize()
        {
            return _tableContext.Rows.Count * _tableContext.TCINFO.RowSize;
        }

        /// <summary>
        ///     Reads the table row matrix from the specified reader.
        /// </summary>
        /// <param name="reader"></param>
        /// <remarks>
        ///     Determine the number of rows from the row matrix.
        /// </remarks>
        internal void Read(BinaryReader reader)
        {
            int numberOfRows = GetNumberOfRowsInStream(reader.BaseStream);
            long length = reader.BaseStream.Length;

            if (_tableContext.TableRowIndex.RowIndexIdMap.Count < numberOfRows)
            {
                _validationResults.AddError("LTP", "TableContextRowMatrix",
                    string.Format("Row Index contains different number of rows than the row matrix. Row Matrix row count:{0} Row Index row count:{1}", numberOfRows, _tableContext.TableRowIndex.RowIndexIdMap.Count));
                numberOfRows = _tableContext.TableRowIndex.RowIndexIdMap.Count;
                
            }

            int numberOfCEBBytes = _tableContext.TCINFO.GetNumberOfCellExistenceBlockBytes();

            for (int rowMatrixIndex = 0; rowMatrixIndex < numberOfRows; rowMatrixIndex++)
            {
                uint? rowIndexRowId =null;
                if (_tableContext.TableRowIndex.RowIndexIdMap.Forward.ContainsKey(rowMatrixIndex))
                {
                    rowIndexRowId = _tableContext.TableRowIndex.RowIndexIdMap.Forward[rowMatrixIndex];
                }
                else
                {
                    _validationResults.AddError("LTP", "TableContextRowMatrix",
                        string.Format("Row Index Row Id not found for row index {0}", rowMatrixIndex));
                }
                
                long rowStartPosition = reader.BaseStream.Position;


                if (BlockSize.HasValue && length > BlockSize.Value)
                {
                    long endBoundary = (rowStartPosition / BlockSize.Value + 1) * BlockSize.Value;

                    //If this row would not fit in the current block
                    if (rowStartPosition + _tableContext.TCINFO.RowSize > endBoundary)
                    {
                        rowStartPosition = endBoundary;   
                        reader.BaseStream.Position = rowStartPosition;
                    }


                }

                var rowId = reader.ReadUInt32();


                if (rowIndexRowId.HasValue && rowIndexRowId.Value != rowId)
                {
                    _validationResults.AddError("LTP", "TableContextRowMatrix",
                        "RowId is different in the row index and row matrix for the given item");
                }

                reader.BaseStream.Position = rowStartPosition + _tableContext.TCINFO.CellExistenceBlockEndOffset - numberOfCEBBytes;
                var rgbCEB = reader.ReadBytes(numberOfCEBBytes);
                reader.BaseStream.Position = rowStartPosition;

                var tcRowId = new TCROWID() { dwRowID = rowId, dwRowIndex = Convert.ToUInt32(rowMatrixIndex) };
                var tableRow = new TableRow(_tableContext.TCINFO, rgbCEB, tcRowId);

                foreach (TCOLDESC column in _tableContext.TableColumns.IbdataOrderedColumns)
                {
                    //RowID is read above as dwRowID
                    //if (column.PropertyIdentifier == (ushort)PstPropertyTag.PidTagLtpRowId)
                    //{
                    //    continue;
                    //}

                    if (ToReadCell(tableRow, column))
                    {
                        byte[] columnData = reader.ReadBytes(column.cbData);
                        tableRow.RowValues.Add(column.PropertyIdentifier, columnData);

                        //We also read the values stored on the heap or in a subnode, because writing the table writes
                        //every value again. An empty value (the reference is 0) stays as it is in the row.
                        if (!PropertyTypeDefinitions.Get(column.PropertyType).FitsInEightBytes)
                        {
                            HeapNodeID heapNodeId = BitConverter.ToUInt32(columnData, 0);
                            if (heapNodeId != 0)
                            {
                                var value = _tableContext.GetRowValue(tableRow, column.PropertyIdentifier);
                                if (value != null)
                                {
                                    tableRow.HeapOrSubnodeValues.Add(column.PropertyIdentifier, value);
                                }
                            }
                        }
                    }
                    else
                    {
                        reader.BaseStream.Seek(column.cbData, SeekOrigin.Current);
                    }
                    //TODO Check for idData correctness
                }

                reader.BaseStream.Seek(numberOfCEBBytes, SeekOrigin.Current);
                _tableContext.Rows.Add(tableRow);
            }
        }

        
        internal void Write()
        {

        }
    }
}
