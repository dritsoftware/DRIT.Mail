namespace DRIT.Mail.Pst.Folders
{
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    internal class CompositeFolderNBTEntry
    {
        public INbtEntry FolderNodeEntry { get; set; }

        public INbtEntry HierarchyTableNodeEntry { get; set; }

        public INbtEntry ContentsTableNodeEntry { get; set; }

        public INbtEntry AssociatedContentsTableNodeEntry { get; set; }
    }
}
