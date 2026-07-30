namespace DRIT.Mail.Mapi
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using DRIT.Mail.Mapi.NamePropertyLookup;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.Shared.Extensions;

    internal class StubMapiPropertyReaderWriter : AbstractMapiPropertyReaderWriter
    {
        private Dictionary<ushort, KeyValuePair<PropertyType, byte[]>> _propertyValues;

        internal StubMapiPropertyReaderWriter()
        {
            this._propertyValues = new Dictionary<ushort, KeyValuePair<PropertyType, byte[]>>();
            this.NamePropertyLookupMap = new StubNamePropertyLookupMap();
        }

        public override bool IsPropertyIdSet(ushort propertyId)
        {
            return this._propertyValues.ContainsKey(propertyId);
        }

        public override IEnumerable<ushort> GetPropertyIds()
        {
            return this._propertyValues.Keys;
        }

        public override PropertyType GetPropertyType(ushort propertyId)
        {
            return this._propertyValues[propertyId].Key;
        }

        public override IEnumerable<PropertyIdTypePair> GetPropertyIdTypePairs()
        {
            foreach (var propertyId in this._propertyValues.Keys)
            {
                yield return new PropertyIdTypePair(propertyId, this._propertyValues[propertyId].Key);
            }
        }

        public override string[] GetMultipleString(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            var value = this.GetValue(propertyId);

            return
                GetMultiValuedVariableSizeBaseTypePropertiesItems(value)
                    .Select(x => x.ToStringAsUnicode())
                    .ToArray();
        }

        public override string[] GetMultipleString8(ushort propertyId, Encoding encoding)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            var value = this.GetValue(propertyId);
            return
                GetMultiValuedVariableSizeBaseTypePropertiesItems(value)
                    .Select(x => encoding.GetString(x))
                    .ToArray();
            
        }

        public override byte[][] GetMultipleBinary(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            return GetMultiValuedVariableSizeBaseTypePropertiesItems(this.GetValue(propertyId)).ToArray();
        }

        public override byte[] GetValue(ushort propertyId)
        {
            if (!this._propertyValues.ContainsKey(propertyId))
            {
                return null;
            }

            return this._propertyValues[propertyId].Value;
        }

        protected override bool PropertyIdExists(ushort propertyId)
        {
            return this._propertyValues.ContainsKey(propertyId);
        }

        public override void RemoveProperty(ushort propertyId)
        {
            this._propertyValues.Remove(propertyId);
        }

        public override void SetMultipleString(ushort propertyId, string[] value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            var byteValue = GetMultiValuedVariableSizeBaseTypePropertiesByteValue(value.Select(x => Encoding.Unicode.GetBytes(x)).ToList());

            this.SetValue(propertyId, PropertyType.PtypMultipleString, byteValue);
        }

        public override void SetMultipleString8(ushort propertyId, string[] value, Encoding encoding)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            var byteValue = GetMultiValuedVariableSizeBaseTypePropertiesByteValue(value.Select(x => encoding.GetBytes(x)).ToList());

            this.SetValue(propertyId,PropertyType.PtypMultipleString8, byteValue);
        }

        internal override void SetValue(ushort propertyId,PropertyType propertyType, byte[] value)
        {
            var keyValuePair = new KeyValuePair<PropertyType, byte[]>(propertyType, value);
            if (this._propertyValues.ContainsKey(propertyId))
            {
                this._propertyValues[propertyId] = keyValuePair;
                return;
            }

            this._propertyValues.Add(propertyId, keyValuePair);
        }

        public override void SetMultipleBinary(ushort propertyId, byte[][] value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            var byteValue = GetMultiValuedVariableSizeBaseTypePropertiesByteValue(value.Select(x => x).ToList());

            this.SetValue(propertyId, PropertyType.PtypMultipleBinary, byteValue);
        }
    }
}
