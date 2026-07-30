namespace DRIT.Mail.Pst.NDBLayer.DataStructures
{
    /// <summary>
    /// <para>The Root of the database</para>
    /// <para>
    /// The Root structures describes where the Root pages of the NBT and BBT are
    /// located, the EOF location, how much space is free, the allocation state 
    /// flag, and more.
    /// </para>
    /// <para>[MS-PST] 2.2.2.5</para>
    /// </summary>
    internal class Root
    {
        /// <summary>
        /// The number of "orphans" in the BBT
        /// </summary>
        public System.UInt32 cOrphans;

        /// <summary>
        /// EOF of the file, according the header
        /// </summary>
        public long ibFileEof;

        /// <summary>
        /// The location of the last valid AMap page
        /// </summary>
        public long ibAMapLast;

        /// <summary>
        /// Amount of space free in all AMap pages
        /// </summary>
        public long cbAMapFree;

        /// <summary>
        /// Amount of space free in all PMap pages
        /// </summary>
        public long cbPMapFree;

        /// <summary>
        /// The location of the Root of the NBT
        /// </summary>
        public IBlockReference brefNBT;

        /// <summary>
        /// The location of the Root of the BBT
        /// </summary>
        public IBlockReference brefBBT;

        /// <summary>
        /// Indicates if the AMap pages are valid or not
        /// </summary>
        public byte fAMapValid;

        /// <summary>
        /// Indicates which AddRef vector is used
        /// </summary>
        public byte bARVec;

        /// <summary>
        /// Number of elements in the AddRef vector
        /// </summary>
        public ushort cARVec;
    };
}
