namespace DRIT.Mail.Rfc.ICal
{
    /// <summary>
    ///     Specifies the calendar user type (RFC 5545 §3.2.3), the type of a calendar user
    ///     referenced by an attendee or organizer.
    /// </summary>
    public enum CalendarUserType
    {
        /// <summary>
        ///     Individual — an individual user.
        /// </summary>
        Individual,

        /// <summary>
        ///     Group — a group of users.
        /// </summary>
        Group,

        /// <summary>
        ///     Resource — a physical resource.
        /// </summary>
        Resource,

        /// <summary>
        ///     Room — a room resource.
        /// </summary>
        Room,

        /// <summary>
        ///     Unknown — an unknown user type.
        /// </summary>
        Unknown,
    }
}