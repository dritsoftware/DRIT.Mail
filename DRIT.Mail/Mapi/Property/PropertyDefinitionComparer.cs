namespace DRIT.Mail.Mapi.Property
{
    using System.Collections.Generic;

    internal class PropertyDefinitionComparer : IComparer<PropertyDefinition>
    {
        public int Compare(PropertyDefinition x, PropertyDefinition y)
        {
            if (x.PropertyID.HasValue && y.PropertyID.HasValue)
            {
                return x.PropertyID.Value.CompareTo(y.PropertyID.Value);
            }
            if (x.PropertyID.HasValue )
            {
                return  -1;
            }
            if (y.PropertyID.HasValue)
            {
                return 1;
            }
            if (x.PropertySetDefinition != null && y.PropertySetDefinition != null)
            {
                if (x.PropertySetDefinition.Guid.Equals(y.PropertySetDefinition.Guid))
                {
                    if (x.PropertyLongID.HasValue && y.PropertyLongID.HasValue)
                    {
                        //TODO Include the Guid in the comparison
                        return x.PropertyLongID.Value.CompareTo(y.PropertyLongID.Value);
                    }
                }
                else
                {
                    return x.PropertySetDefinition.Guid.CompareTo(y.PropertySetDefinition.Guid);
                }
            }

            if (x.PropertySetDefinition != null)
            {
                return -1;
            }
            
            if (y.PropertySetDefinition != null)
            {
                return 1;
            }

            return x.PropertyName.CompareTo(y.PropertyName);

        }
    }
}
