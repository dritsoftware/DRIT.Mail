namespace DRIT.Mail.Mapi.API.Calendar
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Structures.OXOCAL;

    /// <summary>
    /// Provides delegate information functionality.
    /// </summary>
    public class DelegateInformation
    {
        private MapiDelegateInformation _mapiDelegateInformation;

        /// <summary>
        /// Initializes a new instance of the <see cref="DelegateInformation"/> class.
        /// </summary>
        /// <param name="mapiDelegateInformation">The mapi delegate information used by the operation.</param>
        public DelegateInformation(MapiDelegateInformation mapiDelegateInformation)
        {
            _mapiDelegateInformation = mapiDelegateInformation;
        }

        private ScheduleInfoAppointmentTombstone _scheduleInfoAppointmentTombstone;

        /// <summary>
        /// Gets or sets the schedule info appointment tombstone value.
        /// </summary>
        internal ScheduleInfoAppointmentTombstone ScheduleInfoAppointmentTombstone
        {
            get
            {
                if (_scheduleInfoAppointmentTombstone == null)
                {
                    _scheduleInfoAppointmentTombstone = new ScheduleInfoAppointmentTombstone();

                    if (_mapiDelegateInformation.ScheduleInfoAppointmentTombstone!=null)
                    {
                        _scheduleInfoAppointmentTombstone.Read(_mapiDelegateInformation.ScheduleInfoAppointmentTombstone);
                    }
                }

                return _scheduleInfoAppointmentTombstone;
            }
        }
    }
}
