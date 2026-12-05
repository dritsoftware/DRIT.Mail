namespace DRIT.Mail.Mapi.API
{
    using System;
    using System.Collections.Generic;
    using DRIT.Mail.Mapi.Structures.OXOCAL;
    using DRIT.Mail.Pst.Shared.Date;

    /// <summary>
    /// Provides recurrence pattern structure adapter functionality.
    /// </summary>
    public class RecurrencePatternStructureAdapter
    {
        private RecurrencePatternStructure _recurrencePatternStructure;
        
        /// <summary>
        /// Initializes a new instance of the <see cref="RecurrencePatternStructureAdapter"/> class.
        /// </summary>
        /// <param name="recurrencePatternStructure">The recurrence pattern structure used by the operation.</param>
        internal RecurrencePatternStructureAdapter(RecurrencePatternStructure recurrencePatternStructure)
        {
            this._recurrencePatternStructure = recurrencePatternStructure;


            this._deletedDateTimes = new UIntDateTimeListAdapter(this._recurrencePatternStructure.DeletedInstanceDates,this.SetDeletedInstanceCount);
            this._modifiedDateTimes = new UIntDateTimeListAdapter(this._recurrencePatternStructure.ModifiedInstanceDates,this.SetModifiedInstanceCount);
        }

        /// <summary>
        /// Gets or sets the start date value.
        /// </summary>
        public DateTime StartDate
        {
            get
            {
                return DateTimeExtensionMethods.ConvertToDateTimeFromMinutesSince1601(this._recurrencePatternStructure.StartDate);
            }

            set
            {
                this._recurrencePatternStructure.StartDate = DateTimeExtensionMethods.ConvertToMinutesSince1601(value);
            }
        }

        /// <summary>
        /// Gets or sets the end date value.
        /// </summary>
        public DateTime EndDate
        {
            get
            {
                return DateTimeExtensionMethods.ConvertToDateTimeFromMinutesSince1601(this._recurrencePatternStructure.EndDate);
            }

            set
            {
                this._recurrencePatternStructure.EndDate = DateTimeExtensionMethods.ConvertToMinutesSince1601(value);
            }
        }

        private UIntDateTimeListAdapter _deletedDateTimes;

        /// <summary>
        /// Gets or sets the deleted date times value.
        /// </summary>
        public IList<DateTime> DeletedDateTimes
        {
            get
            {
                return this._deletedDateTimes;
            }
        }

        private void SetDeletedInstanceCount(uint count)
        {
            this._recurrencePatternStructure.DeletedInstanceCount = count;
        }

        private UIntDateTimeListAdapter _modifiedDateTimes;

        /// <summary>
        /// Gets or sets the modified date times value.
        /// </summary>
        public IList<DateTime> ModifiedDateTimes
        {
            get
            {
                return this._modifiedDateTimes;
            }
        }

        private void SetModifiedInstanceCount(uint count)
        {
            this._recurrencePatternStructure.ModifiedInstanceCount = count;
        }
 
    }
}
