namespace DRIT.Mail.Mapi.API.Messages
{
    /// <summary>
    ///     Specifies the transport send priority requested by the sender.
    /// </summary>
    /// <remarks>
    ///     2.2.1.12 PidTagPriority Property
    /// </remarks>
    public enum Priority : uint
    {
        /// <summary>
        ///     Normal.
        /// </summary>
        Normal = 0x00000000,

        /// <summary>
        ///     Urgent.
        /// </summary>
        Urgent = 0x00000001,

        /// <summary>
        ///     Not urgent.
        /// </summary>
        NotUrgent = 0xFFFFFFFF
    }
}
