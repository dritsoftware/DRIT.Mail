namespace DRIT.Mail.Pst.UnitTest.API.Calendar
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Mapi.API.Calendar;

    [TestClass]
    public class ChangeHighlightFlagsTests
    {
        [TestMethod]
        public void Test()
        {
            var flags = new ChangeHighlightFlags(0);

            Assert.IsFalse(flags.AppointmentStartWholePropertyChanged);
            Assert.IsFalse(flags.AppointmentEndWholePropertyChanged);
            Assert.IsFalse(flags.RecurrencePatternChanged);
            Assert.IsFalse(flags.LocationPropertyChanged);
            Assert.IsFalse(flags.NormalizedSubjectPropertyChanged);
            Assert.IsFalse(flags.RequiredAttendeesAdded);
            Assert.IsFalse(flags.OptionalAttendeesAdded);
            Assert.IsFalse(flags.BodyModified);
            Assert.IsFalse(flags.ResponseOrReplyRequestedPropertyChanged);
            Assert.IsFalse(flags.AppointmentNotAllowProposePropertyChanged);

            flags.AppointmentStartWholePropertyChanged = true;
            flags.AppointmentEndWholePropertyChanged = true;
            flags.RecurrencePatternChanged = true;
            flags.LocationPropertyChanged = true;
            flags.NormalizedSubjectPropertyChanged = true;
            flags.RequiredAttendeesAdded = true;
            flags.OptionalAttendeesAdded = true;
            flags.BodyModified = true;
            flags.ResponseOrReplyRequestedPropertyChanged = true;
            flags.AppointmentNotAllowProposePropertyChanged = true;

            Assert.IsTrue(flags.AppointmentStartWholePropertyChanged);
            Assert.IsTrue(flags.AppointmentEndWholePropertyChanged);
            Assert.IsTrue(flags.RecurrencePatternChanged);
            Assert.IsTrue(flags.LocationPropertyChanged);
            Assert.IsTrue(flags.NormalizedSubjectPropertyChanged);
            Assert.IsTrue(flags.RequiredAttendeesAdded);
            Assert.IsTrue(flags.OptionalAttendeesAdded);
            Assert.IsTrue(flags.BodyModified);
            Assert.IsTrue(flags.ResponseOrReplyRequestedPropertyChanged);
            Assert.IsTrue(flags.AppointmentNotAllowProposePropertyChanged);

            flags.RecurrencePatternChanged = false;
            flags.RequiredAttendeesAdded = false;
            Assert.IsFalse(flags.RecurrencePatternChanged);
            Assert.IsFalse(flags.RequiredAttendeesAdded);
            Assert.IsTrue(flags.AppointmentEndWholePropertyChanged);
            Assert.IsTrue(flags.OptionalAttendeesAdded);
        }
    }
}
