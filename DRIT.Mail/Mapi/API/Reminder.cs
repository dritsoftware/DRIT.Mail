namespace DRIT.Mail.Mapi.API
{
    using System;

    using DRIT.Mail.Mapi;

    /// <summary>
    ///     Represents the reminder settings associated with a MAPI message item.
    /// </summary>
    /// <remarks>
    ///     Maps to the PidLidReminder* canonical properties defined in MS-OXOCAL.
    /// </remarks>
    public class Reminder
    {
        private MapiReminder _mapiReminder;

        /// <summary>
        ///     Initialises a new instance of <see cref="Reminder"/> backed by the given MAPI reminder accessor.
        /// </summary>
        /// <param name="mapiReminder">The underlying MAPI reminder property accessor.</param>
        public Reminder(MapiReminder mapiReminder)
        {
            this._mapiReminder = mapiReminder;
        }

        /// <summary>
        ///     Gets or sets whether the reminder settings on this item override the default reminder behaviour.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL PidLidReminderOverride Property
        /// </remarks>
        public bool? OverrideDefault
        {
            get
            {
                return this._mapiReminder.ReminderOverride;
            }

            set
            {
                this._mapiReminder.ReminderOverride = value;
            }
        }

        /// <summary>
        ///     Gets or sets whether a reminder is set for this item.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL PidLidReminderSet Property
        /// </remarks>
        public bool? Set
        {
            get
            {
                return this._mapiReminder.ReminderSet;
            }

            set
            {
                this._mapiReminder.ReminderSet = value;
            }
        }

        /// <summary>
        ///     Gets or sets the path to the sound file to play when the reminder fires.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL PidLidReminderFileParameter Property
        /// </remarks>
        public string SoundFile
        {
            get
            {
                return this._mapiReminder.ReminderFileParameter;
            }

            set
            {
                this._mapiReminder.ReminderFileParameter = value;
            }
        }

        /// <summary>
        ///     Gets or sets the UTC date and time at which the reminder should fire.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL PidLidReminderTime Property
        /// </remarks>
        public DateTime? Time
        {
            get
            {
                return this._mapiReminder.ReminderTime;
            }

            set
            {
                this._mapiReminder.ReminderTime = value;
            }
        }
    }
}
