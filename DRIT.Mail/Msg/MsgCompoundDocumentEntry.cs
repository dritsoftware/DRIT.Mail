namespace DRIT.Mail.Msg
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    ///     Represents an entry in a MSG Compound document.
    /// </summary>
    internal class MsgCompoundDocumentEntry : AbstractMapiPropertyReaderWriter, IMapiPropertyWriter
    {

        private MsgFile _msgFile;

        /// <summary>
        ///     Stores the reference to the compound document.
        /// </summary>
        private ICompoundFile _compoundFile;

        private ICompoundStorage _storage;

        private CachedPropertyStream _propertyStream;

       
        /// <summary>
        /// The _propertyIdentifierContainerNameMap method.
        /// </summary>
        protected Dictionary<ushort, string> _propertyIdentifierContainerNameMap;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="compoundFile"></param>
        /// <param name="storage"></param>
        /// <param name="propertyStream"></param>
        public MsgCompoundDocumentEntry(MsgFile msgFile,ICompoundFile compoundFile, ICompoundStorage storage, CachedPropertyStream propertyStream)
        {
            this._msgFile = msgFile;
            this._compoundFile = compoundFile;
            this._storage = storage;
            this._propertyStream = propertyStream;
            this._propertyIdentifierContainerNameMap = new Dictionary<ushort, string>();
            
        }

        internal ICompoundStorage Storage
        {
            get
            {
                return this._storage;
            }
        }

        /// <summary>
        /// The NamePropertyLookupMap method.
        /// </summary>
        public override Mapi.NamePropertyLookup.AbstractNamePropertyLookupMap NamePropertyLookupMap
        {
            get
            {
                return this._msgFile.MsgNamePropertyLookupMap;
            }
            set
            {
                throw new InvalidOperationException();
            }
        }
        internal CachedPropertyStream PropertyStream
        {
            get
            {
                return this._propertyStream;
            }
        }

        /// <summary>
        ///     Stores the reference to the compound document.
        /// </summary>
        internal ICompoundFile CompoundFile
        {
            get { return _compoundFile; }
        }


        /// <summary>
        ///     Loads the property stream and property storages.
        /// </summary>
        internal void Load()
        {
            this.LoadPropertyStream();
            this.LoadPropertyStorages();
        }

        /// <summary>
        ///     Creates the property stream on the entry if not exists.
        /// </summary>
        internal void EnsurePropertyStreamEntry()
        {
            if (!this._storage.ContainsStream(MsgConstants.PropertiesStream))
            {
                this._storage.CreateStream(MsgConstants.PropertiesStream);
                
            }
            this._propertyStream.Stream = this._storage.GetStream(MsgConstants.PropertiesStream);
        }

        internal ICompoundStorage GetPropertyStreamDirectoryEntry()
        {
            if (!this._storage.ContainsStream(MsgConstants.PropertiesStream))
            {
                return null;
            }
            return this._storage.GetStorage(MsgConstants.PropertiesStream);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     In case of new entries add the property stream entry if not exists.
        /// </remarks>
        private void LoadPropertyStream()
        {
            this.EnsurePropertyStreamEntry();
            
            this._propertyStream.Load();
        }

        /// <summary>
        /// Saves the data to the specified destination.
        /// </summary>
        public virtual void Save()
        {
            this.EnsurePropertyStreamEntry();
            this._propertyStream.Save();         
        }

        private void LoadPropertyStorages()
        {
            foreach (var storageName in this._storage.GetStorageNames())
            {
                if (StreamName.IsPropertyValueStream(storageName) && storageName != MsgConstants.EmbeddedMessageStorageName)
                {
                    var propertyValueStreamStorageName = StreamName.Parse(storageName);

                    if (!this._propertyIdentifierContainerNameMap.ContainsKey(propertyValueStreamStorageName.PropertyIdentifier))
                    {
                        this._propertyIdentifierContainerNameMap.Add(propertyValueStreamStorageName.PropertyIdentifier, storageName);
                    }

                }
            }

            foreach (var streamName in this._storage.GetStreamNames())
            {
                if (StreamName.IsPropertyValueStream(streamName))
                {
                    var propertyValueStreamStorageName = StreamName.Parse(streamName);

                    if (!this._propertyIdentifierContainerNameMap.ContainsKey(propertyValueStreamStorageName.PropertyIdentifier))
                    {
                        this._propertyIdentifierContainerNameMap.Add(propertyValueStreamStorageName.PropertyIdentifier, streamName);
                    }

                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        public byte[] GetMapiProperty(ushort propertyId)
        {
            byte[] propertyStreamValue = null;
            PropertyType propertyType = PropertyType.PtypNull;
            if (this._propertyStream.ContainsProperty(propertyId))
            {
                var entry = this._propertyStream[propertyId];
                propertyType = entry.PropertyType;
                propertyStreamValue = entry.Value;
            }
            

            //TODO What does the stream value contain for those properties stored in storage?
            if (this._propertyIdentifierContainerNameMap.ContainsKey(propertyId))
            {
                string containerName = this._propertyIdentifierContainerNameMap[propertyId];
                if (propertyType != PropertyType.PtypNull)
                {
                    //if (PropertyTypeDefinitions.Get(propertyType).IsMultiple
                    //    && PropertyTypeDefinitions.Get(propertyType).IsVariableSize)
                    //{
                    //    throw new InvalidOperationException();

                    //}
                }
                return this.GetEntryValue((containerName));
            }
            else
            {
                return propertyStreamValue;
            }


            return null;
        }

        /// <summary>
        ///     Gets the value of a variable length multiple valued MAPI property from Property ID.
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        public byte[][] GetMapiVariableLengthMultipleValuedProperty(ushort propertyId)
        {
            byte[] propertyStreamValue = null;
            PropertyType propertyType = PropertyType.PtypNull;
            if (this._propertyStream.ContainsProperty(propertyId))
            {
                var entry = this._propertyStream[propertyId];
                propertyType = entry.PropertyType;
                propertyStreamValue = entry.Value;
            }

            if (this._propertyIdentifierContainerNameMap.ContainsKey(propertyId))
            {
                string containerName = this._propertyIdentifierContainerNameMap[propertyId];
                if (propertyType != PropertyType.PtypNull)
                {
                    if (PropertyTypeDefinitions.Get(propertyType).IsMultiple
                        && PropertyTypeDefinitions.Get(propertyType).IsVariableSize)
                    {
                        return this.GetMapiVariableLengthMultipleValuedProperty(containerName, propertyType);

                    }
                }
                
            }

            return null;
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="containerName"></param>
        /// <returns></returns>
        /// <remarks>
        ///     The number of entries in the length stream MUST be equal to the number of values of the multiple-valued property. 
        ///     The entries in the length stream are stored contiguously. The first entry in the length stream specifies the size of the first value of the multiple-valued property;
        ///     the second entry specifies the size of the second value, and so on. The format of length stream entries depends on the property's type. 
        ///     The following sections specify the format of one entry in the length stream.
        ///     <para>
        ///         2.1.4.2.1 Length Stream
        ///     </para>
        /// </remarks>
        private byte[][] GetMapiVariableLengthMultipleValuedProperty(string containerName, PropertyType propertyType)
        {
            byte[] lengthStreamValue = this.GetEntryValue(containerName);

            var variableLengthMultiValueLengthsSubStorage = new VariableLengthMultiValueLengthsSubStorage(propertyType);
            variableLengthMultiValueLengthsSubStorage.Read(lengthStreamValue);
           
            var values = new List<byte[]>();

            foreach (var streamName in this._storage.GetStreamNames())
            {
                if (streamName.StartsWith(containerName) && streamName.Length == 29)
                {
                    values.Add(this.GetEntryValue(streamName));
                }
            }

            return values.ToArray();
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public byte[] GetEntryValue(string streamName)
        {
            var stream = this._storage.GetStream(streamName);
            if (stream == null)
            {
                return null;
            }
            return stream.GetData();
        }

        /// <summary>
        ///     Gets the data in the specified stream as a string using the specifed encoding to decode the stream data.
        /// </summary>
        /// <param name="streamName">Name of the stream to get string data for.</param>
        /// <param name="streamEncoding">The encoding to decode the stream data with.</param>
        /// <returns>The data in the specified stream as a string.</returns>
        public string GetStreamAsString(string streamName, Encoding streamEncoding)
        {
            var streamReader = new StreamReader(new MemoryStream(this.GetEntryValue(streamName)), streamEncoding);
            string streamContent = streamReader.ReadToEnd();
            streamReader.Close();

            return streamContent;
        }

       

        #region IMapiPropertyWriter

        /// <summary>
        /// Determines whether the specified property identifier is set.
        /// </summary>
        public override bool IsPropertyIdSet(ushort propertyId)
        {
            return this._propertyStream.PropertyStreamEntries.ContainsKey(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public override IEnumerable<ushort> GetPropertyIds()
        {
            foreach (var id in this._propertyStream.PropertyStreamEntries.Keys)
            {
                yield return id;
            }
            foreach (var id in this._propertyIdentifierContainerNameMap.Keys)
            {
                if (!this._propertyStream.PropertyStreamEntries.ContainsKey(id))
                {
                    yield return id;
                }
            }
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public override PropertyType GetPropertyType(ushort propertyId)
        {
            if (this._propertyStream.ContainsProperty(propertyId))
            {
                return this._propertyStream[propertyId].PropertyType;
            }
            if (this._propertyIdentifierContainerNameMap.ContainsKey(propertyId))
            {
                var containerName = this._propertyIdentifierContainerNameMap[propertyId];
                return StreamName.Parse(containerName).PropertyType;
            }
            return PropertyType.PtypNull;
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public override IEnumerable<PropertyIdTypePair> GetPropertyIdTypePairs()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        /// <remarks>
        ///     In case of multiple-valued properties of type PtypMultipleString and PtypMultipleString8 ([MS-OXCDATA] section 2.11.1), all values of the property MUST end with the NULL terminating character.
        /// </remarks>
        public override string[] GetMultipleString(ushort propertyId)
        {
            var values = this.GetMapiVariableLengthMultipleValuedProperty(propertyId);
            if (values == null)
            {
                return null;
            }
            var stringValues = new List<string>();

            foreach (var value in values)
            {

                stringValues.Add(this.DefaultStringEncoding.GetString(value).TrimEnd('\0'));
            }

            return stringValues.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        /// <remarks>
        ///     In case of multiple-valued properties of type PtypMultipleString and PtypMultipleString8 ([MS-OXCDATA] section 2.11.1), all values of the property MUST end with the NULL terminating character.
        /// </remarks>
        public override string[] GetMultipleString8(ushort propertyId, Encoding encoding)
        {
            var values = this.GetMapiVariableLengthMultipleValuedProperty(propertyId);
            if (values == null)
            {
                return null;
            }
            var stringValues = new List<string>();

            foreach (var value in values)
            {
                stringValues.Add(encoding.GetString(value).TrimEnd('\0'));
            }

            return stringValues.ToArray();
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public override byte[][] GetMultipleBinary(ushort propertyId)
        {
            return this.GetMapiVariableLengthMultipleValuedProperty(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public override byte[] GetValue(ushort propertyId)
        {
            return this.GetMapiProperty(propertyId);
        }

        /// <summary>
        /// Determines whether the specified property identifier exists.
        /// </summary>
        protected override bool PropertyIdExists(ushort propertyId)
        {
            if (this._propertyStream.ContainsProperty(propertyId))
            {
                return true;
            }

            if (this._propertyIdentifierContainerNameMap.ContainsKey(propertyId))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        public override void RemoveProperty(ushort propertyId)
        {
            //TODO
            throw new NotImplementedException();
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public override void SetMultipleString(ushort propertyId, string[] value)
        {
            var byteValues = new List<byte[]>();

            foreach (var stringValue in value)
            {
                byteValues.Add(this.DefaultStringEncoding.GetBytes(stringValue));
            }

            this.StoreValue(propertyId, PropertyType.PtypMultipleString,byteValues.ToArray());
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public override void SetMultipleString8(ushort propertyId, string[] value, Encoding encoding)
        {
            var byteValues = new List<byte[]>();

            foreach (var stringValue in value)
            {
                byteValues.Add(encoding.GetBytes(stringValue));
            }

            this.StoreValue(propertyId, PropertyType.PtypMultipleString, byteValues.ToArray());
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public override void SetMultipleBinary(ushort propertyId, byte[][] value)
        {
            this.StoreValue(propertyId,PropertyType.PtypMultipleBinary,value);
        }

        internal override void SetValue(ushort propertyId, PropertyType propertyType, byte[] value)
        {
            this.StoreValue(propertyId,propertyType,value);
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public void SetByteArray(ushort propertyId, byte[] value)
        {
            this.StoreValue(propertyId, PropertyType.PtypBinary, value);
        }

        /// <summary>
        ///     Store single value with specified property ID and property type.
        /// </summary>
        /// <param name="propertyId"></param>
        /// <param name="propertyType"></param>
        /// <param name="value"></param>
        /// <remarks>
        ///     Fixed length properties are stored in the property stream.
        /// </remarks>
        private void StoreValue(ushort propertyId, PropertyType propertyType, byte[] value)
        {
            if (value == null)
            {
                return;
            }

            if (PropertyTypeDefinitions.Get(propertyType).IsVariableSize)
            {
                var entry = new VariableLengthOrMultipleValuedPropertyEntry(propertyId, propertyType,value.Length);
                this._propertyStream.StoreEntry(entry);
                this.StoreValueToSubStorage(propertyId,propertyType,value);
            }
            else
            {
                var entry = new FixedLengthPropertyEntry(propertyId, propertyType);
                entry.Value = value;
                this._propertyStream.StoreEntry(entry);
            }
        }

        /// <summary>
        ///     Store single value with specified property set ID, property long ID and type.
        /// </summary>
        /// <param name="propertySetIdentifier"></param>
        /// <param name="propertyLongIdentifier"></param>
        /// <param name="propertyType"></param>
        /// <param name="value"></param>
        private void StoreNamedValue(PropertySetIdentifier propertySetIdentifier,ushort propertyLongIdentifier, PropertyType propertyType, byte[] value)
        {
            var propertyIdentifier = this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongIdentifier, propertySetIdentifier);
            
            var entry = new FixedLengthPropertyEntry(propertyIdentifier, propertyType);

            if (PropertyTypeDefinitions.Get(propertyType).IsVariableSize)
            {
                this._propertyStream.StoreEntry(entry);
                this.StoreValueToSubStorage(propertyIdentifier, propertyType, value);
            }
            else
            {
                entry.Value = value;
                this._propertyStream.StoreEntry(entry);
            }
        }

        private void StoreValue(ushort propertyId, PropertyType propertyType, byte[][] value)
        {
            var subStorage = new VariableLengthMultiValueLengthsSubStorage(value.Select(x => x.Length), propertyType);
            var entry = new VariableLengthOrMultipleValuedPropertyEntry(propertyId, propertyType, subStorage.Size);

            this._propertyStream.StoreEntry(entry);
            this.StoreVariableLengthMultipleValuedPropertyToSubStorage(propertyId, propertyType, value);
                

        }
        /// <summary>
        ///     Store the specified in a sub storage.
        /// </summary>
        /// <param name="propertyId"></param>
        /// <param name="propertyType"></param>
        /// <param name="value"></param>
        /// <remarks>
        ///     If a storage stream already exists for the specified propertyId and property type, then replace it contents with the new value.
        ///     If not, then build the name of the new storage stream, create a corresponding document entry.
        /// </remarks>
        private void StoreValueToSubStorage(ushort propertyId, PropertyType propertyType, byte[] value)
        {
            //Property value exists
            if (this._propertyIdentifierContainerNameMap.ContainsKey(propertyId))
            {
                string containerName = this._propertyIdentifierContainerNameMap[propertyId];
                var stream = this._storage.GetStream(containerName);
                stream.SetData(value);
            }
            else
            {
                var streamName = new StreamName();
                streamName.PropertyIdentifier = propertyId;
                streamName.PropertyType = propertyType;

                var entry = this._storage.CreateStream(streamName.Name);
                entry.SetData(value);      
                this._propertyIdentifierContainerNameMap.Add(propertyId,streamName.Name);
            }
        }

        internal void StoreVariableLengthMultipleValuedPropertyToSubStorage(ushort propertyId, PropertyType propertyType, byte[][] value)
        {
            var subStorage = new VariableLengthMultiValueLengthsSubStorage(value.Select(x => x.Length), propertyType);

            string lengthsStreamStorageName;
            ICompoundStream lengthsStreamStorage = null;
            //Property value exists
            if (this._propertyIdentifierContainerNameMap.ContainsKey(propertyId))
            {
                lengthsStreamStorageName = this._propertyIdentifierContainerNameMap[propertyId];
                lengthsStreamStorage = this._storage.GetStream(lengthsStreamStorageName);
                lengthsStreamStorage.SetData(subStorage.ToBytes());

                var storageNamesToDelete = this._storage.GetStorageNames().Where(x => x.StartsWith(lengthsStreamStorageName));
                //Remove sub storage entries
                foreach (var storageToDelete in storageNamesToDelete)
                {
                    this._storage.RemoveStorage(storageToDelete);
                    
                }
            }
            else
            {
                var storageName = new StreamName();
                storageName.PropertyIdentifier = propertyId;
                storageName.PropertyType = propertyType;
                lengthsStreamStorageName = storageName.Name;
                lengthsStreamStorage = this._storage.CreateStream(storageName.Name);
                lengthsStreamStorage.SetData(subStorage.ToBytes());
                
                
                this._propertyIdentifierContainerNameMap.Add(propertyId, storageName.Name);
            }

            for (int i = 0; i < value.Length; i++)
            {
                string indexedStorageName = string.Format("{0}-{1}", lengthsStreamStorageName, i.ToString("X8"));

                var stream = this._storage.CreateStream(indexedStorageName);
                stream.SetData(value[i]);
            }
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public void SetNamedBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyId, bool value)
        {
            byte[] byteValue = BitConverter.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier,propertyId, PropertyType.PtypBoolean, byteValue);
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public void SetNamedDateTime(PropertySetIdentifier propertySetIdentifier, ushort propertyId, DateTime value)
        {
            byte[] byteValue = BitConverter.GetBytes(value.ToFileTimeUtc());
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypTime, byteValue);
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public void SetNamedSingle(PropertySetIdentifier propertySetIdentifier, ushort propertyId, float value)
        {
            byte[] byteValue = BitConverter.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypFloating64, byteValue);
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public void SetNamedDouble(PropertySetIdentifier propertySetIdentifier, ushort propertyId, double value)
        {
            byte[] byteValue = BitConverter.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypFloating64, byteValue);
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public void SetNamedInt16(PropertySetIdentifier propertySetIdentifier, ushort propertyId, short value)
        {
            byte[] byteValue = BitConverter.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypInteger16, byteValue);
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public void SetNamedInt32(PropertySetIdentifier propertySetIdentifier, ushort propertyId, int value)
        {
            byte[] byteValue = BitConverter.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypInteger32, byteValue);
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public void SetNamedInt64(PropertySetIdentifier propertySetIdentifier, ushort propertyId, long value)
        {
            byte[] byteValue = BitConverter.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypInteger64, byteValue);
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public void SetNamedString(PropertySetIdentifier propertySetIdentifier, ushort propertyId, string value)
        {
            byte[] byteValue = this.DefaultStringEncoding.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypString, byteValue);
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        public void SetNamedByteArray(PropertySetIdentifier propertySetIdentifier, ushort propertyId, byte[] value)
        {
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypBinary, value);
        }

        #endregion
    }
}
