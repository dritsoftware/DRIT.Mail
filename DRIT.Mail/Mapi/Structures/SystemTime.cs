namespace DRIT.Mail.Mapi.Structures
{
    using System.IO;
    using System;
    using System.Runtime.InteropServices;

    /// <summary>
    /// 
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 2)]
    internal struct SystemTime
    {
        /// <summary>
        /// Stores the year value used by this type.
        /// </summary>
        public ushort Year;

        /// <summary>
        /// Stores the month value used by this type.
        /// </summary>
        public ushort Month;

        /// <summary>
        /// Stores the day of week value used by this type.
        /// </summary>
        public ushort DayOfWeek;

        /// <summary>
        /// Stores the day value used by this type.
        /// </summary>
        public ushort Day;

        /// <summary>
        /// Stores the hour value used by this type.
        /// </summary>
        public ushort Hour;

        /// <summary>
        /// Stores the minute value used by this type.
        /// </summary>
        public ushort Minute;

        /// <summary>
        /// Stores the second value used by this type.
        /// </summary>
        public ushort Second;

        /// <summary>
        /// Stores the milliseconds value used by this type.
        /// </summary>
        public ushort Milliseconds;

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemTime"/> class.
        /// </summary>
        /// <param name="dt">Specifies the dt value.</param>
        public SystemTime(DateTime dt)
        {
            dt = dt.ToUniversalTime();
            this.Year = Convert.ToUInt16(dt.Year);
            this.Month = Convert.ToUInt16(dt.Month);
            this.DayOfWeek = Convert.ToUInt16(dt.DayOfWeek);
            this.Day = Convert.ToUInt16(dt.Day);
            this.Hour = Convert.ToUInt16(dt.Hour);
            this.Minute = Convert.ToUInt16(dt.Minute);
            this.Second = Convert.ToUInt16(dt.Second);
            this.Milliseconds = Convert.ToUInt16(dt.Millisecond);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemTime"/> class.
        /// </summary>
        /// <param name="transitionTime">The transition time used by the operation.</param>
        /// <param name="year">
        ///     The year that a transition on a fixed date is for (a fixed date is written as an absolute date, a floating
        ///     one as the n-th weekday of a month with year 0).
        /// </param>
        public SystemTime(TimeZoneInfo.TransitionTime transitionTime, int year = 0)
        {
            if (transitionTime.IsFixedDateRule)
            {
                this.Year = Convert.ToUInt16(year);
                this.Month = Convert.ToUInt16(transitionTime.Month);
                this.Day = Convert.ToUInt16(transitionTime.Day);
                this.DayOfWeek = 0;
            }
            else
            {
                this.Year = 0;
                this.Month = Convert.ToUInt16(transitionTime.Month);
                this.Day = Convert.ToUInt16(transitionTime.Week);
                this.DayOfWeek = Convert.ToUInt16((int)transitionTime.DayOfWeek);
            }

            this.Hour = Convert.ToUInt16(transitionTime.TimeOfDay.Hour);
            this.Minute = Convert.ToUInt16(transitionTime.TimeOfDay.Minute);
            this.Second = Convert.ToUInt16(transitionTime.TimeOfDay.Second);
            this.Milliseconds = Convert.ToUInt16(transitionTime.TimeOfDay.Millisecond);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemTime"/> class.
        /// </summary>
        public SystemTime(
            ushort year,
            ushort month,
            ushort day,
            ushort hour = 0,
            ushort minute = 0,
            ushort second = 0,
            ushort millisecond = 0)
        {
            this.Year = year;
            this.Month = month;
            this.DayOfWeek = 0;
            this.Day = day;
            this.Hour = hour;
            this.Minute = minute;
            this.Second = second;
            this.Milliseconds = millisecond;

        }
        /// <summary>
        /// Initializes a new instance of the <see cref="SystemTime"/> class.
        /// </summary>
        public SystemTime(
            ushort year,
            ushort month,
            ushort dayofweek,
            ushort day,
            ushort hour = 0,
            ushort minute = 0,
            ushort second = 0,
            ushort millisecond = 0)
        {
            this.Year = year;
            this.Month = month;
            this.DayOfWeek = dayofweek;
            this.Day = day;
            this.Hour = hour;
            this.Minute = minute;
            this.Second = second;
            this.Milliseconds = millisecond;
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemTime"/> class.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public SystemTime(BinaryReader reader)
            : this(reader.ReadUInt16(),
                reader.ReadUInt16(),
                reader.ReadUInt16(),
                reader.ReadUInt16(),
                reader.ReadUInt16(),
                reader.ReadUInt16(),
                reader.ReadUInt16(),
                reader.ReadUInt16())
        {
            
        }

        /// <summary>
        /// The implicit operator DateTime method.
        /// </summary>
        /// <param name="st">Specifies the st value.</param>
        public static implicit operator DateTime(SystemTime st)
        {
            if (st.Year == 0 || st == MinValue)
            {
                return DateTime.MinValue;
            }
            if (st == MaxValue)
            {
                return DateTime.MaxValue;
            }
            return new DateTime(
                st.Year, st.Month, st.Day, st.Hour, st.Minute, st.Second, st.Milliseconds, DateTimeKind.Local);
        }

        /// <summary>
        /// The implicit operator TimeZoneInfo method.
        /// </summary>
        /// <param name="st">Specifies the st value.</param>
        public static implicit operator TimeZoneInfo.TransitionTime(SystemTime st)
        {
            return TimeZoneInfo.TransitionTime.CreateFloatingDateRule(
                DateTime.MinValue.AddHours(st.Hour).AddMinutes(st.Minute),
                st.Month,
                st.Day,
                (DayOfWeek)Convert.ToInt32(st.DayOfWeek));
        }

        /// <summary>
        ///     Gets the date and time that this transition is on in a year, or <see langword="null"/> when there is none
        ///     (the month is 0, or an absolute date is for another year). Day is the n-th weekday (5 is the last one) when
        ///     the year is 0, a day of the month otherwise (MS-OXOCAL 2.2.1.41.1, [MS-DTYP] 2.3.13).
        /// </summary>
        /// <param name="year">The year.</param>
        public DateTime? InYear(int year)
        {
            if (this.Month < 1 || this.Month > 12)
            {
                return null;
            }

            DateTime date;
            if (this.Year != 0)
            {
                if (this.Year != year || this.Day < 1 || this.Day > DateTime.DaysInMonth(year, this.Month))
                {
                    return null;
                }

                date = new DateTime(year, this.Month, this.Day);
            }
            else
            {
                if (this.Day < 1 || this.Day > 5 || this.DayOfWeek > 6)
                {
                    return null;
                }

                var first = new DateTime(year, this.Month, 1);
                int offset = (this.DayOfWeek - (int)first.DayOfWeek + 7) % 7;
                int day = 1 + offset + (this.Day - 1) * 7;
                int last = DateTime.DaysInMonth(year, this.Month);
                while (day > last)
                {
                    day -= 7;
                }

                date = new DateTime(year, this.Month, day);
            }

            return date.AddHours(this.Hour).AddMinutes(this.Minute).AddSeconds(this.Second).AddMilliseconds(this.Milliseconds);
        }

        /// <summary>
        /// Stores the operator value used by this type.
        /// </summary>
        /// <param name="s1">Specifies the s1 value.</param>
        /// <param name="s2">Specifies the s2 value.</param>
        public static bool operator ==(SystemTime s1, SystemTime s2)
        {
            return (s1.Year == s2.Year && s1.Month == s2.Month && s1.Day == s2.Day && s1.Hour == s2.Hour
                    && s1.Minute == s2.Minute && s1.Second == s2.Second && s1.Milliseconds == s2.Milliseconds);
        }

        /// <summary>
        /// The operator != method.
        /// </summary>
        /// <param name="s1">Specifies the s1 value.</param>
        /// <param name="s2">Specifies the s2 value.</param>
        public static bool operator !=(SystemTime s1, SystemTime s2)
        {
            return !(s1 == s2);
        }

        /// <summary>
        /// Stores the max value value used by this type.
        /// </summary>
        /// <summary>
        /// Stores the min value value used by this type.
        /// </summary>
        public static readonly SystemTime MinValue, MaxValue;

        static SystemTime()
        {
            MinValue = new SystemTime(1601, 1, 1);
            MaxValue = new SystemTime(30827, 12, 31, 23, 59, 59, 999);
        }

        /// <summary>
        /// Processes the equals data.
        /// </summary>
        /// <param name="obj">Specifies the obj value.</param>
        public override bool Equals(object obj)
        {
            if (obj is SystemTime)
            {
                return ((SystemTime)obj) == this;
            }
            return base.Equals(obj);
        }

        /// <summary>
        /// Gets the hash code.
        /// </summary>
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.Year);
            writer.Write(this.Month);
            writer.Write(this.DayOfWeek);
            writer.Write(this.Day);
            writer.Write(this.Hour);
            writer.Write(this.Minute);
            writer.Write(this.Second);
            writer.Write(this.Milliseconds);
        }
    }
}
