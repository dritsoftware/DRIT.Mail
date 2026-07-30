using System.Collections.Generic;

namespace DRIT.Mail.Pst.LTPLayer
{
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.Shared.Bytes;

    internal class PropertyDefinitionValuePairComparer : IEqualityComparer<PropertyDefinitionValuePair>
    {
        public bool Equals(PropertyDefinitionValuePair x, PropertyDefinitionValuePair y)
        {
            if (x == null && y == null)
            {
                return true;
            }

            if (x == null || y == null)
            {
                return false;
            }

            var propertyDefinitionComparer = new PropertyDefinitionEqualityComparer();
            if (!propertyDefinitionComparer.Equals(x.PropertyDefinition, y.PropertyDefinition))
            {
                return false;
            }

            var valueComparer = new ByteArrayComparer();
            return valueComparer.Equals(x.Value, y.Value);
        }

        public int GetHashCode(PropertyDefinitionValuePair obj)
        {
            unchecked
            {
                int hash = 17;
                
                if (obj.PropertyDefinition != null)
                {
                    hash = (hash * 23) + PropertyDefinitionEqualityComparer.GetPropertyDefinitionHashCode(obj.PropertyDefinition);
                }
                if (obj.Value != null)
                {
                    hash = (hash * 23) + ByteArrayComparer.GetByteArrayHashCode(obj.Value);
                }

                return hash;
            }
        }
    }
}
