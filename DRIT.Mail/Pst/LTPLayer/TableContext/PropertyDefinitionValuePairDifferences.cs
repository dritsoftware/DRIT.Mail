using System;
using System.Collections.Generic;
using System.Linq;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    internal class PropertyDefinitionValuePairDifferences
    {
        public PropertyDefinitionValuePairDifferences()
        {
            Same = new List<PropertyDefinitionValuePair>();
            Different = new List<PropertyDefinitionValuePair>();
        }

        public static PropertyDefinitionValuePairDifferences Create(PropertyDefinitionValuePair[] propertyDefinitionValuePairsA, PropertyDefinitionValuePair[] propertyDefinitionValuePairsB, ushort[] excludedPropertyIds)
        {
            if (propertyDefinitionValuePairsA.Length != propertyDefinitionValuePairsB.Length)
            {
                throw new ArgumentException("The Length of the array in the parameter arguments should be equal.");
            }
            var differences = new PropertyDefinitionValuePairDifferences();
            var comparer = new PropertyDefinitionValuePairComparer();

            var same = propertyDefinitionValuePairsA.Union(propertyDefinitionValuePairsB, comparer).ToArray();

            var differentA = propertyDefinitionValuePairsA.Except(propertyDefinitionValuePairsB, comparer).ToArray();
                    
            foreach (var propertyDefinitionValuePair in differentA)
            {
                if (excludedPropertyIds.Contains(propertyDefinitionValuePair.PropertyDefinition.PropertyID.Value))
                {
                    continue;
                }

                differences.Different.Add(propertyDefinitionValuePair);
            }
            

            return differences;
        }

        public bool HasDifferent
        {
            get { return Different.Count > 0; }
        }

        public List<PropertyDefinitionValuePair> Same { get; private set; }

        public List<PropertyDefinitionValuePair> Different { get; private set; }
    }
}
