namespace DRIT.Mail.Mapi.NamePropertyLookup
{
    using System.IO;

    using System;

    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.Shared.Bytes;

    /// <summary>
    /// Provides nameid functionality.
    /// </summary>
    internal class NAMEID
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NAMEID"/> class.
        /// </summary>
        public NAMEID()
        {
            
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="NAMEID"/> class.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public NAMEID(NAMEID value)
        {
            this.dwPropertyID = value.dwPropertyID;
            this.N = value.N;
            this.wGuid = value.wGuid;
            this.wPropIdx = value.wPropIdx;
        }
        /// <summary>
        /// Stores the size value used by this type.
        /// </summary>
        public const int Size = 8;
        /// <summary>
        ///     If the N field is 1, this value is the byte offset into the String stream in which the string name of the property is stored.
        ///     If the N field is 0, this value contains the value of numerical name.
        /// </summary>
        public uint dwPropertyID;

        /// <summary>
        /// Gets or sets the pst property tag value.
        /// </summary>
        public PstPropertyTag PstPropertyTag
        {
            get
            {
                return (PstPropertyTag)this.dwPropertyID;
            }
        }

        /// <summary>
        ///     Named property identifier type. If this value is 1, the named property identifier is a string. 
        ///     If this value is 0, the named property identifier is a 16-bit numerical value.
        /// </summary>
        public bool N;

        /// <summary>
        /// Stores the w guid value used by this type.
        /// </summary>
        public ushort wGuid;

        /// <summary>
        /// Stores the w prop idx value used by this type.
        /// </summary>
        public ushort wPropIdx;

        /// <summary>
        /// Gets or sets the property id value.
        /// </summary>
        public ushort PropertyId
        {
            get
            {
                return Convert.ToUInt16(this.wPropIdx + 0x8000);
            }
        }

        /// <summary>
        /// Gets the bucket.
        /// </summary>
        public int GetBucket()
        {
            return CalculateBucket(this.ToBytes());
        }

        internal static int CalculateBucket(byte[] value)
        {
            uint first = BitConverter.ToUInt32(new byte[] { value[0], value[1], value[2], value[3] }, 0);
            uint second = BitConverter.ToUInt32(new byte[] { value[4], value[5], value[6], value[7] }, 0);
            uint secondFFFF = second & 0XFFFF;

            uint xor = first ^ secondFFFF;

            uint result = xor % 251;

            return Convert.ToInt32(result);
        }

        /// <summary>
        /// Processes the to bytes data.
        /// </summary>
        public byte[] ToBytes()
        {
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                this.Write(writer);
                return stream.ToArray();
            }
        }
        /// <summary>
        ///     
        /// </summary>
        /// <param name="reader"></param>
        /// <remarks>
        ///     N is the first bit of the 4-6 bytes.
        ///     wGuid is only 15 bit long.
        /// </remarks>
        public void Read(BinaryReader reader)
        {
            this.dwPropertyID = reader.ReadUInt32();
            var wGuidValue = reader.ReadUInt16();
            this.N = BitHelper.GetBits(wGuidValue, 1, 1, false) == 1;
            this.wGuid = Convert.ToUInt16(BitHelper.GetBits(wGuidValue, 2, 15));
            this.wPropIdx = reader.ReadUInt16();          
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.dwPropertyID);
            ushort wGuidValue = 0;
            wGuidValue = Convert.ToUInt16(BitHelper.SetBits(wGuidValue, Convert.ToUInt16(this.N), 1, 1,1));
            wGuidValue = Convert.ToUInt16(BitHelper.SetBits(wGuidValue, this.wGuid, 1, 2, 15));
            writer.Write(wGuidValue);
            writer.Write(this.wPropIdx);
        }
    }
}
