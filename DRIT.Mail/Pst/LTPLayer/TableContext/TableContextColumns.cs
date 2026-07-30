using System;
using System.Collections.Generic;
using System.Linq;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.Shared.Linq;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    internal class TableContextColumns
    {
        private readonly TCINFO _tcinfo;

        private List<TCOLDESC> _fourAndEightByteColumns;

        private List<TCOLDESC> _twoByteColumns;

        private List<TCOLDESC> _oneByteColumns;

        private List<TCOLDESC> _ibitOrderedColumns;

        private List<TCOLDESC> _ibdataOrderedColumns;

        private Dictionary<uint, TCOLDESC> _propertyIdColumnMap;
 
        public TableContextColumns(TCINFO tcinfo)
        {
            _tcinfo = tcinfo;

            _fourAndEightByteColumns = new List<TCOLDESC>();
            _twoByteColumns = new List<TCOLDESC>();
            _oneByteColumns = new List<TCOLDESC>();
            _ibitOrderedColumns = new List<TCOLDESC>();
            _ibdataOrderedColumns = new List<TCOLDESC>();
            _propertyIdColumnMap = new Dictionary<uint, TCOLDESC>();
            Initialize();
        }

        internal List<TCOLDESC> FourAndEightByteColumns
        {
            get
            {
                return _fourAndEightByteColumns;
            }
        }

        internal List<TCOLDESC> TwoByteColumns
        {
            get
            {
                return _twoByteColumns;
            }
        }

        internal List<TCOLDESC> OneByteColumns
        {
            get
            {
                return _oneByteColumns;
            }
        }

        internal List<TCOLDESC> IbitOrderedColumns
        {
            get
            {
                return _ibitOrderedColumns;
            }
        }

        internal List<TCOLDESC> IbdataOrderedColumns
        {
            get
            {
                return _ibdataOrderedColumns;
            }
        }

        internal void Initialize()
        {
            _ibdataOrderedColumns = _tcinfo.rgTCOLDESC.Values.OrderBy(x => x.ibData).ToList();
            _ibitOrderedColumns = _tcinfo.rgTCOLDESC.Values.OrderBy(x => x.iBit).ToList();
            foreach (TCOLDESC column in IbitOrderedColumns)
            {
                AddToSizeSpecificGroup(column);
            }
        }

        public void AddColumn(PropertyDefinition propertyDefinition)
        {
            AddColumn(propertyDefinition.PropertyID.Value, propertyDefinition.DataType.PropertyType);       
        }



        public void AddColumnIfNotExists(PropertyIdTypePair propertyIdTypePair)
        {
            if (!_propertyIdColumnMap.ContainsKey(propertyIdTypePair.PropertyId))
            {
                AddColumn(propertyIdTypePair.PropertyId, propertyIdTypePair.PropertyType);
            }
        }

        public void AddColumnsIfNotExists(IEnumerable<PropertyIdTypePair> propertyIdTypePairs)
        {
            propertyIdTypePairs.ForEach(x=> AddColumnIfNotExists(x));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyIdentifier"></param>
        /// <param name="propertyType"></param>
        /// <param name="size"></param>
        public void AddColumn(ushort propertyIdentifier, PropertyType propertyType)
        {
            var propertyDefinition = PropertyTypeDefinitions.Get(propertyType);

            if (_propertyIdColumnMap.ContainsKey(propertyIdentifier))
            {
                return;
            }

            byte size = (byte)propertyDefinition.PropertySize;

            if (propertyDefinition.IsVariableSize || propertyDefinition.IsMultiple || propertyDefinition.PropertySize == PropertySize.Sixteen)
            {
                size = 4;
            }

            var tableColumn = new TCOLDESC() { PropertyIdentifier = propertyIdentifier, PropertyType = propertyType };
            tableColumn.cbData = size;

            if (_tcinfo.rgTCOLDESC.Count == 0)
            {
                tableColumn.iBit = 0;
                
            }
            else
            {
                byte maximumibit = _tcinfo.rgTCOLDESC.Values.Select(x => x.iBit).Max();
                
                tableColumn.iBit = Convert.ToByte(maximumibit + 1);
            }

            AddToSizeSpecificGroup(tableColumn);
            IbitOrderedColumns.Add(tableColumn);
            _propertyIdColumnMap.Add(propertyIdentifier,tableColumn);
            _tcinfo.rgTCOLDESC.Add(propertyIdentifier, tableColumn);
            _tcinfo.cCols = Convert.ToByte(_tcinfo.rgTCOLDESC.Count);
            UpdateIbdata();
        }

        public bool ContainsColumn(ushort propertyIdentifier)
        {
            return _tcinfo.rgTCOLDESC.ContainsKey(propertyIdentifier);
        }

        public TCOLDESC GetColumn(ushort propertyIdentifier)
        {
            return _tcinfo.rgTCOLDESC[propertyIdentifier];
        }

        

        private void AddToSizeSpecificGroup(TCOLDESC column)
        {
            if (column.cbData == 1)
            {
                OneByteColumns.Add(column);
            }
            else if (column.cbData == 2)
            {
                TwoByteColumns.Add(column);
            }
            else
            {
                FourAndEightByteColumns.Add(column);
            }
            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     Updates rgib in TCINFO
        /// </remarks>
        private void UpdateIbdata()
        {
            IbdataOrderedColumns.Clear();
            ushort ibData = 0;

            foreach (var column in FourAndEightByteColumns)
            {
                column.ibData = ibData;
                ibData += column.cbData;
                IbdataOrderedColumns.Add(column);
                _tcinfo.rgib[0] = Convert.ToUInt16(column.ibData + column.cbData);
            }

            if (TwoByteColumns.Count == 0)
            {
                _tcinfo.rgib[1] = _tcinfo.rgib[0];
            }
            else
            {
                foreach (var column in TwoByteColumns)
                {
                    column.ibData = ibData;
                    ibData += column.cbData;
                    IbdataOrderedColumns.Add(column);
                    _tcinfo.rgib[1] = Convert.ToUInt16(column.ibData + column.cbData);
                }
            }

            if (OneByteColumns.Count == 0)
            {
                _tcinfo.rgib[2] = _tcinfo.rgib[1];
            }
            else
            {
                foreach (var column in OneByteColumns)
                {
                    column.ibData = ibData;
                    ibData += column.cbData;
                    IbdataOrderedColumns.Add(column);
                    _tcinfo.rgib[2] = Convert.ToUInt16(column.ibData + column.cbData);
                }
            }

            var lastColumn = IbdataOrderedColumns[IbdataOrderedColumns.Count - 1];
            _tcinfo.CellExistenceBlockEndOffset = Convert.ToUInt16(lastColumn.ibData + lastColumn.cbData + _tcinfo.GetNumberOfCellExistenceBlockBytes());
        }
    }
}
