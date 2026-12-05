namespace DRIT.Mail.Mapi.API.Contacts
{
    using DRIT.Mail.Pst.Shared.Bytes;

    /// <summary>
    /// Provides business card field info text format functionality.
    /// </summary>
    public class BusinessCardFieldInfoTextFormat
    {
        /// <summary>
        /// Gets or sets the value value.
        /// </summary>
        public byte Value { get; set; }

        /// <summary>
        /// Gets or sets the center align value.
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
        /// Gets or sets the right align value.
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
        /// Gets or sets the underline value.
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
        /// Gets or sets the italic value.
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
        /// Gets or sets the bold value.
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
        /// Gets or sets the multiline value.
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
