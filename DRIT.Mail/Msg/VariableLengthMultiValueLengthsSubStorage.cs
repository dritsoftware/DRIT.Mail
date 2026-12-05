namespace DRIT.Mail.Msg
{
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     
    /// </summary>
    /// <remarks>
    ///     
    /// </remarks>
    internal class VariableLengthMultiValueLengthsSubStorage
    {
        private List<int> _lengths;

        private PropertyType _propertyType;

        /// <summary>
        /// Initializes a new instance of the <see cref="VariableLengthMultiValueLengthsSubStorage"/> class.
        /// </summary>
        /// <param name="propertyType">The property type used by the operation.</param>
        public VariableLengthMultiValueLengthsSubStorage(PropertyType propertyType)
        {
            this._propertyType = propertyType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VariableLengthMultiValueLengthsSubStorage"/> class.
        /// </summary>
        /// <param name="lengths">Specifies the lengths value.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        public VariableLengthMultiValueLengthsSubStorage(IEnumerable<int> lengths,PropertyType propertyType):this(propertyType)
        {
            this._lengths = new List<int>();
            this._lengths.AddRange(lengths);      
        }

        /// <summary>
        /// Gets or sets the size value.
        /// </summary>
        /// <summary>
        ///     The size of the length stream in bytes, which is the size that the property stream entry of the property has
        ///     (4 bytes for each value of a string, 8 for each value of a binary: the length and a reserved number).
        /// </summary>
        public int Size
        {
            get
            {
                return this._lengths.Count * EntrySize(this._propertyType);
            }
        }

        public byte[] Value;

        internal static int EntrySize(PropertyType propertyType)
        {
            return propertyType == PropertyType.PtypMultipleBinary ? 8 : 4;
        }

        /// <summary>
        ///     Gets the lengths of the values from the length stream: one entry for each value.
        /// </summary>
        /// <param name="value">The content of the length stream.</param>
        public void Read(byte[] value)
        {
            this._lengths = new List<int>();
            int entrySize = EntrySize(this._propertyType);
            for (int offset = 0; offset + entrySize <= value.Length; offset += entrySize)
            {
                this._lengths.Add(System.BitConverter.ToInt32(value, offset));
            }
        }

        /// <summary>
        ///     The number of values (after <see cref="Read(byte[])"/>).
        /// </summary>
        public int Count
        {
            get { return this._lengths == null ? 0 : this._lengths.Count; }
        }

        public void Write(BinaryWriter writer)
        {
            foreach (int length in this._lengths)
            {
                writer.Write(length);
                if (this._propertyType == PropertyType.PtypMultipleBinary)
                {
                    writer.Write((int)0);
                }
            }
        }

        /// <summary>
        /// Processes the to bytes data.
        /// </summary>
        public byte[] ToBytes()
        {
            using (var stream = new MemoryStream())
            {
                this.Write(new BinaryWriter(stream));
                return stream.ToArray();
            }
        }
    }
}
