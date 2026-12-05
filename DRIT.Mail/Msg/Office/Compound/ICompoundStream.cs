namespace DRIT.Mail.Msg.Office.Compound
{
    /// <summary>
    /// Defines operations for icompound stream.
    /// </summary>
    internal interface ICompoundStream : ICompoundEntry
    {
        /// <summary>
        /// Gets the data.
        /// </summary>
        byte[] GetData();

        /// <summary>
        /// Sets the data.
        /// </summary>
        /// <param name="value">The value to process.</param>
        void SetData(byte[] value);

        /// <summary>
        /// Gets or sets the stream size value.
        /// </summary>
        long StreamSize { get; }

        /// <summary>
        /// Reads the range.
        /// </summary>
        /// <param name="offset">The offset within the data.</param>
        /// <param name="count">The count value.</param>
        byte[] ReadRange(long offset, int count);
    }
}
