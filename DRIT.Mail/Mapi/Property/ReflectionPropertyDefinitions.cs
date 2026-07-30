using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Mapi.Property
{
    internal class ReflectionPropertyDefinitions
    {
        private Dictionary<ushort, PropertyDefinition> _propertyDefinitions = new Dictionary<ushort, PropertyDefinition>();

        private PropertySetDefinitions _propertySetDefinitions = new PropertySetDefinitions();

        public ReflectionPropertyDefinitions()
        {
            this.Build();
        }

        public Dictionary<ushort, PropertyDefinition> PropertyDefinitions
        {
            get { return _propertyDefinitions; }
        }

        private void Build()
        {
            foreach (var propertyDefinition in this.GetPropertyDefinitions())
            {
                if (propertyDefinition.PropertyID.HasValue)
                {
                    if (!this.PropertyDefinitions.ContainsKey(propertyDefinition.PropertyID.Value))
                    {
                        this.PropertyDefinitions.Add(propertyDefinition.PropertyID.Value, propertyDefinition);
                    }
                    
                }
                else if (propertyDefinition.PropertyLongID.HasValue)
                {
                    if (!this.PropertyDefinitions.ContainsKey(propertyDefinition.PropertyLongID.Value))
                    {
                        this.PropertyDefinitions.Add(propertyDefinition.PropertyLongID.Value, propertyDefinition);
                    }
                }
            }
        }

        private IEnumerable<PropertyDefinition> GetPropertyDefinitions()
        {
            return this.GetPropertyDefinitions(this.GetConstants(typeof (Constants)));
        }

        private IEnumerable<PropertyDefinition> GetPropertyDefinitions(IEnumerable<FieldInfo> fieldInfos)
        {
            foreach (var fieldInfo in fieldInfos)
            {
                var propertyDefinition = new PropertyDefinition();
                propertyDefinition.CanonicalName = fieldInfo.Name;

                if (propertyDefinition.PropertyDefinitionType == PropertyDefinitionType.Tag)
                {
                    propertyDefinition.PropertyID = (ushort)fieldInfo.GetRawConstantValue();
                    if (propertyDefinition.PropertyID < 0x8000)
                    {
                        yield return propertyDefinition;
                    }
                }

                if (propertyDefinition.PropertyDefinitionType == PropertyDefinitionType.Lid)
                {
                    propertyDefinition.PropertyLongID = (ushort)fieldInfo.GetRawConstantValue();

                    var propertySetIdentifier = this.GetPropertySetIdentifier(propertyDefinition.PropertyLongID.Value);
                    if (propertySetIdentifier.HasValue)
                    {
                        propertyDefinition.PropertySetDefinition =
                            this._propertySetDefinitions.GetByIdentifier(propertySetIdentifier.Value);
                    }
                    yield return propertyDefinition;
                }

                //if (propertyDefinition.PropertyDefinitionType == PropertyDefinitionType.Name)
                //{
                //    yield return propertyDefinition;
                //}
            }
        }

        private PropertySetIdentifier? GetPropertySetIdentifier(ushort propertyLongId)
        {
            if (propertyLongId == Constants.PidLidPromptSendUpdate)
            {
                return PropertySetIdentifier.Common;
            }

            if (propertyLongId >= 0x8000 && propertyLongId < 0x8100)
            {
                return PropertySetIdentifier.Address;
            }

            if (propertyLongId >= 0x8100 && propertyLongId < 0x8200)
            {
                return PropertySetIdentifier.Task;
            }

            if (propertyLongId >= 0x8200 && propertyLongId < 0x8300)
            {
                return PropertySetIdentifier.Appointment;
            }

            if (propertyLongId >= 0x8500 && propertyLongId < 0x8600)
            {
                return PropertySetIdentifier.Common;
            }

            if (propertyLongId >= 0x8700 && propertyLongId < 0x8800)
            {
                return PropertySetIdentifier.Log;
            }

            if (propertyLongId >= 0x8900 && propertyLongId < 0x9000)
            {
                return PropertySetIdentifier.PostRss;
            }

            return null;
        }

        private IEnumerable<FieldInfo> GetConstants(System.Type type)
        {

            // Gets all public and static fields
            FieldInfo[] fieldInfos = type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            // This tells it to get the fields from all base types as well

            // Go through the list and only pick out the constants
            foreach (FieldInfo fi in fieldInfos)
                // IsLiteral determines if its value is written at 
                //   compile time and not changeable
                // IsInitOnly determine if the field can be set 
                //   in the body of the constructor
                // for C# a field which is readonly keyword would have both true 
                //   but a const field would have only IsLiteral equal to true
                if (fi.IsLiteral && !fi.IsInitOnly)
                {
                    yield return fi;
                }

            
        }
    }
}
