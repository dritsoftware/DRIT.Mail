namespace DRIT.Mail.Mapi.UnitTest.Structures.OXOCAL
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi.Structures.OXOCAL;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The recurrence of an appointment (MS-OXOCAL 2.2.1.44.5). The two values were written by Outlook: a weekly
    ///     appointment with one changed occurrence (a busy status and a body of its own, which is why the flags are 0x0220)
    ///     and a yearly one.
    /// </summary>
    [TestClass]
    public class AppointmentRecurrencePatternTests
    {
        private const string WeeklyWithAnException =
            "043004300B2001000000E0970000040000000000000004000000232000000A00000000000000010000002023EC0C010000002023EC0C20ADE90CDF80E95A0630000009300000D00200002A0300000100F025EC0C4A26EC0CF025EC0C2002010000000000000004000000001000000000000000000000";

        private const string Yearly =
            "043004300D2002000000000000000C0000000000000002000000FFFFFFFF00000000000000000000000000000000A062D20CDF80E95A063000000930000000000000A005000000000000000000000000";

        private static byte[] Hex(string text)
        {
            return Enumerable.Range(0, text.Length / 2).Select(i => Convert.ToByte(text.Substring(i * 2, 2), 16)).ToArray();
        }

        [TestMethod]
        public void Value_WrittenByOutlookWithAnException_IsReadAndWrittenAgainByteForByte()
        {
            var value = Hex(WeeklyWithAnException);

            var pattern = new AppointmentRecurrencePattern(value);

            Assert.AreEqual(1, pattern.ExceptionCount);
            Assert.AreEqual(OverrideFlags.ARO_BUSYSTATUS | OverrideFlags.ARO_EXCEPTIONAL_BODY, pattern.ExceptionInfo[0].OverrideFlags);
            Assert.AreEqual(1u, pattern.ExceptionInfo[0].BusyStatus);
            Assert.AreEqual(0x1000, pattern.ExtendedException[0].ChangeHighlight);
            CollectionAssert.AreEqual(value, pattern.ToByteArray());
        }

        [TestMethod]
        public void Value_WrittenByOutlookWithoutExceptions_IsReadAndWrittenAgainByteForByte()
        {
            var value = Hex(Yearly);

            CollectionAssert.AreEqual(value, new AppointmentRecurrencePattern(value).ToByteArray());
        }

        [TestMethod]
        public void ExceptionInfo_WithEveryOverride_IsWrittenAndReadBackWithOnlyTheFieldsOfItsFlags()
        {
            var pattern = new AppointmentRecurrencePattern(Hex(WeeklyWithAnException));
            var info = pattern.ExceptionInfo[0];
            info.OverrideFlags = OverrideFlags.ARO_SUBJECT | OverrideFlags.ARO_MEETINGTYPE | OverrideFlags.ARO_REMINDERDELTA | OverrideFlags.ARO_REMINDER
                | OverrideFlags.ARO_LOCATION | OverrideFlags.ARO_BUSYSTATUS | OverrideFlags.ARO_ATTACHMENT | OverrideFlags.ARO_SUBTYPE | OverrideFlags.ARO_APPTCOLOR;
            info.Subject = "Review";
            info.Location = "Room 4";
            info.MeetingType = 3;
            info.ReminderDelta = 15;
            info.ReminderSet = 1;
            info.BusyStatus = 2;
            info.Attachment = 1;
            info.SubType = 1;
            info.AppointmentColor = 7;
            pattern.ExceptionInfo[0] = info;
            pattern.ExtendedException[0].WideCharSubject = "Review";
            pattern.ExtendedException[0].WideCharLocation = "Room 4";

            var read = new AppointmentRecurrencePattern(pattern.ToByteArray());

            var back = read.ExceptionInfo[0];
            Assert.AreEqual("Review", back.Subject);
            Assert.AreEqual("Room 4", back.Location);
            Assert.AreEqual(3u, back.MeetingType);
            Assert.AreEqual(15u, back.ReminderDelta);
            Assert.AreEqual(1u, back.ReminderSet, "the reminder is its own flag, not the one of the reminder delta");
            Assert.AreEqual(2u, back.BusyStatus);
            Assert.AreEqual(1u, back.Attachment);
            Assert.AreEqual(1u, back.SubType);
            Assert.AreEqual(7u, back.AppointmentColor);
            Assert.AreEqual("Review", read.ExtendedException[0].WideCharSubject);
            Assert.AreEqual("Room 4", read.ExtendedException[0].WideCharLocation);
        }

        [TestMethod]
        public void ExceptionInfo_WithoutAppointmentColorFlag_HasNoColorField()
        {
            // The value of Outlook has a busy status only: the color is not there, and the bytes that follow are the
            // reserved block of the pattern and the extended exception.
            var pattern = new AppointmentRecurrencePattern(Hex(WeeklyWithAnException));

            Assert.AreEqual(0u, pattern.ExceptionInfo[0].AppointmentColor);
            Assert.AreEqual(0, pattern.ReservedBlock1.Length);
            Assert.AreEqual(4u, pattern.ExtendedException[0].ChangeHighlightSize);
        }

        [TestMethod]
        public void RecurrencePattern_WithMoreDeletedThanModifiedInstances_IsWrittenWithEachListOnce()
        {
            var pattern = new RecurrencePatternStructure();
            pattern.DeletedInstanceDates.Add(216802080u);
            pattern.DeletedInstanceDates.Add(216802081u);
            pattern.DeletedInstanceDates.Add(216802082u);
            pattern.DeletedInstanceCount = 3;
            pattern.ModifiedInstanceDates.Add(216802080u);
            pattern.ModifiedInstanceCount = 1;

            using (var stream = new MemoryStream())
            {
                pattern.Write(new BinaryWriter(stream));
                var read = new RecurrencePatternStructure();
                read.Read(stream.ToArray());

                Assert.AreEqual(3, read.DeletedInstanceDates.Count);
                Assert.AreEqual(1, read.ModifiedInstanceDates.Count);
            }
        }

        [TestMethod]
        public void Value_ThatStatesMoreBytesThanItHas_IsRefusedWithAnEndOfStream()
        {
            var damaged = Hex(WeeklyWithAnException);
            // The size of the reserved block that follows the exceptions.
            int sizeOffset = damaged.Length - 20;
            for (int i = 0; i < 4; i++)
            {
                damaged[sizeOffset + i] = 0xFF;
            }

            Assert.ThrowsException<EndOfStreamException>(() => new AppointmentRecurrencePattern(damaged));
        }
    }
}
