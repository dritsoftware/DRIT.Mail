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
        /// Stores the property identifier container name map value used by this type.
        /// </summary>
        protected Dictionary<ushort, string> _propertyIdentifierContainerNameMap;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="compoundFile"></param>
        /// <param name="storage"></param>
        /// <param name="propertyStream"></param>
        /// <param name="msgFile">The msg file used by the operation.</param>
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
        /// Gets or sets the name property lookup map value.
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
            this._propertyStream.Stream = this._storage.GetStream(MsgConstants.PropertiesStream)
                ?? throw new DRIT.Mail.Msg.Office.Compound.Core.CompoundException(
                    DRIT.Mail.Msg.Office.Compound.Core.CompoundErrorCode.InvalidDirectoryTree,
                    "The property stream of the message is not found: the tree of the entries of the file is damaged.");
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

        /// <summary>
        ///     Gets the numbers that the next recipient and the next attachment get according to the header of the property stream
        ///     (0 for a message that is new): the key is the number of the next recipient, the value the one of the next attachment.
        /// </summary>
        internal KeyValuePair<int, int> GetNextObjectNumbers()
        {
            var topLevel = this._propertyStream as TopLevelPropertyStream;
            if (topLevel != null)
            {
                return new KeyValuePair<int, int>(Clamp(topLevel.Header.NextRecipientID), Clamp(topLevel.Header.NextAttachmentID));
            }

            var embedded = this._propertyStream as EmbeddedMessagePropertyStream;
            if (embedded != null)
            {
                return new KeyValuePair<int, int>(Clamp(embedded.Header.NextRecipientID), Clamp(embedded.Header.NextAttachmentID));
            }

            return new KeyValuePair<int, int>(0, 0);
        }

        private static int Clamp(uint number)
        {
            return number > int.MaxValue ? int.MaxValue : (int)number;
        }

        /// <summary>
        ///     Sets the numbers that the property stream of a message has in its header: how many recipients and attachments the
        ///     message has and the numbers that the next ones get.
        /// </summary>
        /// <param name="recipientCount">The number of recipients.</param>
        /// <param name="attachmentCount">The number of attachments.</param>
        /// <param name="nextRecipientNumber">The number that the next recipient gets.</param>
        /// <param name="nextAttachmentNumber">The number that the next attachment gets.</param>
        internal void SetObjectCounts(int recipientCount, int attachmentCount, int nextRecipientNumber, int nextAttachmentNumber)
        {
            var topLevel = this._propertyStream as TopLevelPropertyStream;
            if (topLevel != null)
            {
                topLevel.Header.RecipientCount = (uint)recipientCount;
                topLevel.Header.AttachmentCount = (uint)attachmentCount;
                topLevel.Header.NextRecipientID = (uint)nextRecipientNumber;
                topLevel.Header.NextAttachmentID = (uint)nextAttachmentNumber;
                return;
            }

            var embedded = this._propertyStream as EmbeddedMessagePropertyStream;
            if (embedded != null)
            {
                embedded.Header.RecipientCount = (uint)recipientCount;
                embedded.Header.AttachmentCount = (uint)attachmentCount;
                embedded.Header.NextRecipientID = (uint)nextRecipientNumber;
                embedded.Header.NextAttachmentID = (uint)nextAttachmentNumber;
            }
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
        /// <param name="propertyType">The property type used by the operation.</param>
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
            byte[] lengthStreamValue = this.GetEntryValue(containerName) ?? new byte[0];

            var variableLengthMultiValueLengthsSubStorage = new VariableLengthMultiValueLengthsSubStorage(propertyType);
            variableLengthMultiValueLengthsSubStorage.Read(lengthStreamValue);

            // One value stream for each entry of the length stream, named after the position of the value.
            var values = new byte[variableLengthMultiValueLengthsSubStorage.Count][];
            for (int i = 0; i < values.Length; i++)
            {
                string valueStreamName = string.Format("{0}-{1}", containerName, i.ToString("X8"));
                values[i] = this.GetEntryValue(valueStreamName);
                if (values[i] == null)
                {
                    throw new System.IO.InvalidDataException(
                        "The value " + i + " of a multi-valued property is missing: there is no stream " + valueStreamName + ".");
                }
            }

            return values;
        }

        /// <summary>
        /// Gets the entry value.
        /// </summary>
        /// <param name="streamName">The stream name used by the operation.</param>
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
        /// <param name="propertyId">The MAPI property identifier.</param>
        public override bool IsPropertyIdSet(ushort propertyId)
        {
            return this._propertyStream.PropertyStreamEntries.ContainsKey(propertyId);
        }

        /// <summary>
        /// Gets the property ids.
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
        /// Gets the property type.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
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
        /// Gets the property id type pairs.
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

            // The values of PtypMultipleString are UTF-16, the ones of PtypMultipleString8 are in the code page of the message.
            bool string8 = this._propertyStream.ContainsProperty(propertyId)
                           && this._propertyStream[propertyId].PropertyType == PropertyType.PtypMultipleString8;
            var encoding = string8 ? this.DefaultStringEncoding : Encoding.Unicode;

            foreach (var value in values)
            {
                stringValues.Add(encoding.GetString(value).TrimEnd('\0'));
            }

            return stringValues.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyId"></param>
        /// <param name="encoding">The encoding to use.</param>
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
        /// Gets the multiple binary.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public override byte[][] GetMultipleBinary(ushort propertyId)
        {
            return this.GetMapiVariableLengthMultipleValuedProperty(propertyId);
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public override byte[] GetValue(ushort propertyId)
        {
            return this.GetMapiProperty(propertyId);
        }

        /// <summary>
        /// Determines whether the specified property identifier exists.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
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
        /// <param name="propertyId">The MAPI property identifier.</param>
        public override void RemoveProperty(ushort propertyId)
        {
            this._propertyStream.RemoveEntry(propertyId);
            this.RemoveValueStreams(propertyId);
        }

        /// <summary>
        ///     Removes what holds the value of a property: its stream (or storage), and for a multi-valued property the streams of
        ///     the values.
        /// </summary>
        private void RemoveValueStreams(ushort propertyId)
        {
            string containerName;
            if (!this._propertyIdentifierContainerNameMap.TryGetValue(propertyId, out containerName))
            {
                return;
            }

            foreach (var valueStream in this._storage.GetStreamNames().Where(x => x.StartsWith(containerName + "-")).ToList())
            {
                this._storage.RemoveStorage(valueStream);
            }

            this._storage.RemoveStorage(containerName);
            this._propertyIdentifierContainerNameMap.Remove(propertyId);
        }

        /// <summary>
        /// Sets the multiple string.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public override void SetMultipleString(ushort propertyId, string[] value)
        {
            var byteValues = new List<byte[]>();

            // The values are UTF-16 and each one ends with the terminator (MS-OXMSG 2.1.3.2).
            foreach (var stringValue in value)
            {
                byteValues.Add(WithTerminator(Encoding.Unicode.GetBytes(stringValue), 2));
            }

            this.StoreValue(propertyId, PropertyType.PtypMultipleString, byteValues.ToArray());
        }

        /// <summary>
        /// Sets the multiple string8.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        /// <param name="encoding">The encoding to use.</param>
        public override void SetMultipleString8(ushort propertyId, string[] value, Encoding encoding)
        {
            var byteValues = new List<byte[]>();

            foreach (var stringValue in value)
            {
                byteValues.Add(WithTerminator(encoding.GetBytes(stringValue), 1));
            }

            this.StoreValue(propertyId, PropertyType.PtypMultipleString8, byteValues.ToArray());
        }

        /// <summary>
        /// Sets the multiple binary.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public override void SetMultipleBinary(ushort propertyId, byte[][] value)
        {
            this.StoreValue(propertyId,PropertyType.PtypMultipleBinary,value);
        }

        internal override void SetValue(ushort propertyId, PropertyType propertyType, byte[] value)
        {
            this.StoreValue(propertyId,propertyType,value);
        }

        /// <summary>
        /// Sets the byte array.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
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
                // The size in the property stream counts the terminator of a string, which the stream of the value does not
                // have (2 bytes for UTF-16, 1 for 8-bit text).
                int size = value.Length + (propertyType == PropertyType.PtypString ? 2 : propertyType == PropertyType.PtypString8 ? 1 : 0);
                var entry = new VariableLengthOrMultipleValuedPropertyEntry(propertyId, propertyType, size);
                this._propertyStream.StoreEntry(entry);
                this.StoreValueToSubStorage(propertyId,propertyType,value);
            }
            else
            {
                this.RemoveValueStreams(propertyId);
                var entry = new FixedLengthPropertyEntry(propertyId, propertyType);
                entry.Value = value;
                this._propertyStream.StoreEntry(entry);
            }
        }

        /// <summary>
        ///     Store single value with specified property set ID, property long ID and type.
        /// </summary>
        private void StoreNamedValue(PropertySetIdentifier propertySetIdentifier,ushort propertyLongIdentifier, PropertyType propertyType, byte[] value)
        {
            var propertyIdentifier = this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongIdentifier, propertySetIdentifier);
            this.StoreValue(propertyIdentifier, propertyType, value);
        }

        private static byte[] WithTerminator(byte[] value, int terminatorLength)
        {
            var result = new byte[value.Length + terminatorLength];
            System.Buffer.BlockCopy(value, 0, result, 0, value.Length);
            return result;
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
            var streamName = new StreamName();
            streamName.PropertyIdentifier = propertyId;
            streamName.PropertyType = propertyType;

            string containerName;
            if (this._propertyIdentifierContainerNameMap.TryGetValue(propertyId, out containerName))
            {
                var existing = this._storage.GetStream(containerName);
                if (containerName == streamName.Name && existing != null)
                {
                    existing.SetData(value);
                    return;
                }

                // The property had another type (so another name), or the container is not a stream: it is replaced.
                this.RemoveValueStreams(propertyId);
            }

            var entry = this._storage.CreateStream(streamName.Name);
            entry.SetData(value);
            this._propertyIdentifierContainerNameMap.Add(propertyId, streamName.Name);
        }

        internal void StoreVariableLengthMultipleValuedPropertyToSubStorage(ushort propertyId, PropertyType propertyType, byte[][] value)
        {
            var subStorage = new VariableLengthMultiValueLengthsSubStorage(value.Select(x => x.Length), propertyType);

            var storageName = new StreamName();
            storageName.PropertyIdentifier = propertyId;
            storageName.PropertyType = propertyType;
            string lengthsStreamStorageName = storageName.Name;

            // What the property had before (the streams of the values, and the lengths stream if it has another type) goes.
            this.RemoveValueStreams(propertyId);

            var lengthsStream = this._storage.CreateStream(lengthsStreamStorageName);
            lengthsStream.SetData(subStorage.ToBytes());
            this._propertyIdentifierContainerNameMap.Add(propertyId, lengthsStreamStorageName);

            for (int i = 0; i < value.Length; i++)
            {
                string indexedStorageName = string.Format("{0}-{1}", lengthsStreamStorageName, i.ToString("X8"));

                var stream = this._storage.CreateStream(indexedStorageName);
                stream.SetData(value[i]);
            }
        }

        /// <summary>
        /// Sets the named boolean.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetNamedBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyId, bool value)
        {
            byte[] byteValue = BitConverter.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier,propertyId, PropertyType.PtypBoolean, byteValue);
        }

        /// <summary>
        /// Sets the named date time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetNamedDateTime(PropertySetIdentifier propertySetIdentifier, ushort propertyId, DateTime value)
        {
            byte[] byteValue = BitConverter.GetBytes(value.ToFileTimeUtc());
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypTime, byteValue);
        }

        /// <summary>
        /// Sets the named single.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetNamedSingle(PropertySetIdentifier propertySetIdentifier, ushort propertyId, float value)
        {
            byte[] byteValue = BitConverter.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypFloating64, byteValue);
        }

        /// <summary>
        /// Sets the named double.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetNamedDouble(PropertySetIdentifier propertySetIdentifier, ushort propertyId, double value)
        {
            byte[] byteValue = BitConverter.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypFloating64, byteValue);
        }

        /// <summary>
        /// Sets the named int16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetNamedInt16(PropertySetIdentifier propertySetIdentifier, ushort propertyId, short value)
        {
            byte[] byteValue = BitConverter.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypInteger16, byteValue);
        }

        /// <summary>
        /// Sets the named int32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetNamedInt32(PropertySetIdentifier propertySetIdentifier, ushort propertyId, int value)
        {
            byte[] byteValue = BitConverter.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypInteger32, byteValue);
        }

        /// <summary>
        /// Sets the named int64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetNamedInt64(PropertySetIdentifier propertySetIdentifier, ushort propertyId, long value)
        {
            byte[] byteValue = BitConverter.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypInteger64, byteValue);
        }

        /// <summary>
        /// Sets the named string.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetNamedString(PropertySetIdentifier propertySetIdentifier, ushort propertyId, string value)
        {
            byte[] byteValue = Encoding.Unicode.GetBytes(value);
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypString, byteValue);
        }

        /// <summary>
        /// Sets the named byte array.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetNamedByteArray(PropertySetIdentifier propertySetIdentifier, ushort propertyId, byte[] value)
        {
            this.StoreNamedValue(propertySetIdentifier, propertyId, PropertyType.PtypBinary, value);
        }

        #endregion
    }
}
