namespace DRIT.Mail.Pst.UnitTest.API
{
    using System;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The time zone of an appointment: the one that <c>CreateNew</c> is given is used, and an appointment that was
    ///     created with the public constructor, which has no time zone, can be given a start and an end.
    /// </summary>
    [TestClass]
    public class AppointmentTimeZoneTests
    {
        private static readonly DateTime LocalStart = new DateTime(2021, 1, 15, 9, 0, 0);

        [TestMethod]
        public void CreateNew_WithATimeZone_StoresTheStartInThatZone()
        {
            var eastern = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
            var appointment = Appointment.CreateNew(new MapiAppointment(), eastern);

            appointment.Start = LocalStart;

            Assert.AreEqual(new DateTime(2021, 1, 15, 14, 0, 0), appointment.StartUTC, "9:00 in New York (UTC-5) is 14:00 UTC");
            Assert.AreEqual(LocalStart, appointment.Start);
        }

        [TestMethod]
        public void CreateNew_WithoutATimeZone_IsRefused()
        {
            Assert.ThrowsException<ArgumentNullException>(() => Appointment.CreateNew(new MapiAppointment(), null));
        }

        [TestMethod]
        public void Start_SetOnAnAppointmentWithoutATimeZone_UsesTheLocalZoneAndReadsBack()
        {
            var appointment = new Appointment(new MapiAppointment());

            appointment.Start = LocalStart;
            appointment.End = LocalStart.AddHours(1);

            Assert.AreEqual(LocalStart, appointment.Start);
            Assert.AreEqual(LocalStart.AddHours(1), appointment.End);
            double expectedBias = -TimeZoneInfo.Local.BaseUtcOffset.TotalMinutes;
            Assert.AreEqual(LocalStart.AddMinutes(expectedBias), appointment.StartUTC);
        }

        [TestMethod]
        public void Start_OfAnAppointmentWithoutATimeZone_IsTheUtcTime()
        {
            var mapi = new MapiAppointment();
            mapi.AppointmentStartWhole = new DateTime(2021, 1, 15, 14, 0, 0, DateTimeKind.Utc);

            var appointment = new Appointment(mapi);

            Assert.AreEqual(appointment.StartUTC, appointment.Start, "without a time zone there is no offset");
            Assert.AreEqual(mapi.AppointmentStartWhole.Value.Ticks, appointment.StartUTC.Value.Ticks);
        }
    }
}
