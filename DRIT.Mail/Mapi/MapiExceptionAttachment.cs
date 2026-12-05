namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXOCAL 2.2.10.1 Exception Attachment Object
    /// </remarks>
    public class MapiExceptionAttachment : MapiMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiExceptionAttachment"/> class.
        /// </summary>
        public MapiExceptionAttachment():this(new StubMapiPropertyReaderWriter())
        {
            
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiExceptionAttachment"/> class.
        /// </summary>
        /// <param name="mapiPropertyReaderWriter">The mapi property reader writer used by the operation.</param>
        internal MapiExceptionAttachment(AbstractMapiPropertyReaderWriter mapiPropertyReaderWriter)
            : base(mapiPropertyReaderWriter)
        {
           
        }

        /// <summary>     
        ///     Gets or sets whether an Attachment object is hidden from the end user.
        /// </summary>
        /// <remarks> 
        ///     MUST be TRUE.
        ///     Reference: MS-OXOCAL 2.2.10.1.1 PidTagAttachmentHidden Property
        /// </remarks>
        public bool? AttachmentHidden
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagAttachmentHidden);
            }

            set
            {
                this.SetBoolean(Constants.PidTagAttachmentHidden, value);
            }
        }

        /// <summary>     
        ///     Gets or sets a value that indicates special handling for an Attachment object.
        /// </summary>
        /// <remarks> 
        ///     MUST include the afException flag (0x00000002).
        ///     Reference: MS-OXOCAL 2.2.10.1.2 PidTagAttachmentFlags Property
        ///     MS-OXPROPS 2.589 PidTagAttachmentFlags
        /// </remarks>
        public int? AttachmentFlags
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAttachmentFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAttachmentFlags, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that represents the way the contents of an attachment are accessed.
        /// </summary>
        /// <remarks>
        ///     MUST be afEmbeddedMessage (0x00000005), which indicates that the exception data in the 
        ///     PidTagAttachDataObject property ([MS-OXCMSG] section 2.2.2.8) is an Embedded Message 
        ///     object.
        ///     Reference: MS-OXOCAL 2.2.10.1.3 PidTagAttachMethod Property
        ///     MS-OXPROPS 2.592 PidTagAttachMethod 
        /// </remarks>
        public int? AttachMethod
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAttachMethod);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAttachMethod, value);    
            }
        }

        /// <summary>     
        ///     Gets the start date and time of the exception in the local time zone of the computer when the exception is 
        ///     created.
        /// </summary>
        /// <remarks>
        ///     This property is informational and cannot be relied on for critical information because if a user 
        ///     changes the client computer's time zone after this property is written, the value of this property will 
        ///     no longer match what is expected by the client.
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.10.1.4 PidTagExceptionStartTime Property
        ///     </para>
        /// </remarks>
        public DateTime? ExceptionStartTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagExceptionStartTime);
            }

            set
            {
                this.SetTime(Constants.PidTagExceptionStartTime, value);
            }
        }

        /// <summary>     
        ///     Gets or sets the end date and time of the exception in the local time zone of the computer when the exception is 
        ///     created.
        /// </summary>
        /// <remarks>
        ///     This property is informational and cannot be relied on for critical information because if a user 
        ///     changes the client computer's time zone after this property is written, the value of this property will 
        ///     no longer match what is expected by the client.
        /// 
        ///     Reference: MS-OXOCAL 2.2.10.1.5 PidTagExceptionEndTime Property
        /// </remarks>
        public DateTime? ExceptionEndTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagExceptionEndTime);
            }

            set
            {
                this.SetTime(Constants.PidTagExceptionEndTime, value);
            }
        }

        /// <summary>     
        ///     Gets or sets the original date and time at which the instance in the recurrence pattern would have occurred if it 
        ///     were not an exception.
        /// </summary>
        /// <remarks>
        ///     This value is specified in UTC.
        /// 
        ///     Reference: MS-OXOCAL 2.2.10.1.5 PidTagExceptionEndTime Property
        /// </remarks>
        public DateTime? ExceptionReplaceTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagExceptionReplaceTime);
            }

            set
            {
                this.SetTime(Constants.PidTagExceptionReplaceTime,value);
            }
        }
    }
}
