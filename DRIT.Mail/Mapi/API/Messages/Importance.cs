namespace DRIT.Mail.Mapi.API.Messages
{
    /// <summary>
    ///     Specifies the level of importance assigned by the sender to a message.
    /// </summary>
    /// <remarks>
    ///     2.2.1.11 PidTagImportance Property
    /// </remarks>
    public enum Importance
    {
        /// <summary>
        ///     Low importance.
        /// </summary>
        Low = 0x00000000,

        /// <summary>
        ///     Normal importance.
        /// </summary>
        Normal = 0x00000001,

        /// <summary>
        ///     High importance.
        /// </summary>
        High = 0x00000002
    }
}
