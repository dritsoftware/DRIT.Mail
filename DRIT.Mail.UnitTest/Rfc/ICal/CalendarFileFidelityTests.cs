namespace DRIT.Mail.Rfc.ICal.UnitTest
{
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Rfc.ICal;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Calendar files as other programs write them: byte order mark, quoted parameter values with commas,
    ///     folds inside a character.
    /// </summary>
    [TestClass]
    public class CalendarFileFidelityTests
    {
        private static Calendar Load(byte[] bytes)
        {
            return Calendar.Load(new MemoryStream(bytes));
        }

        private static byte[] Utf8(string text, bool bom = false)
        {
            byte[] body = new UTF8Encoding(false).GetBytes(text);
            return bom ? new byte[] { 0xEF, 0xBB, 0xBF }.Concat(body).ToArray() : body;
        }

        private static string Wrap(params string[] eventLines)
        {
            return "BEGIN:VCALENDAR\r\nVERSION:2.0\r\nPRODID:-//test//EN\r\nBEGIN:VEVENT\r\nUID:u1@example.com\r\nDTSTAMP:20250101T000000Z\r\nDTSTART:20250301T100000Z\r\n"
                + string.Concat(eventLines.Select(l => l + "\r\n")) + "END:VEVENT\r\nEND:VCALENDAR\r\n";
        }

        [TestMethod]
        public void Load_FileWithUtf8ByteOrderMark_ReadsTheEvent()
        {
            Calendar calendar = Load(Utf8(Wrap("SUMMARY:With BOM"), bom: true));

            Assert.AreEqual(1, calendar.Events.Count);
            Assert.AreEqual("With BOM", calendar.Events[0].Summary);
        }

        [TestMethod]
        public void Load_QuotedCommonNameWithComma_IsOneValue()
        {
            Calendar calendar = Load(Utf8(Wrap(
                "SUMMARY:s",
                "ORGANIZER;CN=\"Doe, John\":mailto:john@example.com",
                "ATTENDEE;CN=\"Roe, Jane\";ROLE=CHAIR:mailto:jane@example.com")));

            CalendarEvent calendarEvent = calendar.Events.Single();
            Assert.AreEqual("Doe, John", calendarEvent.Organizer!.CommonName);
            Assert.AreEqual("Roe, Jane", calendarEvent.Attendees.Single().CommonName);
            Assert.AreEqual(ParticipationRole.Chair, calendarEvent.Attendees.Single().Role);
        }

        [TestMethod]
        public void Load_QuotedValueWithSemicolonAndColon_IsOneValue()
        {
            Calendar calendar = Load(Utf8(Wrap("SUMMARY:s", "ATTENDEE;CN=\"Doe; John: Jr.\":mailto:j@example.com")));

            Assert.AreEqual("Doe; John: Jr.", calendar.Events.Single().Attendees.Single().CommonName);
        }

        [TestMethod]
        public void Load_MemberParameterWithSeveralQuotedValues_GivesEachOne()
        {
            Calendar calendar = Load(Utf8(Wrap("SUMMARY:s", "ATTENDEE;MEMBER=\"mailto:a@example.com\",\"mailto:b@example.com\":mailto:c@example.com")));

            CollectionAssert.AreEqual(
                new[] { "a@example.com", "b@example.com" },
                calendar.Events.Single().Attendees.Single().Members.ToArray());
        }

        [TestMethod]
        public void Load_FoldInTheMiddleOfAUtf8Character_GivesTheCharacter()
        {
            // "é" is C3 A9; the fold is between the two bytes
            byte[] bytes = Utf8(Wrap("SUMMARY:café au lait"));
            string text = Encoding.GetEncoding(28591).GetString(bytes);
            text = text.Replace("cafÃ©", "cafÃ\r\n ©");

            Calendar calendar = Load(Encoding.GetEncoding(28591).GetBytes(text));

            Assert.AreEqual("café au lait", calendar.Events.Single().Summary);
        }
    }
}
