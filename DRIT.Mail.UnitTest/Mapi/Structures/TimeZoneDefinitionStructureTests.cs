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
        public void Write_OfADefinitionThatWasRead_GivesTheSameBytes()
        {
            var testFileLines =
                ResourceHelper.ReadStringLines("DRIT.Mail.Mapi.UnitTest.TestFiles.TimeZoneDefinitionStructure.txt", Assembly.GetExecutingAssembly()).ToList();
            var hexReader = new HexTextDisplayByteArrayReader(testFileLines);
            hexReader.PositionInfoLength = 8;
            var bytes = hexReader.ReadBytes();

            var timezoneDefinition = new TimezoneDefinitionStructure();
            timezoneDefinition.Read(bytes);

            // The sample has a few bytes of padding behind the structure.
            var written = timezoneDefinition.ToByteArray();
            CollectionAssert.AreEqual(bytes.Take(written.Length).ToArray(), written);
            Assert.IsTrue(bytes.Skip(written.Length).All(b => b == 0));
        }

        [DataTestMethod]
        [DataRow("W. Europe Standard Time", -60)]
        [DataRow("Central Europe Standard Time", -60)]
        [DataRow("Eastern Standard Time", 300)]
        [DataRow("Pacific Standard Time", 480)]
        [DataRow("GMT Standard Time", 0)]
        [DataRow("UTC", 0)]
        [DataRow("Tokyo Standard Time", -540)]
        public void DefinitionOfATimeZone_IsWrittenAsTheStructureOfTheSpecificationAndReadBack(string id, int bias)
        {
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(id);
            var definition = new TimezoneDefinitionStructure(timeZone);

            var bytes = definition.ToByteArray();
            var read = new TimezoneDefinitionStructure();
            read.Read(bytes);

            Assert.AreEqual(id, read.KeyName);
            Assert.IsTrue(read.Rules.Length >= 1, "a definition has at least one rule");
            Assert.AreEqual(read.Rules.Length, read.cRules);
            Assert.AreEqual(1, read.Rules.Count(r => r.Flags == 2), "exactly one rule is in effect");
            foreach (var rule in read.Rules)
            {
                Assert.AreEqual(bias, rule.lBias, "the bias is the standard offset in minutes west of UTC");
            }

            // The key name is UTF-16: after the 8 bytes of the header the characters follow with a zero byte each.
            Assert.AreEqual((byte)id[0], bytes[8]);
            Assert.AreEqual(0, bytes[9]);
            Assert.AreEqual(bytes.Length, 4 + read.cbHeader + read.Rules.Length * 66, "the header counts the bytes from the reserved field to the count of the rules");
        }

        [TestMethod]
        public void Definition_WithoutAKeyName_StillHasTheLengthField()
        {
            var definition = new TimezoneDefinitionStructure();
            definition.Rules = new TZRule[0];

            var read = new TimezoneDefinitionStructure();
            read.Read(definition.ToByteArray());

            Assert.AreEqual(string.Empty, read.KeyName);
            Assert.AreEqual(0, read.cRules);
        }

        [TestMethod]
        public void TimeZoneInfoConversion()
        {
            var timeZoneInfo = TimeZoneInfo.Local;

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
