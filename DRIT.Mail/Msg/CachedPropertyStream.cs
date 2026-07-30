using System;
using DRIT.Mail.Mapi.Property;

namespace DRIT.Mail.Msg
{
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    ///     PropertyStream where the values are not read from and written directly to the underlying byte array.
    /// </summary>
    internal abstract class CachedPropertyStream
    {
        private Dictionary<ushort, PropertyEntry> _propertyStreamEntries;
        private Dictionary<ushort, FixedLengthPropertyEntry> _fixedLengthPropertyStreamEntries;
        private Dictionary<ushort, VariableLengthOrMultipleValuedPropertyEntry> _variableLengthPropertyStreamEntries;

        /// <summary>
        /// Initializes a new instance of the <see cref="CachedPropertyStream"/> class.
        /// </summary>
        protected CachedPropertyStream()
        {
            this._propertyStreamEntries = new Dictionary<ushort, PropertyEntry>();
            this._fixedLengthPropertyStreamEntries = new Dictionary<ushort, FixedLengthPropertyEntry>();
            this._variableLengthPropertyStreamEntries = new Dictionary<ushort, VariableLengthOrMultipleValuedPropertyEntry>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CachedPropertyStream"/> class.
        /// </summary>
        protected CachedPropertyStream(ICompoundStream stream)
            : this()
        {
            this.Stream = stream;
        }

        /// <summary>
        /// The EntryCount method.
        /// </summary>
        public int EntryCount
        {
            get
            {
                return Convert.ToInt32((this.Stream.StreamSize - this.HeaderSize) / PropertyEntry.EntrySize);
            }
        }

        /// <summary>
        ///     Header size of the property stream in the IStorage associated with this instance.
        /// </summary>
        public int HeaderSize { get; set; }

        /// <summary>
        /// Gets or sets the Stream.
        /// </summary>
        public ICompoundStream Stream { get; set; }

        /// <summary>
        /// The PropertyStreamEntries method.
        /// </summary>
        public Dictionary<ushort, PropertyEntry> PropertyStreamEntries
        {
            get
            {
                return this._propertyStreamEntries;
            }
        }

        /// <summary>
        /// The ContainsProperty method.
        /// </summary>
        public bool ContainsProperty(ushort propertyId)
        {
            return this._propertyStreamEntries.ContainsKey(propertyId);
        }

        /// <summary>
        /// The this[ushort] method.
        /// </summary>
        public PropertyEntry this[ushort propertyId]
        {
            get
            {
                return this._propertyStreamEntries[propertyId];
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     Do not load if Entry.Data is null or empty.
        /// </remarks>
        public void Load()
        {
            var data = this.Stream.GetData();
            if (data.Length == 0)
            {
                return;
            }
            using (var stream = new MemoryStream(data))
            {
                this.ReadHeader(stream);
                this.ReadEntries(stream);
            }
        }

        /// <summary>
        /// The StoreEntry method.
        /// </summary>
        public void StoreEntry(FixedLengthPropertyEntry entry)
        {
            if (this._fixedLengthPropertyStreamEntries.ContainsKey(entry.PropertyIdentifier))
            {
                this._fixedLengthPropertyStreamEntries[entry.PropertyIdentifier].Value = entry.Value;
            }
            else
            {
                this._fixedLengthPropertyStreamEntries.Add(entry.PropertyIdentifier, entry);
            }

            if (this.ContainsProperty(entry.PropertyIdentifier))
            {
                this._propertyStreamEntries[entry.PropertyIdentifier].Value = entry.Value;
            }
            else
            {
                this._propertyStreamEntries.Add(entry.PropertyIdentifier, entry);
            }
        }

        /// <summary>
        /// The StoreEntry method.
        /// </summary>
        public void StoreEntry(VariableLengthOrMultipleValuedPropertyEntry entry)
        {
            if (this._variableLengthPropertyStreamEntries.ContainsKey(entry.PropertyIdentifier))
            {
                this._variableLengthPropertyStreamEntries[entry.PropertyIdentifier].Value = entry.Value;
            }
            else
            {
                this._variableLengthPropertyStreamEntries.Add(entry.PropertyIdentifier, entry);
            }

            if (this.ContainsProperty(entry.PropertyIdentifier))
            {
                this._propertyStreamEntries[entry.PropertyIdentifier].Value = entry.Value;
            }
            else
            {
                this._propertyStreamEntries.Add(entry.PropertyIdentifier, entry);
            }
        }



        /// <summary>
        /// The ReadHeader method.
        /// </summary>
        protected abstract void ReadHeader(Stream stream);

        /// <summary>
        /// The WriteHeader method.
        /// </summary>
        protected abstract void WriteHeader(Stream stream);

        /// <summary>
        /// The ReadEntries method.
        /// </summary>
        protected void ReadEntries(Stream stream)
        {
            for (int i = 0; i < this.EntryCount; i++)
            {
                var entry = new PropertyEntry();
                entry.Read(stream);

                if (entry.PropertyIdentifier == 0)
                {
                    continue;
                }

                PropertyTypeDefinition propertyTypeDefinition;
                try
                {
                    propertyTypeDefinition = PropertyTypeDefinitions.Get(entry.PropertyType);
                }
                catch (KeyNotFoundException)
                {
                    continue;
                }

                if (propertyTypeDefinition.IsVariableSize || propertyTypeDefinition.IsMultiple)
                {
                    var variableEntry = new VariableLengthOrMultipleValuedPropertyEntry(entry);
                    this._variableLengthPropertyStreamEntries.Add(entry.PropertyIdentifier, variableEntry);
                }
                else
                {
                    var fixedEntry = new FixedLengthPropertyEntry(entry);
                    this._fixedLengthPropertyStreamEntries.Add(entry.PropertyIdentifier, fixedEntry);
                }
                this._propertyStreamEntries.Add(entry.PropertyIdentifier, entry);
            }
        }

        /// <summary>
        ///     Writes the entries from the cache to the stream.
        /// </summary>
        /// <param name="stream"></param>
        protected void WriteEntries(Stream stream)
        {
            foreach (var entry in this._fixedLengthPropertyStreamEntries.Values)
            {
                entry.Write(new BinaryWriter(stream));
            }

            foreach (var entry in this._variableLengthPropertyStreamEntries.Values)
            {
                entry.Write(new BinaryWriter(stream));
            }
        }

        /// <summary>
        /// Saves the data to the specified destination.
        /// </summary>
        public void Save()
        {
            using (var stream = new MemoryStream())
            {
                this.WriteHeader(stream);
                this.WriteEntries(stream);
                this.Stream.SetData(stream.ToArray());
                
            }
        }
    }
}
