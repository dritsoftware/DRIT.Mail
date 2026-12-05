namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///    Represents a class that enables a user to discover and act upon appointments, tasks,
    ///    messages, or contacts that have a deadline or for which follow-up is necessary..
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Reference: MS-OXORMDR
    ///     </para>
    /// </remarks>
    public class MapiReminder : AbstractMapiItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiReminder"/> class.
        /// </summary>
        /// <param name="readerWriter">The reader writer used by the operation.</param>
        internal MapiReminder(AbstractMapiPropertyReaderWriter readerWriter)
            : base(readerWriter)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiReminder"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">The mapi property reader used by the operation.</param>
        /// <param name="mapiPropertyWriter">The mapi property writer used by the operation.</param>
        internal MapiReminder(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        /// <summary>
        ///     Gets or sets whether a reminder is set on the Message object.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///     If a Recurring Calendar object has the PidLidReminderSet property set to TRUE, the client can
        ///     override this value for exceptions. For details, see the definition of the PidLidAppointmentRecur
        ///     property in [MS-OXOCAL] section 2.2.1.44.
        ///     </para>
        ///     <para>
        ///     If the PidLidReminderSet property is set to FALSE on a Recurring Calendar object, reminders are
        ///     disabled for the entire series, including exceptions.
        ///     </para>
        ///     <para>
        ///     For Recurring Task objects, the PidLidReminderSet property cannot be overridden by
        ///     exceptions. For details, see [MS-OXOTASK] section 2.2.2.2.6.
        ///     </para>
        ///     Reference: MS-OXORMDR 2.2.1.1 PidLidReminderSet Property
        /// </remarks>
        public bool? ReminderSet
        {
            get
            {
                return this.GetBoolean(PropertySetIdentifier.Common, Constants.PidLidReminderSet);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Common, Constants.PidLidReminderSet, value);
            }
        }

        /// <summary>
        ///     Gets or sets the time when a reminder transitions from pending to overdue.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///     This property MUST be set if the
        ///     PidLidReminderSet property (section 2.2.1.1) is set to TRUE. Clients MUST set the value of this
        ///     property in Coordinated Universal Time (UTC).
        ///     </para>
        ///     <para>
        ///     This property is not overridden by exceptions; there is a single signal time per Recurring Calendar object.
        ///     </para>
        ///     <para>
        ///     The value of this property is not interpreted strictly as UTC. For details, see [MS-OXOCAL] section 3.1.5.5.
        ///     </para>
        ///     Reference: MS-OXORMDR 2.2.1.2 PidLidReminderSignalTime Property
        /// </remarks>
        public DateTime? ReminderSignalTime
        {
            get
            {
                return this.GetTime(PropertySetIdentifier.Common, Constants.PidLidReminderSignalTime);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Common, Constants.PidLidReminderSignalTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the interval, in minutes, between the time at which the reminder first becomes overdue and the start time of the Calendar object.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         This property MUST be set on Calendar objects. For all Message objects other than
        ///         Calendar objects, this property SHOULD be set to 0x00000000 and is ignored.
        ///     </para>
        ///     <para>
        ///         When a reminder is dismissed for one instance of a Recurring Calendar object, the value of this
        ///         property is used in the calculation of the signal time for the next instance. For details about creating
        ///         Calendar objects, see [MS-OXOCAL] section 3.1.4.1.
        ///     </para>
        ///     Reference: MS-OXORMDR 22.2.1.3 PidLidReminderDelta Property
        /// </remarks>
        public int? ReminderDelta
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Common, Constants.PidLidReminderDelta);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Common, Constants.PidLidReminderDelta, value);
            }
        }

        /// <summary>
        ///     Gets or sets  the initial signal time for Message objects other than Calendar objects.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///      For Calendar objects, the value of this property
        ///      represents the time after which the user would be late; that is, the start time of the appointment.
        ///      Clients MUST set the value in UTC.
        ///     </para>
        ///     Reference: MS-OXORMDR 2.2.1.4 PidLidReminderTime Property
        /// </remarks>
        public DateTime? ReminderTime
        {
            get
            {
                return this.GetTime(PropertySetIdentifier.Common, Constants.PidLidReminderTime);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Common, Constants.PidLidReminderTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the client should respect the values of the ReminderPlaySound property and the ReminderFileParameter property.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXORMDR 2.2.1.5 PidLidReminderOverride Property
        /// </remarks>
        public bool? ReminderOverride
        {
            get
            {
                return this.GetBoolean(PropertySetIdentifier.Common, Constants.PidLidReminderOverride);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Common, Constants.PidLidReminderOverride, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the client should play a sound when the reminder becomes overdue.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXORMDR 2.2.1.6 PidLidReminderPlaySound Property
        /// </remarks>
        public bool? ReminderPlaySound
        {
            get
            {
                return this.GetBoolean(PropertySetIdentifier.Common, Constants.PidLidReminderPlaySound);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Common, Constants.PidLidReminderPlaySound, value);
            }
        }

        /// <summary>
        ///     Gets or sets  the full path (but may specify only the file name) of the sound that a client should play when the
        ///     reminder for the Message object becomes overdue. If this property is not present, the client can use
        ///     a default value.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXORMDR 2.2.1.7 PidLidReminderFileParameter Property
        /// </remarks>
        public string ReminderFileParameter
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidReminderFileParameter);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidReminderFileParameter, value);
            }
        }

        /// <summary>
        ///     Gets or sets the due time that the sender wants upon receipt of a Message object, presumably for an associated work item. 
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXORMDR 2.2.1.8 PidTagReplyTime Property
        /// </remarks>
        public DateTime? ReplyTime
        {
            get
            {
                return this.GetTime(Constants.PidTagReplyTime);
            }

            set
            {
                this.SetTime(Constants.PidTagReplyTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the reminder type value.
        ///     This property should not be set, and its value must be ignored.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXORMDR 2.2.1.9 PidLidReminderType Property
        /// </remarks>
        public int? ReminderType
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Common, Constants.PidLidReminderType);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Common, Constants.PidLidReminderType, value);
            }
        }
    }
}
