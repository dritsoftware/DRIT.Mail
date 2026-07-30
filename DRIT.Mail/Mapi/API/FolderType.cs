namespace DRIT.Mail.Mapi.API
{
    /// <summary>
    ///     Specifies the type of the folder
    /// </summary>
    public enum FolderType
    {
        /// <summary>
        ///     The Root folder of the folder hierarchy table; that is, a folder that has no parent folder.
        /// </summary>
        Root = 0,

        /// <summary>
        ///     A generic folder that contains messages and other folders.
        /// </summary>
        Generic = 1,

        /// <summary>
        ///     A folder that contains the results of a search, in the form of links to messages that meet search criteria.
        /// </summary>
        Search = 2
    }
}
