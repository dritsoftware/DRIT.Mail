namespace DRIT.Mail.Mapi.API.Messages
{
    /// <summary>
    ///     Specifies the sender's assessment of the sensitivity of a message.
    /// </summary>
    /// <remarks>
    ///     2.2.1.13 PidTagSensitivity Property
    /// </remarks>
    public enum Sensitivity
    {
        /// <summary>
        ///     Normal.
        /// </summary>
        Normal = 0x00000000,

        /// <summary>
        ///     Personal.
        /// </summary>
        Personal = 0x00000001,

        /// <summary>
        ///     Private.
        /// </summary>
        Private = 0x00000002,

        /// <summary>
        ///     Confidential.
        /// </summary>
        Confidential = 0x00000003,
    }
}
