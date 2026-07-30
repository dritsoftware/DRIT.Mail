namespace DRIT.Mail.Rfc.VCard
{
    /// <summary>
    ///     Specifies the type of a telephone number (RFC 6350 §6.4.1, RFC 2426 §3.3.1).
    /// </summary>
    public enum VCardPhoneType
    {
        /// <summary>
        ///     Home telephone number.
        /// </summary>
        Home,

        /// <summary>
        ///     Work telephone number.
        /// </summary>
        Work,

        /// <summary>
        ///     Voice telephone number.
        /// </summary>
        Voice,

        /// <summary>
        ///     Facsimile number.
        /// </summary>
        Fax,

        /// <summary>
        ///     Messaging service number.
        /// </summary>
        Msg,

        /// <summary>
        ///     Cellular telephone number.
        /// </summary>
        Cell,

        /// <summary>
        ///     Pager number.
        /// </summary>
        Pager,

        /// <summary>
        ///     Bulletin board service number.
        /// </summary>
        BBS,

        /// <summary>
        ///     Modem number.
        /// </summary>
        Modem,

        /// <summary>
        ///     Car phone number.
        /// </summary>
        Car,

        /// <summary>
        ///     ISDN number.
        /// </summary>
        ISDN,

        /// <summary>
        ///     Video conferencing number.
        /// </summary>
        Video,

        /// <summary>
        ///     Personal communication services number.
        /// </summary>
        PCS,

        /// <summary>
        ///     Preferred telephone number.
        /// </summary>
        Preferred,
    }
}