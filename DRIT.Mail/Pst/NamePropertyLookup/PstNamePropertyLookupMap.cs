using DRIT.Mail.Mapi.NamePropertyLookup;
using DRIT.Mail.Mapi.Property;

namespace DRIT.Mail.Pst.NamePropertyLookup
{
    using System;
    using System.IO;
    using DRIT.Mail.Pst.LTPLayer.PropertyContext;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.Shared.Extensions;

    /// <summary>
    /// Provides pst name property lookup map functionality.
    /// </summary>
    internal class PstNamePropertyLookupMap : AbstractPropertyContextNamePropertyLookupMap
    {
        
        private Node _node;

        private AbstractNodeDatabase _nodeDatabase;

        

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nodeDatabase"></param>
        /// <remarks>
        ///     IT should get the whole PST file stream since the PC can involve multiple blocks.
        /// </remarks>
        private PstNamePropertyLookupMap(AbstractNodeDatabase nodeDatabase)
        {
            this._nodeDatabase = nodeDatabase;   
            
        }

        internal static PstNamePropertyLookupMap CreateNew(AbstractNodeDatabase nodeDatabase)
        {
            var namePropertyLookupMap = new PstNamePropertyLookupMap(nodeDatabase);
            namePropertyLookupMap._node = namePropertyLookupMap._nodeDatabase.AddNode(SpecialInternalNid.NID_NAME_TO_ID_MAP);
            namePropertyLookupMap._propertyContext = PropertyContextReaderWriter.Create(namePropertyLookupMap._nodeDatabase, namePropertyLookupMap._node);
            namePropertyLookupMap.CreateDefaultOutlookItems();
            return namePropertyLookupMap;
        }

        internal static PstNamePropertyLookupMap CreateForExistingNode(AbstractNodeDatabase nodeDatabase)
        {
            var namePropertyLookupMap = new PstNamePropertyLookupMap(nodeDatabase);

            var foundNode = namePropertyLookupMap._nodeDatabase.GetNode(SpecialInternalNid.NID_NAME_TO_ID_MAP);
            if (!foundNode.IsFound)
            {
                nodeDatabase.File.ValidationResults.AddError("NDB", "PstNamePropertyLookupMap",
                    string.Format("NID {0} for Name Property Lookup Map is not found.", SpecialInternalNid.NID_NAME_TO_ID_MAP));
                return null;
            }
            namePropertyLookupMap._node = foundNode.Value;
            
            namePropertyLookupMap._propertyContext = new PropertyContextReaderWriter(namePropertyLookupMap._nodeDatabase, namePropertyLookupMap._node);
            return namePropertyLookupMap;
        }

        /// <summary>
        ///     Create name property mappings which are created by Outlook when creating an empty PST file.
        /// </summary>
        internal void CreateDefaultOutlookItems()
        {
            var propertySetDefinitions = new PropertySetDefinitions();
            this._guidList.Add(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment).Guid);
            this._guidList.Add(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.InternetHeaders).Guid);
            this._guidList.Add(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Common).Guid);
            this.CreateOrGetPropertyIdentifier(33285, new Guid("00062002-0000-0000-c000-000000000046"));
            this.CreateOrGetPropertyIdentifier("content-class");
        }

        /// <summary>
        /// Processes the on numeric entry stream entry written data.
        /// </summary>
        /// <param name="nameId">The name id identifier.</param>
        protected override void OnNumericEntryStreamEntryWritten(NAMEID nameId)
        {
            var newValue = nameId.ToBytes();
            int bucket = NAMEID.CalculateBucket(newValue);
            ushort propertyId = Convert.ToUInt16(0x1000 + bucket);

            var currentValue = this._propertyContext.GetValue(propertyId);
            var value = newValue;
            if (currentValue != null && currentValue.Length > 0)
            {
                value = currentValue.Merge(newValue);
            }
            this._propertyContext.SetValue(propertyId, PropertyType.PtypBinary, value);
        }

        /// <summary>
        /// Processes the on string entry read data.
        /// </summary>
        /// <param name="nameid">The nameid identifier.</param>
        /// <param name="value">The value to process.</param>
        protected override void OnStringEntryRead(NAMEID nameid, string value)
        {
            if (!this._stringPropertyMappingStreamNameIds.ContainsKey(nameid))
            {
                this._validationErrors.Add(string.Format("There is no stored mapping stream NAMEID for entry stream NAMEID wGuid:{0} wPropIdx:{1}", nameid.wGuid, nameid.wPropIdx));
                return; // Exit early instead of trying to access the missing key
            }

            this._mappingStreamStringNamesToCrc[value] = this._stringPropertyMappingStreamNameIds[nameid].dwPropertyID;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <remarks>
        ///   
        /// </remarks>
        public void Read(Stream stream)
        {
            this._propertyContext.Read();

            this.ReadHashTable();
            base.ReadValues();

            
        }

        

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public void Write(Stream stream)
        {
            if (!this.IsModified)
            {
                return;
            }

            this.ClearHashBuckets();

            this._propertyContext.SetValue((ushort)PstPropertyTag.PidTagNameidBucketCount, PropertyType.PtypInteger32, BitConverter.GetBytes(0xFB));
            base.Write();

            this._propertyContext.Write();
            this.IsModified = false;
        }

        /// <summary>
        ///     Removes the hash buckets stored in the property context, so that writing the entries builds them again.
        /// </summary>
        /// <remarks>
        ///     The entries of a bucket are added to the value that is already stored, so buckets that were read or
        ///     written before would contain every entry twice.
        /// </remarks>
        private void ClearHashBuckets()
        {
            const int BucketCount = 0xFB;
            for (int bucket = 0; bucket < BucketCount; bucket++)
            {
                this._propertyContext.PropertyContextStorage.Records.Remove((ushort)(0x1000 + bucket));
            }
        }
    }
}
