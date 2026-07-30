namespace DRIT.Mail.Mapi.API
{
    /// <summary>
    ///     Represents the collection of attachments on a MAPI message, with factory and lookup operations.
    /// </summary>
    public interface IAttachmentList
    {
        /// <summary>
        ///     Adds a file from disk as an attachment.
        /// </summary>
        /// <param name="fileFullName">The full path of the file to attach.</param>
        void AddFromFile(string fileFullName);

        /// <summary>
        ///     Creates a new, empty <see cref="Attachment"/> and adds it to the collection.
        /// </summary>
        /// <returns>The newly created <see cref="Attachment"/> instance.</returns>
        Attachment Create();

        /// <summary>
        ///     Retrieves an attachment by its long file name.
        /// </summary>
        /// <param name="longFileName">The long file name to search for.</param>
        /// <returns>The matching <see cref="Attachment"/>, or <see langword="null"/> if not found.</returns>
        Attachment GetByLongFileName(string longFileName);

        /// <summary>
        ///     Retrieves an attachment by its ordinal number.
        /// </summary>
        /// <param name="number">The zero-based attachment number.</param>
        /// <returns>The matching <see cref="Attachment"/>.</returns>
        Attachment GetByNumber(int number);
    }
}
