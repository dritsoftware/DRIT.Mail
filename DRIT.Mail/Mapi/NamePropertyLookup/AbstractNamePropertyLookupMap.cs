namespace DRIT.Mail.Mapi.NamePropertyLookup
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.Shared.Algorithms;
    using DRIT.Mail.Pst.Shared.Collections;
    using DRIT.Mail.Pst.Shared.Extensions;

    /// <summary>
    /// Represents the AbstractNamePropertyLookupMap class.
    /// </summary>
    internal abstract class AbstractNamePropertyLookupMap
    {
        /// <summary>
        /// The _calculatedNamedPropertyIdToCrcMap method.
        /// </summary>
        protected Dictionary<string, long> _calculatedNamedPropertyIdToCrcMap = new Dictionary<string, long>(); 

        /// <summary>
        /// The _propertySetDefinitions method.
        /// </summary>
        protected PropertySetDefinitions _propertySetDefinitions;

        /// <summary>
        /// The _guidList method.
        /// </summary>
        protected List<Guid> _guidList;

        private Map<PropertySetLongIdPair, ushort> _propertyLongIdToPropertyIdMap;

        private Map<string, ushort> _propertyNameToPropertyIdMap;

        /// <summary>
        /// The _bucketPropertyNameMap method.
        /// </summary>
        protected Map<int, string> _bucketPropertyNameMap = new Map<int, string>(); 

        /// <summary>
        /// The _validationErrors method.
        /// </summary>
        protected List<string> _validationErrors;

        /// <summary>
        /// The FirstAssignablePropertyIdentifier method.
        /// </summary>
        public const ushort FirstAssignablePropertyIdentifier = 0x8000;
        /// <summary>
        ///     The PidLid Property Long IDs are mapped to an property identifier starting at 0x8000. 
        ///     The predefined PidTag properties are defined up to 0x8000;  
        /// </summary>
        protected ushort _nextAssignablePropertyIdentifier = FirstAssignablePropertyIdentifier;

        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractNamePropertyLookupMap"/> class.
        /// </summary>
        protected AbstractNamePropertyLookupMap()
        {
            this._guidList = new List<Guid>();
            this._propertyLongIdToPropertyIdMap = new Map<PropertySetLongIdPair, ushort>();
            this._propertyNameToPropertyIdMap = new Map<string, ushort>();
            this._propertySetDefinitions = new PropertySetDefinitions();
            this._validationErrors = new List<string>();
        }



        /// <summary>
        /// The PropertyNameToPropertyIdMap method.
        /// </summary>
        public Map<string, ushort> PropertyNameToPropertyIdMap
        {
            get { return this._propertyNameToPropertyIdMap; }
        }

        /// <summary>
        /// The PropertyLongIdToPropertyIdMap method.
        /// </summary>
        public Map<PropertySetLongIdPair, ushort> PropertyLongIdToPropertyIdMap
        {
            get
            {
                return this._propertyLongIdToPropertyIdMap;
            }
        }

        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        public void From(AbstractNamePropertyLookupMap other)
        {
            foreach (var propertySetLongIdPair in other.PropertyLongIdToPropertyIdMap.Forward.Keys)
            {
                this.CreateOrGetPropertyIdentifier(propertySetLongIdPair.PropertyLongId,
                    propertySetLongIdPair.PropertySetIdentifierGuid);
            }

            foreach (var propertyName in other.PropertyNameToPropertyIdMap.Forward.Keys)
            {
                this.CreateOrGetPropertyIdentifier(propertyName);
            }
        }

        /// <summary>
        ///     Gets the Property ID of a property specified by its Property set and Property long ID (LID).
        /// </summary>
        /// <param name="propertyLongIdentifier">Property long ID (LID)</param>
        /// <param name="propertySetIdentifier">Property set</param>
        /// <returns>The Property ID is exists. Null if it does not exists.</returns>
        /// <remarks>
        ///     Properties starting with PidLid.
        /// </remarks>
        public virtual ushort? GetPropertyIdentifier(ushort propertyLongIdentifier, PropertySetIdentifier propertySetIdentifier)
        {
            return this.GetPropertyIdentifier(propertyLongIdentifier, (int)propertySetIdentifier);
        }

        /// <summary>
        ///     Gets the Property ID of a property specified by its Property long ID (LID) and the index of the property set.
        /// </summary>
        /// <param name="propertyLongIdentifier">Property long ID (LID)</param>
        /// <param name="propertySetIndex">Index of the property set.</param>
        /// <returns>The Property ID is exists. Null if it does not exists.</returns>
        internal ushort? GetPropertyIdentifier(ushort propertyLongIdentifier, int propertySetIndex)
        {
            var namedPropertyKey = new PropertySetLongIdPair(this._propertySetDefinitions[propertySetIndex].Guid, propertyLongIdentifier);

            if (!this._propertyLongIdToPropertyIdMap.Forward.ContainsKey(namedPropertyKey))
            {
                return null;
            }
            return this._propertyLongIdToPropertyIdMap.Forward[namedPropertyKey];
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="propertyLongIdentifier"></param>
        /// <param name="propertySetIdentifier"></param>
        /// <returns></returns>
        /// <remarks>
        ///     If the Property set - Property long ID pair is not found, then get the next assignable property identifier,
        ///     and use that for mapping. The _nextAssignablePropertyIdentifier member variable should be increased by one.
        /// </remarks>
        public virtual ushort CreateOrGetPropertyIdentifier(ushort propertyLongIdentifier, PropertySetIdentifier propertySetIdentifier)
        {
            var definition = this._propertySetDefinitions[(int) propertySetIdentifier];

            return this.CreateOrGetPropertyIdentifier(propertyLongIdentifier,definition.Guid);
        }

        /// <summary>
        /// The CreateOrGetPropertyIdentifier method.
        /// </summary>
        public virtual ushort CreateOrGetPropertyIdentifier(ushort propertyLongIdentifier, Guid guid)
        {


            if (!this._guidList.Contains(guid))
            {
                this._guidList.Add(guid);
            }

            var namedPropertyKey = new PropertySetLongIdPair(guid, propertyLongIdentifier);
            if (this._propertyLongIdToPropertyIdMap.Forward.ContainsKey(namedPropertyKey))
            {
                return this._propertyLongIdToPropertyIdMap.Forward[namedPropertyKey];
            }

            ushort propertyIdentifier = this._nextAssignablePropertyIdentifier;
            this._propertyLongIdToPropertyIdMap.Add(namedPropertyKey, propertyIdentifier);

            this._nextAssignablePropertyIdentifier++;
            return propertyIdentifier;
        }

        /// <summary>
        /// The CreateOrGetPropertyIdentifier method.
        /// </summary>
        public virtual ushort CreateOrGetPropertyIdentifier(string propertyName)
        {
            if (this._propertyNameToPropertyIdMap.Forward.ContainsKey(propertyName))
            {
                return this._propertyNameToPropertyIdMap.Forward[propertyName];
            }

            ushort propertyIdentifier = this._nextAssignablePropertyIdentifier;

            this._propertyNameToPropertyIdMap.Add(propertyName,propertyIdentifier);

            this._nextAssignablePropertyIdentifier++;
            return propertyIdentifier;
        }

        internal void EnsurePropertyDefinitions(IEnumerable<PropertyDefinition> propertyDefinitions)
        {
            foreach (var propertyDefinition in propertyDefinitions)
            {
                if (propertyDefinition.PropertyLongID.HasValue)
                {
                    ushort propertyIdentifier = this.CreateOrGetPropertyIdentifier(
                       propertyDefinition.PropertyLongID.Value,
                       propertyDefinition.PropertySetDefinition.Guid);

                    propertyDefinition.PropertyID = propertyIdentifier;
                }
                else if (!string.IsNullOrEmpty(propertyDefinition.PropertyName))
                {
                    ushort propertyIdentifier =
                        this.CreateOrGetPropertyIdentifier(propertyDefinition.PropertyName);
                    propertyDefinition.PropertyID = propertyIdentifier;
                }

            }
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public virtual ushort? GetPropertyIdentifier(string propertyName)
        {
            if (!this._propertyNameToPropertyIdMap.Forward.ContainsKey(propertyName))
            {
                return null;
            }
            return this._propertyNameToPropertyIdMap.Forward[propertyName];
        }

        /// <summary>
        /// </summary>
        /// <remarks>
        ///     Get the NameId related PC records based on their IDs.
        ///     Set the values from the Heap.
        /// </remarks>
        public virtual void ReadValues()
        {
            byte[] nameidStreamGuid = this.GetGuidStreamValue();
            byte[] nameidStreamEntry = this.GetEntryStreamValue();
            byte[] nameidStreamString = this.GetStringStreamValue();

            this._guidList = this.ReadGuidStream(nameidStreamGuid);

            this.ProcessEntries(this.ReadEntryStream(nameidStreamEntry), nameidStreamString);

            this.SetFirstAssignablePropertyIdentifier();
        }

        

        /// <summary>
        /// The OnNumericalEntryRead method.
        /// </summary>
        protected virtual void OnNumericalEntryRead(NAMEID nameid)
        {

        }

        /// <summary>
        /// The OnStringEntryRead method.
        /// </summary>
        protected virtual void OnStringEntryRead(NAMEID nameid,string propertyName)
        {
            
        }

        /// <summary>
        /// The OnNumericEntryStreamEntryWritten method.
        /// </summary>
        protected virtual void OnNumericEntryStreamEntryWritten(NAMEID nameId)
        {

        }

        /// <summary>
        /// The OnStringEntryStreamEntryWritten method.
        /// </summary>
        protected virtual void OnStringEntryStreamEntryWritten(NAMEID nameId,string propertyName)
        {

        }
        /// <summary>
        ///     Reads the contents of the GUID stream.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <remarks>
        ///     The GUIDs are stored in the stream consecutively like an array. If there are multiple named properties that have the same property set GUID,
        ///     then the GUID is stored only once and all the named properties will refer to it by its index.
        ///     <para>
        ///         2.2.3.1.1 GUID Stream
        ///     </para>
        /// </remarks>
        protected List<Guid> ReadGuidStream(byte[] value)
        {
            if (value == null || value.Length == 0)
            {
                return new List<Guid>();
            }
            int numberOfGuids = value.Length / (int)PropertyTypeDefinitions.Get(PropertyType.PtypGuid).PropertySize;

            var guidList = new List<Guid>();

            using (var stream = new MemoryStream(value))
            {
                var reader = new BinaryReader(stream);
                for (int i = 0; i < numberOfGuids; ++i)
                {
                    guidList.Add(new Guid(reader.ReadBytes(16)));

                }
            }

            return guidList;
        }

        /// <summary>
        /// The ReadEntryStream method.
        /// </summary>
        protected IEnumerable<NAMEID> ReadEntryStream(byte[] value)
        {
            if (value == null || value.Length == 0)
            {
                yield break;
            }

            int entryCount = value.Length / 8;
            using (var entryStream = new MemoryStream(value))
            {
                var reader = new BinaryReader(entryStream);
                for (int entryIndex = 0; entryIndex < entryCount; entryIndex++)
                {
                    var entry = new NAMEID();
                    entry.Read(reader);
                    yield return entry;
                }
            }
        }

        /// <summary>
        /// The ProcessEntries method.
        /// </summary>
        protected void ProcessEntries(IEnumerable<NAMEID> entryList, byte[] nameidStreamString)
        {
            foreach (var entry in entryList)
            {
                if (!entry.N) //identifier is a 16-bit numerical value
                {
                    Guid guid;

                    if (entry.wGuid == 1)
                    {
                        guid = this._propertySetDefinitions[(int)PropertySetIdentifier.Mapi].Guid;
                    }
                    else if (entry.wGuid == 2)
                    {
                        guid = this._propertySetDefinitions[(int)PropertySetIdentifier.PublicStrings].Guid;
                    }
                    else
                    {
                        if (entry.wGuid - 3 > this._guidList.Count)
                        {
                            this._validationErrors.Add(string.Format("Invalid wGuid: {0}", entry.wGuid));
                            continue;
                        }
                        guid = this._guidList[entry.wGuid - 3];
                    }

                    
                    this._propertyLongIdToPropertyIdMap.Add(new PropertySetLongIdPair(guid, (ushort)entry.dwPropertyID), entry.PropertyId);
                    this.OnNumericalEntryRead(entry);
                }
                else
                {
                   

                    this.ReadStringEntry(nameidStreamString, entry);
                }
            }
        }

        /// <summary>
        ///     Reads a String entry.
        ///     2.4.7.4 The String Stream
        /// </summary>
        /// <param name="nameidStreamString"></param>
        /// <param name="entry"></param>
        /// <remarks>
        ///     The String Stream contains a string Name for every NAMEID record whose N bit is set to 1. 
        ///     The corresponding value in propertyLongId is the byte offset to the beginning of the corresponding Name string in the String Stream. 
        ///     The Name string is in Unicode format, even for ANSI PSTs. Each string is preceded by the a DWORD giving the length of the string, in bytes. 
        ///     NAMEID records given the offset of this length DWORD. 
        ///     Padding is also added to the end of each string, so each length/string pair ends on a 4 byte boundary. The strings are not null terminated.
        /// </remarks>
        protected void ReadStringEntry(byte[] nameidStreamString, NAMEID entry)
        {
            byte[] lengthBytes = new byte[4];

            if (entry.dwPropertyID > nameidStreamString.Length)
            {
                this._validationErrors.Add(string.Format("Invalid String Stream offset: {0}",entry.dwPropertyID));
                return;
            }

            
            Array.Copy(nameidStreamString, entry.dwPropertyID, lengthBytes, 0, 4);
            uint length = BitConverter.ToUInt32(lengthBytes, 0);
            byte[] stringBytes = new byte[length];
            Array.Copy(nameidStreamString, entry.dwPropertyID + 4, stringBytes, 0, length);

            string value = stringBytes.ToStringAsUnicode();

            byte[] allBytes = new byte[lengthBytes.Length + stringBytes.Length];

            Array.Copy(nameidStreamString, entry.dwPropertyID, allBytes, 0, allBytes.Length);
            this.PropertyNameToPropertyIdMap.Add(value, entry.PropertyId);
            this._calculatedNamedPropertyIdToCrcMap.Add(value, Crc32.Compute(allBytes));
            //this._crcNameIdMap.Add(Crc32.CRC32String(value),entry);
            this.OnStringEntryRead(entry,value);
            
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        protected void SetFirstAssignablePropertyIdentifier()
        {
            foreach (ushort propertyIdentifier in this._propertyLongIdToPropertyIdMap.Forward.Values)
            {
                if (propertyIdentifier > this._nextAssignablePropertyIdentifier)
                {
                    this._nextAssignablePropertyIdentifier = propertyIdentifier;
                }
            }
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        protected abstract byte[] GetEntryStreamValue();

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        protected abstract byte[] GetGuidStreamValue();

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        protected abstract byte[] GetStringStreamValue();

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        protected abstract void SetEntryStreamValue(byte[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        protected abstract void SetGuidStreamValue(byte[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        protected abstract void SetStringStreamValue(byte[] value);

        /// <summary>
        /// </summary>
        internal virtual void Write()
        {
            this.WriteGuidStream();

            using (var entryStream = new MemoryStream())
            {
                using (var stringStream = new MemoryStream())
                {
                    var entryWriter = new BinaryWriter(entryStream);
                    var stringWriter = new BinaryWriter(stringStream);

                    this.WriteEntries(entryWriter, stringWriter);

                    this.SetEntryStreamValue(entryStream.ToArray());
                    this.SetStringStreamValue(stringStream.ToArray());
                }
            }
        }

        /// <summary>
        /// </summary>
        /// <remarks>
        ///     Get the range of property identifiers created from 0x8000.
        ///     Determine if it is a Property Long ID or Property name.
        ///     Create the corresponding entry.
        /// </remarks>
        protected void WriteEntries(BinaryWriter entryWriter, BinaryWriter stringWriter)
        {
            uint stringStreamOffset = 0;

            int entriesWritten = 0;
            for (ushort propertyIdentifier = FirstAssignablePropertyIdentifier;
                propertyIdentifier < this._nextAssignablePropertyIdentifier;
                propertyIdentifier++)
            {
                var nameId = new NAMEID();
                if (this._propertyLongIdToPropertyIdMap.Reverse.ContainsKey(propertyIdentifier))
                {
                    nameId.N = false;

                    PropertySetLongIdPair propertySetLongIdPair =
                        this._propertyLongIdToPropertyIdMap.Reverse[propertyIdentifier];

                    //PropertySetDefinition propertySetDefinition = _propertySetDefinitions[
                    //    _propertySetDefinitions.IndexOf(propertySetLongIdPair.PropertySetIdentifierGuid)];

                    PropertySetDefinition propertySetDefinition =
                        this._propertySetDefinitions.GetByGuid(propertySetLongIdPair.PropertySetIdentifierGuid);
                    nameId.dwPropertyID = propertySetLongIdPair.PropertyLongId;
                    if (propertySetDefinition != null && propertySetDefinition.PropertySetIdentifier == PropertySetIdentifier.Mapi)
                    {
                        nameId.wGuid = 1;
                    }
                    else if (propertySetDefinition != null && propertySetDefinition.PropertySetIdentifier == PropertySetIdentifier.PublicStrings)
                    {
                        nameId.wGuid = 2;
                    }
                    else
                    {
                        nameId.wGuid =
                            Convert.ToUInt16(this._guidList.IndexOf(propertySetLongIdPair.PropertySetIdentifierGuid) + 3);
                    }

                    nameId.wPropIdx = Convert.ToUInt16(propertyIdentifier - FirstAssignablePropertyIdentifier);
                    this.OnNumericEntryStreamEntryWritten(nameId);
                }
                else if (this.PropertyNameToPropertyIdMap.Reverse.ContainsKey(propertyIdentifier))
                {
                    string propertyName = this.PropertyNameToPropertyIdMap.Reverse[propertyIdentifier];
                    nameId.dwPropertyID = stringStreamOffset;
                    nameId.N = true;
                    nameId.wGuid = 2;
                    nameId.wPropIdx = Convert.ToUInt16(propertyIdentifier - FirstAssignablePropertyIdentifier);

                    //Writes length and the string to the string stream
                    stringWriter.Write(Convert.ToUInt32(propertyName.Length * 2));
                    stringWriter.Write(Encoding.Unicode.GetBytes(propertyName));

                    stringStreamOffset = Convert.ToUInt32(stringWriter.BaseStream.Position);
                    this.OnStringEntryStreamEntryWritten(nameId,propertyName);
                }
                else
                {
                    throw new ApplicationException(
                        string.Format(
                            "The created property identifier {0} is not found as neither a Property Long Id nor a property name."));
                }

                nameId.Write(entryWriter);
                entriesWritten++;
            }
        }

        

        /// <summary>
        /// </summary>
        protected void WriteGuidStream()
        {
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                this.WriteGuidStream(writer);
                this.SetGuidStreamValue(stream.ToArray());
            }
        }

        /// <summary>
        /// The WriteGuidStream method.
        /// </summary>
        protected void WriteGuidStream(BinaryWriter writer)
        {
            foreach (Guid guid in this._guidList)
            {
                writer.Write(guid.ToByteArray());
            }
        }
    }
}
