namespace DRIT.Mail.Mapi.Property
{
    using System.Collections.Generic;

    internal class PropertyDefinitionEqualityComparer : IEqualityComparer<PropertyDefinition>
    {
        public bool Equals(PropertyDefinition x, PropertyDefinition y)
        {
            if (x == null && y == null)
            {
                return true;
            }

            if (x == null || y == null)
            {
                return false;
            }

            if (x.PropertyID != y.PropertyID)
            {
                return false;
            }

            if (!string.Equals(x.PropertyName, y.PropertyName))
            {
                return false;
            }

            if (x.PropertyLongID != y.PropertyLongID)
            {
                return false;
            }

            if (x.DataType == null && y.DataType == null)
            {
                return true;
            }

            if (x.DataType == null || y.DataType == null)
            {
                return false;
            }

            if (x.DataType.PropertyType != y.DataType.PropertyType)
            {
                return false;
            }

            return true;
        }

        public int GetHashCode(PropertyDefinition obj)
        {
            return GetPropertyDefinitionHashCode(obj);
        }

        public static int GetPropertyDefinitionHashCode(PropertyDefinition obj)
        {
            unchecked
            {
                int hash = 17;
                if (obj.PropertyID.HasValue)
                {
                    hash = (hash * 23) + obj.PropertyID.GetHashCode();
                }
                if (obj.PropertyLongID.HasValue)
                {
                    hash = (hash * 23) + obj.PropertyLongID.GetHashCode();
                }
                if (obj.PropertyName != null)
                {
                    hash = (hash * 23) + obj.PropertyName.GetHashCode();
                }
                if (obj.DataType != null)
                {
                    hash = (hash * 23) + obj.DataType.PropertyType.GetHashCode();
                }

                return hash;
            }
        }
    }
}
