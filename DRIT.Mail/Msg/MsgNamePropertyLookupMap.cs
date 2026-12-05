using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.Shared.Extensions;

namespace DRIT.Mail.Msg
{
    using System;

    using DRIT.Mail.Mapi.NamePropertyLookup;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    /// </summary>
    /// <remarks>
    ///     2.2.3 Named Property Mapping Storage
    /// </remarks>
    internal class MsgNamePropertyLookupMap : AbstractNamePropertyLookupMap
    {
        internal const int MappindStreamPropertyIdStart = 0x1000;
        internal const int MappindStreamPropertyIdEnd = 0x1000 + 0x1F;
        /// <summary>
        /// Stores the guid stream name value used by this type.
        /// </summary>
        public const string GuidStreamName = "__substg1.0_00020102";
        /// <summary>
        /// Stores the entry stream name value used by this type.
        /// </summary>
        public const string EntryStreamName = "__substg1.0_00030102";
        /// <summary>
        /// Stores the string stream name value used by this type.
        /// </summary>
        public const string StringStreamName = "__substg1.0_00040102";

        private readonly ICompoundFile _compoundFile;
        /// <summary>
        /// Stores the storage value used by this type.
        /// </summary>
        protected ICompoundStorage _storage;

        private List<string> _validMappingStreamNames = new List<string>();

        private NamedPropertyCrc32HashCalculator _propertyNameHashCalculator = new NamedPropertyCrc32HashCalculator();
        /// <summary>
        /// 
        /// </summary>
        private Dictionary<ushort, List<NAMEID>> _mappingStreamsByMappingStreamPropertyId = new Dictionary<ushort, List<NAMEID>>(); 

        private Dictionary<NAMEID,NAMEID> _stringPropertyMappingStreamNameIds = new Dictionary<NAMEID, NAMEID>(new NameIdGuidPropIdxEqualityComparer());

        private Dictionary<NAMEID, NAMEID> _numericPropertyMappingStreamNameIds = new Dictionary<NAMEID, NAMEID>(new NameIdGuidPropIdxEqualityComparer());

        private Dictionary<string,uint> _mappingStreamStringNamesToCrc = new Dictionary<string, uint>();
 
        /// <summary>
        /// Initializes a new instance of the <see cref="MsgNamePropertyLookupMap"/> class.
        /// </summary>
        /// <param name="compoundFile">The compound file used by the operation.</param>
        /// <param name="storage">Specifies the storage value.</param>
        public MsgNamePropertyLookupMap(ICompoundFile compoundFile,ICompoundStorage storage)
        {
            this._compoundFile = compoundFile;
            this._storage = storage;
        }

        internal void CreateDefaultOutlookItems()
        {
            this.CreateOrGetPropertyIdentifier("content-class");
        }
        /// <summary>
        ///     Gets the binary stored value of the Entry stream.
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///     The entry stream MUST be named "__substg1.0_00030102" and consist of 8-byte entries, one for each named property being stored. 
        ///     The properties are assigned unique numeric IDs (distinct from any property ID assignment) starting from a base of 0x8000. 
        ///     The IDs MUST be numbered consecutively, like an array.
        ///     <para>
        ///         2.2.3.1.2 Entry Stream
        ///     </para>
        /// </remarks>
        protected override byte[] GetEntryStreamValue()
        {
            var stream = this._storage.GetStream(EntryStreamName);
            return stream == null ? new byte[0] : stream.GetData();
        }

        /// <summary>
        ///     Gets the binary stored value of the GUID stream.
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///     The GUID stream MUST be named "__substg1.0_00020102". It MUST store the property set GUID part of the property name of all named properties in the Message object or
        ///     any of its subobjects, except for those named properties that have PS_MAPI or PS_PUBLIC_STRINGS, as described in [MS-OXPROPS] section 1.3.2, as their property set GUID.
        ///     <para>
        ///         2.2.3.1.1 GUID Stream
        ///     </para>
        /// </remarks>
        protected override byte[] GetGuidStreamValue()
        {
            var stream = this._storage.GetStream(GuidStreamName);
            return stream == null ? new byte[0] : stream.GetData();
        }

        /// <summary>
        ///     Gets the binary stored value of the string stream.
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///     The string stream MUST be named "__substg1.0_00040102". It MUST consist of one entry for each string named property, and all entries MUST be arranged consecutively, like in an array.
        ///     <para>
        ///         2.2.3.1.3 String Stream
        ///     </para>
        /// </remarks>
        protected override byte[] GetStringStreamValue()
        {
            var stream = this._storage.GetStream(StringStreamName);
            return stream == null ? new byte[0] : stream.GetData();
        }

        /// <summary>
        /// Processes the on numerical entry read data.
        /// </summary>
        /// <param name="nameid">The nameid identifier.</param>
        protected override void OnNumericalEntryRead(NAMEID nameid)
        {
            if (!this._numericPropertyMappingStreamNameIds.ContainsKey(nameid))
            {
                this._validationErrors.Add(string.Format("There is no stored mapping stream NAMEID for entry stream NAMEID wGuid:{0} wPropIdx:{1}", nameid.wGuid, nameid.wPropIdx));
            }
            
        }

        /// <summary>
        ///     Gets the data from the mapping stream for the specified NAMEID.
        /// </summary>
        /// <param name="nameId"></param>
        /// <returns></returns>
        private byte[] GetMappingStreamData(NAMEID nameId)
        {
            var streamName = GetStreamName(nameId);
            var compoundStream = this._storage.GetStream(streamName);
            return compoundStream.GetData();
        }

        private NAMEID GetMappingStreamNAMEID(NAMEID nameid)
        {
            var streamId = GetStringStreamId(nameid);

            
            NAMEID[] nameids;
            if (!this._mappingStreamsByMappingStreamPropertyId.ContainsKey(streamId))
            {
                nameids = this.GetMappingStreamNameIds(nameid).ToArray();
                if (nameids.Length > 0)
                {
                    this._mappingStreamsByMappingStreamPropertyId.Add(streamId,new List<NAMEID>(nameids));
                } 
            }
            else
            {
                nameids = this._mappingStreamsByMappingStreamPropertyId[streamId].ToArray();
            }

            //TODO Use Dictionary with different keys for 
            foreach (var mappingStreamNameid in nameids)
            {
                if (mappingStreamNameid.wGuid == nameid.wGuid && mappingStreamNameid.wPropIdx == nameid.wPropIdx)
                {
                    return mappingStreamNameid;
                }
            }

            return null;
        }
        /// <summary>
        ///     Get the mapping stream NAMEIDs for the particular id.
        /// </summary>
        /// <param name="nameid"></param>
        /// <returns></returns>
        private IEnumerable<NAMEID> GetMappingStreamNameIds(NAMEID nameid)
        {
            return this.GetMappingStreamNameIds(this.GetMappingStreamData(nameid));
        }

        private IEnumerable<NAMEID> GetMappingStreamNameIds(string mappingStreamName)
        {
            var stream = this._storage.GetStream(mappingStreamName);
            return this.GetMappingStreamNameIds(stream == null ? new byte[0] : stream.GetData());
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
        /// Processes the on string entry read data.
        /// </summary>
        /// <param name="nameid">The nameid identifier.</param>
        /// <param name="propertyName">The MAPI property name.</param>
        protected override void OnStringEntryRead(NAMEID nameid, string propertyName)
        {
            // A mapping stream that does not have the entry is a fault of the file, not a reason to refuse the message: the hash
            // of the name is worked out.
            uint crc;
            NAMEID mappingStreamNameId;
            if (this._stringPropertyMappingStreamNameIds.TryGetValue(nameid, out mappingStreamNameId))
            {
                crc = mappingStreamNameId.dwPropertyID;
            }
            else
            {
                this._validationErrors.Add(string.Format("There is no stored mapping stream NAMEID for entry stream NAMEID wGuid:{0} wPropIdx:{1}", nameid.wGuid, nameid.wPropIdx));
                crc = this._propertyNameHashCalculator.CalculateCrc32Hash(propertyName);
            }

            this._mappingStreamStringNamesToCrc[propertyName] = crc;

            //this._mappingStreamStringNamesToCrc.Add(propertyName,mappingStreamNameid.dwPropertyID);
            //using (var stream = new MemoryStream(storedValue))
            //{
            //    var valueReader = new BinaryReader(stream);
            //    var storedNameId = new NAMEID();
            //    storedNameId.Read(valueReader);
            //    if (storedNameId.N)
            //    {
            //        //TODO Remove
            //        //+		[0]	{[32771, 3046679997]}	System.Collections.Generic.KeyValuePair<ushort,long>

            //        var crc = storedNameId.dwPropertyID;
            //        var reverseCrc = BitConverter.ToUInt32(new byte[] { 0x04, 0x50, 0xB8, 0x59 }, 0);
            //        var alternateCrc = Crc32.CRC32Bytes(Encoding.Unicode.GetBytes("urn:schemas:mailheader:content-type"));
            //        var calculatedNormalNameCrc = Crc32.CRC32Bytes(Encoding.BigEndianUnicode.GetBytes("Content-Type"));

            //        var propertyIdCrc = Crc32.CRC32Bytes(BitConverter.GetBytes(nameId.PropertyId));
            //        var calculateddwPropertyIdCrc = Crc32.CRC32Bytes(BitConverter.GetBytes(nameId.dwPropertyID));
            //    }
            //}
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameId"></param>
        protected override void OnNumericEntryStreamEntryWritten(NAMEID nameId)
        {
            var newValue = nameId.ToBytes();
            
            var streamName = GetStreamName(nameId);
            this.AddMappingStreamNameId(streamName,newValue);

        }

        /// <summary>
        /// Processes the on string entry stream entry written data.
        /// </summary>
        /// <param name="nameId">The name id identifier.</param>
        /// <param name="propertyName">The MAPI property name.</param>
        protected override void OnStringEntryStreamEntryWritten(NAMEID nameId, string propertyName)
        {
            var mappingStreamNameId = new NAMEID(nameId);
            mappingStreamNameId.dwPropertyID = this._propertyNameHashCalculator.CalculateCrc32Hash(propertyName);

            var newValue = mappingStreamNameId.ToBytes();
            var streamName = GetStreamName(nameId);
            this.AddMappingStreamNameId(streamName, newValue);
        }

        private void AddMappingStreamNameId(string streamName, byte[] newValue)
        {
            var stream = this._storage.GetStream(streamName);
            byte[] currentValue = null;
            if (stream != null)
            {
                currentValue = this._storage.GetStream(streamName).GetData();
            }
            else
            {
                stream = this._storage.CreateStream(streamName);
            }

            var value = newValue;
            if (currentValue != null && currentValue.Length > 0)
            {
                value = currentValue.Merge(newValue);
            }

            stream.SetData(value);
        }

        internal static ushort GetNumericalStreamId(NAMEID nameId)
        {
            return Convert.ToUInt16(0x1000 + ((nameId.dwPropertyID ^ (nameId.wGuid << 1))) % 0x1F);
        }

        internal static ushort GetStringStreamId(NAMEID nameId)
        {
            return Convert.ToUInt16(0x1000 + ((nameId.dwPropertyID ^ (nameId.wGuid << 1 | 1))) % 0x1F);
        }

        internal static string GetStreamName(NAMEID nameId)
        {
            long streamID;
            if (nameId.N)
            {
                streamID = GetStringStreamId(nameId);
            }
            else
            {
                streamID = GetNumericalStreamId(nameId);
            }
             
            return string.Format("__substg1.0_{0}0102", streamID.ToString("X4"));
        }



        /// <summary>
        /// Reads the values.
        /// </summary>
        public override void ReadValues()
        {
            if (!this._storage.ContainsStream(GuidStreamName))
            {
                return;
            }
            this.ReadMappingStreams();
            base.ReadValues();
        }

        internal void ReadMappingStreams()
        {
            foreach (var streamName in this._storage.GetStreamNames())
            {
                if (streamName.Length != 20 || !StreamName.IsPropertyValueStream(streamName))
                {
                    continue;
                }

                var parsedStreamName = StreamName.Parse(streamName);

                if (parsedStreamName.PropertyIdentifier >= MappindStreamPropertyIdStart &&
                    parsedStreamName.PropertyIdentifier <= MappindStreamPropertyIdEnd)
                {
                    var nameids = this.GetMappingStreamNameIds(streamName);
                    if (!this._mappingStreamsByMappingStreamPropertyId.ContainsKey(parsedStreamName.PropertyIdentifier))
                    {
                        this._mappingStreamsByMappingStreamPropertyId.Add(parsedStreamName.PropertyIdentifier, new List<NAMEID>(nameids));
                    }

                    foreach (var nameid in nameids)
                    {
                        if (nameid.N)
                        {
                            if (!this._stringPropertyMappingStreamNameIds.ContainsKey(nameid))
                            {
                                this._stringPropertyMappingStreamNameIds.Add(nameid,nameid);
                            }
                        }
                        else
                        {
                            if (!this._numericPropertyMappingStreamNameIds.ContainsKey(nameid))
                            {
                                this._numericPropertyMappingStreamNameIds.Add(nameid,nameid);
                            }
                        }
                    }
                }
            }
        }
 
        /// <summary>
        /// </summary>
        internal override void Write()
        {
            EnsureChildEntries();

            // The mapping streams are written again from all the names, so what is in them stays out: if it stayed, every save
            // would add each entry once more.
            foreach (var streamName in this._storage.GetStreamNames().ToList())
            {
                if (streamName.Length != 20 || !StreamName.IsPropertyValueStream(streamName))
                {
                    continue;
                }

                var parsedStreamName = StreamName.Parse(streamName);
                if (parsedStreamName.PropertyIdentifier >= MappindStreamPropertyIdStart &&
                    parsedStreamName.PropertyIdentifier <= MappindStreamPropertyIdEnd)
                {
                    this._storage.RemoveStorage(streamName);
                }
            }

            base.Write();
        }

        /// <summary>
        ///     Create child directory entries for the guid, entry and string storages if necessary.
        /// </summary>
        internal void EnsureChildEntries()
        {
            if (!this._storage.ContainsStream(GuidStreamName))
            {
                this._storage.CreateStream(GuidStreamName);
            }

            if (!this._storage.ContainsStream(EntryStreamName))
            {
                this._storage.CreateStream(EntryStreamName);                
            }

            if (!this._storage.ContainsStream(StringStreamName))
            {
                this._storage.CreateStream(StringStreamName);
            }
        }

        /// <summary>
        /// Sets the entry stream value.
        /// </summary>
        /// <param name="value">The value to process.</param>
        protected override void SetEntryStreamValue(byte[] value)
        {
            this._storage.GetStream(EntryStreamName).SetData(value);
        }

        /// <summary>
        /// Sets the guid stream value.
        /// </summary>
        /// <param name="value">The value to process.</param>
        protected override void SetGuidStreamValue(byte[] value)
        {
            this._storage.GetStream(GuidStreamName).SetData(value);
        }

        /// <summary>
        /// Sets the string stream value.
        /// </summary>
        /// <param name="value">The value to process.</param>
        protected override void SetStringStreamValue(byte[] value)
        {
            this._storage.GetStream(StringStreamName).SetData(value);
        }
    }
}
