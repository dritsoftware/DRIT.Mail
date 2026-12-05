namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using DRIT.Mail.Mapi.Structures;
    using System.IO;

    /// <summary>
    ///     
    /// </summary>
    /// <remarks>
    ///     MS-OXOCAL 2.2.1.39 PidLidTimeZoneStruct Property
    /// </remarks>
    internal class PidLidTimeZoneStructStructure
    {
        /// <summary>
        ///     This field specifies the time zone's offset in minutes from UTC.
        /// </summary>
        public int lBias;

        /// <summary>
        ///     This field specifies the offset in minutes from the value stored in the lBias field during standard time.
        /// </summary>
        public int lStandardBias;

        /// <summary>
        ///     This field specifies the offset in minutes from lBias during daylight saving time.
        /// </summary>
        public int lDaylightBias;

        /// <summary>
        ///     This field matches the stStandardDate's wYear member.
        /// </summary>
        public ushort wStandardYear;

        /// <summary>
        ///     Field contains the date and local time to begin using the value of the lStandardBias field
        /// </summary>
        public SystemTime stStandardDate;

        /// <summary>
        ///     This field is equal to the value of the stDaylightDate's wYear field.
        /// </summary>
        public ushort wDaylightYear;

        /// <summary>
        ///     Contains the date and local time that specifies when to begin using the value stored in the lDaylightBias field. 
        ///     This property has the same format and constraints as the stStandardDate field.
        /// </summary>
        public SystemTime stDaylightDate;

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            
            this.lBias = reader.ReadInt32();
            this.lStandardBias = reader.ReadInt32();
            this.lDaylightBias = reader.ReadInt32();
            this.wStandardYear = reader.ReadUInt16();
            this.stStandardDate = new SystemTime(reader);
            this.wDaylightYear = reader.ReadUInt16();
            this.stDaylightDate = new SystemTime(reader);
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {          
            writer.Write(this.lBias);
            writer.Write(this.lStandardBias);
            writer.Write(this.lDaylightBias);
            writer.Write(this.wStandardYear);
            this.stStandardDate.Write(writer);
            writer.Write(this.wDaylightYear);
            this.stDaylightDate.Write(writer);
        }
    }
}
