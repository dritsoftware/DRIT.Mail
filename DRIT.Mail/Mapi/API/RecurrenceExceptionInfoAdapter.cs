namespace DRIT.Mail.Mapi.API
{
    using System;
    using DRIT.Mail.Mapi.Structures.OXOCAL;
    using DRIT.Mail.Pst.Shared.Date;

    /// <summary>
    /// Provides recurrence exception info adapter functionality.
    /// </summary>
    public class RecurrenceExceptionInfoAdapter
    {
        private ExceptionInfo _exceptionInfo;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecurrenceExceptionInfoAdapter"/> class.
        /// </summary>
        /// <param name="exceptionInfo">The exception info used by the operation.</param>
        internal RecurrenceExceptionInfoAdapter(ExceptionInfo exceptionInfo)
        {
            this._exceptionInfo = exceptionInfo;
        }

        /// <summary>
        /// Gets or sets the original start date value.
        /// </summary>
        public DateTime OriginalStartDate
        {
            get
            {
                return DateTimeExtensionMethods.ConvertToDateTimeFromMinutesSince1601(this._exceptionInfo.OriginalStartDate);
            }

            set
            {
                this._exceptionInfo.OriginalStartDate = DateTimeExtensionMethods.ConvertToMinutesSince1601(value);
            }
        }

        /// <summary>
        /// Gets or sets the start date time value.
        /// </summary>
        public DateTime StartDateTime
        {
            get
            {
                return DateTimeExtensionMethods.ConvertToDateTimeFromMinutesSince1601(this._exceptionInfo.StartDateTime);
            }

            set
            {
                this._exceptionInfo.StartDateTime = DateTimeExtensionMethods.ConvertToMinutesSince1601(value);
            }
        }

        /// <summary>
        /// Gets or sets the end date value.
        /// </summary>
        public DateTime EndDate
        {
            get
            {
                return DateTimeExtensionMethods.ConvertToDateTimeFromMinutesSince1601(this._exceptionInfo.EndDateTime);
            }

            set
            {
                this._exceptionInfo.EndDateTime = DateTimeExtensionMethods.ConvertToMinutesSince1601(value);
            }
        }
    }
}
