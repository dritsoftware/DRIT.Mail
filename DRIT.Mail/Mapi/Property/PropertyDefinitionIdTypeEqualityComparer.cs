namespace DRIT.Mail.Mapi.Property
{
    using System.Collections.Generic;

    internal class PropertyDefinitionIdTypeEqualityComparer : IEqualityComparer<PropertyDefinition>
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
            if (obj == null)
            {
                return 0;
            }
            unchecked
            {
                int hash = 17;
                hash = (hash * 23) + obj.PropertyID.GetHashCode();
                if (obj.DataType != null)
                {
                    hash = (hash * 23) + obj.DataType.PropertyType.GetHashCode();
                }
                
                return hash;
            }
        }
    }
}
