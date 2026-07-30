namespace DRIT.Mail.Pst.MessagingLayer
{
    using System;
    using System.Collections.Generic;
    using DRIT.Mail.Pst.LTPLayer.PropertyContext;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     
    /// </summary>
    internal abstract class AbstractPropertyContextMapiPropertyReaderWriter : AbstractMapiPropertyReaderWriter
    {
        protected PropertyContextReaderWriter _propertyContext;

        public override IEnumerable<ushort> GetPropertyIds()
        {
            return this._propertyContext.PropertyContextStorage.Records.Keys;
        }

        public override bool IsPropertyIdSet(ushort propertyId)
        {
            return this._propertyContext.PropertyContextStorage.Records.ContainsKey(propertyId);
        }

        public override PropertyType GetPropertyType(ushort propertyId)
        {
            return this._propertyContext.PropertyContextStorage.Records[propertyId].PropTypeValue;
        }

        public override IEnumerable<PropertyIdTypePair> GetPropertyIdTypePairs()
        {
            foreach (var record in this._propertyContext.PropertyContextStorage.GetRecords())
            {
                yield return
                    new PropertyIdTypePair(record.wPropId,record.PropTypeValue);
            }
        }
        

        

        public override byte[] GetValue(ushort key)
        {
            return this._propertyContext.GetValue(key);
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
