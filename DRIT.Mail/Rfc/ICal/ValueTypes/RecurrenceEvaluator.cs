namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    ///     Evaluates a <see cref="RecurrenceRule"/> (RFC 5545 §3.3.10) to generate occurrence
    ///     date-times. Given a rule and a start date-time (DTSTART), the evaluator produces the
    ///     ordered set of date-times that satisfy the rule, bounded by <c>COUNT</c>, <c>UNTIL</c>,
    ///     or an explicit range.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     For each interval period (determined by <c>FREQ</c> and <c>INTERVAL</c>) the days (or, for the
    ///     frequencies below <c>DAILY</c>, the times) of the period are taken that satisfy the <c>BY*</c>
    ///     parts: <c>BYMONTH</c>, <c>BYWEEKNO</c>, <c>BYYEARDAY</c>, <c>BYMONTHDAY</c> and <c>BYDAY</c> select
    ///     days of the period (they expand or limit it, as the table of RFC 5545 §3.3.10 says: for example a
    ///     <c>BYMONTHDAY</c> in a <c>YEARLY</c> rule without <c>BYMONTH</c> is a day of every month of the year),
    ///     <c>BYHOUR</c>, <c>BYMINUTE</c> and <c>BYSECOND</c> give the times of a day. A <c>BYDAY</c> with an
    ///     ordinal is the nth such weekday of the month (<c>MONTHLY</c>, and <c>YEARLY</c> with <c>BYMONTH</c>) or
    ///     of the year (<c>YEARLY</c> without <c>BYMONTH</c>). The parts that a rule does not have default to the
    ///     values of DTSTART (the day of the month for <c>MONTHLY</c>, the month and day for <c>YEARLY</c>, the
    ///     weekday for <c>WEEKLY</c>, the time of day). <c>BYSETPOS</c> then selects positions of the candidates
    ///     of the period. The result is filtered by <c>UNTIL</c> and limited by <c>COUNT</c>.
    ///     </para>
    ///     <para>
    ///     The first occurrence is always DTSTART itself, provided it falls within the bounds (RFC 5545 §3.8.2.4:
    ///     DTSTART defines the first instance of the set), also when DTSTART is not an instance of the rule; it
    ///     counts for <c>COUNT</c>.
    ///     </para>
    /// </remarks>
    public static class RecurrenceEvaluator
    {
        /// <summary>
        ///     The default maximum number of occurrences generated when neither <c>COUNT</c>,
        ///     <c>UNTIL</c>, nor an explicit range bound the result. This guards against
        ///     unbounded recurrence rules (e.g. <c>FREQ=DAILY</c> with no end).
        /// </summary>
        public const int DefaultMaxOccurrences = 1000;

        /// <summary>The periods that are looked at for one rule at most (a rule that has no instance ends here).</summary>
        private const int MaxPeriods = 1500000;

        /// <summary>The years after DTSTART in which instances are looked for (the Gregorian calendar repeats every 400 years).</summary>
        private const int HorizonYears = 400;

        /// <summary>
        ///     Evaluates the specified recurrence rule starting from <paramref name="start"/>,
        ///     returning all occurrences. The result is bounded by <c>COUNT</c> or <c>UNTIL</c>
        ///     if present in the rule; otherwise it is bounded by
        ///     <see cref="DefaultMaxOccurrences"/>.
        /// </summary>
        /// <param name="rule">The recurrence rule to evaluate. Must not be null.</param>
        /// <param name="start">The start date-time (DTSTART). Must not be null.</param>
        /// <returns>An ordered list of occurrence date-times, starting with <paramref name="start"/>.</returns>
        public static IReadOnlyList<ICalDateTime> Evaluate(RecurrenceRule rule, ICalDateTime start)
        {
            return Evaluate(rule, start, null, null, DefaultMaxOccurrences);
        }

        /// <summary>
        ///     Evaluates the specified recurrence rule starting from <paramref name="start"/>,
        ///     returning the occurrences that are within an optional range.
        /// </summary>
        /// <param name="rule">The recurrence rule to evaluate. Must not be null.</param>
        /// <param name="start">The start date-time (DTSTART). Must not be null.</param>
        /// <param name="rangeStart">
        ///     The inclusive lower bound of the range, or null for no lower bound. Occurrences
        ///     before this bound are still counted toward <c>COUNT</c> but are not returned.
        /// </param>
        /// <param name="rangeEnd">The inclusive upper bound of the range, or null for no upper bound.</param>
        /// <param name="maxOccurrences">
        ///     The maximum number of occurrences that are returned. A value that is not positive means
        ///     <see cref="DefaultMaxOccurrences"/>.
        /// </param>
        /// <returns>An ordered list of occurrence date-times.</returns>
        public static IReadOnlyList<ICalDateTime> Evaluate(
            RecurrenceRule rule,
            ICalDateTime start,
            ICalDateTime? rangeStart,
            ICalDateTime? rangeEnd,
            int maxOccurrences)
        {
            if (rule == null)
            {
                throw new ArgumentNullException(nameof(rule));
            }

            if (start == null)
            {
                throw new ArgumentNullException(nameof(start));
            }

            if (maxOccurrences <= 0)
            {
                maxOccurrences = DefaultMaxOccurrences;
            }

            var context = new EvaluationContext(rule, start, rangeStart, rangeEnd, maxOccurrences);
            return context.Run();
        }

        private sealed class EvaluationContext
        {
            private readonly RecurrenceRule rule;
            private readonly ICalDateTime start;
            private readonly ICalDateTime? rangeStart;
            private readonly ICalDateTime? rangeEnd;
            private readonly int maxOccurrences;
            private readonly List<ICalDateTime> results;
            private readonly HashSet<DateTime> seen;
            private readonly DateTimeKind kind;
            private readonly bool subDaily;

            // the parts of the rule with the defaults of DTSTART
            private readonly List<int> months;
            private readonly List<int> monthDays;
            private readonly List<int> yearDays;
            private readonly List<int> weekNumbers;
            private readonly HashSet<DayOfWeek> plainDays;
            private readonly List<KeyValuePair<DayOfWeek, int>> nthDays;
            private readonly bool nthInMonth;

            private int totalCount;

            internal EvaluationContext(
                RecurrenceRule rule,
                ICalDateTime start,
                ICalDateTime? rangeStart,
                ICalDateTime? rangeEnd,
                int maxOccurrences)
            {
                this.rule = rule;
                this.start = start;
                this.rangeStart = rangeStart;
                this.rangeEnd = rangeEnd;
                this.maxOccurrences = maxOccurrences;
                this.results = new List<ICalDateTime>();
                this.seen = new HashSet<DateTime>();
                this.totalCount = 0;
                this.kind = start.Value.Kind;
                this.subDaily = rule.Frequency < RecurrenceFrequency.Daily;

                this.months = new List<int>(rule.ByMonths);
                this.monthDays = new List<int>(rule.ByMonthDays);
                this.yearDays = new List<int>(rule.ByYearDays);
                this.weekNumbers = new List<int>(rule.ByWeekNumbers);
                this.plainDays = new HashSet<DayOfWeek>();
                this.nthDays = new List<KeyValuePair<DayOfWeek, int>>();

                // an ordinal means something for MONTHLY and YEARLY only
                bool ordinals = rule.Frequency == RecurrenceFrequency.Monthly || rule.Frequency == RecurrenceFrequency.Yearly;
                foreach (WeekDay day in rule.ByDays)
                {
                    if (day.Ordinal.HasValue && day.Ordinal.Value != 0 && ordinals)
                    {
                        this.nthDays.Add(new KeyValuePair<DayOfWeek, int>(day.Day, day.Ordinal.Value));
                    }
                    else
                    {
                        this.plainDays.Add(day.Day);
                    }
                }

                // the ordinal is counted in the month, or in the year when a YEARLY rule has no BYMONTH
                this.nthInMonth = rule.Frequency == RecurrenceFrequency.Monthly || this.months.Count > 0;

                // what the rule does not say comes from DTSTART (RFC 5545 §3.3.10)
                bool anyDay = this.weekNumbers.Count > 0 || this.yearDays.Count > 0 || this.monthDays.Count > 0 || rule.ByDays.Count > 0;
                if (!anyDay)
                {
                    DateTime s = start.Value;
                    switch (rule.Frequency)
                    {
                        case RecurrenceFrequency.Yearly:
                            if (this.months.Count == 0)
                            {
                                this.months.Add(s.Month);
                            }

                            this.monthDays.Add(s.Day);
                            break;
                        case RecurrenceFrequency.Monthly:
                            this.monthDays.Add(s.Day);
                            break;
                        case RecurrenceFrequency.Weekly:
                            this.plainDays.Add(s.DayOfWeek);
                            break;
                    }
                }
            }

            internal List<ICalDateTime> Run()
            {
                DateTime untilDate = this.ComputeUntilDate();

                // The first occurrence is always DTSTART itself, provided it is within bounds.
                this.TryAddOccurrence(this.start.Value);

                if (this.IsCountSatisfied() || this.results.Count >= this.maxOccurrences)
                {
                    return this.results;
                }

                this.GenerateOccurrences(untilDate);
                return this.results;
            }

            private DateTime ComputeUntilDate()
            {
                DateTime until = DateTime.MaxValue;
                if (this.rule.Until != null)
                {
                    until = this.rule.Until.Value;
                }

                if (this.rangeEnd != null && this.rangeEnd.Value < until)
                {
                    until = this.rangeEnd.Value;
                }

                return until;
            }

            private void GenerateOccurrences(DateTime untilDate)
            {
                DateTime periodStart = this.GetFirstPeriodStart();
                // a rule with an interval of n periods has a cycle that is n times longer
                int horizon = HorizonYears * Math.Max(1, this.rule.Interval);
                int lastYear = (int)Math.Min((long)this.start.Value.Year + horizon, 9990);

                for (int period = 0; period < MaxPeriods && periodStart.Year <= lastYear; period++)
                {
                    List<DateTime> candidates = this.ExpandPeriod(periodStart);
                    this.ApplySetPos(candidates);

                    foreach (DateTime candidate in candidates)
                    {
                        if (candidate > untilDate)
                        {
                            return;
                        }

                        if (candidate < this.start.Value)
                        {
                            continue;
                        }

                        this.TryAddOccurrence(candidate);

                        if (this.IsCountSatisfied() || this.results.Count >= this.maxOccurrences)
                        {
                            return;
                        }
                    }

                    if (periodStart > untilDate)
                    {
                        return;
                    }

                    DateTime next = this.AdvancePeriod(periodStart);
                    if (next <= periodStart)
                    {
                        return;
                    }

                    periodStart = next;
                }
            }

            private DateTime GetFirstPeriodStart()
            {
                // The first period is the period that contains DTSTART.
                DateTime s = this.start.Value;
                switch (this.rule.Frequency)
                {
                    case RecurrenceFrequency.Secondly:
                        return new DateTime(s.Year, s.Month, s.Day, s.Hour, s.Minute, s.Second, this.kind);
                    case RecurrenceFrequency.Minutely:
                        return new DateTime(s.Year, s.Month, s.Day, s.Hour, s.Minute, 0, this.kind);
                    case RecurrenceFrequency.Hourly:
                        return new DateTime(s.Year, s.Month, s.Day, s.Hour, 0, 0, this.kind);
                    case RecurrenceFrequency.Weekly:
                        return this.GetWeekStart(s);
                    case RecurrenceFrequency.Monthly:
                        return new DateTime(s.Year, s.Month, 1, 0, 0, 0, this.kind);
                    case RecurrenceFrequency.Yearly:
                        return new DateTime(s.Year, 1, 1, 0, 0, 0, this.kind);
                    default:
                        return new DateTime(s.Year, s.Month, s.Day, 0, 0, 0, this.kind);
                }
            }

            private DateTime GetWeekStart(DateTime date)
            {
                int offset = ((int)date.DayOfWeek - (int)this.rule.WeekStart + 7) % 7;
                return new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, this.kind).AddDays(-offset);
            }

            private DateTime AdvancePeriod(DateTime current)
            {
                int interval = this.rule.Interval < 1 ? 1 : this.rule.Interval;
                try
                {
                    switch (this.rule.Frequency)
                    {
                        case RecurrenceFrequency.Secondly:
                            return current.AddSeconds(interval);
                        case RecurrenceFrequency.Minutely:
                            return current.AddMinutes(interval);
                        case RecurrenceFrequency.Hourly:
                            return current.AddHours(interval);
                        case RecurrenceFrequency.Weekly:
                            return current.AddDays(7L * interval);
                        case RecurrenceFrequency.Monthly:
                            return current.AddMonths(interval);
                        case RecurrenceFrequency.Yearly:
                            return current.AddYears(interval);
                        default:
                            return current.AddDays(interval);
                    }
                }
                catch (ArgumentOutOfRangeException)
                {
                    return DateTime.MaxValue;
                }
            }

            // ------------------------------------------------------------------ the candidates of a period

            private List<DateTime> ExpandPeriod(DateTime periodStart)
            {
                if (this.subDaily)
                {
                    return this.ExpandSubDaily(periodStart);
                }

                var result = new List<DateTime>();
                DateTime first;
                int days;
                switch (this.rule.Frequency)
                {
                    case RecurrenceFrequency.Yearly:
                        first = periodStart;
                        days = DateTime.IsLeapYear(periodStart.Year) ? 366 : 365;
                        break;
                    case RecurrenceFrequency.Monthly:
                        first = periodStart;
                        days = DateTime.DaysInMonth(periodStart.Year, periodStart.Month);
                        break;
                    case RecurrenceFrequency.Weekly:
                        first = periodStart;
                        days = 7;
                        break;
                    default:
                        first = periodStart;
                        days = 1;
                        break;
                }

                List<int> hours = this.rule.ByHours.Count > 0 ? this.rule.ByHours.Distinct().OrderBy(x => x).ToList() : new List<int> { this.start.Value.Hour };
                List<int> minutes = this.rule.ByMinutes.Count > 0 ? this.rule.ByMinutes.Distinct().OrderBy(x => x).ToList() : new List<int> { this.start.Value.Minute };
                List<int> seconds = this.rule.BySeconds.Count > 0 ? this.rule.BySeconds.Distinct().OrderBy(x => x).ToList() : new List<int> { this.start.Value.Second };

                for (int i = 0; i < days; i++)
                {
                    DateTime day;
                    try
                    {
                        day = first.AddDays(i);
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        break;
                    }

                    if (!this.DayMatches(day, periodStart))
                    {
                        continue;
                    }

                    foreach (int hour in hours)
                    {
                        foreach (int minute in minutes)
                        {
                            foreach (int second in seconds)
                            {
                                if (hour < 24 && minute < 60 && second < 60)
                                {
                                    result.Add(new DateTime(day.Year, day.Month, day.Day, hour, minute, second, this.kind));
                                }
                            }
                        }
                    }
                }

                result.Sort();
                return result;
            }

            /// <summary>The frequencies below DAILY: the BY parts of the day and of the time limit the period, the smaller units expand it.</summary>
            private List<DateTime> ExpandSubDaily(DateTime periodStart)
            {
                var result = new List<DateTime>();
                if (!this.DayMatches(periodStart, periodStart))
                {
                    return result;
                }

                if (this.rule.ByHours.Count > 0 && !this.rule.ByHours.Contains(periodStart.Hour))
                {
                    return result;
                }

                switch (this.rule.Frequency)
                {
                    case RecurrenceFrequency.Hourly:
                        List<int> minutes = this.rule.ByMinutes.Count > 0 ? this.rule.ByMinutes.Distinct().OrderBy(x => x).ToList() : new List<int> { this.start.Value.Minute };
                        List<int> seconds = this.rule.BySeconds.Count > 0 ? this.rule.BySeconds.Distinct().OrderBy(x => x).ToList() : new List<int> { this.start.Value.Second };
                        foreach (int minute in minutes)
                        {
                            foreach (int second in seconds)
                            {
                                if (minute < 60 && second < 60)
                                {
                                    result.Add(new DateTime(periodStart.Year, periodStart.Month, periodStart.Day, periodStart.Hour, minute, second, this.kind));
                                }
                            }
                        }

                        break;
                    case RecurrenceFrequency.Minutely:
                        if (this.rule.ByMinutes.Count > 0 && !this.rule.ByMinutes.Contains(periodStart.Minute))
                        {
                            return result;
                        }

                        List<int> secondsOfMinute = this.rule.BySeconds.Count > 0 ? this.rule.BySeconds.Distinct().OrderBy(x => x).ToList() : new List<int> { this.start.Value.Second };
                        foreach (int second in secondsOfMinute)
                        {
                            if (second < 60)
                            {
                                result.Add(new DateTime(periodStart.Year, periodStart.Month, periodStart.Day, periodStart.Hour, periodStart.Minute, second, this.kind));
                            }
                        }

                        break;
                    default:
                        if (this.rule.ByMinutes.Count > 0 && !this.rule.ByMinutes.Contains(periodStart.Minute))
                        {
                            return result;
                        }

                        if (this.rule.BySeconds.Count > 0 && !this.rule.BySeconds.Contains(periodStart.Second))
                        {
                            return result;
                        }

                        result.Add(periodStart);
                        break;
                }

                result.Sort();
                return result;
            }

            /// <summary>Whether a day is one of the days that the BY parts select.</summary>
            private bool DayMatches(DateTime day, DateTime periodStart)
            {
                if (this.months.Count > 0 && !this.months.Contains(day.Month))
                {
                    return false;
                }

                if (this.weekNumbers.Count > 0 && !this.MatchesWeekNumber(day))
                {
                    return false;
                }

                if (this.yearDays.Count > 0 && !this.MatchesYearDay(day))
                {
                    return false;
                }

                if (this.monthDays.Count > 0 && !this.MatchesMonthDay(day))
                {
                    return false;
                }

                if (this.plainDays.Count > 0 || this.nthDays.Count > 0)
                {
                    bool weekday = this.plainDays.Contains(day.DayOfWeek);
                    if (!weekday && this.nthDays.Count > 0)
                    {
                        weekday = this.MatchesNthDay(day);
                    }

                    if (!weekday)
                    {
                        return false;
                    }
                }

                return true;
            }

            private bool MatchesMonthDay(DateTime day)
            {
                int daysInMonth = DateTime.DaysInMonth(day.Year, day.Month);
                foreach (int md in this.monthDays)
                {
                    if ((md > 0 && day.Day == md) || (md < 0 && day.Day == daysInMonth + md + 1))
                    {
                        return true;
                    }
                }

                return false;
            }

            private bool MatchesYearDay(DateTime day)
            {
                int daysInYear = DateTime.IsLeapYear(day.Year) ? 366 : 365;
                foreach (int yd in this.yearDays)
                {
                    if ((yd > 0 && day.DayOfYear == yd) || (yd < 0 && day.DayOfYear == daysInYear + yd + 1))
                    {
                        return true;
                    }
                }

                return false;
            }

            private bool MatchesNthDay(DateTime day)
            {
                // the position of the day among the days of its weekday in the month (or the year), from the start and from the end
                int position;
                int fromEnd;
                if (this.nthInMonth)
                {
                    position = ((day.Day - 1) / 7) + 1;
                    fromEnd = ((DateTime.DaysInMonth(day.Year, day.Month) - day.Day) / 7) + 1;
                }
                else
                {
                    int daysInYear = DateTime.IsLeapYear(day.Year) ? 366 : 365;
                    position = ((day.DayOfYear - 1) / 7) + 1;
                    fromEnd = ((daysInYear - day.DayOfYear) / 7) + 1;
                }

                foreach (KeyValuePair<DayOfWeek, int> nth in this.nthDays)
                {
                    if (nth.Key == day.DayOfWeek && ((nth.Value > 0 && nth.Value == position) || (nth.Value < 0 && -nth.Value == fromEnd)))
                    {
                        return true;
                    }
                }

                return false;
            }

            private bool MatchesWeekNumber(DateTime day)
            {
                int weekYear;
                int week = this.GetWeekNumber(day, out weekYear);
                int weeks = this.GetWeeksInYear(weekYear);
                foreach (int wn in this.weekNumbers)
                {
                    if ((wn > 0 && week == wn) || (wn < 0 && week == weeks + wn + 1))
                    {
                        return true;
                    }
                }

                return false;
            }

            /// <summary>The start of week 1 of a year: the first week (by WKST) that has at least four days in the year.</summary>
            private DateTime FirstWeekStart(int year)
            {
                var jan4 = new DateTime(year, 1, 4);
                int offset = ((int)jan4.DayOfWeek - (int)this.rule.WeekStart + 7) % 7;
                return jan4.AddDays(-offset);
            }

            private int GetWeeksInYear(int year)
            {
                return (int)(this.FirstWeekStart(year + 1) - this.FirstWeekStart(year)).TotalDays / 7;
            }

            private int GetWeekNumber(DateTime day, out int weekYear)
            {
                weekYear = day.Year;
                DateTime first = this.FirstWeekStart(day.Year);
                if (day.Date < first)
                {
                    weekYear = day.Year - 1;
                    first = this.FirstWeekStart(weekYear);
                }
                else if (day.Year < 9999 && day.Date >= this.FirstWeekStart(day.Year + 1))
                {
                    weekYear = day.Year + 1;
                    first = this.FirstWeekStart(weekYear);
                }

                return ((int)(day.Date - first).TotalDays / 7) + 1;
            }

            private void ApplySetPos(List<DateTime> candidates)
            {
                if (this.rule.BySetPositions.Count == 0 || candidates.Count == 0)
                {
                    return;
                }

                var selected = new List<DateTime>();
                int count = candidates.Count;
                foreach (int pos in this.rule.BySetPositions)
                {
                    int index;
                    if (pos > 0)
                    {
                        index = pos - 1;
                    }
                    else if (pos < 0)
                    {
                        index = count + pos;
                    }
                    else
                    {
                        continue;
                    }

                    if (index >= 0 && index < count && !selected.Contains(candidates[index]))
                    {
                        selected.Add(candidates[index]);
                    }
                }

                candidates.Clear();
                candidates.AddRange(selected);
                candidates.Sort();
            }

            private void TryAddOccurrence(DateTime candidate)
            {
                // DTSTART is also generated by the expansion of the first period: an instance counts once.
                DateTime key = this.start.IsDateOnly ? candidate.Date : candidate;
                if (!this.seen.Add(key))
                {
                    return;
                }

                this.totalCount++;

                // Occurrences outside the range count toward COUNT but are not returned.
                if (this.IsInRange(candidate))
                {
                    this.results.Add(new ICalDateTime(candidate, this.start.IsUtc, this.start.IsDateOnly, this.start.TimeZoneId));
                }
            }

            private bool IsInRange(DateTime candidate)
            {
                if (this.rangeStart != null && candidate < this.rangeStart.Value)
                {
                    return false;
                }

                if (this.rangeEnd != null && candidate > this.rangeEnd.Value)
                {
                    return false;
                }

                return true;
            }

            private bool IsCountSatisfied()
            {
                return this.rule.Count.HasValue && this.totalCount >= this.rule.Count.Value;
            }
        }
    }
}
