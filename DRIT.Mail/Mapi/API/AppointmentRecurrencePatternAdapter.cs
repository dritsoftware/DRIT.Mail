namespace DRIT.Mail.Mapi.API
{
    using DRIT.Mail.Mapi.Structures.OXOCAL;

    /// <summary>
    /// Represents the AppointmentRecurrencePatternAdapter class.
    /// </summary>
    public class AppointmentRecurrencePatternAdapter
    {
        private AppointmentRecurrencePattern _appointmentRecurrencePattern;



        private RecurrencePatternStructureAdapter _recurrencePatternStructureAdapter;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppointmentRecurrencePatternAdapter"/> class.
        /// </summary>
        internal AppointmentRecurrencePatternAdapter(AppointmentRecurrencePattern appointmentRecurrencePattern)
        {
            this._appointmentRecurrencePattern = appointmentRecurrencePattern;
            this._recurrencePatternStructureAdapter = new RecurrencePatternStructureAdapter(this._appointmentRecurrencePattern.RecurrencePattern);
        }

        internal AppointmentRecurrencePattern AppointmentRecurrencePattern
        {
            get
            {
                return this._appointmentRecurrencePattern;
            }
        }

        /// <summary>
        /// The RecurrencePatternStructureAdapter method.
        /// </summary>
        internal RecurrencePatternStructureAdapter RecurrencePatternStructureAdapter
        {
            get
            {
                return this._recurrencePatternStructureAdapter;
            }
        }
    }
}
