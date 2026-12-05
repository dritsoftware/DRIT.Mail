using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.PhysicalLayout;
using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    /// <summary>
    ///     Represents an abstract implementation of a Table Context.
    /// </summary>
    internal class TableContextReaderWriter
    {
       

        public TCINFO TCINFO;

        private TableContextColumns _tableColumns;

        private TableContextRowIndex _tableRowIndex;

        private TableContextRowMatrix _tableRowMatrix;

        public List<TableRow> Rows { get; private set; }

        private ValidationResults _validationResults;

        private AbstractNodeDatabase _nodeDatabase;

        private INode _node;

        protected AbstractPstFile _file;

        private ITableContextStorage _tableContextStorage;

        public TableContextReaderWriter(AbstractPstFile file, INode node):this(file.NodeDatabase,node)
        {
            _file = file;
        }

        //public TableContext(AbstractPstFile file, uint nid)
        //{
        //    this._file = file;
        //}

        /// <summary>
        ///     Creates a PstTableContext based on the specified block entry on the node.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="nodeDatabase">The node database used by the operation.</param>
        public TableContextReaderWriter(AbstractNodeDatabase nodeDatabase, INode node)
            : this(new HeapOnNodeReaderWriter(nodeDatabase, node))
        {
            _file = nodeDatabase.File;
        }

        internal TableContextReaderWriter(HeapOnNodeReaderWriter heapOnNode)
            : this((AbstractHeapOnNodeReaderWriter)heapOnNode)
        {
            _tableContextStorage = new WriteLaterHeapOnNodeTableContextStorage(this, heapOnNode);
            _tableRowIndex = new TableContextRowIndex(TableContextStorage);
            _node = heapOnNode.Node;
            _nodeDatabase = heapOnNode.NodeDatabase;
            _tableRowMatrix.BlockSize = _nodeDatabase.NdbConfiguration.MaximumBlockSize - _nodeDatabase.NdbConfiguration.BlockTrailerSize;
            _validationResults = heapOnNode.ValidationResults;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="heapOnNode">The heap on node used by the operation.</param>
        internal TableContextReaderWriter(AbstractHeapOnNodeReaderWriter heapOnNode):this()
        {
            _tableContextStorage = new WriteLaterHeapOnNodeTableContextStorage(this, heapOnNode);
            _tableRowIndex = new TableContextRowIndex(TableContextStorage);
        }

        internal TableContextReaderWriter(ITableContextStorage tableContextStorage):this()
        {

            _tableContextStorage = tableContextStorage;
            _tableRowIndex = new TableContextRowIndex(TableContextStorage);
        }

        private TableContextReaderWriter()
        {
            TCINFO = new TCINFO();
            Rows = new List<TableRow>();
            _tableColumns = new TableContextColumns(TCINFO);
            _tableRowMatrix = new TableContextRowMatrix(this);

            _validationResults = new ValidationResults();
        }

        internal AbstractPstFile File
        {
            get { return _file; }
        }

        

        internal TableContextColumns TableColumns
        {
            get
            {
                return _tableColumns;
            }
        }



        internal TableContextRowIndex TableRowIndex
        {
            get
            {
                return _tableRowIndex;
            }
        }

        internal TableContextRowMatrix TableRowMatrix
        {
            get
            {
                return _tableRowMatrix;
            }
        }

        internal ITableContextStorage TableContextStorage
        {
            get { return _tableContextStorage; }
        }

        public static TableContextReaderWriter Create(Stream stream, AbstractNodeDatabase nodeDatabase, Node node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(nodeDatabase, node);

            var tableContext = new TableContextReaderWriter(heapOnNode);
            return tableContext;
        }

        /// <summary>
        ///     Adds row with the specified row ID to the table.
        /// </summary>
        /// <param name="dwRowID"></param>
        /// <returns>The created TableRow.</returns>
        internal TableRow AddRow(uint dwRowID)
        {
            var row = new TableRow(TCINFO);
            row.TCROWID.dwRowID = dwRowID;
            row.TCROWID.dwRowIndex = Convert.ToUInt32(Rows.Count);
            row.RowValues.Add((ushort)PstPropertyTag.PidTagLtpRowVer, BitConverter.GetBytes(row.TCROWID.dwRowIndex + 1));
            TableRowIndex.RowIndexIdMap.Add(Convert.ToInt32(row.TCROWID.dwRowIndex), row.TCROWID.dwRowID);
            Rows.Add(row);
            return row;
        }

        /// <summary>
        ///     Inserts a row with the specified row ID at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index at which to insert the row.</param>
        /// <param name="dwRowID">The row ID for the new row.</param>
        /// <returns>The created TableRow.</returns>
        internal TableRow InsertRow(int index, uint dwRowID)
        {
            if (index < 0 || index > Rows.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index),
                    string.Format("index must be between 0 and {0}, but was {1}.", Rows.Count, index));
            }

            var row = new TableRow(TCINFO);
            row.TCROWID.dwRowID = dwRowID;
            Rows.Insert(index, row);

            ReindexRows();

            return row;
        }

        /// <summary>
        ///     Reindexes all rows and rebuilds the row index ID map.
        /// </summary>
        private void ReindexRows()
        {
            TableRowIndex.RowIndexIdMap.Clear();
            for (int i = 0; i < Rows.Count; i++)
            {
                Rows[i].TCROWID.dwRowIndex = Convert.ToUInt32(i);
                Rows[i].RowValues[(ushort)PstPropertyTag.PidTagLtpRowVer] = BitConverter.GetBytes(Convert.ToUInt32(i) + 1);
                TableRowIndex.RowIndexIdMap.Add(Convert.ToInt32(Rows[i].TCROWID.dwRowIndex), Rows[i].TCROWID.dwRowID);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dwRowID"></param>
        /// <remarks></remarks>
        internal void DeleteRowById(uint dwRowID)
        {
            var row = Rows.First(x => x.TCROWID.dwRowID == dwRowID);
            Rows.Remove(row);

            ReindexRows();
        }

        /// <summary>
        ///     Removes all rows from the table.
        /// </summary>
        internal void ClearRows()
        {
            Rows.Clear();
            TableRowIndex.RowIndexIdMap.Clear();
        }
        /// <summary>
        ///     
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///     Name Property Lookup Map is used to get the property exact definitions. That is why this method is placed here. 
        /// </remarks>
        public IEnumerable<PropertyDefinition> GetColumnPropertyDefinitions()
        {
            foreach (var colDesc in TCINFO.Columns)
            {
                yield return GetColumnPropertyIdDefinitionPair(colDesc).PropertyDefinition;
            }
        }

        public IEnumerable<PropertyIdDefinitionPair> GetColumnPropertyIdDefinitionPairs()
        {
            foreach (var colDesc in TCINFO.Columns)
            {
                yield return GetColumnPropertyIdDefinitionPair(colDesc);
            }
        }

        internal IEnumerable<PropertyDefinitionValuePair> GetPropertyDefinitionValuePairs(TableRow row)
        {

            foreach (var colDesc in TableColumns.IbdataOrderedColumns)
            {
                yield return new PropertyDefinitionValuePair(GetColumnPropertyIdDefinitionPair(colDesc).PropertyDefinition, GetRowValue(row,colDesc.PropertyIdentifier));
            }
        }

        internal PropertyIdDefinitionPair GetColumnPropertyIdDefinitionPair(TCOLDESC colDesc)
        {
            PropertyDefinition propertyDefinition;
            if (
                    _file.NamePropertyLookupMap.PropertyLongIdToPropertyIdMap.Reverse.ContainsKey(
                        colDesc.PropertyIdentifier))
            {
                var propertySetLongIdPair =
                    _file.NamePropertyLookupMap.PropertyLongIdToPropertyIdMap.Reverse[
                        colDesc.PropertyIdentifier];
                propertyDefinition = new PropertyDefinition(new PropertySetDefinition() { Guid = propertySetLongIdPair.PropertySetIdentifierGuid }, propertySetLongIdPair.PropertyLongId, colDesc.PropertyType);
            }
            else if (
                _file.NamePropertyLookupMap.PropertyNameToPropertyIdMap.Reverse.ContainsKey(
                    colDesc.PropertyIdentifier))
            {
                string propertyName =
                    _file.NamePropertyLookupMap.PropertyNameToPropertyIdMap.Reverse[colDesc.PropertyIdentifier];
                propertyDefinition = new PropertyDefinition() { PropertyName = propertyName, DataType = PropertyTypeDefinitions.Get(colDesc.PropertyType) };
            }
            else
            {
                propertyDefinition = PropertyDefinition.Create(colDesc.PropertyIdentifier, colDesc.PropertyType);
            }

            return new PropertyIdDefinitionPair(colDesc.PropertyIdentifier,propertyDefinition);
        }

        

        

        

        

        /// <summary>
        /// 
        /// </summary>
        /// <param name="row"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <remarks>
        ///     If the cached HeapOrSubnode values contain the specified property id, then return that.
        /// </remarks>
        public byte[] GetRowValue(TableRow row, ushort key)
        {

            return TableContextStorage.GetRowValue(row, key);
        }

        public void SetRowValue(TableRow row, ushort propertyIdentifier, byte[] value)
        {
            TableContextStorage.SetRowValue(row,propertyIdentifier,value);
        }



        


        

        /// <summary>
        ///     Reads the Table Context from the specified stream.
        /// </summary>
        /// <param name="stream"></param>
        public void Read(Stream stream)
        {
            TableContextStorage.Read(stream);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     Write the header to have the proper allocations of following parts.
        ///     Determine the size of the row index and row matrix.
        ///     Write the row index.
        ///     If the row matrix fits on the heap, write it there, otherwise write it to a subnode. 
        ///     Write the header again with proper values.
        /// </remarks>
        public void Write()
        {
            TableContextStorage.Write();
        }

        
        /// <summary>
        ///     Write the row matrix to a byte array.
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///     If the byte representation fits in 8 bytes and the value is present in row values, write directly the value.
        /// 
        /// </remarks>
        internal byte[] GetRowMatrixAsBytes()
        {
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                int rowIndex = 0;

                int cebSize = TCINFO.GetNumberOfCellExistenceBlockBytes();

                int estimatedLength = Rows.Count * TCINFO.RowSize; 
                foreach (var row in Rows)
                {
                    long rowStartPosition = writer.BaseStream.Position;

                    if (TableRowMatrix.BlockSize.HasValue && estimatedLength > TableRowMatrix.BlockSize.Value)
                    {
                        long endBoundary = (rowStartPosition / TableRowMatrix.BlockSize.Value + 1) * TableRowMatrix.BlockSize.Value;

                        //If this row would not fit in the current block
                        if (rowStartPosition + TCINFO.RowSize > endBoundary)
                        {
                            //long offset = endBoundary - rowStartPosition;
                            rowStartPosition = endBoundary;
                            //reader.BaseStream.Seek(offset, SeekOrigin.Current);
                            writer.BaseStream.Position = rowStartPosition;
                        }
                    }
                    foreach (var columnDescription in TableColumns.IbdataOrderedColumns)
                    {
                        if (columnDescription.PropertyIdentifier == (ushort)PstPropertyTag.PidTagLtpRowId)
                        {
                            writer.Write(row.TCROWID.dwRowID);
                        }
                        else if (PropertyTypeDefinitions.Get(columnDescription.PropertyType).FitsInEightBytes && row.RowValues.ContainsKey(columnDescription.PropertyIdentifier))
                        {
                            var value = row.RowValues[columnDescription.PropertyIdentifier];

                            if (value != null)
                            {
                                if (columnDescription.PropertyType == PropertyType.PtypBoolean)
                                {
                                    writer.Write(value[0]);
                                }
                                else
                                {
                                    if (value.Length != columnDescription.cbData)
                                    {
                                        throw new Exception("Value length should equal to column cbData");
                                    }
                                    writer.Write(value);
                                }
                            }
                            else
                            {
                                stream.Seek(columnDescription.cbData, SeekOrigin.Current);    
                            }
                        }
                        else if (row.HeapOrSubnodeValues.ContainsKey(columnDescription.PropertyIdentifier))
                        {          
                            writer.Write(TableContextStorage.WriteLargerThanEightBytesVariableValue(row, columnDescription));
                        }
                        else
                        {
                            stream.Seek(columnDescription.cbData, SeekOrigin.Current);
                        }

                        //TODO Threw exception for row matrix larger than a block
                        //if (stream.Position != (columnDescription.ibData + columnDescription.cbData) + (this.TCINFO.RowSize * rowIndex))
                        //{
                        //    throw new ApplicationException();
                        //}
                    }
                    writer.Write(row.rgbCEB);
                    //stream.Seek(cebSize, SeekOrigin.Current);
                    rowIndex++;
                }

                return stream.ToArray();
            }
        }
    }
}
