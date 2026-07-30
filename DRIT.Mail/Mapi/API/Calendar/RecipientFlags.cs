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
        public RecipientFlags(MapiRecipient mapiRecipient)
        {
            _mapiRecipient = mapiRecipient;

            if (!_mapiRecipient.RecipientFlags.HasValue)
            {
                _mapiRecipient.RecipientFlags = 0;
            }
        }

        /// <summary>
        /// The Value method.
        /// </summary>
        public int Value
        {
            get
            {
                return _mapiRecipient.RecipientFlags.Value;
            }

            set
            {
                _mapiRecipient.RecipientFlags = value;
            }
        }

        /// <summary>
        /// The HasValue method.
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
        /// The ExceptionalResponse method.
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
        /// The ExceptionalDeleted method.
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
        /// The Original method.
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
