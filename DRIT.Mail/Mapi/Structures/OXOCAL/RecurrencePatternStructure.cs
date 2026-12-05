namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using DRIT.Mail.Pst.Shared.Date;
    using System;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    ///     The RecurrencePattern structure specifies a recurrence pattern. 
    ///     The fields of this structure are stored in little-endian byte order.
    /// </summary>
    /// <remarks>
    ///     MS-OXOCAL 2.2.1.44.1 RecurrencePattern Structure Page 32
    /// </remarks>
    internal class RecurrencePatternStructure
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="RecurrencePatternStructure"/> class.
        /// </summary>
        public RecurrencePatternStructure()
        {
            this.DeletedInstanceDates = new List<uint>();
            this.ModifiedInstanceDates = new List<uint>();
        }
        /// <summary>
        ///     This field MUST be set to 0x3004.
        /// </summary>
        public ushort ReaderVersion;

        /// <summary>
        ///     This field MUST be set to 0x3004.
        /// </summary>
        public ushort WriterVersion;

        /// <summary>
        /// Stores the recur frequency value used by this type.
        /// </summary>
        public Frequency RecurFrequency;

        /// <summary>
        /// Stores the pattern type value used by this type.
        /// </summary>
        public Pattern PatternType;

        /// <summary>
        /// Stores the pattern type specific value used by this type.
        /// </summary>
        public byte[] PatternTypeSpecific;

        /// <summary>
        /// Stores the calendar type value used by this type.
        /// </summary>
        public Calendar CalendarType;

        /// <summary>
        ///     An integer that specifies the first ever day, week, or month of a recurring series, dating back to a reference date, which is January 1, 1601, for a Gregorian
        ///     calendar. The value and its meaning depend on the value of the RecurFrequency field. The
        ///     value of the FirstDateTime field is used to determine the valid dates of a recurring series, as
        ///     specified in section 2.2.1.44.1.2.
        /// </summary>
        public uint FirstDateTime;

        /// <summary>
        ///     An integer that specifies the interval at which the meeting pattern specified in PatternTypeSpecific field repeats. 
        ///     The Period value MUST be between 1 and the maximum recurrence interval, which is 999 days for daily recurrences, 
        ///     99 weeks for weekly recurrences, and 99 months for monthly recurrences. The following table lists the values for this field based on the recurrence frequency, which is specified in the RecurFrequency field.
        /// </summary>
        public uint Period;

        /// <summary>
        ///     This field is only used for scheduling tasks; otherwise the value MUST be zero (0). For more details about sliding tasks, see [MS-OXOTASK] section 3.1.4.6.2.
        /// </summary>
        public uint SlidingFlag;

        /// <summary>
        ///     An integer that specifies the ending type for the recurrence. 
        ///     This field MUST be set to one of the values listed in the following table.
        /// </summary>
        /// <remarks>
        ///     End after date - 0x00002021
        ///     End after N occurrences - 0x00002022
        ///     Never end - SHOULD be 0x00002023 but can be 0xFFFFFFFF
        /// </remarks>
        public uint EndType;

        /// <summary>
        ///     integer that specifies the number of occurrences in a recurrence.
        /// </summary>
        /// <remarks>
        ///     When the EndType of the pattern is "End after date", this value always has to be computed. Although the value of this field is always set, its value has no meaning on a recurring series that has no end date. 
        ///     This value can be set to 0x0000000A for a recurring series with no end date.&lt;14&gt;
        /// </remarks>
        public uint OccurrenceCount;

        /// <summary>
        ///     An integer that specifies the day on which the calendar week begins. The default value is Sunday (0x00000000).
        /// </summary>
        public uint FirstDOW;

        /// <summary>
        ///     An integer that specifies the number of elements in the DeletedInstanceDates field.
        /// </summary>
        public uint DeletedInstanceCount;

        /// <summary>
        ///     An array of dates, each of which is the original instance date of either a deleted instance or a modified instance for this recurrence.
        ///     The number of dates contained in this array is specified by the DeletedInstanceCount field. 
        ///     Each date is stored as the number of minutes between midnight, January 1, 1601, and midnight of the specified day, in the time zone specified by the PidLidTimeZoneStruct property (section 2.2.1.39). 
        ///     The dates are ordered from earliest to latest.
        /// </summary>
        /// <remarks>
        ///     The array contains exactly one element for each deleted instance, and every deleted instance is represented. 
        ///     The array also contains an entry for every modified instance. 
        ///     The array SHOULD NOT contain duplicate entries. 
        ///     Deleted instances for which there is no corresponding value in the ModifiedInstanceDates field imply that they have been completely removed from the pattern.
        /// </remarks>
        public List<uint> DeletedInstanceDates;

        /// <summary>
        ///     An integer that specifies the number of elements in the ModifiedInstanceDates field. 
        ///     The value of this field MUST be less than or equal to the value of the DeletedInstanceCount field.
        /// </summary>
        public uint ModifiedInstanceCount;

        /// <summary>
        ///     An array of dates, each of which is the date of a modified instance. 
        ///     The number of dates contained in this array is specified by the ModifiedInstanceCount field. 
        ///     Each date is stored as the number of minutes between midnight, January 1, 1601, and midnight of the specified day, in the time zone specified by the PidLidTimeZoneStruct property (section 2.2.1.39). 
        ///     The dates are ordered from earliest to latest.
        /// </summary>
        /// <remarks>
        ///     The array contains exactly one element for each modified instance, and every modified instance is represented. 
        ///     The array SHOULD NOT contain duplicate entries. Every modified instance also has to have an entry in the DeletedInstanceDates field with the original instance date.
        /// </remarks>
        public List<uint> ModifiedInstanceDates;

        /// <summary>
        ///     An integer that specifies the date of the first occurrence. 
        ///     The value is the number of minutes between midnight, January 1, 1601, and midnight of the date of the first occurrence.
        /// </summary>
        public uint StartDate;

        /// <summary>
        ///     An integer that specifies the ending date for the recurrence. 
        ///     The value is the number of minutes between midnight, January 1, 1601, and midnight of the date of the last occurrence. 
        ///     When the value of the EndType field is 0x00002022 (end after n occurrences),
        ///     this value is calculated based on the number of occurences If the recurrence does not have an end date, the value of the EndDate field MUST be set to 0x5AE980DF.
        /// </summary>
        public uint EndDate;

        

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     MS-OXOCAL 2.2.1.44.1.1 Calculating the Value of the FirstDateTime Field
        /// </remarks>
        public void CalculateSetFirstDateTime()
        {
            if (this.RecurFrequency == Frequency.Daily)
            {
                this.FirstDateTime = this.StartDate % this.Period;
            }
            else if (this.RecurFrequency == Frequency.Weekly)
            {
                var startDate = DateTimeExtensionMethods.ConvertToDateTimeFromMinutesSince1601(this.StartDate);
                var firstDayOfWeek = startDate.GetFirstDayOfWeek((DayOfWeek)this.FirstDOW);
                var numberOfMinutes = DateTimeExtensionMethods.ConvertToMinutesSince1601(firstDayOfWeek);
                var numberOfMinutesBetweenRecurrences = 10080 * this.Period;
                this.FirstDateTime = numberOfMinutes % numberOfMinutesBetweenRecurrences;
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
                using (var binaryReader = new BinaryReader(stream))
                {
                    this.Read(binaryReader);
                }
            }
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="binaryReader">The binary reader used by the operation.</param>
        public void Read(BinaryReader binaryReader)
        {
            this.ReaderVersion = binaryReader.ReadUInt16();
            this.WriterVersion = binaryReader.ReadUInt16();
            this.RecurFrequency = (Frequency)binaryReader.ReadInt16();
            this.PatternType = (Pattern)binaryReader.ReadInt16();
            this.CalendarType = (Calendar)binaryReader.ReadInt16();
            this.FirstDateTime = binaryReader.ReadUInt32();
            this.Period = binaryReader.ReadUInt32();
            this.SlidingFlag = binaryReader.ReadUInt32();
            
            switch (this.PatternType)
            {
                case Pattern.Day:
                    break;
                case Pattern.Week:
                    this.PatternTypeSpecific = binaryReader.ReadBytes(4);
                    break;
                case Pattern.Month:
                case Pattern.MonthEnd:
                case Pattern.HjMonth:
                case Pattern.HjMonthEnd:
                    this.PatternTypeSpecific = binaryReader.ReadBytes(4);
                    break;
                case Pattern.MonthNth:
                case Pattern.HjMonthNth:
                    this.PatternTypeSpecific = binaryReader.ReadBytes(8);
                    break;
            }

            this.EndType = binaryReader.ReadUInt32();
            this.OccurrenceCount = binaryReader.ReadUInt32();
            this.FirstDOW = binaryReader.ReadUInt32();
            this.DeletedInstanceCount = binaryReader.ReadUInt32();
            DRIT.Mail.Mapi.Structures.SafeRead.EnsureItems(binaryReader, this.DeletedInstanceCount, 4);
            
            for (int i = 0; i < this.DeletedInstanceCount; i++)
            {
                this.DeletedInstanceDates.Add(binaryReader.ReadUInt32());
            }

            this.ModifiedInstanceCount = binaryReader.ReadUInt32();
            DRIT.Mail.Mapi.Structures.SafeRead.EnsureItems(binaryReader, this.ModifiedInstanceCount, 4);
            
            for (int i = 0; i < this.ModifiedInstanceCount; i++)
            {
                this.ModifiedInstanceDates.Add(binaryReader.ReadUInt32());
            }
            this.StartDate = binaryReader.ReadUInt32();
            this.EndDate = binaryReader.ReadUInt32();
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.ReaderVersion);
            writer.Write(this.WriterVersion);
            writer.Write((short)this.RecurFrequency);
            writer.Write((short)this.PatternType);
            writer.Write((short)this.CalendarType);
            writer.Write(this.FirstDateTime);
            writer.Write(this.Period);
            writer.Write(this.SlidingFlag);

            if (this.PatternTypeSpecific != null)
            {
                writer.Write(this.PatternTypeSpecific);
            }
            

            writer.Write(this.EndType);
            writer.Write(this.OccurrenceCount);
            writer.Write(this.FirstDOW);
            writer.Write(this.DeletedInstanceCount);
            
            for (int i = 0; i < this.DeletedInstanceCount; i++)
            {
                writer.Write(this.DeletedInstanceDates[i]);
            }

            writer.Write(this.ModifiedInstanceCount);

            for (int i = 0; i < this.ModifiedInstanceCount; i++)
            {
                writer.Write(this.ModifiedInstanceDates[i]);
            }
            writer.Write(this.StartDate);
            writer.Write(this.EndDate);
        }

        /// <summary>
        ///      MS-OXOCAL 2.2.1.44.1 RecurrencePattern Structure Page 32 RecurFrequency
        /// </summary>
        internal enum Frequency
        {
            /// <summary>
            /// The Frequency method.
            /// </summary>
            Daily = 0x200A,
            /// <summary>
            /// The Frequency method.
            /// </summary>
            Weekly = 0x200B,
            /// <summary>
            /// The Frequency method.
            /// </summary>
            Monthly = 0x200C,
            /// <summary>
            /// The Frequency method.
            /// </summary>
            Yearly = 0x200D
        }

        /// <summary>
        /// Defines the RecurrencePatternStructure enumeration.
        /// </summary>
        internal enum Pattern
        {
            /// <summary>
            ///     The event has a daily recurrence.
            /// </summary>
            Day = 0x0000,

            /// <summary>
            ///     The event has a weekly recurrence.
            /// </summary>
            Week = 0x0001,

            /// <summary>
            ///     The event has a monthly recurrence.
            /// </summary>
            Month = 0x0002,

            /// <summary>
            ///     The event has a month-end recurrence.
            /// </summary>
            MonthEnd = 0x0004,

            /// <summary>
            ///     The event has an every nth month pattern.
            /// </summary>
            MonthNth = 0x0003,

            /// <summary>
            ///     The event has a monthly recurrence in the Hijri calendar. For this value in the PatternType field, 
            ///     the value of the CalendarType field MUST be set to 0x0000.
            /// </summary>
            HjMonth = 0x000A,

            /// <summary>
            ///     The event has an every nth month pattern in the Hijri calendar. 
            ///     For this value in the PatternType field, the value of the CalendarType field MUST be set to 0x0000.
            /// </summary>
            HjMonthNth = 0x000B,

            /// <summary>
            ///     The event has a month end recurrence in the Hijri calendar. For this value in the PatternType field, 
            ///     the value of the CalendarType field MUST be set to 0x0000.
            /// </summary>
            HjMonthEnd = 0x000C
        }

        /// <summary>
        /// Defines the RecurrencePatternStructure enumeration.
        /// </summary>
        internal enum Calendar
        {
            /// <summary>
            ///     The default value for the calendar type is Gregorian.
            /// </summary>
            /// <remarks>
            ///     If the value of the PatternType field is HjMonth, HjMonthNth, or HjMonthEnd and the value of the CalendarType field is Default,
            ///     this recurrence uses the Hijri calendar.
            /// </remarks>
            Default = 0x0000,

            /// <summary>
            ///     Gregorian (localized) calendar
            /// </summary>
            CAL_GREGORIAN = 0x0001,

            /// <summary>
            ///     Gregorian (U.S.) calendar
            /// </summary>
            CAL_GREGORIAN_US = 0x0002,

            /// <summary>
            ///     Japanese Emperor era calendar
            /// </summary>
            CAL_JAPAN = 0x0003,

            /// <summary>
            ///     Taiwan calendar
            /// </summary>
            CAL_TAIWAN = 0x0004,

            /// <summary>
            ///     Korean Tangun era calendar
            /// </summary>
            CAL_KOREA = 0x0005,

            /// <summary>
            ///     Hijri (Arabic Lunar) calendar
            /// </summary>
            CAL_HIJRI = 0x0006,

            /// <summary>
            ///     Thai calendar
            /// </summary>
            CAL_THAI = 0x0007,

            /// <summary>
            ///     Hebrew lunar calendar
            /// </summary>
            CAL_HEBREW = 0x0008,

            /// <summary>
            ///     Gregorian Middle East French calendar
            /// </summary>
            CAL_GREGORIAN_ME_FRENCH = 0x0009,

            /// <summary>
            ///     Gregorian Arabic calendar
            /// </summary>
            CAL_GREGORIAN_ARABIC = 0x000A,

            /// <summary>
            ///     Gregorian transliterated English calendar
            /// </summary>
            CAL_GREGORIAN_XLIT_ENGLISH = 0x000B,

            /// <summary>
            ///     Gregorian transliterated French calendar
            /// </summary>
            CAL_GREGORIAN_XLIT_FRENCH = 0x000C,

            /// <summary>
            ///     Japanese lunar calendar
            /// </summary>
            CAL_LUNAR_JAPANESE = 0x000E,

            /// <summary>
            ///     Chinese lunar calendar
            /// </summary>
            CAL_CHINESE_LUNAR = 0x000F,

            /// <summary>
            ///     Saka era calendar
            /// </summary>
            CAL_SAKA = 0x0010,

            /// <summary>
            ///     Lunar ETO Chinese calendar
            /// </summary>
            CAL_LUNAR_ETO_CHN = 0x0011,

            /// <summary>
            ///     Lunar ETO Korean calendar
            /// </summary>
            CAL_LUNAR_ETO_KOR = 0x0012,

            /// <summary>
            ///     Lunar Rokuyou calendar
            /// </summary>
            CAL_LUNAR_ROKUYOU = 0x0013,

            /// <summary>
            ///     Korean lunar calendar
            /// </summary>
            CAL_LUNAR_KOREAN = 0x0014,

            /// <summary>
            ///     Um Al Qura calendar
            /// </summary>
            CAL_UMALQURA = 0x0017
        }
    }
}
