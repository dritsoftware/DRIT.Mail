namespace DRIT.Mail.Mapi
{
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// 
    /// </summary>
    public class MapiDelegateInformation : AbstractMapiItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiDelegateInformation"/> class.
        /// </summary>
        public MapiDelegateInformation()
            : this(new StubMapiPropertyReaderWriter())
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiDelegateInformation"/> class.
        /// </summary>
        /// <param name="readerWriter">The reader writer used by the operation.</param>
        internal MapiDelegateInformation(AbstractMapiPropertyReaderWriter readerWriter)
            : base(readerWriter)
        {

        }

        #region Common Properties

        /// <summary>
        ///     Gets or sets the specific type of the Message object.
        /// </summary>
        /// <remarks>
        ///     MUST be set to "IPM.Microsoft.ScheduleData.FreeBusy". 
        /// 
        ///     Reference: MS-OXODLGT 2.2.2.1.1 PidTagMessageClass Property
        /// </remarks>
        public  string MessageClass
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
        ///     Gets or sets the normalized subject of the message, as specified in [MS-OXCMAIL] section 2.2.3.2.6.1. 
        /// </summary>
        /// <remarks>
        ///     MUST be set to "LocalFreebusy".
        ///     
        ///     Reference: MS-OXODLGT 2.2.2.1.2 PidTagNormalizedSubject Property
        /// </remarks>
        public string NormalizedSubject
        {
            get
            {
                return this.GetString(Constants.PidTagNormalizedSubject);
            }

            set
            {
                this.SetString(Constants.PidTagNormalizedSubject,value);
            }
        }

        #endregion

        #region Delegate Information Properties

        /// <summary>
        ///     Gets or sets whether the delegator wants to receive copies of the meeting-related objects that are sent to the delegate.
        /// </summary>
        /// <remarks>
        ///     MUST be set to "IPM.Microsoft.ScheduleData.FreeBusy". 
        /// 
        ///     Reference: MS-OXODLGT 2.2.2.2.1 PidTagScheduleInfoDelegatorWantsCopy Property
        /// </remarks>
        public bool? ScheduleInfoDelegatorWantsCopy
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagScheduleInfoDelegatorWantsCopy);
            }

            set
            {
                this.SetBoolean(Constants.PidTagScheduleInfoDelegatorWantsCopy,value);
            }
        }

        /// <summary>
        ///     Gets or sets whether whether the delegator wants to receive informational updates.
        /// </summary>
        /// <remarks> 
        ///     Reference: MS-OXODLGT 2.2.2.2.2 PidTagScheduleInfoDelegatorWantsInfo Property
        /// </remarks>
        public bool? ScheduleInfoDelegatorWantsInfo
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagScheduleInfoDelegatorWantsInfo);
            }

            set
            {
                this.SetBoolean(Constants.PidTagScheduleInfoDelegatorWantsInfo,value);
            }
        }

        /// <summary>
        ///     Gets or sets the names of the delegates.
        /// </summary>
        /// <remarks> 
        ///     Each entry contains the value of the DisplayName property of each delegate's Address Book object.
        ///     
        ///     This property MAY be accessed and manipulated as a PtypMultipleString8 ([MS-OXCDATA]
        ///     section 2.11.1) property, which can cause a loss of fidelity when converting from Unicode.
        ///     <para>
        ///         Reference: MS-OXODLGT 2.2.2.2.3 PidTagScheduleInfoDelegateNames Property
        ///     </para>
        /// </remarks>
        public string[] ScheduleInfoDelegateNames
        {
            get
            {
                return this.GetMultipleString(Constants.PidTagScheduleInfoDelegateNames);
            }

            set
            {
                this.SetMultipleString(Constants.PidTagScheduleInfoDelegateNames, value);
            }
        }

        /// <summary>
        ///     Gets or sets the names of the delegates.
        /// </summary>
        /// <remarks> 
        ///     Each entry contains the value of the DisplayName property of each delegate's Address Book object.
        ///     <para>
        ///         This property is accessed and manipulated as a PtypMultipleString ([MS-OXCDATA] section 
        ///         2.11.1) property, preserving the fidelity of Unicode information.
        ///     </para>
        ///     <para>
        ///         Reference: MS-OXODLGT 2.2.2.2.4 PidTagScheduleInfoDelegateNamesW Property
        ///     </para>
        /// </remarks>
        public string[] ScheduleInfoDelegateNamesW
        {
            get
            {
                return this.GetMultipleString(Constants.PidTagScheduleInfoDelegateNamesW);
            }

            set
            {
                this.SetMultipleString(Constants.PidTagScheduleInfoDelegateNamesW,value);
            }
        }

        /// <summary>
        ///     Gets or sets the EntryIDs of the delegates.
        /// </summary>
        /// <remarks>     
        ///     Each entry contains the value of the PidTagEntryId property ([MSOXCPERM] section 2.2.4) of each delegate's Address Book object.
        /// 
        ///     Reference: MS-OXODLGT 2.2.2.2.5 PidTagScheduleInfoDelegateEntryIds Property
        /// </remarks>
        public byte[][] ScheduleInfoDelegateEntryIds
        {
            get
            {
                return this.GetMultipleBinary(Constants.PidTagScheduleInfoDelegateEntryIds);
            }

            set
            {
                this.SetMultipleBinary(Constants.PidTagScheduleInfoDelegateEntryIds, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether delegates can view Message objects that are marked as private, meaning the Sensitivity property 
        ///     has a value of 0x00000002.
        /// </summary>
        /// <remarks>     
        ///     Each entry of this property MUST be set to one of the following values.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Flag name</term>
        ///             <term>Value</term>
        ///             <term>Description</term>
        ///         </listheader>
        ///         <item>
        ///             <term>HidePrivate</term>
        ///             <term>0x00000000</term>
        ///             <term>The delegate SHOULD NOT be allowed to view the Message object that is marked as private.</term>
        ///         </item>
        ///         <item>
        ///             <term>ShowPrivate</term>
        ///             <term>0x00000001</term>
        ///             <term>The delegate SHOULD be allowed to view the Message object that is marked as private.</term>
        ///         </item>
        ///     </list>
        ///     Reference: MS-OXODLGT 2.2.2.2.6 PidTagDelegateFlags Property
        /// </remarks>
        public int[] DelegateFlags
        {
            get
            {
                return this.GetMultipleInteger32(Constants.PidTagDelegateFlags);
            }

            set
            {
                this.SetMultipleInteger32(Constants.PidTagDelegateFlags, value);    
            }
        }

        /// <summary>
        ///     Gets or sets a value which is set to TRUE by the client, regardless of user input.
        /// </summary>
        /// <remarks> 
        ///     Reference: MS-OXODLGT 2.2.2.2.7 PidTagScheduleInfoDontMailDelegates Property
        /// </remarks>
        public bool? ScheduleInfoDontMailDelegates
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagScheduleInfoDontMailDelegates);
            }

            set
            {
                this.SetBoolean(Constants.PidTagScheduleInfoDontMailDelegates, value);
            }
        }
        #endregion

        #region MS-OXOCAL 2.2.12 Delegate Information Object

        /// <summary>
        ///     Gets a value which is used to calculate the start and end dates of the range of free/busy status data to be published to the public folders, 
        ///     as specified in [MS-OXOPFFB]..
        /// </summary>
        /// <remarks>
        ///     The value of this property MUST be greater than or equal to 
        ///     0x00000000 and less than or equal to 0x00000024. This property is not required. 
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.12.1 PidTagFreeBusyCountMonths Property
        ///     </para>
        /// </remarks>
        public int? FreeBusyCountMonths
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagFreeBusyCountMonths);
            }

            set
            {
                this.SetInteger32(Constants.PidTagFreeBusyCountMonths,value);
            }
        }

        /// <summary>
        ///     Gets or sets whether a client or server SHOULD automatically respond to all meeting requests for the attendee or Resource object.
        /// </summary>
        /// <remarks>
        ///     The response MUST be acceptance, unless an 
        ///     additional constraint specified by the ScheduleInfoDisallowRecurringAppts or ScheduleInfoDisallowOverlappingAppts property is met. 
        ///     A value of FALSE or the absence of this property indicates that a client or server does not 
        ///     automatically accept meeting requests. This property is not required. 
        ///     <para>
        ///         Reference: MS-OXODLGT 2.2.12.2 PidTagScheduleInfoAutoAcceptAppointments Property
        ///     </para>
        /// </remarks>
        public bool? ScheduleInfoAutoAcceptAppointments
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagScheduleInfoAutoAcceptAppointments);
            }

            set
            {
                this.SetBoolean(Constants.PidTagScheduleInfoAutoAcceptAppointments, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating when automatically responding to 
        ///     meeting requests, a client or server should decline Meeting Request objects that represent a recurring 
        ///     series. A value of FALSE or the absence of this property indicates that recurring meetings are 
        ///     accepted.
        /// </summary>
        /// <remarks>
        ///     The ScheduleInfoDisallowRecurringAppts property is 
        ///     only meaningful when the value of the ScheduleInfoAutoAcceptAppointments property 
        ///     is TRUE. This property is not required. 
        /// 
        ///     Reference: MS-OXODLGT 2.2.12.3 PidTagScheduleInfoDisallowRecurringAppts Property
        /// </remarks>
        public bool? ScheduleInfoDisallowRecurringAppts
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagScheduleInfoDisallowRecurringAppts);
            }

            set
            {
                this.SetBoolean(Constants.PidTagScheduleInfoDisallowRecurringAppts, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating when automatically responding to 
        ///     meeting requests, a client or server declines instances that overlap with previously scheduled 
        ///     events.  A value of FALSE or the absence of this property indicates that overlapping instances are 
        ///     accepted.
        /// </summary>
        /// <remarks>
        ///     The ScheduleInfoDisallowOverlappingAppts property is 
        ///     only meaningful when the value of the ScheduleInfoAutoAcceptAppointments property 
        ///     is TRUE. This property is not required. 
        /// 
        ///     Reference: MS-OXODLGT 2.2.12.4 PidTagScheduleInfoDisallowOverlappingAppts Property
        /// </remarks>
        public bool? ScheduleInfoDisallowOverlappingAppts
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagScheduleInfoDisallowOverlappingAppts);
            }

            set
            {
                this.SetBoolean(Constants.PidTagScheduleInfoDisallowOverlappingAppts, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of tombstones.
        /// </summary>
        /// <remarks>
        ///     This property is not required. If this property does not exist when a meeting is declined by the delegator or the 
        ///     delegate, it MUST be created. 
        /// 
        ///     Reference: MS-OXOCAL 2.2.12.5 PidTagScheduleInfoAppointmentTombstone Property
        /// </remarks>
        public byte[] ScheduleInfoAppointmentTombstone
        {
            get
            {
                return this.GetBinary(Constants.PidTagScheduleInfoAppointmentTombstone);
            }

            set
            {
                this.SetBinary(Constants.PidTagScheduleInfoAppointmentTombstone, value);
            }
        }
        #endregion
    }
}
