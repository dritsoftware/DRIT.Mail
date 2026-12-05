namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    /// <summary>
    /// Defines the available recurrence days occurence values.
    /// </summary>
    internal enum RecurrenceDaysOccurence : uint
    {
        /// <summary>
        ///     The recurrence falls on the first occurrence of the days specified in every month.
        /// </summary>
        First = 0x00000001,

        /// <summary>
        ///     The recurrence falls on the second occurrence of the days specified in every month.
        /// </summary>
        Second = 0x00000002,

        /// <summary>
        ///     The recurrence falls on the third occurrence of the days specified in every month.
        /// </summary>
        Third = 0x00000003,

        /// <summary>
        ///     The recurrence falls on the fourth occurrence of the days specified in every month.
        /// </summary>
        Fourth = 0x00000004,

        /// <summary>
        ///     The recurrence falls on the last occurrence of the days specified in every month.
        /// </summary>
        Last = 0x00000005
    }
}
