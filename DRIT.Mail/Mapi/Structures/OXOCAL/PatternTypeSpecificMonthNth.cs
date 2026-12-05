namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using System;

    /// <summary>
    ///     Represents day flags and occurrence of the recurrence's days for a MonthNth or HjMonthNth recurrence pattern.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXOCAL 2.2.1.44.1.6 PatternTypeSpecific MonthNth
    /// </remarks>
    internal class PatternTypeSpecificMonthNth : PatternTypeSpecificWeek
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PatternTypeSpecificMonthNth"/> class.
        /// </summary>
        /// <param name="recurrencePatternStructure">The recurrence pattern structure used by the operation.</param>
        public PatternTypeSpecificMonthNth(RecurrencePatternStructure recurrencePatternStructure)
            : base(recurrencePatternStructure)
        {
        }

        /// <summary>
        /// Gets or sets the days value value.
        /// </summary>
        protected override uint DaysValue
        {
            get
            {
                return BitConverter.ToUInt32(this._recurrencePatternStructure.PatternTypeSpecific, 0);
            }

            set
            {
                var daysBytes = BitConverter.GetBytes(value);
                Array.Copy(daysBytes, 0, this._recurrencePatternStructure.PatternTypeSpecific,0,4);
            }
        }

        /// <summary>
        /// Gets or sets the recurrence days occurence value.
        /// </summary>
        public RecurrenceDaysOccurence RecurrenceDaysOccurence
        {
            get
            {
                return (RecurrenceDaysOccurence)BitConverter.ToUInt32(this._recurrencePatternStructure.PatternTypeSpecific, 4);
            }

            set
            {
                var bytes = BitConverter.GetBytes((uint)value);
                Array.Copy(bytes, 0, this._recurrencePatternStructure.PatternTypeSpecific, 4, 4);
            }
        }
    }
}
