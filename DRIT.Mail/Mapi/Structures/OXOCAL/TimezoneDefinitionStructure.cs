namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using DRIT.Mail.Pst.Shared.Extensions;
    using System;
    using System.IO;

    /// <summary>
    ///     
    /// </summary>
    /// <remarks>
    ///     Reference 2.2.1.41 PidLidAppointmentTimeZoneDefinitionRecur Property
    /// </remarks>
    internal class TimezoneDefinitionStructure
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TimezoneDefinitionStructure"/> class.
        /// </summary>
        public TimezoneDefinitionStructure()
        {
            this.MajorVersion = 0x02;
            this.MinorVersion = 0x01;
            this.cbHeader = 0;
            this.Reserved = 0x0002;
            this.cchKeyName = 0;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TimezoneDefinitionStructure"/> class.
        /// </summary>
        public TimezoneDefinitionStructure(TimeZoneInfo timeZoneInfo)
            : this()
        {
            this.From(timeZoneInfo);
        }

        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        public void From(TimeZoneInfo timeZoneInfo)
        {
            this.KeyName = timeZoneInfo.Id;
            this.Rules = new TZRule[timeZoneInfo.GetAdjustmentRules().Length];

            int i = 0;
            foreach (var adjustmentRule in timeZoneInfo.GetAdjustmentRules())
            {
                this.Rules[i] = new TZRule(adjustmentRule);
                i++;
            }
        }

        /// <summary>
        /// The ToTimeZoneInfo method.
        /// </summary>
        public TimeZoneInfo ToTimeZoneInfo()
        {
            return TimeZoneInfo.FindSystemTimeZoneById(this.KeyName);
            //string id;
            //TimeSpan baseUtcOffset;
            //string displayName;
            //string standardDisplayName;
            //string daylightDisplayName;
            //TimeZoneInfo.AdjustmentRule[] adjustmentRules;
            //return TimeZoneInfo.CreateCustomTimeZone()
        }

    /// <summary>
        ///     This field is set to 0x02.
        /// </summary>
        public byte MajorVersion;

        /// <summary>
        ///     This field is set to 0x01.
        /// </summary>
        public byte MinorVersion;

        /// <summary>
        ///     An integer that specifies the number of bytes contained in the Reserved, cchKeyName, KeyName, and cRules fields.
        /// </summary>
        public ushort cbHeader;

        /// <summary>
        ///     This field MUST be set to 0x0002.
        /// </summary>
        public ushort Reserved;

        /// <summary>
        ///     An integer that specifies the number of characters in the KeyName field.
        /// </summary>
        public ushort cchKeyName;

        private string keyName;

        /// <summary>
        /// The KeyName method.
        /// </summary>
        public string KeyName
        {
            get
            {
                return this.keyName;
            }

            set
            {
                this.keyName = value;
                this.cchKeyName = Convert.ToUInt16(value.Length);
                this.UpdateHeaderNumberOfBytes();
            }
        }

        private void UpdateHeaderNumberOfBytes()
        {
            this.cbHeader = Convert.ToUInt16(2 + 2 + (this.cchKeyName * 2) + 2);
        }
        /// <summary>
        ///     An integer that specifies the number of TZRule structures in the TZRules field. The minimum is 1; the maximum is 1024.
        /// </summary>
        public ushort cRules;

        /// <summary>
        /// The Rules method.
        /// </summary>
        public TZRule[] Rules;

        

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        public void Read(byte[] data)
        {
            using (var stream = new MemoryStream(data))
            {
                var reader = new BinaryReader(stream);
                this.Read(reader);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void Read(BinaryReader reader)
        {
            this.MajorVersion = reader.ReadByte();
            this.MinorVersion = reader.ReadByte();
            this.cbHeader = reader.ReadUInt16();
            this.Reserved = reader.ReadUInt16();
            this.cchKeyName = reader.ReadUInt16();
            this.KeyName = reader.ReadBytes(this.cchKeyName * 2).ToStringAsUnicode();
            this.cRules = reader.ReadUInt16();
            this.Rules = new TZRule[this.cRules];
            for (int i = 0; i < this.cRules; i++)
            {
                this.Rules[i] = new TZRule();
                this.Rules[i].Read(reader);
            }
        }

        /// <summary>
        /// The ToByteArray method.
        /// </summary>
        public byte[] ToByteArray()
        {
            using (var stream = new MemoryStream())
            {
                this.Write(new BinaryWriter(stream));
                return stream.ToArray();
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.MajorVersion);
            writer.Write(this.MinorVersion);
            writer.Write(this.cbHeader);
            writer.Write(this.Reserved);

            if (string.IsNullOrEmpty(this.KeyName))
            {
                this.cchKeyName = 0;             
            }
            else
            {
                this.cchKeyName = Convert.ToUInt16(this.KeyName.Length);
                writer.Write(this.cchKeyName);
                writer.Write(this.KeyName);
            }
            
            writer.Write(this.cRules);

            if (this.Rules != null)
            {
                foreach (var rule in this.Rules)
                {
                    rule.Write(writer);
                }
            }
            
        }
    }
}
