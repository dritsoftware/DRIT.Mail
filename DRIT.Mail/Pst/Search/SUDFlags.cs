namespace DRIT.Mail.Pst.Search
{
    using System;

    [Flags]
    internal enum SUDFlags
    {
        /// <summary>
        ///     Change search Folder object priority to foreground.
        /// </summary>
        SUDF_PRIORITY_LOW = 0x0001,

        /// <summary>
        ///     Change search Folder object priority to background.
        /// </summary>
        SUDF_PRIORITY_HIGH = 0x0002,

        /// <summary>
        ///     Request full rebuild of search Folder object contents.
        /// </summary>
        SUDF_SEARCH_RESTART = 0x0004,

        /// <summary>
        ///     Display Name of Folder object changed.
        /// </summary>
        SUDF_NAME_CHANGED = 0x0008,

        /// <summary>
        ///     Move from non-SDO domain to SDO domain.
        /// </summary>
        SUDF_MOVE_OUT_TO_IN = 0x0010,

        /// <summary>
        ///     Move from SDO domain to SDO domain.
        /// </summary>
        SUDF_MOVE_IN_TO_IN = 0x0020,

        /// <summary>
        ///     Move from SDO domain to non-SDO domain.
        /// </summary>
        SUDF_MOVE_IN_TO_OUT = 0x0040,

        /// <summary>
        ///     Move between non-SDO domains.
        /// </summary>
        SUDF_MOVE_OUT_TO_OUT = 0x0080,

        /// <summary>
        ///     Make sure spam Message object deleted on server.
        /// </summary>
        SUDF_SPAM_CHECK_SERVER = 0x0100,

        /// <summary>
        ///     Delegate Root Name of Folder object changed.
        /// </summary>
        SUDF_SET_DEL_NAME  = 0x0200,

        /// <summary>
        ///     Search is finished for associated object.
        /// </summary>
        SUDF_SRCH_DONE = 0x0400,

        /// <summary>
        ///     Object is validated against the SDO.
        /// </summary>
        SUDF_DOMAIN_CHECKED = 0x8000
    }
}
