namespace DRIT.Mail.Pst.Folders
{
    using System.Collections.Generic;

    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.LTPLayer.PropertyContext;

    /// <summary>
    /// 
    /// </summary>
    public class SearchFolder : Folder
    {
        private AbstractPstFile _file;

        private readonly INbtEntry _folderNodeEntry;

        private SearchFolder(AbstractPstFile file, INbtEntry folderNodeEntry, PstPropertyContextFolder folder):base(folder)
        {
            this._file = file;
            this._folderNodeEntry = folderNodeEntry;
            this.Folder = folder;
        }

        internal static SearchFolder Create(
            AbstractPstFile file,
            Node folderNode)
        {
            var propertyContext = PropertyContextReaderWriter.Create(file.NodeDatabase, folderNode);
            var propertyStorage = new PropertyContextMapiPropertyReaderWriter(propertyContext, file.NamePropertyLookupMap);
            var propertyContextFolder = new PstPropertyContextFolder(propertyStorage);
            var folder = new SearchFolder(file, folderNode.NbtEntry, propertyContextFolder);

            return folder;
        }

        internal static SearchFolder Read(AbstractPstFile file, INbtEntry folderNodeEntry)
        {
            var propertyStorage = new PropertyContextMapiPropertyReaderWriter(
                file,
                file.NodeDatabase.GetNode(folderNodeEntry));
            var propertyContextFolder = new PstPropertyContextFolder(propertyStorage);
            var folder = new SearchFolder(file, folderNodeEntry, propertyContextFolder);

            return folder;
        }

        /// <summary>
        /// Gets or sets the folder value.
        /// </summary>
        internal PstPropertyContextFolder Folder { get; private set; }



        internal INbtEntry FolderNodeEntry
        {
            get
            {
                return this._folderNodeEntry;
            }
        }

        internal AbstractPstFile File
        {
            get
            {
                return this._file;
            }
        }

        /// <summary>
        /// Processes the to string data.
        /// </summary>
        public override string ToString()
        {
            return this.Folder.DisplayName;
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        public void Write()
        {
            this.Folder.Write();
        }
    }
}
