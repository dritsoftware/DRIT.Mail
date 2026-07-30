using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.LTPLayer
{
    using DRIT.Mail.Mapi.Property;

    internal class PropertyDefinitionValuePair
    {
        public PropertyDefinitionValuePair(PropertyDefinition propertyDefinition, byte[] value)
        {
            this.PropertyDefinition = propertyDefinition;
            this.Value = value;
        }
        public PropertyDefinition PropertyDefinition { get; set; }

        public byte[] Value { get; set; }
    }
}
