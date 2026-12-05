namespace DRIT.Mail.Pst.MessagingLayer
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using DRIT.Mail.Pst.Validation;
    using DRIT.Mail.Pst.LTPLayer.PropertyContext;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     
    /// </summary>
    internal abstract class AbstractPropertyContextMapiPropertyReaderWriter : AbstractMapiPropertyReaderWriter
    {
        protected PropertyContextReaderWriter _propertyContext;

        private const string ReadingProperties = "the properties of an item could not be read";

        public override IEnumerable<ushort> GetPropertyIds()
        {
            return PstCorruption.Guard(() => this._propertyContext.PropertyContextStorage.Records.Keys, ReadingProperties);
        }

        public override bool IsPropertyIdSet(ushort propertyId)
        {
            return PstCorruption.Guard(() => this._propertyContext.PropertyContextStorage.Records.ContainsKey(propertyId), ReadingProperties);
        }

        public override PropertyType GetPropertyType(ushort propertyId)
        {
            return PstCorruption.Guard(() => this._propertyContext.PropertyContextStorage.Records[propertyId].PropTypeValue, ReadingProperties);
        }

        public override IEnumerable<PropertyIdTypePair> GetPropertyIdTypePairs()
        {
            // The records are read completely inside the guard; the caller then enumerates a plain list.
            return PstCorruption.Guard(
                () => this._propertyContext.PropertyContextStorage.GetRecords()
                    .Select(record => new PropertyIdTypePair(record.wPropId, record.PropTypeValue))
                    .ToList(),
                ReadingProperties);
        }

        public override byte[] GetValue(ushort key)
        {
            return PstCorruption.Guard(() => this._propertyContext.GetValue(key), ReadingProperties);
        }

        

        protected override bool PropertyIdExists(ushort propertyId)
        {
            var record = this.GetRecord(propertyId);
            return record != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        protected PCBTHRecord GetRecord(ushort key)
        {
            if (this._propertyContext.PropertyContextStorage.Records.ContainsKey(key))
            {
                return this._propertyContext.PropertyContextStorage.Records[key];
            }
            return null;
        }


        public override void RemoveProperty(ushort propertyId)
        {
            this._propertyContext.PropertyContextStorage.Records.Remove(propertyId);
        }

        

        

        

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyId"></param>
        /// <param name="propertyType"></param>
        /// <param name="value"></param>
        /// <remarks>
        ///     Converts Boolean byte array representation to four bytes.
        /// </remarks>
        internal override void SetValue(ushort propertyId, PropertyType propertyType, byte[] value)
        {
            if (propertyType == PropertyType.PtypBoolean && value.Length != 4)
            {
                this._propertyContext.SetValue(propertyId, propertyType, BitConverter.GetBytes(Convert.ToInt32(BitConverter.ToBoolean(value, 0))));
            }
            else
            {
                this._propertyContext.SetValue(propertyId, propertyType, value);
            }
            
        }

        public abstract void Write();
    }
}
