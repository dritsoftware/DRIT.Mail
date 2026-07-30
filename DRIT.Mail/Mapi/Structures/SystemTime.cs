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
        /// The Year method.
        /// </summary>
        public ushort Year;

        /// <summary>
        /// The Month method.
        /// </summary>
        public ushort Month;

        /// <summary>
        /// The DayOfWeek method.
        /// </summary>
        public ushort DayOfWeek;

        /// <summary>
        /// The Day method.
        /// </summary>
        public ushort Day;

        /// <summary>
        /// The Hour method.
        /// </summary>
        public ushort Hour;

        /// <summary>
        /// The Minute method.
        /// </summary>
        public ushort Minute;

        /// <summary>
        /// The Second method.
        /// </summary>
        public ushort Second;

        /// <summary>
        /// The Milliseconds method.
        /// </summary>
        public ushort Milliseconds;

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemTime"/> class.
        /// </summary>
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
        public SystemTime(TimeZoneInfo.TransitionTime transitionTime)
        {
            this.Year = 0;
            this.Month = Convert.ToUInt16(transitionTime.Month);
            this.Day = Convert.ToUInt16(transitionTime.Week);
            this.DayOfWeek = Convert.ToUInt16((int)transitionTime.DayOfWeek);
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
        public static implicit operator TimeZoneInfo.TransitionTime(SystemTime st)
        {
            return TimeZoneInfo.TransitionTime.CreateFloatingDateRule(
                DateTime.MinValue.AddHours(st.Hour).AddMinutes(st.Minute),
                st.Month,
                st.Day,
                (DayOfWeek)Convert.ToInt32(st.DayOfWeek));
        }

        /// <summary>
        /// The operator == method.
        /// </summary>
        public static bool operator ==(SystemTime s1, SystemTime s2)
        {
            return (s1.Year == s2.Year && s1.Month == s2.Month && s1.Day == s2.Day && s1.Hour == s2.Hour
                    && s1.Minute == s2.Minute && s1.Second == s2.Second && s1.Milliseconds == s2.Milliseconds);
        }

        /// <summary>
        /// The operator != method.
        /// </summary>
        public static bool operator !=(SystemTime s1, SystemTime s2)
        {
            return !(s1 == s2);
        }

        /// <summary>
        /// The MaxValue method.
        /// </summary>
        /// <summary>
        /// The MinValue method.
        /// </summary>
        public static readonly SystemTime MinValue, MaxValue;

        static SystemTime()
        {
            MinValue = new SystemTime(1601, 1, 1);
            MaxValue = new SystemTime(30827, 12, 31, 23, 59, 59, 999);
        }

        /// <summary>
        /// The Equals method.
        /// </summary>
        public override bool Equals(object obj)
        {
            if (obj is SystemTime)
            {
                return ((SystemTime)obj) == this;
            }
            return base.Equals(obj);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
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
