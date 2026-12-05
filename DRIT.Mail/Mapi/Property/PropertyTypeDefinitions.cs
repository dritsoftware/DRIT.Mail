namespace DRIT.Mail.Mapi.Property
{
    using System.Collections.Generic;

    /// <summary>
    /// Provides property type definitions functionality.
    /// </summary>
    internal static class PropertyTypeDefinitions
    {
        /// <summary>
        /// Stores the property type definition map value used by this type.
        /// </summary>
        public static Dictionary<PropertyType, PropertyTypeDefinition> PropertyTypeDefinitionMap = new Dictionary<PropertyType, PropertyTypeDefinition>(); 
        static PropertyTypeDefinitions()
        {
            PropertyTypeDefinitionMap.Add(PropertyType.PtypInteger16, new PropertyTypeDefinition(PropertyType.PtypInteger16,PropertySize.Two));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypInteger32, new PropertyTypeDefinition(PropertyType.PtypInteger32, PropertySize.Four));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypFloating32, new PropertyTypeDefinition(PropertyType.PtypFloating32, PropertySize.Four));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypFloating64, new PropertyTypeDefinition(PropertyType.PtypFloating64, PropertySize.Eight));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypCurrency, new PropertyTypeDefinition(PropertyType.PtypCurrency, PropertySize.Eight));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypFloatingTime, new PropertyTypeDefinition(PropertyType.PtypFloatingTime, PropertySize.Eight));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypErrorCode, new PropertyTypeDefinition(PropertyType.PtypErrorCode, PropertySize.Four));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypBoolean, new PropertyTypeDefinition(PropertyType.PtypBoolean, PropertySize.One));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypObject, new PropertyTypeDefinition(PropertyType.PtypObject, PropertySize.Variable));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypInteger64, new PropertyTypeDefinition(PropertyType.PtypInteger64, PropertySize.Eight));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypString, new PropertyTypeDefinition(PropertyType.PtypString, PropertySize.Variable));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypString8, new PropertyTypeDefinition(PropertyType.PtypString8, PropertySize.Variable));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypTime, new PropertyTypeDefinition(PropertyType.PtypTime, PropertySize.Eight));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypGuid, new PropertyTypeDefinition(PropertyType.PtypGuid, PropertySize.Sixteen));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypBinary, new PropertyTypeDefinition(PropertyType.PtypBinary, PropertySize.Variable));

            PropertyTypeDefinitionMap.Add(PropertyType.PtypServerId, new PropertyTypeDefinition(PropertyType.PtypServerId, PropertySize.Variable));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypRestriction, new PropertyTypeDefinition(PropertyType.PtypRestriction, PropertySize.Variable));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypRuleAction, new PropertyTypeDefinition(PropertyType.PtypRuleAction, PropertySize.Variable));

            PropertyTypeDefinitionMap.Add(PropertyType.PtypMultipleInteger16, new PropertyTypeDefinition(PropertyType.PtypMultipleInteger16, PropertySize.Two, true));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypMultipleInteger32, new PropertyTypeDefinition(PropertyType.PtypMultipleInteger32, PropertySize.Four, true));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypMultipleFloating32, new PropertyTypeDefinition(PropertyType.PtypMultipleFloating32, PropertySize.Four, true));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypMultipleFloating64, new PropertyTypeDefinition(PropertyType.PtypMultipleFloating64, PropertySize.Eight, true));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypMultipleCurrency, new PropertyTypeDefinition(PropertyType.PtypMultipleCurrency, PropertySize.Eight, true));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypMultipleFloatingTime, new PropertyTypeDefinition(PropertyType.PtypMultipleFloatingTime, PropertySize.Eight, true));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypMultipleInteger64, new PropertyTypeDefinition(PropertyType.PtypMultipleInteger64, PropertySize.Eight, true)); 
            PropertyTypeDefinitionMap.Add(PropertyType.PtypMultipleString, new PropertyTypeDefinition(PropertyType.PtypMultipleString, PropertySize.Variable,true));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypMultipleString8, new PropertyTypeDefinition(PropertyType.PtypMultipleString8, PropertySize.Variable, true));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypMultipleTime, new PropertyTypeDefinition(PropertyType.PtypMultipleTime, PropertySize.Eight, true));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypMultipleGuid, new PropertyTypeDefinition(PropertyType.PtypMultipleGuid, PropertySize.Sixteen, true));
            PropertyTypeDefinitionMap.Add(PropertyType.PtypMultipleBinary, new PropertyTypeDefinition(PropertyType.PtypMultipleBinary, PropertySize.Variable, true));
        }

        /// <summary>
        /// Processes the is known property type data.
        /// </summary>
        /// <param name="propertyType">The property type used by the operation.</param>
        public static bool IsKnownPropertyType(PropertyType propertyType)
        {
            return PropertyTypeDefinitionMap.ContainsKey(propertyType);
        }
        /// <summary>
        /// Processes the get data.
        /// </summary>
        /// <param name="propertyType">The property type used by the operation.</param>
        public  static PropertyTypeDefinition Get(PropertyType propertyType)
        {
            return PropertyTypeDefinitionMap[propertyType];
        }
    }
}
