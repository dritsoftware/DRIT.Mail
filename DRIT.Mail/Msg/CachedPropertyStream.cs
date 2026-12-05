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

        // Entries that are not kept by number: see ReadEntries.
        private readonly List<PropertyEntry> _keptEntries = new List<PropertyEntry>();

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
        /// <param name="stream">The stream used to read or write the data.</param>
        protected CachedPropertyStream(ICompoundStream stream)
            : this()
        {
            this.Stream = stream;
        }

        /// <summary>
        /// Gets or sets the entry count value.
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
        /// Gets or sets the stream value.
        /// </summary>
        public ICompoundStream Stream { get; set; }

        /// <summary>
        /// Gets or sets the property stream entries value.
        /// </summary>
        public Dictionary<ushort, PropertyEntry> PropertyStreamEntries
        {
            get
            {
                return this._propertyStreamEntries;
            }
        }

        /// <summary>
        /// Processes the contains property data.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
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
        /// Processes the store entry data.
        /// </summary>
        /// <param name="entry">The entry to process.</param>
        public void StoreEntry(FixedLengthPropertyEntry entry)
        {
            this.ReplaceEntry(entry);
            this._fixedLengthPropertyStreamEntries.Add(entry.PropertyIdentifier, entry);
            this._propertyStreamEntries.Add(entry.PropertyIdentifier, entry);
        }

        /// <summary>
        /// Processes the store entry data.
        /// </summary>
        /// <param name="entry">The entry to process.</param>
        public void StoreEntry(VariableLengthOrMultipleValuedPropertyEntry entry)
        {
            this.ReplaceEntry(entry);
            this._variableLengthPropertyStreamEntries.Add(entry.PropertyIdentifier, entry);
            this._propertyStreamEntries.Add(entry.PropertyIdentifier, entry);
        }

        /// <summary>
        ///     Takes the entry of a property out of the stream, if it has one; the new entry takes its flags. A property that is
        ///     stored again with another type has the new type: the entry is replaced, not just its value.
        /// </summary>
        private void ReplaceEntry(PropertyEntry entry)
        {
            PropertyEntry old;
            if (this._propertyStreamEntries.TryGetValue(entry.PropertyIdentifier, out old))
            {
                entry.Flags = old.Flags;
            }

            this.RemoveEntry(entry.PropertyIdentifier);
        }

        /// <summary>
        ///     Removes the entry of a property. The entries that are kept as they are (see <see cref="ReadEntries"/>) stay.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public void RemoveEntry(ushort propertyId)
        {
            this._propertyStreamEntries.Remove(propertyId);
            this._fixedLengthPropertyStreamEntries.Remove(propertyId);
            this._variableLengthPropertyStreamEntries.Remove(propertyId);
        }

        /// <summary>
        /// Reads the header.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        protected abstract void ReadHeader(Stream stream);

        /// <summary>
        /// Writes the header.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        protected abstract void WriteHeader(Stream stream);

        /// <summary>
        /// Reads the entries.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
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

                // The entries are kept by the number of the property. An entry that the stream has for a number that an earlier
                // entry has (the same number with another type), and an entry of a type that is not known, are kept as they are
                // and written as they are: their streams stay in the file untouched.
                PropertyTypeDefinition propertyTypeDefinition = null;
                try
                {
                    propertyTypeDefinition = PropertyTypeDefinitions.Get(entry.PropertyType);
                }
                catch (KeyNotFoundException)
                {
                }

                if (propertyTypeDefinition == null || this._propertyStreamEntries.ContainsKey(entry.PropertyIdentifier))
                {
                    this._keptEntries.Add(entry);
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

            foreach (var entry in this._keptEntries)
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
