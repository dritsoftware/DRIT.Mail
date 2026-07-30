namespace DRIT.Mail.Mapi.API.Contacts
{
    using DRIT.Mail.Pst.Shared.Bytes;

    /// <summary>
    /// Represents the BusinessCardFieldInfoLabelFormat class.
    /// </summary>
    public class BusinessCardFieldInfoLabelFormat
    {
        /// <summary>
        /// Gets or sets the Value.
        /// </summary>
        public byte Value { get; set; }

        

        /// <summary>
        /// The RightToLeftReadingOrder method.
        /// </summary>
        public bool RightToLeftReadingOrder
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
        /// The LabelLeft method.
        /// </summary>
        public bool LabelLeft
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
        /// The LabelRight method.
        /// </summary>
        public bool LabelRight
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
