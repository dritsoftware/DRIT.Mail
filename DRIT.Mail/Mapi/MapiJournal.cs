namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///    Represents a class which is used to track activity related to a meeting, task, contact, or application file.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Activity on a file such as a spreadsheet or word-processing document can also be tracked. This protocol 
    ///         defines a Journal object to represent a journal entry that contains a log of the activity. The 
    ///         properties of a Journal object specify the name of the activity, the duration, any contacts (3) that 
    ///         are associated with the activity, and other details.
    ///     </para> 
    ///     <para>
    ///         Reference: MS-OXOJRNL
    ///     </para>
    /// </remarks>
    public class MapiJournal : MapiMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiJournal"/> class.
        /// </summary>
        public MapiJournal():this(new StubMapiPropertyReaderWriter())
        {
            
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiJournal"/> class.
        /// </summary>
        /// <param name="mapiPropertyReaderWriter">The mapi property reader writer used by the operation.</param>
        internal MapiJournal(AbstractMapiPropertyReaderWriter mapiPropertyReaderWriter)
            : base(mapiPropertyReaderWriter)
        {
           
        }
        

        /// <summary>
        ///     Gets or sets the name of the activity that is being recorded.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOJRNL 2.2.1.1 PidLidLogType Property
        /// </remarks>
        public string LogType
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Log, Constants.PidLidLogType);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Log, Constants.PidLidLogType, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that describes the activity that is being recorded.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOJRNL 2.2.1.2 PidLidLogTypeDesc Property
        /// </remarks>
        public string LogTypeDesc
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Log, Constants.PidLidLogTypeDesc);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Log, Constants.PidLidLogTypeDesc, value);
            }
        }

        /// <summary>
        ///     Gets or sets the time, in Coordinated Universal Time (UTC), at which the activity began.
        /// </summary>
        /// <remarks>
        ///     The value of this property MUST be equal to the value of the CommonStart property.
        ///     <para>
        ///         Reference: MS-OXOJRNL 2.2.1.3 PidLidLogStart Property
        ///     </para>
        /// </remarks>
        public DateTime? LogStart
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Log, Constants.PidLidLogStart);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Log, Constants.PidLidLogStart, value);
            }
        }

        /// <summary>
        ///     Gets or sets the time, in Coordinated Universal Time (UTC), at which the activity ended.
        /// </summary>
        /// <remarks>
        ///     The value of this property MUST be equal to the value of the CommonEnd property and therefore greater than or equal to the LogStart property.
        ///     <para>
        ///         Reference: MS-OXOJRNL 2.2.1.4 PidLidLogEnd Property
        ///     </para>
        /// </remarks>
        public DateTime? LogEnd
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Log, Constants.PidLidLogEnd);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Log, Constants.PidLidLogEnd, value);
            }
        }
    }
}
