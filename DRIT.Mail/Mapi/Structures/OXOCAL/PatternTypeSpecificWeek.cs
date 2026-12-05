namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using DRIT.Mail.Pst.Shared.Bytes;
    using System;

    /// <summary>
    ///     Represents day flags for a weekly recurrence pattern.
    /// </summary>
    /// <remarks>
    ///     Reference: 2.2.1.44.1.4 PatternTypeSpecific Week
    /// </remarks>
    internal class PatternTypeSpecificWeek
    {
        /// <summary>
        /// Stores the recurrence pattern structure value used by this type.
        /// </summary>
        protected RecurrencePatternStructure _recurrencePatternStructure;

        /// <summary>
        /// Initializes a new instance of the <see cref="PatternTypeSpecificWeek"/> class.
        /// </summary>
        /// <param name="recurrencePatternStructure">The recurrence pattern structure used by the operation.</param>
        public PatternTypeSpecificWeek(RecurrencePatternStructure recurrencePatternStructure)
        {
            this._recurrencePatternStructure = recurrencePatternStructure;
        }

        /// <summary>
        /// Gets or sets the days value value.
        /// </summary>
        protected virtual uint DaysValue
        {
            get
            {
                if (this._recurrencePatternStructure.PatternTypeSpecific == null)
                {
                    return 0;
                }
                return BitConverter.ToUInt32(this._recurrencePatternStructure.PatternTypeSpecific,0);
            }

            set
            {
                this._recurrencePatternStructure.PatternTypeSpecific = BitConverter.GetBytes(value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the event occurs on Saturday.
        /// </summary>
        /// <remarks>
        ///     Sa (1 bit): (0x00000040) 
        /// </remarks>
        public bool Saturday
        {
            get
            {
                return BitManipulation.GetBit(this.DaysValue, 1);
            }

            set
            {
                this.DaysValue = BitManipulation.SetBit(this.DaysValue, 1, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the event occurs on Friday.
        /// </summary>
        /// <remarks>
        ///     F (1 bit): (0x00000020)  
        /// </remarks>
        public bool Friday
        {
            get
            {
                return BitManipulation.GetBit(this.DaysValue, 2);
            }

            set
            {
                this.DaysValue = BitManipulation.SetBit(this.DaysValue, 2, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the event occurs on Thursday.
        /// </summary>
        /// <remarks>
        ///     Th (1 bit): (0x00000010)  
        /// </remarks>
        public bool Thursday
        {
            get
            {
                return BitManipulation.GetBit(this.DaysValue, 3);
            }

            set
            {
                this.DaysValue = BitManipulation.SetBit(this.DaysValue, 3, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the event occurs on Wednesday.
        /// </summary>
        /// <remarks>
        ///     W (1 bit): (0x00000008) 
        /// </remarks>
        public bool Wednesday
        {
            get
            {
                return BitManipulation.GetBit(this.DaysValue, 4);
            }

            set
            {
                this.DaysValue = BitManipulation.SetBit(this.DaysValue, 4, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the event occurs on Tuesday.
        /// </summary>
        /// <remarks>
        ///     Tu (1 bit): (0x00000004)   
        /// </remarks>
        public bool Tuesday
        {
            get
            {
                return BitManipulation.GetBit(this.DaysValue, 5);
            }

            set
            {
                this.DaysValue = BitManipulation.SetBit(this.DaysValue, 5, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the event occurs on Monday.
        /// </summary>
        /// <remarks>
        ///     M (1 bit): (0x00000002)  
        /// </remarks>
        public bool Monday
        {
            get
            {
                return BitManipulation.GetBit(this.DaysValue, 6);
            }

            set
            {
                this.DaysValue = BitManipulation.SetBit(this.DaysValue, 6, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the event occurs on Sunday.
        /// </summary>
        /// <remarks>
        ///     Su (1 bit): (0x00000001)  
        /// </remarks>
        public bool Sunday
        {
            get
            {
                return BitManipulation.GetBit(this.DaysValue, 7);
            }

            set
            {
                this.DaysValue = BitManipulation.SetBit(this.DaysValue, 7, value);
            }
        }

        /// <summary>
        /// Sets the day of week.
        /// </summary>
        /// <param name="dayOfWeek">The day of week used by the operation.</param>
        public void SetDayOfWeek(DayOfWeek dayOfWeek)
        {
            //TODO Test
            BitManipulation.SetBit(this.DaysValue, (int)dayOfWeek % 7, true);
        }
    }
}
