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
        public VariableLengthMultiValueLengthsSubStorage(PropertyType propertyType)
        {
            this._propertyType = propertyType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VariableLengthMultiValueLengthsSubStorage"/> class.
        /// </summary>
        public VariableLengthMultiValueLengthsSubStorage(IEnumerable<int> lengths,PropertyType propertyType):this(propertyType)
        {
            this._lengths = new List<int>();
            this._lengths.AddRange(lengths);      
        }

        /// <summary>
        /// The Size method.
        /// </summary>
        public int Size
        {
            get
            {
                return this._lengths.Count * 8;
            }
        }

        /// <summary>
        /// The Value method.
        /// </summary>
        public byte[] Value;

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        public void Read(byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                this.Read(stream, value.Length / 8);
            }
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        public void Read(Stream stream)
        {
            var reader = new BinaryReader(stream);
            this.Read(reader);
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        public void Read(Stream stream, int totalLength)
        {
            var reader = new BinaryReader(stream);
            this.Read(reader);
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        public void Read(BinaryReader reader)
        {
            
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        public void Read(BinaryReader reader, int totalLength)
        {
            for (int i = 0; i <= totalLength; i++)
            {
                int length = reader.ReadInt32();
                this._lengths.Add(length);
                if (this._propertyType == PropertyType.PtypMultipleBinary)
                {
                    int reserved = reader.ReadInt32();
                }

            }
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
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
        /// The ToBytes method.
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
