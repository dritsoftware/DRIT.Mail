namespace DRIT.Mail.Pst.Search
{
    internal enum SUDType
    {
        /// <summary>
        ///     Invalid SUD Type.
        /// </summary>
        SUDT_NULL = 0x00,

        /// <summary>
        ///     Message added.
        /// </summary>
        SUDT_MSG_ADD = 0x01,

        /// <summary>
        ///     Message modified.
        /// </summary>
        SUDT_MSG_MOD = 0x02,

        /// <summary>
        ///     Message deleted.
        /// </summary>
        SUDT_MSG_DEL = 0x03,

        /// <summary>
        ///     Message moved.
        /// </summary>
        SUDT_MSG_MOV = 0x04,

        /// <summary>
        ///     Folder object added. 
        /// </summary>
        SUDT_FLD_ADD = 0x05,

        /// <summary>
        ///     Folder object modified.
        /// </summary>
        SUDT_FLD_MOD = 0x06,

        /// <summary>
        ///     Folder object deleted.
        /// </summary>
        SUDT_FLD_DEL = 0x07,

        /// <summary>
        ///     Folder object moved.
        /// </summary>
        SUDT_FLD_MOV = 0x08,

        /// <summary>
        ///     Search Folder object added.
        /// </summary>
        SUDT_SRCH_ADD = 0x09,

        /// <summary>
        ///     Search Folder object modified.
        /// </summary>
        SUDT_SRCH_MOD = 0x0A,

        /// <summary>
        ///     Search Folder object deleted.
        /// </summary>
        SUDT_SRCH_DEL = 0x0B,

        /// <summary>
        ///     Message modified, contents table affected.
        /// </summary>
        SUDT_MSG_ROW_MOD = 0x0C,

        /// <summary>
        ///     Message identified as spam.
        /// </summary>
        SUDT_MSG_SPAM = 0x0D,

        /// <summary>
        ///     Content-indexed Message object deleted.
        /// </summary>
        SUDT_IDX_MSG_DEL = 0x0E,

        /// <summary>
        ///     Message has been indexed.
        /// </summary>
        SUDT_MSG_IDX = 0x0F
    }
}
