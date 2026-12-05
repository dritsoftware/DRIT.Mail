namespace DRIT.Mail.Mapi.API.Contacts
{
    using DRIT.Mail.Pst.Shared.Bytes;

    /// <summary>
    /// Provides business card field info label format functionality.
    /// </summary>
    public class BusinessCardFieldInfoLabelFormat
    {
        /// <summary>
        /// Gets or sets the value value.
        /// </summary>
        public byte Value { get; set; }

        

        /// <summary>
        /// Gets or sets the right to left reading order value.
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
        /// Gets or sets the label left value.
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
        /// Gets or sets the label right value.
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
