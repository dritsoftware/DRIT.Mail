namespace DRIT.Mail.Mapi.API.Calendar
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.Shared.Bytes;

    /// <summary>
    ///     Represents flags in the RecipientFlags property value.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXOCAL 2.2.4.10.1 PidTagRecipientFlags Property
    /// </remarks>
    public class RecipientFlags
    {
        private MapiRecipient _mapiRecipient;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecipientFlags"/> class.
        /// </summary>
        /// <param name="mapiRecipient">The mapi recipient used by the operation.</param>
        public RecipientFlags(MapiRecipient mapiRecipient)
        {
            _mapiRecipient = mapiRecipient;

        }

        /// <summary>
        /// Gets or sets the value; a value that is not set is 0, and reading does not set it.
        /// </summary>
        public int Value
        {
            get
            {
                return _mapiRecipient.RecipientFlags ?? 0;
            }

            set
            {
                _mapiRecipient.RecipientFlags = value;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this object has value.
        /// </summary>
        public bool HasValue
        {
            get
            {
                return _mapiRecipient.RecipientFlags.HasValue;
            }
        }

        /// <summary>
        ///    Gets or sets whether the recipient is a sendable attendee.
        /// </summary>
        /// <remarks>
        ///     A - recipSendable (1 bit)
        /// </remarks>
        public bool Sendable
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
        ///    Gets or sets whether the recipient is the meeting organizer.
        /// </summary>
        /// <remarks>
        ///     B - recipOrganizer (1 bit)
        /// </remarks>
        public bool MeetingOrganizer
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
        /// Gets or sets the exceptional response value.
        /// </summary>
        public bool ExceptionalResponse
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
        /// Gets or sets the exceptional deleted value.
        /// </summary>
        public bool ExceptionalDeleted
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
        /// Gets or sets the original value.
        /// </summary>
        public bool Original
        {
            get
            {
                return BitManipulation.GetBit(Value, 8);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 8, value);
            }
        }
    }
}
