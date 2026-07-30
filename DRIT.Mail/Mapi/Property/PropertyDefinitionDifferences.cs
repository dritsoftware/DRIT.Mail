namespace DRIT.Mail.Mapi.Property
{
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    ///     Represents differences between two sets of property definitions.
    /// </summary>
    internal class PropertyDefinitionDifferences
    {
        /// <summary>
        ///     Creates the differences specifying the two property defintion sets.
        /// </summary>
        /// <param name="propertySetDefinitionsA"></param>
        /// <param name="propertySetDefinitionsB"></param>
        /// <returns></returns>
        internal static PropertyDefinitionDifferences Create(IEnumerable<PropertyDefinition> propertySetDefinitionsA, IEnumerable<PropertyDefinition> propertySetDefinitionsB)
        {
            var propertyDefinitionDifference = new PropertyDefinitionDifferences();
            propertyDefinitionDifference.Intersect = propertySetDefinitionsA.Intersect(propertySetDefinitionsB,
                new PropertyDefinitionEqualityComparer()).ToArray();

            propertyDefinitionDifference.OnlyInA =
                propertySetDefinitionsA.Except(propertySetDefinitionsB, new PropertyDefinitionEqualityComparer()).ToArray();

            propertyDefinitionDifference.OnlyInB =
                propertySetDefinitionsB.Except(propertySetDefinitionsA, new PropertyDefinitionEqualityComparer()).ToArray();

            return propertyDefinitionDifference;
        }

        /// <summary>
        ///     Gets property definitions present only in the A set.
        /// </summary>
        public PropertyDefinition[] OnlyInA { get; private set; }

        /// <summary>
        ///     Gets property definitions present only in the B set.
        /// </summary>
        public PropertyDefinition[] OnlyInB { get; private set; }

        /// <summary>
        ///     Gets property definitions present both in A and B sets.
        /// </summary>
        public PropertyDefinition[] Intersect { get; private set; }
    }
}
