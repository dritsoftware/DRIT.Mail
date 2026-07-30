namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    /// <summary>
    ///     2.2.2.8.3.2.2 XXBLOCK
    ///     The XXBLOCK further expands the data that is associated with a node by using an array of BIDs that 
    ///     reference XBLOCKs. A BLOCKTRAILER is present at the end of an XXBLOCK, and the end of the 
    ///     BLOCKTRAILER MUST be aligned on a 64-byte boundary.
    /// </summary>
    internal class Unicode4kXXBlock : UnicodeXXBlock
    {
        public Unicode4kXXBlock()
            : base(new Unicode4kBlockTrailer(),NdbConfiguration.Unicode4kBlockSizeIncrement)
        {
            
        }
    }
}
