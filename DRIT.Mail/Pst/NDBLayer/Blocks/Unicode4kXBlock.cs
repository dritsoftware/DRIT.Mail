namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    /// <summary>     
    ///     XBLOCKs are used when the data associated with a node data that exceeds 65536 bytes in size. The 
    ///     XBLOCK expands the data that is associated with a node by using an array of BIDs that reference 
    ///     data blocks that contain the data stream associated with the node. A BLOCKTRAILER is present at 
    ///     the end of an XBLOCK, and the end of the BLOCKTRAILER MUST be aligned on a 64-byte boundary.
    /// </summary>
    /// <remarks>
    ///     MS-PST 2.2.2.8.3.2.1 XBLOCK
    /// </remarks>
    internal class Unicode4kXBlock : UnicodeXBlock
    {
        public Unicode4kXBlock()
            : base(new Unicode4kBlockTrailer(),NdbConfiguration.Unicode4kBlockSizeIncrement)
        {
            
        }

        public static int Unicode4kXBlockMaximumCapacityBytes
        {
            get
            {
                return Unicode4kXBlockMaximumEntries * (NdbConfiguration.Unicode4kMaximumBlockSize - Unicode4kBlockTrailer.Unicode4kBlockTrailerSize);
            }
        }

        public static int Unicode4kXBlockMaximumEntries
        {
            get
            {
                return (NdbConfiguration.Unicode4kMaximumBlockSize - (1 + 1 + 2 + 4 + Unicode4kBlockTrailer.Unicode4kBlockTrailerSize)) / 8;
            }
        }
    }
}
