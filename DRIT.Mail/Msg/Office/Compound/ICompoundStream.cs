namespace DRIT.Mail.Msg.Office.Compound
{
    /// <summary>
    /// Defines the ICompoundStream interface.
    /// </summary>
    internal interface ICompoundStream : ICompoundEntry
    {
        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        byte[] GetData();

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetData(byte[] value);

        /// <summary>
        /// The StreamSize method.
        /// </summary>
        long StreamSize { get; }

        /// <summary>
        /// The ReadRange method.
        /// </summary>
        byte[] ReadRange(long offset, int count);
    }
}
