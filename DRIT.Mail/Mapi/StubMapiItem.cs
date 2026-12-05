namespace DRIT.Mail.Mapi
{
    /// <summary>
    /// Provides stub mapi item functionality.
    /// </summary>
    public class StubMapiItem : AbstractMapiItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StubMapiItem"/> class.
        /// </summary>
        /// <param name="readerWriter">The reader writer used by the operation.</param>
        internal StubMapiItem(AbstractMapiPropertyReaderWriter readerWriter)
            : base(readerWriter)
        {
        }
    }
}
