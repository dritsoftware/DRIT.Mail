namespace DRIT.Mail.Mapi.API
{
    using System;
    using DRIT.Mail.Mapi.Structures.OXOCAL;
    using DRIT.Mail.Pst.Shared.Date;

    /// <summary>
    /// Represents the RecurrenceExceptionInfoAdapter class.
    /// </summary>
    public class RecurrenceExceptionInfoAdapter
    {
        private ExceptionInfo _exceptionInfo;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecurrenceExceptionInfoAdapter"/> class.
        /// </summary>
        internal RecurrenceExceptionInfoAdapter(ExceptionInfo exceptionInfo)
        {
            this._exceptionInfo = exceptionInfo;
        }

        /// <summary>
        /// The OriginalStartDate method.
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
        /// The StartDateTime method.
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
        /// The EndDate method.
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
