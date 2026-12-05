namespace DRIT.Mail.Msg
{
    using System;
    using System.Globalization;
    using System.IO;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// Provides property entry functionality.
    /// </summary>
    internal class PropertyEntry
    {
        /// <summary>
        /// Stores the entry size value used by this type.
        /// </summary>
        public const int EntrySize = 16;

        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyEntry"/> class.
        /// </summary>
        public PropertyEntry()
        {
            this.Readable = true;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyEntry"/> class.
        /// </summary>
        /// <param name="propertyEntry">The property entry used by the operation.</param>
        public PropertyEntry(PropertyEntry propertyEntry)
        {
            this.PropertyIdentifier = propertyEntry.PropertyIdentifier;
            this.PropertyType = propertyEntry.PropertyType;
            this.Flags = propertyEntry.Flags;
            this.Value = propertyEntry.Value;
        }

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     Stored in the first two bytes of Property Tag.
        ///     
        /// </remarks>
        public PropertyType PropertyType;

        /// <summary>
        /// Stores the property identifier value used by this type.
        /// </summary>
        public ushort PropertyIdentifier;

        /// <summary>
        ///     Flags giving context to the property
        /// </summary>
        public PropertyEntryFlags Flags = 0;

        private byte[] value;

        /// <summary>
        /// Gets or sets the value value.
        /// </summary>
        public byte[] Value
        {
            get
            {
                return this.value;
            }
            set
            {
                if (value.Length == 1)
                {
                    this.value = BitConverter.GetBytes(Convert.ToUInt64(BitConverter.ToBoolean(value, 0)));
                }
                else if (value.Length == 2)
                {
                    this.value = BitConverter.GetBytes(Convert.ToUInt64(BitConverter.ToUInt16(value, 0)));
                }
                else if (value.Length == 4)
                {
                    this.value = BitConverter.GetBytes(Convert.ToUInt64(BitConverter.ToUInt32(value, 0)));
                }
                else if (value.Length == 8)
                {
                    this.value = value;
                }
                
            }
        }

        /// <summary>
        /// Gets or sets the mandatory value.
        /// </summary>
        public bool Mandatory
        {
            get { return (this.Flags & PropertyEntryFlags.PROPATTR_MANDATORY) != 0; }
            set
            {
                if (value)
                {
                    this.Flags |= PropertyEntryFlags.PROPATTR_MANDATORY;
                }
                else
                {
                    this.Flags &= ~PropertyEntryFlags.PROPATTR_MANDATORY;
                }

            }
        }

        /// <summary>
        /// Gets or sets the readable value.
        /// </summary>
        public bool Readable
        {
            get
            {
                return (this.Flags & PropertyEntryFlags.PROPATTR_READABLE) != 0;
            }

            set
            {
                if (value)
                {
                    this.Flags |= PropertyEntryFlags.PROPATTR_READABLE;
                }
                else
                {
                    this.Flags &= ~PropertyEntryFlags.PROPATTR_READABLE;
                }

            }
        }

        /// <summary>
        /// Gets or sets the writeable value.
        /// </summary>
        public bool Writeable
        {
            get
            {
                return (this.Flags & PropertyEntryFlags.PROPATTR_WRITABLE) != 0;
            }

            set
            {
                if (value)
                {
                    this.Flags |= PropertyEntryFlags.PROPATTR_WRITABLE;
                }
                else
                {
                    this.Flags &= ~PropertyEntryFlags.PROPATTR_WRITABLE;
                }

            }
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public void Read(byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                this.Read(stream);
            }
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public void Read(Stream stream)
        {
            var reader = new BinaryReader(stream);
            this.Read(reader);
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            this.PropertyType = (PropertyType)reader.ReadUInt16();

            byte[] propertyIdentifierBytes = reader.ReadBytes(2);
            //get property identifer located in 3nd and 4th bytes as a hexdecimal string
            var propertyIdentifierOrderedBytes = new[] { propertyIdentifierBytes[1], propertyIdentifierBytes[0] };
            string propIdentString = BitConverter.ToString(propertyIdentifierOrderedBytes).Replace("-", "");
            this.PropertyIdentifier = UInt16.Parse(propIdentString, NumberStyles.HexNumber);
            this.Flags = (PropertyEntryFlags)reader.ReadUInt32();
            this.Value = reader.ReadBytes(8);
        }


        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write((ushort)this.PropertyType);
            string propIdentString = this.PropertyIdentifier.ToString("X4");
            var propertyIdentifierBytes = new byte[] { Convert.ToByte(propIdentString.Substring(2, 2), 16), Convert.ToByte(propIdentString.Substring(0, 2), 16) };
            writer.Write(propertyIdentifierBytes);
            writer.Write((uint)this.Flags);
            writer.Write(this.Value);
        }

    }
}
