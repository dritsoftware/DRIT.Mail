namespace DRIT.Mail.Mapi.Structures
{
    /// <summary>
    /// Valid database types (OST vs. PST), [MS-PST] 2.2.2.6
    /// </summary>
    internal enum DatabaseType
    {
        /// <summary>
        /// A OST file
        /// </summary>
        database_ost = 12,
        /// <summary>
        /// A PST file
        /// </summary>
        database_pst = 19
    }
}
