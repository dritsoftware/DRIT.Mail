namespace DRIT.Mail.Pst.PhysicalLayout.Header
{
    /// <summary>
    /// Defines the available ndb version values.
    /// </summary>
    public enum NdbVersion
    {
        /// <summary>
        /// Stores the ansi value used by this type.
        /// </summary>
        Ansi = 0x0F,
        /// <summary>
        /// Stores the unicode value used by this type.
        /// </summary>
        Unicode = 0x17,
        /// <summary>
        /// Stores the unicode4k value used by this type.
        /// </summary>
        Unicode4k = 0x24
    }
}
