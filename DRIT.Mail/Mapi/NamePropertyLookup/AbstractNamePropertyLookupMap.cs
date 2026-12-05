namespace DRIT.Mail.Mapi.NamePropertyLookup
{
    using System;
    using System.Collections.Generic;
using System.Linq;
    using System.IO;
    using System.Text;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.Shared.Algorithms;
    using DRIT.Mail.Pst.Shared.Collections;
    using DRIT.Mail.Pst.Shared.Extensions;

    /// <summary>
    /// Provides abstract name property lookup map functionality.
    /// </summary>
    internal abstract class AbstractNamePropertyLookupMap
    {
        /// <summary>
        /// Stores the calculated named property id to crc map value used by this type.
        /// </summary>
        protected Dictionary<string, long> _calculatedNamedPropertyIdToCrcMap = new Dictionary<string, long>(); 

        /// <summary>
        /// Stores the property set definitions value used by this type.
        /// </summary>
        protected PropertySetDefinitions _propertySetDefinitions;

        /// <summary>
        /// Stores the guid list value used by this type.
        /// </summary>
        protected List<Guid> _guidList;

        private Map<PropertySetLongIdPair, ushort> _propertyLongIdToPropertyIdMap;

        private Map<string, ushort> _propertyNameToPropertyIdMap;

        // The property set of the names that are not in the set of the public strings (the internet headers, for example).
        private readonly Dictionary<string, Guid> _propertyNameSets = new Dictionary<string, Guid>();

        /// <summary>
        /// Stores the bucket property name map value used by this type.
        /// </summary>
        protected Map<int, string> _bucketPropertyNameMap = new Map<int, string>(); 

        /// <summary>
        /// Stores the validation errors value used by this type.
        /// </summary>
        protected List<string> _validationErrors;

        /// <summary>
        /// Stores the first assignable property identifier value used by this type.
        /// </summary>
        public const ushort FirstAssignablePropertyIdentifier = 0x8000;
        /// <summary>
        ///     The PidLid Property Long IDs are mapped to an property identifier starting at 0x8000. 
        ///     The predefined PidTag properties are defined up to 0x8000;  
        /// </summary>
        protected ushort _nextAssignablePropertyIdentifier = FirstAssignablePropertyIdentifier;

        /// <summary>
        ///     Gets whether a property identifier was assigned since the map was read or written.
        /// </summary>
        /// <remarks>
        ///     A map that was read and not extended is not written again: writing rebuilds every stream and hash bucket
        ///     from the entries this class understood, which is not worth risking when nothing changed.
        /// </remarks>
        internal bool IsModified { get; set; }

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
        /// Gets or sets the property name to property id map value.
        /// </summary>
        public Map<string, ushort> PropertyNameToPropertyIdMap
        {
            get { return this._propertyNameToPropertyIdMap; }
        }

        /// <summary>
        /// Gets or sets the property long id to property id map value.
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
        /// <param name="other">Specifies the other value.</param>
        /// <summary>
        ///     Gets the property set of a property that has a name: the one that the name was read with, or the public strings.
        /// </summary>
        /// <param name="propertyName">The name.</param>
        internal Guid GetPropertyNameSet(string propertyName)
        {
            Guid guid;
            return this._propertyNameSets.TryGetValue(propertyName, out guid)
                ? guid
                : this._propertySetDefinitions[(int)PropertySetIdentifier.PublicStrings].Guid;
        }

        /// <summary>
        ///     Sets the property set of a property that has a name (the name is written with it).
        /// </summary>
        /// <param name="propertyName">The name.</param>
        /// <param name="propertySet">The property set.</param>
        internal void SetPropertyNameSet(string propertyName, Guid propertySet)
        {
            if (propertySet == this._propertySetDefinitions[(int)PropertySetIdentifier.PublicStrings].Guid)
            {
                this._propertyNameSets.Remove(propertyName);
            }
            else
            {
                this._propertyNameSets[propertyName] = propertySet;
                if (propertySet != this._propertySetDefinitions[(int)PropertySetIdentifier.Mapi].Guid && !this._guidList.Contains(propertySet))
                {
                    this._guidList.Add(propertySet);
                }
            }

            this.IsModified = true;
        }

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
                this.SetPropertyNameSet(propertyName, other.GetPropertyNameSet(propertyName));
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
        /// Creates the or get property identifier.
        /// </summary>
        /// <param name="propertyLongIdentifier">The property long identifier identifier.</param>
        /// <param name="guid">The guid identifier.</param>
        public virtual ushort CreateOrGetPropertyIdentifier(ushort propertyLongIdentifier, Guid guid)
        {


            if (!this._guidList.Contains(guid))
            {
                this._guidList.Add(guid);
                this.IsModified = true;
            }

            var namedPropertyKey = new PropertySetLongIdPair(guid, propertyLongIdentifier);
            if (this._propertyLongIdToPropertyIdMap.Forward.ContainsKey(namedPropertyKey))
            {
                return this._propertyLongIdToPropertyIdMap.Forward[namedPropertyKey];
            }

            ushort propertyIdentifier = this._nextAssignablePropertyIdentifier;
            this._propertyLongIdToPropertyIdMap.Add(namedPropertyKey, propertyIdentifier);

            this._nextAssignablePropertyIdentifier++;
            this.IsModified = true;
            return propertyIdentifier;
        }

        /// <summary>
        /// Creates the or get property identifier.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        public virtual ushort CreateOrGetPropertyIdentifier(string propertyName)
        {
            if (this._propertyNameToPropertyIdMap.Forward.ContainsKey(propertyName))
            {
                return this._propertyNameToPropertyIdMap.Forward[propertyName];
            }

            ushort propertyIdentifier = this._nextAssignablePropertyIdentifier;

            this._propertyNameToPropertyIdMap.Add(propertyName,propertyIdentifier);

            this._nextAssignablePropertyIdentifier++;
            this.IsModified = true;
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
        /// Gets the property identifier.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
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
        /// Processes the on numerical entry read data.
        /// </summary>
        /// <param name="nameid">The nameid identifier.</param>
        protected virtual void OnNumericalEntryRead(NAMEID nameid)
        {

        }

        /// <summary>
        /// Processes the on string entry read data.
        /// </summary>
        /// <param name="nameid">The nameid identifier.</param>
        /// <param name="propertyName">The MAPI property name.</param>
        protected virtual void OnStringEntryRead(NAMEID nameid,string propertyName)
        {
            
        }

        /// <summary>
        /// Processes the on numeric entry stream entry written data.
        /// </summary>
        /// <param name="nameId">The name id identifier.</param>
        protected virtual void OnNumericEntryStreamEntryWritten(NAMEID nameId)
        {

        }

        /// <summary>
        /// Processes the on string entry stream entry written data.
        /// </summary>
        /// <param name="nameId">The name id identifier.</param>
        /// <param name="propertyName">The MAPI property name.</param>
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
        /// Reads the entry stream.
        /// </summary>
        /// <param name="value">The value to process.</param>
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
        /// Processes the process entries data.
        /// </summary>
        /// <param name="entryList">The entry list used by the operation.</param>
        /// <param name="nameidStreamString">The nameid stream string used by the operation.</param>
        protected void ProcessEntries(IEnumerable<NAMEID> entryList, byte[] nameidStreamString)
        {
            foreach (var entry in entryList)
            {
                if (entry.wPropIdx >= 0x8000)
                {
                    this._validationErrors.Add(string.Format("Invalid property index: {0}", entry.wPropIdx));
                    continue;
                }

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
                        // Index 0 and 1 are not used in the GUID stream: the first stored GUID has wGuid 3.
                        if (entry.wGuid < 3 || entry.wGuid - 3 >= this._guidList.Count)
                        {
                            this._validationErrors.Add(string.Format("Invalid wGuid: {0}", entry.wGuid));
                            continue;
                        }
                        guid = this._guidList[entry.wGuid - 3];
                    }

                    var key = new PropertySetLongIdPair(guid, (ushort)entry.dwPropertyID);
                    if (!this._propertyLongIdToPropertyIdMap.TryAdd(key, entry.PropertyId))
                    {
                        // A repeated entry is harmless. One that maps the same name to another identifier, or another
                        // name to the same identifier, is a conflict: the first mapping is kept.
                        if (!this._propertyLongIdToPropertyIdMap.Forward.ContainsKey(key)
                            || this._propertyLongIdToPropertyIdMap.Forward[key] != entry.PropertyId)
                        {
                            this._validationErrors.Add(string.Format("Conflicting name mapping for property identifier {0}", entry.PropertyId));
                        }

                        continue;
                    }

                    this.OnNumericalEntryRead(entry);
                }
                else
                {
                   

                    // A name is in a property set too (the internet headers, the public strings...), like a number is.
                    Guid? nameSet = null;
                    if (entry.wGuid == 1)
                    {
                        nameSet = this._propertySetDefinitions[(int)PropertySetIdentifier.Mapi].Guid;
                    }
                    else if (entry.wGuid >= 3 && entry.wGuid - 3 < this._guidList.Count)
                    {
                        nameSet = this._guidList[entry.wGuid - 3];
                    }

                    this.ReadStringEntry(nameidStreamString, entry, nameSet);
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
        protected void ReadStringEntry(byte[] nameidStreamString, NAMEID entry, Guid? propertySet = null)
        {
            byte[] lengthBytes = new byte[4];

            if (nameidStreamString == null || (long)entry.dwPropertyID + 4 > nameidStreamString.Length)
            {
                this._validationErrors.Add(string.Format("Invalid String Stream offset: {0}",entry.dwPropertyID));
                return;
            }


            Array.Copy(nameidStreamString, entry.dwPropertyID, lengthBytes, 0, 4);
            uint length = BitConverter.ToUInt32(lengthBytes, 0);
            if ((long)entry.dwPropertyID + 4 + length > nameidStreamString.Length)
            {
                this._validationErrors.Add(string.Format("The name at String Stream offset {0} is longer than the stream", entry.dwPropertyID));
                return;
            }

            byte[] stringBytes = new byte[length];
            Array.Copy(nameidStreamString, entry.dwPropertyID + 4, stringBytes, 0, length);

            string value = stringBytes.ToStringAsUnicode();

            byte[] allBytes = new byte[lengthBytes.Length + stringBytes.Length];

            Array.Copy(nameidStreamString, entry.dwPropertyID, allBytes, 0, allBytes.Length);
            if (!this.PropertyNameToPropertyIdMap.TryAdd(value, entry.PropertyId))
            {
                // A repeated entry is harmless; a name with two identifiers (or an identifier with two names) is a conflict.
                if (!this.PropertyNameToPropertyIdMap.Forward.ContainsKey(value)
                    || this.PropertyNameToPropertyIdMap.Forward[value] != entry.PropertyId)
                {
                    this._validationErrors.Add(string.Format("Conflicting name mapping for property identifier {0}", entry.PropertyId));
                }

                return;
            }

            if (propertySet.HasValue && propertySet.Value != this._propertySetDefinitions[(int)PropertySetIdentifier.PublicStrings].Guid)
            {
                this._propertyNameSets[value] = propertySet.Value;
            }

            this._calculatedNamedPropertyIdToCrcMap[value] = Crc32.Compute(allBytes);
            //this._crcNameIdMap.Add(Crc32.CRC32String(value),entry);
            this.OnStringEntryRead(entry,value);
            
        }

        /// <summary>
        /// Sets the first assignable property identifier.
        /// </summary>
        protected void SetFirstAssignablePropertyIdentifier()
        {
            // The next identifier to assign is the one after the highest identifier that is in use, from either kind
            // of entry. Using the highest one itself would give a new name the identifier of an existing one.
            foreach (ushort propertyIdentifier in this._propertyLongIdToPropertyIdMap.Forward.Values
                         .Concat(this._propertyNameToPropertyIdMap.Forward.Values))
            {
                if (propertyIdentifier >= this._nextAssignablePropertyIdentifier && propertyIdentifier < ushort.MaxValue)
                {
                    this._nextAssignablePropertyIdentifier = (ushort)(propertyIdentifier + 1);
                }
            }
        }

        /// <summary>
        /// Gets the entry stream value.
        /// </summary>
        protected abstract byte[] GetEntryStreamValue();

        /// <summary>
        /// Gets the guid stream value.
        /// </summary>
        protected abstract byte[] GetGuidStreamValue();

        /// <summary>
        /// Gets the string stream value.
        /// </summary>
        protected abstract byte[] GetStringStreamValue();

        /// <summary>
        /// Sets the entry stream value.
        /// </summary>
        /// <param name="value">The value to process.</param>
        protected abstract void SetEntryStreamValue(byte[] value);

        /// <summary>
        /// Sets the guid stream value.
        /// </summary>
        /// <param name="value">The value to process.</param>
        protected abstract void SetGuidStreamValue(byte[] value);

        /// <summary>
        /// Sets the string stream value.
        /// </summary>
        /// <param name="value">The value to process.</param>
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
        /// <param name="entryWriter">The entry writer used by the operation.</param>
        /// <param name="stringWriter">The string writer used by the operation.</param>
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
                    Guid nameSet;
                    if (this._propertyNameSets.TryGetValue(propertyName, out nameSet))
                    {
                        var nameSetDefinition = this._propertySetDefinitions.GetByGuid(nameSet);
                        if (nameSetDefinition != null && nameSetDefinition.PropertySetIdentifier == PropertySetIdentifier.Mapi)
                        {
                            nameId.wGuid = 1;
                        }
                        else if (this._guidList.Contains(nameSet))
                        {
                            nameId.wGuid = Convert.ToUInt16(this._guidList.IndexOf(nameSet) + 3);
                        }
                    }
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
                            "The created property identifier {0} is not found as neither a Property Long Id nor a property name.",
                            propertyIdentifier));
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
        /// Writes the guid stream.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        protected void WriteGuidStream(BinaryWriter writer)
        {
            foreach (Guid guid in this._guidList)
            {
                writer.Write(guid.ToByteArray());
            }
        }
    }
}
