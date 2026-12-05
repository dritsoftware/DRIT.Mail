namespace DRIT.Mail.Mapi.API.Calendar
{
    using DRIT.Mail.Pst.Shared.Bytes;
    using System;

    /// <summary>
    /// Provides change highlight flags functionality.
    /// </summary>
    public class ChangeHighlightFlags
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeHighlightFlags"/> class.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public ChangeHighlightFlags(int value)
        {
            Value = value;
        }

        /// <summary>
        /// Gets or sets the value value.
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        ///     Gets or sets whether the AppointmentStartWhole property has changed.
        /// </summary>
        public bool AppointmentStartWholePropertyChanged
        {
            get
            {
                return BitManipulation.GetBit(Value, 0);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 0, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the AppointmentEndWhole property has changed.
        /// </summary>
        public bool AppointmentEndWholePropertyChanged
        {
            get
            {
                return BitManipulation.GetBit(Value, 1);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 1, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the recurrence pattern has changed.
        /// </summary>
        public bool RecurrencePatternChanged
        {
            get
            {
                return BitManipulation.GetBit(Value, 2);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 2, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the Location property has changed.
        /// </summary>
        public bool LocationPropertyChanged
        {
            get
            {
                return BitManipulation.GetBit(Value, 3);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 3, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the NormalizedSubject property has changed.
        /// </summary>
        public bool NormalizedSubjectPropertyChanged
        {
            get
            {
                return BitManipulation.GetBit(Value, 4);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 4, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether one or more required attendees were added.
        /// </summary>
        public bool RequiredAttendeesAdded
        {
            get
            {
                return BitManipulation.GetBit(Value, 5);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 5, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether one or more optional attendees were added.
        /// </summary>
        public bool OptionalAttendeesAdded
        {
            get
            {
                return BitManipulation.GetBit(Value, 6);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 6, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the body was modified.
        /// </summary>
        public bool BodyModified
        {
            get
            {
                return BitManipulation.GetBit(Value, 7);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 7, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether either the ResponseRequested property or the ReplyRequested property has changed.
        /// </summary>
        public bool ResponseOrReplyRequestedPropertyChanged
        {
            get
            {
                return BitManipulation.GetBit(Value, 9);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 9, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the AppointmentNotAllowPropose property has changed.
        /// </summary>
        public bool AppointmentNotAllowProposePropertyChanged
        {
            get
            {
                return BitManipulation.GetBit(Value, 10);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 10, value);
            }
        }
    }
}
