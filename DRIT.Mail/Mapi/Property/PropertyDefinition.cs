namespace DRIT.Mail.Mapi.Property
{
    using System;
    using System.Collections.Generic;

    internal class PropertyDefinition
    {
        public PropertyDefinition()
        {
            
        }

        public PropertyDefinition(PropertySetDefinition propertySetDefinition, ushort propertyLongID,
            PropertyType propertyType)
        {
            this.PropertySetDefinition = propertySetDefinition;
            this.PropertyLongID = propertyLongID;
            this.DataType = PropertyTypeDefinitions.Get(propertyType);
        }

        public static PropertyDefinition Create(ushort propertyId, PropertyType propertyType)
        {
            var propertyDefinition = new PropertyDefinition();
            propertyDefinition.PropertyID = propertyId;
            propertyDefinition.DataType = PropertyTypeDefinitions.Get(propertyType);
            return propertyDefinition;
        }

        public const string PidLidPrefix = "PidLid";

        public const string PidNamePrefix = "PidName";

        public const string PidTagPrefix = "PidTag";

        public string CanonicalName { get; set; }

        public string Description { get; set; }

        public PropertySetDefinition PropertySetDefinition { get; set; }

        public PropertyTypeDefinition DataType { get; set; }

        public ushort? PropertyID { get; set; }

        public ushort? PropertyLongID { get; set; }

        public string PropertyLongIDHex
        {
            get
            {
                if (this.PropertyLongID.HasValue)
                {
                    return this.PropertyLongID.Value.ToString("X");
                }
                return null;
            }
        }

        public string PropertyName { get; set; }

        public string Area { get; set; }

        public PropertyDefinitionType PropertyDefinitionType
        {
            get
            {
                if (this.CanonicalName.StartsWith(PropertyDefinition.PidTagPrefix))
                {
                    return PropertyDefinitionType.Tag;
                }

                if (this.CanonicalName.StartsWith(PropertyDefinition.PidLidPrefix))
                {
                    return PropertyDefinitionType.Lid;

                }

                if (this.CanonicalName.StartsWith(PropertyDefinition.PidNamePrefix))
                {
                    return PropertyDefinitionType.Name;
                }

                throw new InvalidOperationException("Invalid canonical name.");
            }
        }

        public static Type GetSystemType(PropertyType mapiPropertyType)
        {
            var typeMap = new Dictionary<PropertyType, Type>();
            typeMap.Add(PropertyType.PtypInteger16, typeof(short));
            typeMap.Add(PropertyType.PtypInteger32, typeof(int));
            typeMap.Add(PropertyType.PtypFloating32, typeof(float));
            typeMap.Add(PropertyType.PtypFloating64, typeof(double));
            typeMap.Add(PropertyType.PtypCurrency, typeof(decimal));
            typeMap.Add(PropertyType.PtypFloatingTime, typeof(DateTime));
            typeMap.Add(PropertyType.PtypErrorCode, typeof(int));
            typeMap.Add(PropertyType.PtypBoolean, typeof(bool));
            typeMap.Add(PropertyType.PtypObject, typeof(byte[]));
            typeMap.Add(PropertyType.PtypInteger64, typeof(long));
            typeMap.Add(PropertyType.PtypString, typeof(string));
            typeMap.Add(PropertyType.PtypString8, typeof(string));
            typeMap.Add(PropertyType.PtypTime, typeof(DateTime));
            typeMap.Add(PropertyType.PtypGuid, typeof(Guid));
            typeMap.Add(PropertyType.PtypBinary, typeof(byte[]));
            typeMap.Add(PropertyType.PtypMultipleInteger16, typeof(short[]));
            typeMap.Add(PropertyType.PtypMultipleInteger32, typeof(int[]));
            typeMap.Add(PropertyType.PtypMultipleFloating32, typeof(float[]));
            typeMap.Add(PropertyType.PtypMultipleFloating64, typeof(double[]));
            typeMap.Add(PropertyType.PtypMultipleCurrency, typeof(decimal[]));
            typeMap.Add(PropertyType.PtypMultipleFloatingTime, typeof(DateTime[]));
            typeMap.Add(PropertyType.PtypMultipleInteger64, typeof(long[]));
            typeMap.Add(PropertyType.PtypMultipleString, typeof(string[]));
            typeMap.Add(PropertyType.PtypMultipleString8, typeof(string[]));
            typeMap.Add(PropertyType.PtypMultipleTime, typeof(DateTime[]));
            typeMap.Add(PropertyType.PtypMultipleGuid, typeof(Guid[]));
            typeMap.Add(PropertyType.PtypMultipleBinary, typeof(byte[][]));

            if (typeMap.ContainsKey(mapiPropertyType))
            {
                return typeMap[mapiPropertyType];
            }
            return typeof(object);
        }

        public string GetName()
        {
            if (this.CanonicalName.StartsWith(PidTagPrefix) || this.CanonicalName.StartsWith(PidLidPrefix))
            {
                return this.CanonicalName.Remove(0, 6);
            }

            if (this.CanonicalName.StartsWith(PidNamePrefix))
            {
                return this.CanonicalName.Remove(0, 7);
            }

            throw new InvalidOperationException("CanonicalName should start with Pid");
        }

        
    }
}
