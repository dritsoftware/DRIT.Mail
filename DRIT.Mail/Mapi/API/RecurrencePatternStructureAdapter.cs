namespace DRIT.Mail.Mapi.API
{
    using System;
    using System.Collections.Generic;
    using DRIT.Mail.Mapi.Structures.OXOCAL;
    using DRIT.Mail.Pst.Shared.Date;

    /// <summary>
    /// Represents the RecurrencePatternStructureAdapter class.
    /// </summary>
    public class RecurrencePatternStructureAdapter
    {
        private RecurrencePatternStructure _recurrencePatternStructure;
        
        /// <summary>
        /// Initializes a new instance of the <see cref="RecurrencePatternStructureAdapter"/> class.
        /// </summary>
        internal RecurrencePatternStructureAdapter(RecurrencePatternStructure recurrencePatternStructure)
        {
            this._recurrencePatternStructure = recurrencePatternStructure;


            this._deletedDateTimes = new UIntDateTimeListAdapter(this._recurrencePatternStructure.DeletedInstanceDates,this.SetDeletedInstanceCount);
            this._modifiedDateTimes = new UIntDateTimeListAdapter(this._recurrencePatternStructure.ModifiedInstanceDates,this.SetModifiedInstanceCount);
        }

        /// <summary>
        /// The StartDate method.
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
        /// The EndDate method.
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
        /// The DeletedDateTimes method.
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
        /// The ModifiedDateTimes method.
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
