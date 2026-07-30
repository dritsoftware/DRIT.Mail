namespace DRIT.Mail.Mapi.Property
{
    using DRIT.Mail.Pst.Shared.Linq;
    using System.Collections.Generic;

    internal class PropertyDefinitions
    {
        public PropertyDefinitions()
        {
            this.ByName = new Dictionary<string, PropertyDefinition>();
            this.ByCanonicalName = new Dictionary<string, PropertyDefinition>();
            this.PropertyIDToCanonicalName = new Dictionary<ushort, string>();
            this.PropertySetLongIdPairToCanonicalName = new Dictionary<PropertySetLongIdPair, string>();
            this.PropertyNameToCanonicalName = new Dictionary<string, string>();
        }

        public Dictionary<string, PropertyDefinition> ByName { get; private set; }

        public Dictionary<string, PropertyDefinition> ByCanonicalName { get; private set; }

        public Dictionary<ushort, string> PropertyIDToCanonicalName { get; private set; }

        public Dictionary<PropertySetLongIdPair, string> PropertySetLongIdPairToCanonicalName { get; private set; }

        public Dictionary<string, string> PropertyNameToCanonicalName { get; private set; }

        public void AddRange(IEnumerable<PropertyDefinition> propertyDefinitions)
        {
            propertyDefinitions.ForEach(x=>this.Add(x));
        }

        public void Add(PropertyDefinition propertyDefinition)
        {
            if (propertyDefinition.CanonicalName.StartsWith(PropertyDefinition.PidLidPrefix))
            {
                this.PropertySetLongIdPairToCanonicalName.Add(new PropertySetLongIdPair(propertyDefinition.PropertySetDefinition.Guid,propertyDefinition.PropertyLongID.Value), propertyDefinition.CanonicalName);
            }

            if (propertyDefinition.CanonicalName.StartsWith(PropertyDefinition.PidTagPrefix))
            {
                if (!this.PropertyIDToCanonicalName.ContainsKey(propertyDefinition.PropertyID.Value))
                {
                    this.PropertyIDToCanonicalName.Add(propertyDefinition.PropertyID.Value, propertyDefinition.CanonicalName);
                }
            }

            if (propertyDefinition.CanonicalName.StartsWith(PropertyDefinition.PidNamePrefix))
            {
                if (!this.PropertyNameToCanonicalName.ContainsKey(propertyDefinition.PropertyName))
                {
                    this.PropertyNameToCanonicalName.Add(propertyDefinition.PropertyName, propertyDefinition.CanonicalName);
                }
                
            }

            //TODO ExceptionReplaceTime has both PidLid and PidTag definitions
            if (!this.ByName.ContainsKey(propertyDefinition.GetName()))
            {
                this.ByName.Add(propertyDefinition.GetName(), propertyDefinition);
            }
            
            this.ByCanonicalName.Add(propertyDefinition.CanonicalName, propertyDefinition);
        }

    }
}
