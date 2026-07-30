using System;

namespace DRIT.Mail.Pst.API
{
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.MessagingLayer;

    /// <summary>
    ///     Represents a PST file-specific appointment.
    ///     Extends <see cref="Appointment"/> with PST-level property context persistence.
    /// </summary>
    public class PstAppointment : Appointment
    {
        private PstMapiAppointment pstMapiAppointment;

        /// <summary>
        ///     Initialises a new instance of <see cref="PstAppointment"/> backed by the given MAPI appointment node.
        /// </summary>
        /// <param name="pstMapiAppointment">The underlying PST MAPI appointment node.</param>
        public PstAppointment(PstMapiAppointment pstMapiAppointment)
            : base(pstMapiAppointment)
        {
            this.pstMapiAppointment = pstMapiAppointment;
        }

        internal PstAppointment(PstMapiAppointment pstMapiAppointment, TimeZoneInfo timeZoneInfo)
            : base(pstMapiAppointment, timeZoneInfo)
        {
            this.pstMapiAppointment = pstMapiAppointment;
        }

        /// <summary>
        ///     Creates a new <see cref="PstAppointment"/> with default property values applied.
        /// </summary>
        /// <param name="mapiAppointment">The underlying PST MAPI appointment node.</param>
        /// <param name="timeZoneInfo">The time zone to use for start and end times.</param>
        /// <returns>A new <see cref="PstAppointment"/> instance with default values set.</returns>
        public static PstAppointment CreateNew(PstMapiAppointment mapiAppointment, TimeZoneInfo timeZoneInfo)
        {
            var appointment = new PstAppointment(mapiAppointment, timeZoneInfo);
            appointment.SetDefaultValues();
            return appointment;
        }

        internal PstMapiAppointment PstMapiAppointment
        {
            get
            {
                return this.pstMapiAppointment;
            }
        }

        /// <summary>
        ///     Persists all property changes to the underlying PST property context.
        /// </summary>
        public override void Save()
        {
            base.Save();

            this.PstMapiAppointment.PropertyContextMapiPropertyReaderWriter.PropertyContext.Write();
        }
    }
}
