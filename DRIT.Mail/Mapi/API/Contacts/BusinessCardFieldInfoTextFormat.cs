namespace DRIT.Mail.Mapi.API.Contacts
{
    using DRIT.Mail.Pst.Shared.Bytes;

    /// <summary>
    /// Represents the BusinessCardFieldInfoTextFormat class.
    /// </summary>
    public class BusinessCardFieldInfoTextFormat
    {
        /// <summary>
        /// Gets or sets the Value.
        /// </summary>
        public byte Value { get; set; }

        /// <summary>
        /// The CenterAlign method.
        /// </summary>
        public bool CenterAlign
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
        /// The RightAlign method.
        /// </summary>
        public bool RightAlign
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
        /// The Underline method.
        /// </summary>
        public bool Underline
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
        /// The Italic method.
        /// </summary>
        public bool Italic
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
        /// The Bold method.
        /// </summary>
        public bool Bold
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
        /// The Multiline method.
        /// </summary>
        public bool Multiline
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
    }
}
