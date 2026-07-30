namespace DRIT.Mail.Mapi.API.Calendar
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Structures.OXOCAL;

    /// <summary>
    /// Represents the DelegateInformation class.
    /// </summary>
    public class DelegateInformation
    {
        private MapiDelegateInformation _mapiDelegateInformation;

        /// <summary>
        /// Initializes a new instance of the <see cref="DelegateInformation"/> class.
        /// </summary>
        public DelegateInformation(MapiDelegateInformation mapiDelegateInformation)
        {
            _mapiDelegateInformation = mapiDelegateInformation;
        }

        private ScheduleInfoAppointmentTombstone _scheduleInfoAppointmentTombstone;

        /// <summary>
        /// The ScheduleInfoAppointmentTombstone method.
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
