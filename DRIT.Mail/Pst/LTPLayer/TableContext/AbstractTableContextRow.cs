using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DRIT.Mail.Mapi;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.Shared.Extensions;
using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    internal class AbstractTableContextRow : AbstractMapiPropertyReaderWriter
    {
        private TableContextReaderWriter _tableContext;
        private TableRow _tableRow;

        protected AbstractTableContextRow(TableContextReaderWriter tableContext, TableRow tableRow)
        {
            _tableContext = tableContext;
            _tableRow = tableRow;
        }

        /// <summary>
        ///     Sets the values for the common property ids in the specified property reader writer to the current one.
        /// </summary>
        /// <param name="propertyReader"></param>
        public override void From(IMapiPropertyReader propertyReader)
        {
            var otherPropertyIds = propertyReader.GetPropertyIds();
            var propertyIds = GetPropertyIds().ToArray();
            var commonPropertyIds = otherPropertyIds.Intersect(propertyIds).ToArray();
            foreach (ushort propertyId in commonPropertyIds)
            {
                if (propertyReader.IsPropertyIdSet(propertyId))
                {
                    var propertyType = GetPropertyType(propertyId);
                    var value = propertyReader.GetValue(propertyId);

                    if (value != null && PropertyTypeDefinitions.Get(propertyType).FitsInEightBytes)
                    {
                        var columnDescription = _tableContext.TCINFO.rgTCOLDESC[propertyId];
                        if (value.Length != columnDescription.cbData)
                        {
                            var normalized = new byte[columnDescription.cbData];
                            Array.Copy(value, 0, normalized, 0, Math.Min(value.Length, columnDescription.cbData));
                            value = normalized;
                        }
                    }

                    SetValue(propertyId, propertyType, value);
                }
            }
        }

        private const string ReadingRow = "a table row could not be read";

        public override bool IsPropertyIdSet(ushort propertyId)
        {
            return PstCorruption.Guard(() => _tableRow.GetCellExists(propertyId), ReadingRow);
        }

        public IMapiPropertyReader MapiPropertyReader
        {
            get
            {
                return this;
            }
        }

        public AbstractMapiPropertyReaderWriter ReaderWriter
        {
            get
            {
                return this;
            }
        }

        public TableRow TableRow
        {
            get
            {
                return _tableRow;
            }
        }

        public override IEnumerable<ushort> GetPropertyIds()
        {
            return _tableContext.TCINFO.rgTCOLDESC.Keys;
        }

        public override PropertyType GetPropertyType(ushort propertyId)
        {
            return PstCorruption.Guard(() => _tableContext.TCINFO.rgTCOLDESC[propertyId].PropertyType, ReadingRow);
        }

        public override IEnumerable<PropertyIdTypePair> GetPropertyIdTypePairs()
        {
            return PstCorruption.Guard(
                () => _tableContext.TableColumns.IbdataOrderedColumns
                    .Select(column => new PropertyIdTypePair(column.PropertyIdentifier, column.PropertyType))
                    .ToList(),
                ReadingRow);
        }

        public override byte[] GetValue(ushort propertyId)
        {
            return PstCorruption.Guard(() => _tableContext.GetRowValue(_tableRow, propertyId), ReadingRow);
        }

        public override byte[][] GetMultipleBinary(ushort propertyId)
        {
            if (!PropertyIdExists(propertyId))
            {
                return null;
            }
            return GetMultiValuedVariableSizeBaseTypePropertiesItems(GetValue(propertyId)).ToArray();
        }

        public override string[] GetMultipleString(ushort propertyId)
        {
            if (!PropertyIdExists(propertyId))
            {
                return null;
            }

            var value = GetValue(propertyId);

            string[] rgDataItems = GetMultiValuedVariableSizeBaseTypePropertiesItems(value).Select(x => x.ToStringAsUnicode()).ToArray();

            return rgDataItems;
        }

        public override string[] GetMultipleString8(ushort propertyId, Encoding encoding)
        {
            if (!PropertyIdExists(propertyId))
            {
                return null;
            }

            var value = GetValue(propertyId);

            string[] rgDataItems = GetMultiValuedVariableSizeBaseTypePropertiesItems(value).Select(x => encoding.GetString(x)).ToArray();

            return rgDataItems;
        }

        protected override bool PropertyIdExists(ushort propertyId)
        {
            return _tableContext.TCINFO.rgTCOLDESC.ContainsKey(propertyId);
        }

        public override void RemoveProperty(ushort propertyId)
        {
            _tableRow.RowValues.Remove(propertyId);
            _tableRow.SetCellExists(propertyId,false);
        }

        public override void SetMultipleString(ushort propertyId, string[] value)
        {
            var byteValue = GetMultiValuedVariableSizeBaseTypePropertiesByteValue(value.Select(x => Encoding.Unicode.GetBytes(x)).ToList());

            SetValue(propertyId, PropertyType.PtypMultipleString, byteValue);
        }

        public override void SetMultipleString8(ushort propertyId, string[] value, Encoding encoding)
        {
            var byteValue = GetMultiValuedVariableSizeBaseTypePropertiesByteValue(value.Select(x => encoding.GetBytes(x)).ToList());

            SetValue(propertyId, PropertyType.PtypMultipleString8, byteValue);
        }

        internal override void SetValue(ushort propertyId,PropertyType propertyType, byte[] value)
        {
            //this._tableRow.RowValues.Add(propertyId,value);
            _tableContext.SetRowValue(_tableRow, propertyId,value);
        }

        public override void SetMultipleBinary(ushort propertyId, byte[][] value)
        {
            var byteValue = GetMultiValuedVariableSizeBaseTypePropertiesByteValue(value.Select(x => x).ToList());

            SetValue(propertyId, PropertyType.PtypMultipleBinary, byteValue);
        }
    }
}
