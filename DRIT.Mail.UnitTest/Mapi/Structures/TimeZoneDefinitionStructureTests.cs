using System.Reflection;

namespace DRIT.Mail.Mapi.UnitTest.Structures
{
    using System;
    using System.Linq;

    using DRIT.Mail.Pst.Shared.IO;
    using DRIT.Mail.Mapi.Structures.OXOCAL;
    using DRIT.Mail.Pst.Shared.Reflection;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class TimezoneDefinitionStructureTests
    {
        [TestMethod]
        public void Read()
        {
            var testFileLines =
                ResourceHelper.ReadStringLines("DRIT.Mail.Mapi.UnitTest.TestFiles.TimeZoneDefinitionStructure.txt", Assembly.GetExecutingAssembly()).ToList();
            var hexReader = new HexTextDisplayByteArrayReader(testFileLines);
            hexReader.PositionInfoLength = 8;
            var bytes = hexReader.ReadBytes();

            var timezoneDefinition = new TimezoneDefinitionStructure();
            timezoneDefinition.Read(bytes);

        }

        [TestMethod]
        public void TimeZoneInfoConversion()
        {
            var timeZoneInfo = TimeZoneInfo.Local;

            Assert.AreEqual("(UTC+01:00) Belgrade, Bratislava, Budapest, Ljubljana, Prague", timeZoneInfo.DisplayName);
            Assert.AreEqual("Central Europe Standard Time", timeZoneInfo.StandardName);
            Assert.AreEqual("Central Europe Standard Time", timeZoneInfo.Id);
            Assert.AreEqual(60,timeZoneInfo.BaseUtcOffset.TotalMinutes);

            Assert.AreEqual(1,timeZoneInfo.GetAdjustmentRules().Length);
            Assert.AreEqual(DateTime.MinValue,timeZoneInfo.GetAdjustmentRules()[0].DateStart);
            Assert.AreEqual(new DateTime(9999,12,31), timeZoneInfo.GetAdjustmentRules()[0].DateEnd);

            Assert.AreEqual(3, timeZoneInfo.GetAdjustmentRules()[0].DaylightTransitionStart.Month);
            Assert.AreEqual(5, timeZoneInfo.GetAdjustmentRules()[0].DaylightTransitionStart.Week);
            Assert.AreEqual(1, timeZoneInfo.GetAdjustmentRules()[0].DaylightTransitionStart.Day);
            Assert.AreEqual(DayOfWeek.Sunday, timeZoneInfo.GetAdjustmentRules()[0].DaylightTransitionStart.DayOfWeek);
            Assert.AreEqual(DateTime.MinValue.AddHours(2), timeZoneInfo.GetAdjustmentRules()[0].DaylightTransitionStart.TimeOfDay);

            Assert.AreEqual(10, timeZoneInfo.GetAdjustmentRules()[0].DaylightTransitionEnd.Month);
            Assert.AreEqual(5, timeZoneInfo.GetAdjustmentRules()[0].DaylightTransitionEnd.Week);
            Assert.AreEqual(1, timeZoneInfo.GetAdjustmentRules()[0].DaylightTransitionEnd.Day);
            Assert.AreEqual(DayOfWeek.Sunday, timeZoneInfo.GetAdjustmentRules()[0].DaylightTransitionEnd.DayOfWeek);
            Assert.AreEqual(DateTime.MinValue.AddHours(3), timeZoneInfo.GetAdjustmentRules()[0].DaylightTransitionEnd.TimeOfDay);

            Assert.AreEqual(60, timeZoneInfo.GetAdjustmentRules()[0].DaylightDelta.TotalMinutes);
        }
    }
}
