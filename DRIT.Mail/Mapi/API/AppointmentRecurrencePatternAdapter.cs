namespace DRIT.Mail.Mapi.API
{
    using DRIT.Mail.Mapi.Structures.OXOCAL;

    /// <summary>
    /// Provides appointment recurrence pattern adapter functionality.
    /// </summary>
    public class AppointmentRecurrencePatternAdapter
    {
        private AppointmentRecurrencePattern _appointmentRecurrencePattern;



        private RecurrencePatternStructureAdapter _recurrencePatternStructureAdapter;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppointmentRecurrencePatternAdapter"/> class.
        /// </summary>
        /// <param name="appointmentRecurrencePattern">The appointment recurrence pattern used by the operation.</param>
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
        /// Gets or sets the recurrence pattern structure adapter value.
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
