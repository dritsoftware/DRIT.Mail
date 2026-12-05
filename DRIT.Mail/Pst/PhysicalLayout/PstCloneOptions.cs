namespace DRIT.Mail.Pst.PhysicalLayout
{
    /// <summary>
    ///     Controls the strategy used when cloning one PST file into another.
    /// </summary>
    public class PstCloneOptions
    {
        /// <summary>
        ///     Initialises a new instance of <see cref="PstCloneOptions"/> with all options disabled.
        /// </summary>
        public PstCloneOptions()
        {
            CloneNodesWithExactBlockData = false;
            CloneBlockIdsAndPositions = false;
            CloneBTPages = false;
        }

        /// <summary>
        ///     Gets or sets whether to clone the file on the level of its nodes: every node and every subnode (recursively,
        ///     so recipients, attachments and large properties are included) is copied with its data, with the same NIDs.
        ///     When <see langword="false"/>, the file is cloned at the message/folder level instead.
        /// </summary>
        /// <remarks>
        ///     The destination must have the format of the source (ANSI, Unicode or Unicode 4K): the data blocks have the
        ///     size of the format and a heap has the structure of its blocks. <see cref="PstFile.CloneFrom(string, string, PstCloneOptions)"/>
        ///     creates it that way; cloning into a file of another format is refused.
        ///     The clone object holds nodes and blocks only: its <c>Folders</c>, message store and name map are not
        ///     filled in. Write it and open the written file to work with it.
        /// </remarks>
        public bool CloneNodesWithExactBlockData { get; set; }

        /// <summary>
        ///     Gets or sets whether the blocks keep their ids and positions in the file, with the same bytes (also the
        ///     blocks no node refers to). Needs <see cref="CloneNodesWithExactBlockData"/>. The clone has the encryption
        ///     method of the source, because the bytes are copied as they are.
        /// </summary>
        public bool CloneBlockIdsAndPositions { get; set; }

        /// <summary>
        ///     Gets or sets whether the pages of the node and block B-trees keep their ids and positions, so the clone has
        ///     the same B-tree layout. Needs <see cref="CloneBlockIdsAndPositions"/>; without it the clone is refused.
        ///     The pages are copied as they are stored in the source file, so a source with changes that are not written
        ///     yet is refused; a source that has no pages yet (it was never written) gets them built when the clone is
        ///     written.
        /// </summary>
        public bool CloneBTPages { get; set; }


    }
}
