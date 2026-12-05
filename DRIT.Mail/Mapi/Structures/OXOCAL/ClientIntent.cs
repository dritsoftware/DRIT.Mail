namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using DRIT.Mail.Pst.Shared.Bytes;

    /// <summary>
    ///     Represents flag on the ClientIntentProperty
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property
    /// </remarks>
    internal class ClientIntent
    {
        private MapiAppointment _mapiAppointment;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientIntent"/> class.
        /// </summary>
        /// <param name="mapiAppointment">The mapi appointment used by the operation.</param>
        public ClientIntent(MapiAppointment mapiAppointment)
        {
            this._mapiAppointment = mapiAppointment;
            if (!this._mapiAppointment.ClientIntent.HasValue)
            {
                this.Value = 0;
            }
        }

        /// <summary>
        /// Gets or sets the value value.
        /// </summary>
        public int Value
        {
            get
            {
                return this._mapiAppointment.ClientIntent.Value;
            }

            set
            {
                this._mapiAppointment.ClientIntent = value;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this object has value.
        /// </summary>
        public bool HasValue
        {
            get
            {
                return this._mapiAppointment.ClientIntent.HasValue;
            }
        }

        /// <summary>
        ///     Gets or sets whether the user is the owner of the Meeting object's Calendar folder. If this bit
        ///     is set, the ciDelegate bit SHOULD NOT be set.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property A - ciManager (1 bit)
        /// </remarks>
        public bool Manager
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 0);
            }

            set
            {
                this.Value = BitManipulation.SetBit(this.Value, 0, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the user is a delegate acting on a Meeting object in a delegator's Calendar folder.
        ///     If this bit is set, the ciManager bit SHOULD NOT be set.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property B - ciDelegate (1 bit)
        /// </remarks>
        public bool Delegate
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 1);
            }

            set
            {
                this.Value = BitManipulation.SetBit(this.Value, 1, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the user deleted the Meeting object with no response sent to the organizer.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property C - ciDeletedWithNoResponse (1 bit)
        /// </remarks>
        public bool DeletedWithNoResponse
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 2);
            }

            set
            {
                this.Value = BitManipulation.SetBit(this.Value, 2, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the user deleted an exception to a recurring series with no response sent to the organizer.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property D - ciDeletedExceptionWithNoResponse (1 bit)
        /// </remarks>
        public bool DeletedExceptionWithNoResponse
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 3);
            }

            set
            {
                this.Value = BitManipulation.SetBit(this.Value, 3, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the user tentatively accepted the meeting request.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property E - ciRespondedTentative (1 bit)
        /// </remarks>
        public bool RespondedTentative
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 4);
            }

            set
            {
                this.Value = BitManipulation.SetBit(this.Value, 4, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the user accepted the meeting request.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property F - ciRespondedAccept (1 bit)
        /// </remarks>
        public bool RespondedAccept 
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 5);
            }

            set
            {
                this.Value = BitManipulation.SetBit(this.Value, 5, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the user declined the meeting request.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property G - ciRespondedDecline (1 bit)
        /// </remarks>
        public bool RespondedDecline
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 6);
            }

            set
            {
                this.Value = BitManipulation.SetBit(this.Value, 6, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the user modified the start time.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property H - ciModifiedStartTime (1 bit)
        /// </remarks>
        public bool ModifiedStartTime
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 7);
            }

            set
            {
                this.Value = BitManipulation.SetBit(this.Value, 7, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the user modified the end time.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property I - ciModifiedEndTime (1 bit)
        /// </remarks>
        public bool ModifiedEndTime
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 8);
            }

            set
            {
                this.Value = BitManipulation.SetBit(this.Value, 8, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the user changed the location of the meeting.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property J - ciModifiedLocation (1 bit)
        /// </remarks>
        public bool ModifiedLocation
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 9);
            }

            set
            {
                this.Value = BitManipulation.SetBit(this.Value, 9, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the user declined an exception to a recurring series.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property K - ciRespondedExceptionDecline (1 bit)
        /// </remarks>
        public bool RespondedExceptionDecline
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 10);
            }

            set
            {
                this.Value = BitManipulation.SetBit(this.Value, 10, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the user canceled a meeting request.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property L - ciCanceled (1 bit)
        /// </remarks>
        public bool Canceled
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 11);
            }

            set
            {
                this.Value = BitManipulation.SetBit(this.Value, 11, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the user canceled an exception to a recurring series.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property M - ciExceptionCanceled (1 bit)
        /// </remarks>
        public bool ExceptionCanceled
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 12);
            }

            set
            {
                this.Value = BitManipulation.SetBit(this.Value, 12, value);
            }
        }
    }
}
