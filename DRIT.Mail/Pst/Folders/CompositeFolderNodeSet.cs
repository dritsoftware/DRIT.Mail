namespace DRIT.Mail.Pst.Folders
{
    using System;
    using DRIT.Mail.Pst.NDBLayer;

    internal class CompositeFolderNodeSet
    {
        public CompositeFolderNodeSet(Node folderNode, Node hierarchyTableNode, Node contentsTableNode, Node associatedContentsTableNode)
        {
            if (folderNode == null) throw new ArgumentNullException(nameof(folderNode));
            if (hierarchyTableNode == null) throw new ArgumentNullException(nameof(hierarchyTableNode));
            if (contentsTableNode == null) throw new ArgumentNullException(nameof(contentsTableNode));
            if (associatedContentsTableNode == null) throw new ArgumentNullException(nameof(associatedContentsTableNode));

            this.FolderNode = folderNode;
            this.HierarchyTableNode = hierarchyTableNode;
            this.ContentsTableNode = contentsTableNode;
            this.AssociatedContentsTableNode = associatedContentsTableNode;
        }

        public Node FolderNode { get; set; }

        public Node HierarchyTableNode { get; set; }

        public Node ContentsTableNode { get; set; }

        public Node AssociatedContentsTableNode { get; set; }

        public CompositeFolderNBTEntry ToCompositeFolderNbtEntry()
        {
            var compositeFolderNBTEntry = new CompositeFolderNBTEntry();
            compositeFolderNBTEntry.FolderNodeEntry = this.FolderNode.NbtEntry;
            compositeFolderNBTEntry.HierarchyTableNodeEntry = this.HierarchyTableNode.NbtEntry;
            compositeFolderNBTEntry.ContentsTableNodeEntry = this.ContentsTableNode.NbtEntry;
            compositeFolderNBTEntry.AssociatedContentsTableNodeEntry = this.AssociatedContentsTableNode.NbtEntry;

            return compositeFolderNBTEntry;
        }
    }
}
