namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// Provides mapi exception embedded message functionality.
    /// </summary>
    public class MapiExceptionEmbeddedMessage : MapiMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiExceptionEmbeddedMessage"/> class.
        /// </summary>
        public MapiExceptionEmbeddedMessage():this(new StubMapiPropertyReaderWriter())
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiExceptionEmbeddedMessage"/> class.
        /// </summary>
        /// <param name="mapiPropertyReaderWriter">The mapi property reader writer used by the operation.</param>
        internal MapiExceptionEmbeddedMessage(AbstractMapiPropertyReaderWriter mapiPropertyReaderWriter)
            : base(mapiPropertyReaderWriter)
        {
           
        }

        /// <summary>
        ///     Gets or sets the specific type of the Message object.
        /// </summary>
        /// <remarks>
        ///     The value of the PidTagMessageClass property ([MS-OXCMSG] section 2.2.1.3) MUST be 
        ///     "IPM.OLE.CLASS.{00061055-0000-0000-C000-000000000046}".
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.10.2.1 PidTagMessageClass Property
        ///     </para>
        /// </remarks>
        public override string MessageClass
        {
            get
            {
                return this.GetString(Constants.PidTagMessageClass);
            }

            set
            {
                this.SetString(Constants.PidTagMessageClass, value);
            }
        }

        /// <summary>     
        ///     Gets or sets the start date and time of the exception and is specified in UTC.
        /// </summary>
        /// <remarks> 
        ///     MUST exist on an Exception object, 
        ///     even if the exception has the same end date and time as the instance in the recurring series to 
        ///     which it corresponds. 
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.10.2.3 PidLidAppointmentStartWhole Property
        ///     </para>
        /// </remarks>
        public DateTime? AppointmentStartWhole
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentStartWhole);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentStartWhole, value);
            }
        }

        /// <summary>     
        ///     Gets or sets the end date and time of the exception and is specified in UTC..
        /// </summary>
        /// <remarks>
        ///     MUST exist on an Exception object, 
        ///     even if the exception has the same end date and time as the instance in the recurring series to 
        ///     which it corresponds.
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.10.2.4 PidLidAppointmentEndWhole Property
        ///     </para>
        /// </remarks>
        public DateTime? AppointmentEndWhole
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentEndWhole);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentEndWhole, value);
            }
        }


        /// <summary>     
        ///     Gets the the date and time within the recurrence pattern that the exception will replace.
        /// </summary>
        /// <remarks>
        ///     The value is specified in UTC. This 
        ///     property allows the Exception Attachment object to be found for a particular instance.
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.10.2.5 PidLidExceptionReplaceTime Property
        ///     </para>
        /// </remarks>
        public DateTime? ExceptionReplaceTime
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Appointment, Constants.PidLidExceptionReplaceTime);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Appointment, Constants.PidLidExceptionReplaceTime, value);
            }
        }

        /// <summary>     
        ///     Gets or sets whether the Exception Embedded Message object has a body that differs from the Recurring 
        ///     Calendar object.
        /// </summary>
        /// <remarks>
        ///     If the value of this property is TRUE, the Exception Embedded Message object
        ///     MUST have a body. If the value of this property is FALSE, or if the property does not exist, a client 
        ///     or server obtains the body from the Recurring Calendar object.
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.10.2.6 PidLidFExceptionalBody Property
        ///     </para>
        /// </remarks>
        public bool? FExceptionalBody
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Appointment, Constants.PidLidFExceptionalBody);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidFExceptionalBody, value);
            }
        }

        /// <summary>     
        ///     Gets or sets whether whether invitations have been sent for the meeting that this Meeting object represents.
        /// </summary>
        /// <remarks>
        ///     If a meeting request has been sent for an exception but not for the recurring series, the value of this property on 
        ///     the Recurring Calendar object will still be FALSE, but the value on the Exception Embedded Message 
        ///     object will be TRUE.
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.10.2.7 PidLidFInvited Property
        ///     </para>
        /// </remarks>
        public bool? FInvited
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Appointment, Constants.PidLidFInvited);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidFInvited,value);
            }
        }
    }
}
