namespace DRIT.Mail.Conversion
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Mapi.Structures;
    using DRIT.Mail.Mapi.Structures.OXOCAL;
    using DRIT.Mail.Pst.Shared.Date;
    using DRIT.Mail.Rfc.ICal;

    /// <summary>
    ///     Converts the recurrence of an appointment between the binary <c>PidLidAppointmentRecur</c> of MAPI
    ///     (MS-OXOCAL 2.2.1.44) and the <c>RRULE</c> of iCalendar (RFC 5545), with the time zone of the series
    ///     (<c>PidLidTimeZoneStruct</c>, the legacy rule with one pair of transitions).
    /// </summary>
    /// <remarks>
    ///     The times in the recurrence data are local times of the zone of the series. A monthly or yearly pattern
    ///     counts its months from January 1601 and keeps in <c>FirstDateTime</c> the month index modulo the period (so
    ///     the month of a yearly pattern is <c>FirstDateTime % 12</c>); a weekly pattern keeps the minutes of the first
    ///     day of the week modulo the period; a daily one keeps the minutes of the start date modulo the period.
    ///     Not converted: the changed body of an exception (it is in an attachment), exceptions that were created
    ///     from iCalendar (they become separate appointments), additional dates (<c>RDATE</c>) and rules that the
    ///     Outlook patterns cannot hold (more than one day of the month, hourly rules, week numbers, year days).
    /// </remarks>
    internal static class RecurrenceConverter
    {
        internal const uint EndByDate = 0x00002021;

        internal const uint EndAfterCount = 0x00002022;

        internal const uint EndNever = 0x00002023;

        internal const uint NeverEndDate = 0x5AE980DF;

        private static readonly DateTime Epoch = new DateTime(1601, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

        // ------------------------------------------------------------------------------------------ time zone

        /// <summary>The legacy time zone rule of a series (PidLidTimeZoneStruct).</summary>
        internal sealed class ZoneRule
        {
            /// <summary>Minutes to add to the local time to get UTC (positive west of Greenwich).</summary>
            internal int Bias;

            internal int StandardBias;

            internal int DaylightBias;

            /// <summary>The start of standard time; month 0 means that there is no daylight saving time.</summary>
            internal SystemTime StandardDate;

            /// <summary>The start of daylight saving time.</summary>
            internal SystemTime DaylightDate;

            internal string Id;

            internal bool HasDaylight => this.DaylightDate.Month != 0 && this.StandardDate.Month != 0;

            internal TimeSpan StandardOffset => TimeSpan.FromMinutes(-(this.Bias + this.StandardBias));

            internal TimeSpan DaylightOffset => TimeSpan.FromMinutes(-(this.Bias + this.DaylightBias));
        }

        internal static ZoneRule UtcZone()
        {
            return new ZoneRule { Id = "UTC" };
        }

        internal static ZoneRule ReadZone(byte[] data)
        {
            if (data == null || data.Length < 48)
            {
                return null;
            }

            try
            {
                var structure = new PidLidTimeZoneStructStructure();
                structure.Read(new BinaryReader(new MemoryStream(data)));
                return new ZoneRule
                {
                    Bias = structure.lBias,
                    StandardBias = structure.lStandardBias,
                    DaylightBias = structure.lDaylightBias,
                    StandardDate = structure.stStandardDate,
                    DaylightDate = structure.stDaylightDate,
                };
            }
            catch (Exception)
            {
                return null;
            }
        }

        internal static byte[] WriteZone(ZoneRule zone)
        {
            var structure = new PidLidTimeZoneStructStructure();
            structure.lBias = zone.Bias;
            structure.lStandardBias = zone.StandardBias;
            structure.lDaylightBias = zone.DaylightBias;
            structure.stStandardDate = zone.StandardDate;
            structure.stDaylightDate = zone.DaylightDate;
            using (var stream = new MemoryStream())
            {
                structure.Write(new BinaryWriter(stream));
                return stream.ToArray();
            }
        }

        /// <summary>The date and time in a year at which a transition happens (the nth weekday of a month).</summary>
        private static DateTime Transition(SystemTime rule, int year)
        {
            DateTime day;
            if (rule.Year != 0)
            {
                // an absolute date
                return new DateTime(rule.Year, rule.Month, Math.Min((int)rule.Day, DateTime.DaysInMonth(rule.Year, rule.Month)), rule.Hour, rule.Minute, 0);
            }

            var first = new DateTime(year, rule.Month, 1);
            int offset = ((int)rule.DayOfWeek - (int)first.DayOfWeek + 7) % 7;
            day = first.AddDays(offset + ((Math.Max((int)rule.Day, 1) - 1) * 7));
            while (day.Month != rule.Month)
            {
                day = day.AddDays(-7);
            }

            return day.AddHours(rule.Hour).AddMinutes(rule.Minute);
        }

        /// <summary>Whether a local wall-clock time is in daylight saving time.</summary>
        private static bool InDaylight(DateTime local, ZoneRule zone)
        {
            if (!zone.HasDaylight)
            {
                return false;
            }

            DateTime start = Transition(zone.DaylightDate, local.Year);
            DateTime end = Transition(zone.StandardDate, local.Year);
            return start < end ? (local >= start && local < end) : (local >= start || local < end);
        }

        internal static DateTime LocalToUtc(DateTime local, ZoneRule zone)
        {
            TimeSpan offset = InDaylight(local, zone) ? zone.DaylightOffset : zone.StandardOffset;
            return DateTime.SpecifyKind(local - offset, DateTimeKind.Utc);
        }

        internal static DateTime UtcToLocal(DateTime utc, ZoneRule zone)
        {
            DateTime local = utc + zone.StandardOffset;
            if (InDaylight(local, zone))
            {
                local = utc + zone.DaylightOffset;
            }

            return DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
        }

        /// <summary>
        ///     The name of the zone: the Windows zone that has the same offsets and transitions, else the offset.
        /// </summary>
        internal static string ZoneId(ZoneRule zone, int year, string hint = null)
        {
            if (zone.Id != null)
            {
                return zone.Id;
            }

            try
            {
                string firstMatch = null;
                foreach (TimeZoneInfo candidate in TimeZoneInfo.GetSystemTimeZones())
                {
                    ZoneRule other = FromTimeZoneInfo(candidate, new DateTime(year, 6, 1));
                    if (other != null && SameRule(zone, other))
                    {
                        // several zones share the rule: the one with the description that the appointment has
                        if (!string.IsNullOrEmpty(hint) && (string.Equals(candidate.DisplayName, hint, StringComparison.OrdinalIgnoreCase) || string.Equals(candidate.Id, hint, StringComparison.OrdinalIgnoreCase)))
                        {
                            return candidate.Id;
                        }

                        firstMatch = firstMatch ?? candidate.Id;
                    }
                }

                if (firstMatch != null)
                {
                    return firstMatch;
                }
            }
            catch (Exception)
            {
                // the list of the zones of the system is not available: the zone is named by its offset
            }

            TimeSpan standard = zone.StandardOffset;
            return "UTC" + (standard < TimeSpan.Zero ? "-" : "+") + Math.Abs(standard.Hours).ToString("00", CultureInfo.InvariantCulture)
                   + ":" + Math.Abs(standard.Minutes).ToString("00", CultureInfo.InvariantCulture)
                   + (zone.HasDaylight ? " (daylight saving time)" : string.Empty);
        }

        private static bool SameRule(ZoneRule a, ZoneRule b)
        {
            if (a.Bias + a.StandardBias != b.Bias + b.StandardBias || a.HasDaylight != b.HasDaylight)
            {
                return false;
            }

            if (!a.HasDaylight)
            {
                return true;
            }

            return a.DaylightBias - a.StandardBias == b.DaylightBias - b.StandardBias
                   && Same(a.DaylightDate, b.DaylightDate) && Same(a.StandardDate, b.StandardDate);
        }

        private static bool Same(SystemTime a, SystemTime b)
        {
            return a.Month == b.Month && a.Day == b.Day && a.DayOfWeek == b.DayOfWeek && a.Hour == b.Hour && a.Minute == b.Minute;
        }

        internal static ZoneRule FromTimeZoneInfo(TimeZoneInfo zone, DateTime date)
        {
            var result = new ZoneRule { Id = zone.Id };
            TimeSpan baseOffset = zone.BaseUtcOffset;
            result.Bias = (int)-baseOffset.TotalMinutes;

            TimeZoneInfo.AdjustmentRule rule = null;
            foreach (var candidate in zone.GetAdjustmentRules())
            {
                if (date >= candidate.DateStart && date <= candidate.DateEnd)
                {
                    rule = candidate;
                }
            }

            if (rule == null || rule.DaylightDelta == TimeSpan.Zero)
            {
                return result;
            }

            result.DaylightBias = (int)-rule.DaylightDelta.TotalMinutes;
            result.DaylightDate = new SystemTime(rule.DaylightTransitionStart);
            result.StandardDate = new SystemTime(rule.DaylightTransitionEnd);
            return result;
        }

        /// <summary>The rule of a zone as a <c>VTIMEZONE</c>.</summary>
        internal static VTimeZone ToVTimeZone(ZoneRule zone, string id)
        {
            var builder = new VTimeZoneBuilder().TimeZoneId(id);
            TimeSpan standard = zone.StandardOffset;
            if (!zone.HasDaylight)
            {
                builder.Component("STANDARD", c => c
                    .Start(new ICalDateTime(new DateTime(1970, 1, 1, 0, 0, 0), false, false, null))
                    .OffsetFrom(new UtcOffset(standard))
                    .OffsetTo(new UtcOffset(standard)));
                return builder.Build();
            }

            TimeSpan daylight = zone.DaylightOffset;
            builder.Component("STANDARD", c => c
                .Start(new ICalDateTime(Transition(zone.StandardDate, 1970), false, false, null))
                .OffsetFrom(new UtcOffset(daylight))
                .OffsetTo(new UtcOffset(standard))
                .RecurrenceRule(RecurrenceRule.Parse(TransitionRule(zone.StandardDate))));
            builder.Component("DAYLIGHT", c => c
                .Start(new ICalDateTime(Transition(zone.DaylightDate, 1970), false, false, null))
                .OffsetFrom(new UtcOffset(standard))
                .OffsetTo(new UtcOffset(daylight))
                .RecurrenceRule(RecurrenceRule.Parse(TransitionRule(zone.DaylightDate))));
            return builder.Build();
        }

        private static string TransitionRule(SystemTime rule)
        {
            int week = rule.Day >= 5 ? -1 : rule.Day;
            return "FREQ=YEARLY;BYMONTH=" + rule.Month.ToString(CultureInfo.InvariantCulture) + ";BYDAY="
                   + week.ToString(CultureInfo.InvariantCulture) + DayCode((DayOfWeek)rule.DayOfWeek);
        }

        /// <summary>The zone rule of a <c>VTIMEZONE</c>, for a year.</summary>
        internal static ZoneRule FromVTimeZone(VTimeZone zone, int year)
        {
            TimeZoneComponent standard = null;
            TimeZoneComponent daylight = null;
            foreach (var component in zone.Components)
            {
                if (component.Start.Value.Year > year)
                {
                    continue;
                }

                bool isDaylight = string.Equals(component.Type, "DAYLIGHT", StringComparison.OrdinalIgnoreCase);
                if (isDaylight)
                {
                    if (daylight == null || component.Start.Value > daylight.Start.Value)
                    {
                        daylight = component;
                    }
                }
                else if (standard == null || component.Start.Value > standard.Start.Value)
                {
                    standard = component;
                }
            }

            if (standard == null)
            {
                standard = zone.Components.FirstOrDefault(c => !string.Equals(c.Type, "DAYLIGHT", StringComparison.OrdinalIgnoreCase));
            }

            if (standard == null)
            {
                return null;
            }

            var result = new ZoneRule { Id = zone.TimeZoneId };
            result.Bias = (int)-standard.OffsetTo.Offset.TotalMinutes;
            if (daylight == null || standard.RecurrenceRule == null || daylight.RecurrenceRule == null)
            {
                return result;
            }

            result.DaylightBias = (int)-(daylight.OffsetTo.Offset - standard.OffsetTo.Offset).TotalMinutes;
            result.DaylightDate = ToSystemTime(daylight);
            result.StandardDate = ToSystemTime(standard);
            if (result.DaylightDate.Month == 0 || result.StandardDate.Month == 0)
            {
                result.DaylightDate = default(SystemTime);
                result.StandardDate = default(SystemTime);
                result.DaylightBias = 0;
            }

            return result;
        }

        private static SystemTime ToSystemTime(TimeZoneComponent component)
        {
            var rule = component.RecurrenceRule;
            if (rule == null || rule.ByMonths.Count != 1 || rule.ByDays.Count != 1 || rule.ByDays[0].Ordinal == null)
            {
                return default(SystemTime);
            }

            int week = rule.ByDays[0].Ordinal.Value;
            DateTime start = component.Start.Value;
            var result = default(SystemTime);
            result.Month = (ushort)rule.ByMonths[0];
            result.DayOfWeek = (ushort)rule.ByDays[0].Day;
            result.Day = (ushort)(week < 0 ? 5 : week);
            result.Hour = (ushort)start.Hour;
            result.Minute = (ushort)start.Minute;
            return result;
        }

        // ------------------------------------------------------------------------------------------ expansion

        private static DateTime DateOf(uint minutesSince1601)
        {
            return Epoch.AddMinutes(minutesSince1601);
        }

        private static uint MinutesOf(DateTime dateTime)
        {
            return (uint)(dateTime - Epoch).TotalMinutes;
        }

        private static int MonthIndex(DateTime date)
        {
            return ((date.Year - 1601) * 12) + date.Month - 1;
        }

        /// <summary>
        ///     The dates (local, at midnight) of the occurrences of a pattern, in the order of the dates, with the end of
        ///     the pattern applied and without the deleted instances. At most <paramref name="max"/> dates are returned.
        /// </summary>
        internal static List<DateTime> Occurrences(RecurrencePatternStructure p, int max)
        {
            var result = new List<DateTime>();
            DateTime start = DateOf(p.StartDate).Date;
            DateTime last = p.EndType == EndByDate ? DateOf(p.EndDate).Date : DateTime.MaxValue;
            long count = p.EndType == EndAfterCount ? p.OccurrenceCount : long.MaxValue;
            long period = Math.Max(1, p.Period);

            IEnumerable<DateTime> candidates;
            switch (p.PatternType)
            {
                case RecurrencePatternStructure.Pattern.Day:
                    candidates = DailyDates(start, p, period);
                    break;
                case RecurrencePatternStructure.Pattern.Week:
                    candidates = WeeklyDates(start, p, period);
                    break;
                default:
                    candidates = MonthlyDates(start, p, period);
                    break;
            }

            foreach (DateTime date in candidates)
            {
                if (date > last || result.Count >= count || result.Count >= max)
                {
                    break;
                }

                result.Add(date);
            }

            return result;
        }

        private static IEnumerable<DateTime> DailyDates(DateTime start, RecurrencePatternStructure p, long periodMinutes)
        {
            long step = Math.Max(1, periodMinutes / 1440);
            DateTime date = start;
            for (int guard = 0; guard < step && MinutesOf(date) % periodMinutes != p.FirstDateTime; guard++)
            {
                date = date.AddDays(1);
            }

            while (date.Year < 4500)
            {
                yield return date;
                date = date.AddDays(step);
            }
        }

        private static IEnumerable<DateTime> WeeklyDates(DateTime start, RecurrencePatternStructure p, long weeks)
        {
            uint mask = p.PatternTypeSpecific != null && p.PatternTypeSpecific.Length >= 4 ? BitConverter.ToUInt32(p.PatternTypeSpecific, 0) : 0;
            int firstDow = (int)(p.FirstDOW % 7);
            long span = weeks * 10080;
            for (DateTime date = start; date.Year < 4500; date = date.AddDays(1))
            {
                if ((mask & (1u << (int)date.DayOfWeek)) == 0)
                {
                    continue;
                }

                DateTime weekStart = date.AddDays(-(((int)date.DayOfWeek - firstDow + 7) % 7));
                if (MinutesOf(weekStart) % span == p.FirstDateTime)
                {
                    yield return date;
                }
            }
        }

        private static IEnumerable<DateTime> MonthlyDates(DateTime start, RecurrencePatternStructure p, long months)
        {
            uint first = p.PatternTypeSpecific != null && p.PatternTypeSpecific.Length >= 4 ? BitConverter.ToUInt32(p.PatternTypeSpecific, 0) : 0;
            uint nth = p.PatternTypeSpecific != null && p.PatternTypeSpecific.Length >= 8 ? BitConverter.ToUInt32(p.PatternTypeSpecific, 4) : 0;
            for (DateTime month = new DateTime(start.Year, start.Month, 1); month.Year < 4500; month = month.AddMonths(1))
            {
                if (MonthIndex(month) % months != p.FirstDateTime)
                {
                    continue;
                }

                int days = DateTime.DaysInMonth(month.Year, month.Month);
                DateTime date;
                switch (p.PatternType)
                {
                    case RecurrencePatternStructure.Pattern.MonthEnd:
                    case RecurrencePatternStructure.Pattern.HjMonthEnd:
                        date = month.AddDays(days - 1);
                        break;
                    case RecurrencePatternStructure.Pattern.MonthNth:
                    case RecurrencePatternStructure.Pattern.HjMonthNth:
                        var matching = new List<DateTime>();
                        for (int day = 0; day < days; day++)
                        {
                            DateTime candidate = month.AddDays(day);
                            if ((first & (1u << (int)candidate.DayOfWeek)) != 0)
                            {
                                matching.Add(candidate);
                            }
                        }

                        if (matching.Count == 0)
                        {
                            continue;
                        }

                        int index = nth >= 5 ? matching.Count - 1 : (int)nth - 1;
                        if (index < 0 || index >= matching.Count)
                        {
                            continue;
                        }

                        date = matching[index];
                        break;
                    default:
                        // a day that the month does not have is the last day of the month
                        date = month.AddDays(Math.Min((int)first, days) - 1);
                        break;
                }

                if (date >= start)
                {
                    yield return date;
                }
            }
        }

        // ------------------------------------------------------------------------------------------ MAPI to iCalendar

        /// <summary>A changed instance of a series.</summary>
        internal sealed class OverrideInstance
        {
            internal ICalDateTime RecurrenceId;

            internal ICalDateTime Start;

            internal ICalDateTime End;

            internal string Subject;

            internal string Location;
        }

        /// <summary>The recurrence of an appointment in the terms of iCalendar.</summary>
        internal sealed class RecurrenceExport
        {
            internal ICalDateTime Start;

            internal ICalDateTime End;

            internal RecurrenceRule Rule;

            internal List<ICalDateTime> ExceptionDates = new List<ICalDateTime>();

            internal List<OverrideInstance> Overrides = new List<OverrideInstance>();

            /// <summary>The definition of the zone, null when the times are UTC.</summary>
            internal VTimeZone Zone;
        }

        /// <summary>
        ///     Reads the recurrence of an appointment; null when the appointment does not recur or the data cannot be read.
        /// </summary>
        internal static RecurrenceExport Export(byte[] recurrenceData, byte[] timeZoneData, string zoneDescription = null)
        {
            if (recurrenceData == null || recurrenceData.Length == 0)
            {
                return null;
            }

            AppointmentRecurrencePattern blob;
            try
            {
                blob = new AppointmentRecurrencePattern(recurrenceData);
            }
            catch (Exception)
            {
                return null;
            }

            RecurrencePatternStructure p = blob.RecurrencePattern;
            List<DateTime> dates = Occurrences(p, 1);
            if (dates.Count == 0)
            {
                return null;
            }

            ZoneRule zone = ReadZone(timeZoneData) ?? UtcZone();
            bool utc = !zone.HasDaylight && zone.Bias + zone.StandardBias == 0;
            string rule = BuildRule(p, blob, zone, utc, out List<DateTime> lastDates);
            if (rule == null)
            {
                return null;
            }

            var export = new RecurrenceExport();
            DateTime startLocal = dates[0].AddMinutes(blob.StartTimeOffset);
            DateTime endLocal = dates[0].AddMinutes(blob.EndTimeOffset);
            string zoneId = utc ? null : ZoneId(zone, startLocal.Year, zoneDescription);
            Func<DateTime, ICalDateTime> at = local => utc
                ? new ICalDateTime(local, true, false, null)
                : new ICalDateTime(local, false, false, zoneId);

            export.Start = at(startLocal);
            export.End = at(endLocal);
            if (!utc)
            {
                export.Zone = ToVTimeZone(zone, zoneId);
            }

            export.Rule = RecurrenceRule.Parse(rule);
            if (p.EndType == EndByDate && lastDates.Count > 0)
            {
                DateTime lastStart = lastDates[lastDates.Count - 1].AddMinutes(blob.StartTimeOffset);
                export.Rule = RecurrenceRule.Parse(rule + ";UNTIL=" + FormatUtc(utc ? lastStart : LocalToUtc(lastStart, zone)));
            }

            var overriddenOriginals = new HashSet<DateTime>();
            for (int i = 0; i < blob.ExceptionInfo.Count; i++)
            {
                ExceptionInfo info = blob.ExceptionInfo[i];
                DateTime original = DateOf(info.OriginalStartDate);
                overriddenOriginals.Add(original.Date);
                var instance = new OverrideInstance
                {
                    RecurrenceId = at(original),
                    Start = at(DateOf(info.StartDateTime)),
                    End = at(DateOf(info.EndDateTime)),
                };
                if ((info.OverrideFlags & OverrideFlags.ARO_SUBJECT) != 0)
                {
                    instance.Subject = info.Subject;
                }

                if ((info.OverrideFlags & OverrideFlags.ARO_LOCATION) != 0)
                {
                    instance.Location = info.Location;
                }

                export.Overrides.Add(instance);
            }

            // the deleted instances; a changed instance is replaced by its override
            foreach (uint deleted in p.DeletedInstanceDates)
            {
                DateTime date = DateOf(deleted).Date;
                if (!overriddenOriginals.Contains(date))
                {
                    export.ExceptionDates.Add(at(date.AddMinutes(blob.StartTimeOffset)));
                }
            }

            return export;
        }

        private static string FormatUtc(DateTime utc)
        {
            return utc.ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);
        }

        private static string BuildRule(RecurrencePatternStructure p, AppointmentRecurrencePattern blob, ZoneRule zone, bool utc, out List<DateTime> lastDates)
        {
            lastDates = new List<DateTime>();
            var sb = new StringBuilder();
            long period = Math.Max(1, p.Period);
            uint first = p.PatternTypeSpecific != null && p.PatternTypeSpecific.Length >= 4 ? BitConverter.ToUInt32(p.PatternTypeSpecific, 0) : 0;
            uint nth = p.PatternTypeSpecific != null && p.PatternTypeSpecific.Length >= 8 ? BitConverter.ToUInt32(p.PatternTypeSpecific, 4) : 0;

            switch (p.PatternType)
            {
                case RecurrencePatternStructure.Pattern.Day:
                    sb.Append("FREQ=DAILY");
                    AppendInterval(sb, period / 1440);
                    break;
                case RecurrencePatternStructure.Pattern.Week:
                    sb.Append("FREQ=WEEKLY");
                    AppendInterval(sb, period);
                    sb.Append(";BYDAY=").Append(DayList(first));
                    if (period > 1 && p.FirstDOW % 7 != 1)
                    {
                        sb.Append(";WKST=").Append(DayCode((DayOfWeek)(p.FirstDOW % 7)));
                    }

                    break;
                case RecurrencePatternStructure.Pattern.Month:
                case RecurrencePatternStructure.Pattern.MonthEnd:
                case RecurrencePatternStructure.Pattern.MonthNth:
                    bool yearly = p.RecurFrequency == RecurrencePatternStructure.Frequency.Yearly;
                    if (yearly)
                    {
                        sb.Append("FREQ=YEARLY");
                        AppendInterval(sb, period / 12);
                        sb.Append(";BYMONTH=").Append(((int)(p.FirstDateTime % 12) + 1).ToString(CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        sb.Append("FREQ=MONTHLY");
                        AppendInterval(sb, period);
                    }

                    if (p.PatternType == RecurrencePatternStructure.Pattern.MonthNth)
                    {
                        sb.Append(";BYDAY=").Append(DayList(first));
                        sb.Append(";BYSETPOS=").Append((nth >= 5 ? -1 : (int)nth).ToString(CultureInfo.InvariantCulture));
                    }
                    else if (p.PatternType == RecurrencePatternStructure.Pattern.MonthEnd || first >= 31)
                    {
                        sb.Append(";BYMONTHDAY=-1");
                    }
                    else
                    {
                        sb.Append(";BYMONTHDAY=").Append(first.ToString(CultureInfo.InvariantCulture));
                    }

                    break;
                default:
                    return null;
            }

            if (p.EndType == EndAfterCount)
            {
                sb.Append(";COUNT=").Append(p.OccurrenceCount.ToString(CultureInfo.InvariantCulture));
            }
            else if (p.EndType == EndByDate)
            {
                lastDates = Occurrences(p, 100000);
            }

            return sb.ToString();
        }

        private static void AppendInterval(StringBuilder sb, long interval)
        {
            if (interval > 1)
            {
                sb.Append(";INTERVAL=").Append(interval.ToString(CultureInfo.InvariantCulture));
            }
        }

        private static string DayList(uint mask)
        {
            var days = new List<string>();
            for (int day = 0; day < 7; day++)
            {
                if ((mask & (1u << day)) != 0)
                {
                    days.Add(DayCode((DayOfWeek)day));
                }
            }

            return string.Join(",", days);
        }

        private static string DayCode(DayOfWeek day)
        {
            return new[] { "SU", "MO", "TU", "WE", "TH", "FR", "SA" }[(int)day];
        }

        // ------------------------------------------------------------------------------------------ iCalendar to MAPI

        /// <summary>What an appointment needs to recur.</summary>
        internal sealed class RecurrenceImport
        {
            internal byte[] Recurrence;

            internal byte[] TimeZone;

            internal string TimeZoneDescription;

            internal int RecurrenceType;

            internal string Description;

            internal DateTime FirstStartUtc;

            internal DateTime FirstEndUtc;

            internal DateTime ClipStartUtc;

            internal DateTime ClipEndUtc;
        }

        /// <summary>
        ///     Builds the recurrence data of an event. Null, with the reason in <paramref name="problem"/>, when the rule
        ///     cannot be held by the recurrence of an appointment.
        /// </summary>
        /// <param name="ev">The event with the recurrence rule.</param>
        /// <param name="zone">The zone of the series (null: UTC).</param>
        /// <param name="excluded">The instances that do not take place (EXDATE and the instances that were replaced).</param>
        /// <param name="problem">The reason, when the rule cannot be converted.</param>
        internal static RecurrenceImport Import(CalendarEvent ev, ZoneRule zone, IEnumerable<ICalDateTime> excluded, out string problem)
        {
            problem = null;
            RecurrenceRule rule = ev.RecurrenceRule;
            if (rule == null || ev.Start == null)
            {
                problem = "the event has no recurrence rule or no start";
                return null;
            }

            if (rule.ByHours.Count > 0 || rule.ByMinutes.Count > 0 || rule.BySeconds.Count > 0 || rule.ByWeekNumbers.Count > 0
                || rule.ByYearDays.Count > 0 || rule.BySetPositions.Count > 1 || rule.ByMonthDays.Count > 1 || rule.ByMonths.Count > 1)
            {
                problem = "the rule '" + rule + "' cannot be held by the recurrence of an appointment";
                return null;
            }

            bool zoneIsUtc = zone == null;
            if (zoneIsUtc)
            {
                zone = UtcZone();
            }

            // the wall-clock time of the series is the time of DTSTART
            DateTime startLocal = ev.Start.IsDateOnly ? ev.Start.Value.Date : ev.Start.Value;

            TimeSpan duration = TimeSpan.Zero;
            if (ev.End != null)
            {
                DateTime endLocal = ev.End.IsUtc && !ev.Start.IsUtc ? UtcToLocal(ev.End.Value, zone) : ev.End.Value;
                duration = endLocal - startLocal;
            }
            else if (ev.Duration != null)
            {
                duration = ev.Duration.Value;
            }
            else if (ev.Start.IsDateOnly)
            {
                duration = TimeSpan.FromDays(1);
            }

            if (duration < TimeSpan.Zero)
            {
                duration = TimeSpan.Zero;
            }

            var p = new RecurrencePatternStructure();
            p.ReaderVersion = 0x3004;
            p.WriterVersion = 0x3004;
            p.CalendarType = RecurrencePatternStructure.Calendar.Default;
            p.SlidingFlag = 0;
            // the week starts on Monday unless the rule says otherwise (RFC 5545 3.3.10)
            p.FirstDOW = HasExplicitWeekStart(rule) ? (uint)(int)rule.WeekStart : 1u;

            DateTime startDate = startLocal.Date;
            int interval = Math.Max(1, rule.Interval);
            var days = rule.ByDays;

            switch (rule.Frequency)
            {
                case RecurrenceFrequency.Daily:
                    if (days.Count > 0)
                    {
                        // every weekday: a daily pattern that is made of the days of one week
                        if (days.Any(d => d.Ordinal != null) || interval != 1)
                        {
                            problem = "the rule '" + rule + "' cannot be held by the recurrence of an appointment";
                            return null;
                        }

                        p.RecurFrequency = RecurrencePatternStructure.Frequency.Daily;
                        p.PatternType = RecurrencePatternStructure.Pattern.Week;
                        p.Period = 1;
                        p.PatternTypeSpecific = BitConverter.GetBytes(DayMask(days));
                        p.FirstDateTime = WeekAlignment(startDate, (int)p.FirstDOW, 1);
                    }
                    else
                    {
                        p.RecurFrequency = RecurrencePatternStructure.Frequency.Daily;
                        p.PatternType = RecurrencePatternStructure.Pattern.Day;
                        p.Period = (uint)(interval * 1440);
                        p.FirstDateTime = MinutesOf(startDate) % p.Period;
                    }

                    break;
                case RecurrenceFrequency.Weekly:
                    if (days.Any(d => d.Ordinal != null))
                    {
                        problem = "the rule '" + rule + "' cannot be held by the recurrence of an appointment";
                        return null;
                    }

                    p.RecurFrequency = RecurrencePatternStructure.Frequency.Weekly;
                    p.PatternType = RecurrencePatternStructure.Pattern.Week;
                    p.Period = (uint)interval;
                    p.PatternTypeSpecific = BitConverter.GetBytes(days.Count == 0 ? 1u << (int)startDate.DayOfWeek : DayMask(days));
                    p.FirstDateTime = WeekAlignment(startDate, (int)p.FirstDOW, interval);
                    break;
                case RecurrenceFrequency.Monthly:
                case RecurrenceFrequency.Yearly:
                    bool yearly = rule.Frequency == RecurrenceFrequency.Yearly;
                    if (!yearly && rule.ByMonths.Count > 0)
                    {
                        problem = "the rule '" + rule + "' cannot be held by the recurrence of an appointment";
                        return null;
                    }

                    p.RecurFrequency = yearly ? RecurrencePatternStructure.Frequency.Yearly : RecurrencePatternStructure.Frequency.Monthly;
                    p.Period = (uint)(yearly ? interval * 12 : interval);
                    int month = yearly && rule.ByMonths.Count == 1 ? rule.ByMonths[0] : startDate.Month;
                    if (!BuildMonthly(p, rule, startDate, month, yearly, out problem))
                    {
                        return null;
                    }

                    // the first month of the series is the month of the first occurrence
                    break;
                default:
                    problem = "the frequency of the rule '" + rule + "' cannot be held by the recurrence of an appointment";
                    return null;
            }

            p.StartDate = MinutesOf(startDate);
            p.EndType = rule.Count.HasValue ? EndAfterCount : (rule.Until != null ? EndByDate : EndNever);
            p.OccurrenceCount = (uint)(rule.Count ?? 10);
            p.EndDate = NeverEndDate;
            if (rule.Until != null)
            {
                DateTime untilLocal = rule.Until.IsUtc && !zoneIsUtc ? UtcToLocal(rule.Until.Value, zone) : rule.Until.Value;
                p.EndDate = MinutesOf(untilLocal.Date);
            }

            // the first date that the pattern gives, and the last one for the end of the series
            p.DeletedInstanceDates = new List<uint>();
            p.ModifiedInstanceDates = new List<uint>();
            var preview = Occurrences(p, p.EndType == EndNever ? 1 : (rule.Count ?? 100000));
            if (preview.Count == 0)
            {
                problem = "the rule '" + rule + "' gives no occurrence";
                return null;
            }

            DateTime firstDate = preview[0];
            if (firstDate != startDate)
            {
                // DTSTART is not an instance of the rule: the series starts at the first instance
                p.StartDate = MinutesOf(firstDate);
            }

            if (p.EndType != EndNever)
            {
                p.EndDate = MinutesOf(preview[preview.Count - 1]);
            }

            if (p.EndType == EndByDate)
            {
                p.OccurrenceCount = (uint)preview.Count;
            }

            var deleted = new SortedSet<uint>();
            if (excluded != null)
            {
                foreach (ICalDateTime date in excluded)
                {
                    DateTime local = date.IsUtc && !zoneIsUtc ? UtcToLocal(date.Value, zone) : date.Value;
                    deleted.Add(MinutesOf(local.Date));
                }
            }

            p.DeletedInstanceDates = deleted.ToList();
            p.DeletedInstanceCount = (uint)p.DeletedInstanceDates.Count;
            p.ModifiedInstanceCount = 0;

            var blob = new AppointmentRecurrencePattern();
            blob.RecurrencePattern = p;
            blob.ReaderVersion2 = 0x3006;
            blob.WriterVersion2 = 0x3009;
            blob.StartTimeOffset = (uint)(startLocal - startLocal.Date).TotalMinutes;
            blob.EndTimeOffset = blob.StartTimeOffset + (uint)duration.TotalMinutes;
            blob.ExceptionCount = 0;
            blob.ReservedBlock1 = new byte[0];
            blob.ReservedBlock2 = new byte[0];

            DateTime firstStart = DateOf(p.StartDate).AddMinutes(blob.StartTimeOffset);
            var result = new RecurrenceImport();
            result.Recurrence = blob.ToByteArray();
            result.TimeZone = zoneIsUtc ? WriteZone(UtcZone()) : WriteZone(zone);
            result.TimeZoneDescription = zoneIsUtc ? "UTC" : zone.Id;
            result.RecurrenceType = rule.Frequency == RecurrenceFrequency.Daily ? 1 : (rule.Frequency == RecurrenceFrequency.Weekly ? 2 : (rule.Frequency == RecurrenceFrequency.Monthly ? 3 : 4));
            result.FirstStartUtc = LocalToUtc(firstStart, zone);
            result.FirstEndUtc = result.FirstStartUtc + duration;
            result.ClipStartUtc = LocalToUtc(DateOf(p.StartDate), zone);
            result.ClipEndUtc = LocalToUtc(DateOf(p.EndDate), zone);
            result.Description = Describe(rule);
            return result;
        }

        private static bool HasExplicitWeekStart(RecurrenceRule rule)
        {
            return rule.ToString().IndexOf("WKST=", StringComparison.Ordinal) >= 0;
        }

        private static uint WeekAlignment(DateTime startDate, int firstDow, int weeks)
        {
            DateTime weekStart = startDate.AddDays(-(((int)startDate.DayOfWeek - firstDow + 7) % 7));
            return MinutesOf(weekStart) % (uint)(10080 * weeks);
        }

        private static uint DayMask(IReadOnlyList<WeekDay> days)
        {
            uint mask = 0;
            foreach (var day in days)
            {
                mask |= 1u << (int)day.Day;
            }

            return mask;
        }

        private static bool BuildMonthly(RecurrencePatternStructure p, RecurrenceRule rule, DateTime startDate, int month, bool yearly, out string problem)
        {
            problem = null;
            var days = rule.ByDays;
            int setPosition = rule.BySetPositions.Count == 1 ? rule.BySetPositions[0] : 0;

            // the month index of the first month of the series, modulo the period
            var firstMonth = new DateTime(startDate.Year, yearly ? month : startDate.Month, 1);
            if (yearly && firstMonth < new DateTime(startDate.Year, startDate.Month, 1))
            {
                firstMonth = firstMonth.AddYears(1);
            }

            p.FirstDateTime = (uint)(MonthIndex(firstMonth) % (int)p.Period);

            if (days.Count > 0)
            {
                uint mask = DayMask(days);
                int nth;
                if (setPosition != 0)
                {
                    nth = setPosition;
                }
                else if (days.Count == 1 && days[0].Ordinal != null)
                {
                    nth = days[0].Ordinal.Value;
                }
                else if (days.All(d => d.Ordinal == null) && rule.ByMonthDays.Count == 0)
                {
                    problem = "the rule '" + rule + "' cannot be held by the recurrence of an appointment";
                    return false;
                }
                else
                {
                    problem = "the rule '" + rule + "' cannot be held by the recurrence of an appointment";
                    return false;
                }

                if (nth == -1)
                {
                    nth = 5;
                }

                if (nth < 1 || nth > 5)
                {
                    problem = "the rule '" + rule + "' cannot be held by the recurrence of an appointment";
                    return false;
                }

                p.PatternType = RecurrencePatternStructure.Pattern.MonthNth;
                var specific = new byte[8];
                Array.Copy(BitConverter.GetBytes(mask), 0, specific, 0, 4);
                Array.Copy(BitConverter.GetBytes((uint)nth), 0, specific, 4, 4);
                p.PatternTypeSpecific = specific;
                return true;
            }

            int dayOfMonth = rule.ByMonthDays.Count == 1 ? rule.ByMonthDays[0] : startDate.Day;
            if (dayOfMonth == -1)
            {
                var specific = new byte[8];
                Array.Copy(BitConverter.GetBytes(0x7Fu), 0, specific, 0, 4);
                Array.Copy(BitConverter.GetBytes(5u), 0, specific, 4, 4);
                p.PatternType = RecurrencePatternStructure.Pattern.MonthNth;
                p.PatternTypeSpecific = specific;
                return true;
            }

            if (dayOfMonth < 1 || dayOfMonth > 31)
            {
                problem = "the rule '" + rule + "' cannot be held by the recurrence of an appointment";
                return false;
            }

            p.PatternType = RecurrencePatternStructure.Pattern.Month;
            p.PatternTypeSpecific = BitConverter.GetBytes((uint)dayOfMonth);
            return true;
        }

        private static string Describe(RecurrenceRule rule)
        {
            return "Occurs " + rule.Frequency.ToString().ToLowerInvariant() + (rule.Interval > 1 ? " every " + rule.Interval + " intervals" : string.Empty);
        }
    }
}
