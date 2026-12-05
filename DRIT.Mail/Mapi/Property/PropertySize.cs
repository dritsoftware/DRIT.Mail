namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    /// Defines the available property size values.
    /// </summary>
    internal enum PropertySize : byte
    {
        /// <summary>
        /// Stores the one value used by this type.
        /// </summary>
        One = 1,
        /// <summary>
        /// Stores the two value used by this type.
        /// </summary>
        Two = 2,
        /// <summary>
        /// Stores the four value used by this type.
        /// </summary>
        Four = 4,
        /// <summary>
        /// Stores the eight value used by this type.
        /// </summary>
        Eight = 8,
        /// <summary>
        /// Stores the sixteen value used by this type.
        /// </summary>
        Sixteen = 16,
        /// <summary>
        /// Stores the variable value used by this type.
        /// </summary>
        Variable = 255
    }
}
