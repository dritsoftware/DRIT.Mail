namespace DRIT.Mail.Rfc.ICal
{
    using System.Collections.Generic;

    /// <summary>
    ///     An attendee of a calendar component (RFC 5545 §3.8.4.1). The value is a
    ///     <c>mailto:</c> URI.
    /// </summary>
    public sealed class Attendee
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Attendee"/> class.
        /// </summary>
        /// <param name="email">The attendee's email as a <c>mailto:</c> URI or bare address.</param>
        /// <param name="commonName">The display name (CN parameter), or null.</param>
        /// <param name="calendarUserType">The calendar user type (CUTYPE parameter), or null.</param>
        /// <param name="role">The participation role (ROLE parameter), or null.</param>
        /// <param name="participationStatus">The participation status (PARTSTAT parameter), or null.</param>
        /// <param name="rsvp">The RSVP expectation (RSVP parameter), or null.</param>
        /// <param name="sentBy">The sent-by address (SENT-BY parameter), or null.</param>
        /// <param name="directoryUri">The directory URI (DIR parameter), or null.</param>
        /// <param name="language">The language (LANGUAGE parameter), or null.</param>
        /// <param name="delegatedFrom">The delegated-from addresses (DELEGATED-FROM parameter).</param>
        /// <param name="delegatedTo">The delegated-to addresses (DELEGATED-TO parameter).</param>
        /// <param name="members">The group members (MEMBER parameter).</param>
        public Attendee(
            string email,
            string? commonName = null,
            CalendarUserType? calendarUserType = null,
            ParticipationRole? role = null,
            ParticipationStatus? participationStatus = null,
            bool? rsvp = null,
            string? sentBy = null,
            string? directoryUri = null,
            string? language = null,
            IReadOnlyList<string>? delegatedFrom = null,
            IReadOnlyList<string>? delegatedTo = null,
            IReadOnlyList<string>? members = null)
        {
            this.Email = email;
            this.CommonName = commonName;
            this.CalendarUserType = calendarUserType;
            this.Role = role;
            this.ParticipationStatus = participationStatus;
            this.Rsvp = rsvp;
            this.SentBy = sentBy;
            this.DirectoryUri = directoryUri;
            this.Language = language;
            this.DelegatedFrom = delegatedFrom ?? System.Array.Empty<string>();
            this.DelegatedTo = delegatedTo ?? System.Array.Empty<string>();
            this.Members = members ?? System.Array.Empty<string>();
        }

        /// <summary>
        ///     Gets the attendee's email address. May be a <c>mailto:</c> URI or a bare
        ///     address.
        /// </summary>
        public string Email { get; }

        /// <summary>
        ///     Gets the display name (CN parameter), or null if not specified.
        /// </summary>
        public string? CommonName { get; }

        /// <summary>
        ///     Gets the calendar user type (CUTYPE parameter), or null if not specified.
        /// </summary>
        public CalendarUserType? CalendarUserType { get; }

        /// <summary>
        ///     Gets the participation role (ROLE parameter), or null if not specified.
        /// </summary>
        public ParticipationRole? Role { get; }

        /// <summary>
        ///     Gets the participation status (PARTSTAT parameter), or null if not specified.
        /// </summary>
        public ParticipationStatus? ParticipationStatus { get; }

        /// <summary>
        ///     Gets the RSVP expectation (RSVP parameter), or null if not specified.
        /// </summary>
        public bool? Rsvp { get; }

        /// <summary>
        ///     Gets the sent-by address (SENT-BY parameter), or null if not specified.
        /// </summary>
        public string? SentBy { get; }

        /// <summary>
        ///     Gets the directory URI (DIR parameter), or null if not specified.
        /// </summary>
        public string? DirectoryUri { get; }

        /// <summary>
        ///     Gets the language (LANGUAGE parameter), or null if not specified.
        /// </summary>
        public string? Language { get; }

        /// <summary>
        ///     Gets the delegated-from addresses (DELEGATED-FROM parameter). May be empty.
        /// </summary>
        public IReadOnlyList<string> DelegatedFrom { get; }

        /// <summary>
        ///     Gets the delegated-to addresses (DELEGATED-TO parameter). May be empty.
        /// </summary>
        public IReadOnlyList<string> DelegatedTo { get; }

        /// <summary>
        ///     Gets the group members (MEMBER parameter). May be empty.
        /// </summary>
        public IReadOnlyList<string> Members { get; }

        /// <summary>
        /// The ToString method.
        /// </summary>
        public override string ToString()
        {
            return this.CommonName != null ? this.CommonName + " <" + this.Email + ">" : this.Email;
        }
    }
}
