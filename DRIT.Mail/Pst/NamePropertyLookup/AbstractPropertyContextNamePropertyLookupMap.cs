using System.Collections.Generic;
using System.IO;
using DRIT.Mail.Pst.MessagingLayer;

namespace DRIT.Mail.Pst.NamePropertyLookup
{
    using System;
    using System.Linq;
    using DRIT.Mail.Pst.LTPLayer.PropertyContext;
    using DRIT.Mail.Mapi.NamePropertyLookup;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     Represents a Name Property Lookup Map based on a PST property context.
    /// </summary>
    internal abstract class AbstractPropertyContextNamePropertyLookupMap : AbstractNamePropertyLookupMap
    {
        private Dictionary<ushort, long> _hashTableNamePropertyIdCrcMap;


        internal PropertyContextReaderWriter _propertyContext;

        /// <summary>
        /// Stores the mapping streams by mapping stream property id value used by this type.
        /// </summary>
        protected Dictionary<ushort, List<NAMEID>> _mappingStreamsByMappingStreamPropertyId = new Dictionary<ushort, List<NAMEID>>();

        /// <summary>
        /// Stores the string property mapping stream name ids value used by this type.
        /// </summary>
        protected Dictionary<NAMEID, NAMEID> _stringPropertyMappingStreamNameIds = new Dictionary<NAMEID, NAMEID>(new NameIdGuidPropIdxEqualityComparer());

        /// <summary>
        /// Stores the numeric property mapping stream name ids value used by this type.
        /// </summary>
        protected Dictionary<NAMEID, NAMEID> _numericPropertyMappingStreamNameIds = new Dictionary<NAMEID, NAMEID>(new NameIdGuidPropIdxEqualityComparer());

        /// <summary>
        /// Stores the mapping stream string names to crc value used by this type.
        /// </summary>
        protected Dictionary<string, uint> _mappingStreamStringNamesToCrc = new Dictionary<string, uint>();

        /// <summary>
        /// Gets the entry stream value.
        /// </summary>
        protected override byte[] GetEntryStreamValue()
        {
            return this._propertyContext.GetValue(PstPropertyTag.PidTagNameidStreamEntry);
        }

        /// <summary>
        /// Gets the guid stream value.
        /// </summary>
        protected override byte[] GetGuidStreamValue()
        {
            return this._propertyContext.GetValue(PstPropertyTag.PidTagNameidStreamGuid);
        }

        /// <summary>
        /// Gets the string stream value.
        /// </summary>
        protected override byte[] GetStringStreamValue()
        {
            return this._propertyContext.GetValue(PstPropertyTag.PidTagNameidStreamString);
        }


        /// <summary>
        ///     2.4.7.5 Hash Table
        /// </summary>
        /// <remarks>
        ///     The bucket count is stored in the property PidTagNameidBucketCount. This property contains the number of hash buckets in the hash table. The value of this property SHOULD be 251 (0xFB). 
        ///     Implementations, however, MUST always consult PidTagNameidBucketCount to obtain the actual bucket count.
        /// </remarks>
        protected void ReadHashTable()
        {
            this._hashTableNamePropertyIdCrcMap = new Dictionary<ushort, long>();
            var reader = new PropertyContextMapiPropertyReaderWriter(this._propertyContext, this);
            //uint bucketCount =
            //    BitConverter.ToUInt32(
            //        this._propertyContext.GetRecord(PstPropertyTag.PidTagNameidBucketCount).dwValueHnid, 0);
            // Files that were repaired or written by other tools can lack the count: then there are no buckets to read.
            if (reader.GetValue((ushort)PstPropertyTag.PidTagNameidBucketCount) == null)
            {
                this._validationErrors.Add("The name property map has no bucket count.");
                return;
            }

            int bucketCount = reader.GetInteger32((ushort)PstPropertyTag.PidTagNameidBucketCount);
            //int bucketBase = reader.GetInteger32((ushort)PstPropertyTag.PidTagNameidBucketBase);

            for (ushort bucketPropertyIdentifier = 0x1000;
                bucketPropertyIdentifier < 0x1000 + bucketCount;
                bucketPropertyIdentifier++)
            {
                var value = reader.GetValue(bucketPropertyIdentifier);

                if (value == null)
                {
                    continue;
                }

                var nameids = this.GetMappingStreamNameIds(value);
                this._mappingStreamsByMappingStreamPropertyId[bucketPropertyIdentifier] = new List<NAMEID>(nameids);

                foreach (var nameid in nameids)
                {
                    // An entry that is stored more than once (as files written by earlier versions of this library
                    // have it) is read once.
                    if (nameid.N)
                    {
                        if (!this._stringPropertyMappingStreamNameIds.ContainsKey(nameid))
                        {
                            this._stringPropertyMappingStreamNameIds.Add(nameid, nameid);
                        }
                    }
                    else
                    {
                        if (!this._numericPropertyMappingStreamNameIds.ContainsKey(nameid))
                        {
                            this._numericPropertyMappingStreamNameIds.Add(nameid, nameid);
                        }
                    }
                }
            }

            //var intersect = this._hashTableNamePropertyIdCrcMap.Keys.Intersect(this._crcNameIdMap.Keys).ToArray();
        }

        private IEnumerable<NAMEID> GetMappingStreamNameIds(byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                int mappingNameidCount = Convert.ToInt32(stream.Length / NAMEID.Size);
                var valueReader = new BinaryReader(stream);

                for (int i = 0; i < mappingNameidCount; i++)
                {
                    var storedNameId = new NAMEID();
                    storedNameId.Read(valueReader);

                    yield return storedNameId;
                }

            }
        }

        /// <summary>
        /// Sets the entry stream value.
        /// </summary>
        /// <param name="value">The value to process.</param>
        protected override void SetEntryStreamValue(byte[] value)
        {
            this._propertyContext.SetValue((ushort)PstPropertyTag.PidTagNameidStreamEntry, PropertyType.PtypBinary, value);
        }

        /// <summary>
        /// Sets the guid stream value.
        /// </summary>
        /// <param name="value">The value to process.</param>
        protected override void SetGuidStreamValue(byte[] value)
        {
            this._propertyContext.SetValue((ushort)PstPropertyTag.PidTagNameidStreamGuid,PropertyType.PtypBinary, value);
        }

        /// <summary>
        /// Sets the string stream value.
        /// </summary>
        /// <param name="value">The value to process.</param>
        protected override void SetStringStreamValue(byte[] value)
        {
            if (value.Length > 0)
            {
                this._propertyContext.SetValue((ushort)PstPropertyTag.PidTagNameidStreamString, PropertyType.PtypBinary, value);
            }
            
        }
    }
}
