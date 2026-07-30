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
        ///     Gets or sets whether to clone each NDB node by copying its raw block data exactly,
        ///     preserving byte-for-byte fidelity at the expense of higher memory usage.
        ///     When <see langword="false"/>, nodes are cloned at the message/folder level instead.
        /// </summary>
        public bool CloneNodesWithExactBlockData { get; set; }

        /// <summary>
        ///     Gets or sets whether to clone the exact block ids and their positions for nodes.
        /// </summary>
        public bool CloneBlockIdsAndPositions { get; set; }

        /// <summary>
        ///     Gets or sets whether to clone the exact BT Page (node and block) entries and positions.
        /// </summary>
        public bool CloneBTPages { get; set; }


    }
}
