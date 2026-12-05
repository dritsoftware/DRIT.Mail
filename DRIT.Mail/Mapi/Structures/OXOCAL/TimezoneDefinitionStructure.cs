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
        /// <param name="timeZoneInfo">The time zone info used by the operation.</param>
        public TimezoneDefinitionStructure(TimeZoneInfo timeZoneInfo)
            : this()
        {
            this.From(timeZoneInfo);
        }

        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        /// <param name="timeZoneInfo">The time zone info used by the operation.</param>
        public void From(TimeZoneInfo timeZoneInfo)
        {
            this.KeyName = timeZoneInfo.Id;
            var adjustmentRules = timeZoneInfo.GetAdjustmentRules();
            var rules = new System.Collections.Generic.List<TZRule>();

            // A rule of a definition stays in effect until the next one starts (the last one indefinitely), but a time zone
            // has no daylight saving time outside of its adjustment rules: a rule without it fills the gaps.
            int coveredUntilYear = 1600;
            foreach (var adjustmentRule in adjustmentRules)
            {
                int startYear = Math.Max(adjustmentRule.DateStart.Year, 1601);
                if (startYear > coveredUntilYear + 1)
                {
                    rules.Add(new TZRule(timeZoneInfo.BaseUtcOffset) { wYear = Convert.ToUInt16(coveredUntilYear + 1) });
                }

                coveredUntilYear = adjustmentRule.DateEnd.Year;

                // The offset of standard time can change with a rule (it did in Russia in 2011).
                var baseOffset = timeZoneInfo.BaseUtcOffset + BaseUtcOffsetDelta(adjustmentRule);

                if (!adjustmentRule.DaylightTransitionStart.IsFixedDateRule && !adjustmentRule.DaylightTransitionEnd.IsFixedDateRule)
                {
                    rules.Add(new TZRule(adjustmentRule, baseOffset));
                    continue;
                }

                // Transitions on fixed dates are absolute dates of one year, so the rule is one rule for each of its years
                // (the years from 1970 to 2100 at most; the rule that precedes or follows is in effect outside of them).
                int firstYear = Math.Max(adjustmentRule.DateStart.Year, 1970);
                int lastYear = Math.Min(adjustmentRule.DateEnd.Year, 2100);
                for (int year = firstYear; year <= lastYear; year++)
                {
                    rules.Add(new TZRule(adjustmentRule, baseOffset, year));
                }

                if (firstYear > lastYear)
                {
                    rules.Add(new TZRule(adjustmentRule, baseOffset));
                }
            }

            if (adjustmentRules.Length > 0 && coveredUntilYear < 9999)
            {
                rules.Add(new TZRule(timeZoneInfo.BaseUtcOffset) { wYear = Convert.ToUInt16(coveredUntilYear + 1) });
            }

            if (rules.Count == 0)
            {
                // At least one rule is needed (the standard offset of a time zone without daylight saving time).
                rules.Add(new TZRule(timeZoneInfo.BaseUtcOffset));
            }

            // The rule that is in effect now is flagged, the others are not.
            int effective = 0;
            for (int i = 0; i < rules.Count; i++)
            {
                if (rules[i].wYear <= DateTime.UtcNow.Year)
                {
                    effective = i;
                }
            }

            for (int i = 0; i < rules.Count; i++)
            {
                rules[i].Flags = (ushort)(i == effective ? 2 : 0);
            }

            this.Rules = rules.ToArray();
            this.cRules = Convert.ToUInt16(this.Rules.Length);
        }

        private static readonly System.Reflection.PropertyInfo BaseUtcOffsetDeltaProperty =
            typeof(TimeZoneInfo.AdjustmentRule).GetProperty(
                "BaseUtcOffsetDelta",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);

        // The change of the offset of standard time that an adjustment rule brings (a public property in newer frameworks,
        // an internal one in the .NET Framework).
        private static TimeSpan BaseUtcOffsetDelta(TimeZoneInfo.AdjustmentRule rule)
        {
            try
            {
                return BaseUtcOffsetDeltaProperty == null ? TimeSpan.Zero : (TimeSpan)BaseUtcOffsetDeltaProperty.GetValue(rule, null);
            }
            catch (Exception)
            {
                return TimeSpan.Zero;
            }
        }

        /// <summary>
        ///     Gets the rule that is in effect in a year: a rule is in effect from January 1 of its year until January 1 of
        ///     the year of the next one, the first rule also before its year. A definition without rules has none.
        /// </summary>
        /// <param name="year">The year.</param>
        public TZRule RuleOfYear(int year)
        {
            if (this.Rules == null || this.Rules.Length == 0)
            {
                return null;
            }

            TZRule chosen = null;
            TZRule earliest = this.Rules[0];
            foreach (var rule in this.Rules)
            {
                if (rule.wYear <= year && (chosen == null || rule.wYear >= chosen.wYear))
                {
                    chosen = rule;
                }

                if (rule.wYear < earliest.wYear)
                {
                    earliest = rule;
                }
            }

            return chosen ?? earliest;
        }

        private static DateTime Shift(DateTime value, double minutes)
        {
            try
            {
                return value.AddMinutes(minutes);
            }
            catch (ArgumentOutOfRangeException)
            {
                return minutes < 0 ? DateTime.MinValue : DateTime.MaxValue;
            }
        }

        /// <summary>
        ///     Converts a time in UTC to the local time of the time zone. A definition without rules is UTC.
        /// </summary>
        /// <param name="utc">The time in UTC; its kind is kept.</param>
        public DateTime ToLocal(DateTime utc)
        {
            var rule = this.RuleOfYear(utc.Year);
            if (rule == null)
            {
                return utc;
            }

            var standard = Shift(utc, rule.StandardOffsetMinutes);
            var rule2 = this.RuleOfYear(standard.Year);

            // The daylight transition is in standard time, the standard one in daylight time.
            if (rule2.HasDaylightSavingTime)
            {
                var start = rule2.stDaylightDate.InYear(standard.Year);
                var end = rule2.stStandardDate.InYear(standard.Year);
                if (start.HasValue && end.HasValue)
                {
                    var startUtc = Shift(DateTime.SpecifyKind(start.Value, utc.Kind), -rule2.StandardOffsetMinutes);
                    var endUtc = Shift(DateTime.SpecifyKind(end.Value, utc.Kind), -rule2.DaylightOffsetMinutes);
                    bool daylight = startUtc <= endUtc
                        ? utc >= startUtc && utc < endUtc
                        : utc >= startUtc || utc < endUtc;
                    return Shift(utc, daylight ? rule2.DaylightOffsetMinutes : rule2.StandardOffsetMinutes);
                }
            }

            return Shift(utc, rule2.StandardOffsetMinutes);
        }

        /// <summary>
        ///     Converts a local time of the time zone to UTC. A time that does not exist (the hour that is skipped when daylight
        ///     saving time starts) or that is there twice (the hour that is repeated when it ends) has the offset of standard
        ///     time, as in <see cref="TimeZoneInfo"/>. A definition without rules is UTC.
        /// </summary>
        /// <param name="local">The local time; its kind is kept.</param>
        public DateTime ToUtc(DateTime local)
        {
            var rule = this.RuleOfYear(local.Year);
            if (rule == null)
            {
                return local;
            }

            if (rule.HasDaylightSavingTime)
            {
                var start = rule.stDaylightDate.InYear(local.Year);
                var end = rule.stStandardDate.InYear(local.Year);
                if (start.HasValue && end.HasValue)
                {
                    double delta = rule.DaylightOffsetMinutes - rule.StandardOffsetMinutes;
                    var afterStart = Shift(start.Value, delta);
                    var beforeEnd = Shift(end.Value, -delta);
                    var value = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
                    bool daylight = start.Value <= end.Value
                        ? value >= afterStart && value < beforeEnd
                        : value >= afterStart || value < beforeEnd;
                    return Shift(local, -(daylight ? rule.DaylightOffsetMinutes : rule.StandardOffsetMinutes));
                }
            }

            return Shift(local, -rule.StandardOffsetMinutes);
        }

        /// <summary>
        /// Processes the to time zone info data.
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
        /// Gets or sets the key name value.
        /// </summary>
        public string KeyName
        {
            get
            {
                return this.keyName;
            }

            set
            {
                this.keyName = value ?? string.Empty;
                this.cchKeyName = Convert.ToUInt16(this.keyName.Length);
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
        /// Stores the rules value used by this type.
        /// </summary>
        public TZRule[] Rules;

        

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="data">The data to process.</param>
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
            this.KeyName = DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, this.cchKeyName * 2L).ToStringAsUnicode();
            this.cRules = reader.ReadUInt16();
            DRIT.Mail.Mapi.Structures.SafeRead.EnsureItems(reader, this.cRules, 66);
            this.Rules = new TZRule[this.cRules];
            for (int i = 0; i < this.cRules; i++)
            {
                this.Rules[i] = new TZRule();
                this.Rules[i].Read(reader);
            }
        }

        /// <summary>
        /// Processes the to byte array data.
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
            // The name is UTF-16 without a terminator, its length in characters comes first, and the counts follow the
            // fields they count.
            var name = this.KeyName ?? string.Empty;
            this.cchKeyName = Convert.ToUInt16(name.Length);
            this.cRules = Convert.ToUInt16(this.Rules == null ? 0 : this.Rules.Length);
            this.UpdateHeaderNumberOfBytes();

            writer.Write(this.MajorVersion);
            writer.Write(this.MinorVersion);
            writer.Write(this.cbHeader);
            writer.Write(this.Reserved);
            writer.Write(this.cchKeyName);
            writer.Write(System.Text.Encoding.Unicode.GetBytes(name));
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
