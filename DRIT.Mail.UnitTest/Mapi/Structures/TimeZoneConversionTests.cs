namespace DRIT.Mail.Mapi.UnitTest.Structures
{
    using System;

    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Mapi.Structures;
    using DRIT.Mail.Mapi.Structures.OXOCAL;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A time zone definition converts between UTC and the local time with the rule that is in effect in the year:
    ///     daylight saving time is applied, as the definitions that Outlook writes describe it.
    /// </summary>
    [TestClass]
    public class TimeZoneConversionTests
    {
        private static DateTime Utc(int y, int mo, int d, int h = 0, int mi = 0)
        {
            return new DateTime(y, mo, d, h, mi, 0, DateTimeKind.Utc);
        }

        // The n-th Sunday of a month (5 is the last one) at an hour, and an absolute date.
        private static SystemTime Floating(int month, int nth, int hour)
        {
            return new SystemTime(year: 0, month: (ushort)month, dayofweek: 0, day: (ushort)nth, hour: (ushort)hour);
        }

        private static SystemTime Absolute(int year, int month, int day, int hour)
        {
            return new SystemTime(year: (ushort)year, month: (ushort)month, day: (ushort)day, hour: (ushort)hour);
        }

        private static DateTime Local(int y, int mo, int d, int h = 0, int mi = 0)
        {
            return new DateTime(y, mo, d, h, mi, 0, DateTimeKind.Unspecified);
        }

        /// <summary>
        ///     The definition of Central Europe as the real files have it: one rule from 1601, standard time from the last
        ///     Sunday of October at 3:00, daylight saving time from the last Sunday of March at 2:00.
        /// </summary>
        private static TimezoneDefinitionStructure CentralEurope()
        {
            var definition = new TimezoneDefinitionStructure { KeyName = "Central Europe Standard Time" };
            definition.Rules = new[]
            {
                new TZRule
                {
                    wYear = 1601,
                    Flags = 2,
                    lBias = -60,
                    lStandardBias = 0,
                    lDaylightBias = -60,
                    stStandardDate = Floating(10, 5, 3),
                    stDaylightDate = Floating(3, 5, 2)
                }
            };
            return definition;
        }

        [TestMethod]
        public void ToUtc_InSummerAndInWinter_UsesTheOffsetOfThatSeason()
        {
            var definition = CentralEurope();

            Assert.AreEqual(Utc(2021, 7, 1, 8), definition.ToUtc(Local(2021, 7, 1, 10)), "summer: UTC+2");
            Assert.AreEqual(Utc(2021, 1, 15, 9), definition.ToUtc(Local(2021, 1, 15, 10)), "winter: UTC+1");
        }

        [TestMethod]
        public void ToLocal_InSummerAndInWinter_UsesTheOffsetOfThatSeason()
        {
            var definition = CentralEurope();

            Assert.AreEqual(Local(2021, 7, 1, 10), definition.ToLocal(Utc(2021, 7, 1, 8)));
            Assert.AreEqual(Local(2021, 1, 15, 10), definition.ToLocal(Utc(2021, 1, 15, 9)));
        }

        [TestMethod]
        public void ToLocal_AroundTheTransitions_SwitchesAtTheRightInstant()
        {
            var definition = CentralEurope();

            // 2021-03-28 at 01:00 UTC the clocks go from 2:00 to 3:00; 2021-10-31 at 01:00 UTC from 3:00 back to 2:00.
            Assert.AreEqual(Local(2021, 3, 28, 1, 59), definition.ToLocal(Utc(2021, 3, 28, 0, 59)));
            Assert.AreEqual(Local(2021, 3, 28, 3, 0), definition.ToLocal(Utc(2021, 3, 28, 1, 0)));
            Assert.AreEqual(Local(2021, 10, 31, 2, 59), definition.ToLocal(Utc(2021, 10, 31, 0, 59)));
            Assert.AreEqual(Local(2021, 10, 31, 2, 0), definition.ToLocal(Utc(2021, 10, 31, 1, 0)));
        }

        [TestMethod]
        public void ToUtc_OfATimeThatDoesNotExistOrIsThereTwice_HasTheOffsetOfStandardTime()
        {
            var definition = CentralEurope();

            Assert.AreEqual(Utc(2021, 3, 28, 1, 30), definition.ToUtc(Local(2021, 3, 28, 2, 30)), "skipped hour");
            Assert.AreEqual(Utc(2021, 10, 31, 1, 30), definition.ToUtc(Local(2021, 10, 31, 2, 30)), "repeated hour");
            Assert.AreEqual(Utc(2021, 3, 28, 1, 0), definition.ToUtc(Local(2021, 3, 28, 3, 0)));
            Assert.AreEqual(Utc(2021, 10, 31, 2, 0), definition.ToUtc(Local(2021, 10, 31, 3, 0)));
        }

        [TestMethod]
        public void ToUtc_WhenTheRuleHasNoDaylightSavingTime_IsTheStandardOffset()
        {
            var definition = new TimezoneDefinitionStructure(TimeZoneInfo.CreateCustomTimeZone("x", TimeSpan.FromHours(5.5), "x", "x"));

            Assert.AreEqual(Utc(2021, 7, 1, 4, 30), definition.ToUtc(Local(2021, 7, 1, 10)));
            Assert.AreEqual(Local(2021, 7, 1, 10), definition.ToLocal(Utc(2021, 7, 1, 4, 30)));
        }

        [TestMethod]
        public void ToLocal_WithoutRules_IsTheTimeItself()
        {
            var definition = new TimezoneDefinitionStructure();

            Assert.AreEqual(Utc(2021, 7, 1, 8), definition.ToLocal(Utc(2021, 7, 1, 8)));
            Assert.AreEqual(Local(2021, 7, 1, 8), definition.ToUtc(Local(2021, 7, 1, 8)));
        }

        [TestMethod]
        public void RuleOfYear_IsTheLastRuleThatStartedAndTheFirstOneBeforeThem()
        {
            var noDaylight = new TZRule { wYear = 1601, lBias = -60 };
            var daylight = new TZRule { wYear = 2007, lBias = -60, lDaylightBias = -60, stStandardDate = Floating(10, 5, 3), stDaylightDate = Floating(3, 5, 2) };
            var definition = new TimezoneDefinitionStructure { Rules = new[] { daylight, noDaylight } };

            Assert.AreSame(noDaylight, definition.RuleOfYear(1990));
            Assert.AreSame(daylight, definition.RuleOfYear(2007));
            Assert.AreSame(daylight, definition.RuleOfYear(2050));
            Assert.AreEqual(Utc(2005, 7, 1, 9), definition.ToUtc(Local(2005, 7, 1, 10)), "2005 has no daylight saving time");
            Assert.AreEqual(Utc(2008, 7, 1, 8), definition.ToUtc(Local(2008, 7, 1, 10)), "2008 has it");
        }

        [TestMethod]
        public void SystemTime_InYear_ResolvesTheNthWeekdayAndTheAbsoluteDate()
        {
            // The last Sunday of March 2021 is the 28th, the second Sunday of March 2021 the 14th, the fifth Sunday of
            // February 2021 does not exist so it is the last one, the 21st.
            Assert.AreEqual(Local(2021, 3, 28, 2), Floating(3, 5, 2).InYear(2021));
            Assert.AreEqual(Local(2021, 3, 14, 2), Floating(3, 2, 2).InYear(2021));
            Assert.AreEqual(Local(2021, 2, 28, 1), Floating(2, 5, 1).InYear(2021));
            Assert.AreEqual(Local(2012, 3, 25, 2, 0), Absolute(2012, 3, 25, 2).InYear(2012));
            Assert.IsNull(Absolute(2012, 3, 25, 2).InYear(2013), "an absolute date is for its year only");
            Assert.IsNull(new SystemTime().InYear(2021), "month 0 is no transition");
        }

        [DataTestMethod]
        [DataRow("W. Europe Standard Time")]
        [DataRow("GMT Standard Time")]
        [DataRow("Eastern Standard Time")]
        [DataRow("Central Standard Time")]
        [DataRow("Mountain Standard Time")]
        [DataRow("Pacific Standard Time")]
        [DataRow("Atlantic Standard Time")]
        [DataRow("Newfoundland Standard Time")]
        [DataRow("AUS Eastern Standard Time")]
        [DataRow("New Zealand Standard Time")]
        [DataRow("Lord Howe Standard Time")]
        [DataRow("Israel Standard Time")]
        [DataRow("Tokyo Standard Time")]
        [DataRow("India Standard Time")]
        [DataRow("US Eastern Standard Time")]
        [DataRow("Russian Standard Time")]
        public void ADefinitionBuiltFromATimeZone_ConvertsLikeTheTimeZone(string id)
        {
            TimeZoneInfo zone;
            try
            {
                zone = TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
                Assert.Inconclusive("The time zone " + id + " is not on this machine.");
                return;
            }

            // The definition is written and read like the one in a message.
            var written = new TimezoneDefinitionStructure(zone);
            var definition = new TimezoneDefinitionStructure();
            definition.Read(written.ToByteArray());

            int differences = 0;
            string first = null;
            for (var utc = Utc(2003, 1, 1); utc < Utc(2031, 1, 1); utc = utc.AddMinutes(30))
            {
                // The first hours of a year are left out: where a transition falls on the turn of the year the
                // framework describes it with an end of the year that a definition cannot have.
                if (utc.Month == 1 && utc.Day == 1 || utc.Month == 12 && utc.Day == 31)
                {
                    continue;
                }

                var expected = TimeZoneInfo.ConvertTimeFromUtc(utc, zone);
                var local = DateTime.SpecifyKind(expected, DateTimeKind.Unspecified);
                var expectedUtc = local - zone.GetUtcOffset(local);
                if (definition.ToLocal(utc) != expected || definition.ToUtc(local) != expectedUtc)
                {
                    differences++;
                    first = first ?? utc.ToString("s");
                }
            }

            Assert.AreEqual(0, differences, id + ": " + differences + " differences, the first at " + first);
        }

        [TestMethod]
        public void ADefinitionBuiltFromATimeZone_HasNoDaylightSavingTimeBeforeItsFirstRuleAndAfterItsLast()
        {
            // US Eastern has rules from 2006 on only, and Azerbaijan until 2015 only.
            var easternRules = TimeZoneInfo.FindSystemTimeZoneById("US Eastern Standard Time").GetAdjustmentRules();
            var eastern = new TimezoneDefinitionStructure(TimeZoneInfo.FindSystemTimeZoneById("US Eastern Standard Time"));
            var azerbaijanZone = TimeZoneInfo.FindSystemTimeZoneById("Azerbaijan Standard Time");
            var azerbaijan = new TimezoneDefinitionStructure(azerbaijanZone);

            Assert.IsTrue(easternRules[0].DateStart.Year >= 2000, "the rule data this test needs");
            Assert.AreEqual(Utc(2004, 7, 1, 15), eastern.ToUtc(Local(2004, 7, 1, 10)), "no daylight saving time before the first rule");
            Assert.AreEqual(Local(2020, 7, 1, 12), azerbaijan.ToLocal(Utc(2020, 7, 1, 8)), "no daylight saving time after the last rule");
            Assert.AreEqual(TimeZoneInfo.ConvertTimeFromUtc(Utc(2020, 7, 1, 8), azerbaijanZone), azerbaijan.ToLocal(Utc(2020, 7, 1, 8)));
        }

        [TestMethod]
        public void ADefinitionBuiltFromATimeZone_WritesFixedDateTransitionsAsAbsoluteDates()
        {
            // The transitions of Russia in 2012 are on fixed dates.
            var zone = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");
            var definition = new TimezoneDefinitionStructure(zone);

            var rule = definition.RuleOfYear(2012);
            Assert.AreEqual(2012, rule.wYear);
            Assert.AreEqual(2012, rule.stDaylightDate.Year, "an absolute date has its year");
            Assert.AreEqual(TimeZoneInfo.ConvertTimeFromUtc(Utc(2012, 7, 1, 8), zone), definition.ToLocal(Utc(2012, 7, 1, 8)));
            Assert.AreEqual(TimeZoneInfo.ConvertTimeFromUtc(Utc(2012, 2, 1, 8), zone), definition.ToLocal(Utc(2012, 2, 1, 8)));
        }

        [TestMethod]
        public void StartAndEnd_OfAnAppointmentInSummer_AreTheTimesOfTheZoneThatIsInEffect()
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById("Central Europe Standard Time");
            var appointment = Appointment.CreateNew(new MapiAppointment(), zone);

            appointment.Start = Local(2021, 7, 1, 10);
            appointment.End = Local(2021, 7, 1, 11);

            Assert.AreEqual(Utc(2021, 7, 1, 8), appointment.StartUTC.Value, "UTC+2 in summer");
            Assert.AreEqual(Utc(2021, 7, 1, 9), appointment.EndUTC.Value);
            Assert.AreEqual(Local(2021, 7, 1, 10), appointment.Start);
            Assert.AreEqual(Local(2021, 7, 1, 11), appointment.End);
            Assert.AreEqual(TimeSpan.FromHours(1), appointment.Duration);

            appointment.Start = Local(2021, 12, 1, 10);
            Assert.AreEqual(Utc(2021, 12, 1, 9), appointment.StartUTC.Value, "UTC+1 in winter");
        }

        [TestMethod]
        public void Start_OfAnAppointmentThatWasRead_UsesTheDefinitionOfTheMessage()
        {
            var mapi = new MapiAppointment();
            mapi.AppointmentStartWhole = Utc(2021, 7, 1, 8);
            mapi.AppointmentEndWhole = Utc(2021, 7, 1, 9);
            var definition = CentralEurope();
            mapi.AppointmentTimeZoneDefinitionStartDisplay = definition.ToByteArray();
            mapi.AppointmentTimeZoneDefinitionEndDisplay = definition.ToByteArray();

            var appointment = new Appointment(mapi);

            Assert.AreEqual(10, appointment.Start.Value.Hour, "08:00 UTC is 10:00 in summer");
            Assert.AreEqual(11, appointment.End.Value.Hour);
        }
    }
}
