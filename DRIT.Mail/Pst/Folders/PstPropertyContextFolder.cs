namespace DRIT.Mail.Pst.Folders
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.MessagingLayer;

    /// <summary>
    ///     Represents a folder which is based on a PST Property Context.
    /// </summary>
    internal class PstPropertyContextFolder : MapiFolder
    {
        private PropertyContextMapiPropertyReaderWriter _propertyStorage;

        internal PstPropertyContextFolder(
            PropertyContextMapiPropertyReaderWriter propertyStorage):base(propertyStorage,propertyStorage)
        {
            this._propertyStorage = propertyStorage;
        }

        internal PropertyContextMapiPropertyReaderWriter PropertyStorage
        {
            get { return _propertyStorage; }
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        public void Write()
        {
            this.PropertyStorage.Write();
        }
    }
}
