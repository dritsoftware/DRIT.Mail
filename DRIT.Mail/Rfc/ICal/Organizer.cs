namespace DRIT.Mail.Rfc.ICal
{
    using System.Collections.Generic;

    /// <summary>
    ///     An organizer of a calendar component (RFC 5545 §3.8.4.3). The value is a
    ///     <c>mailto:</c> URI.
    /// </summary>
    public sealed class Organizer
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Organizer"/> class.
        /// </summary>
        public Organizer(
            string email,
            string? commonName = null,
            string? sentBy = null,
            string? directoryUri = null,
            string? language = null)
        {
            this.Email = email;
            this.CommonName = commonName;
            this.SentBy = sentBy;
            this.DirectoryUri = directoryUri;
            this.Language = language;
        }

        /// <summary>
        ///     Gets the organizer's email address. May be a <c>mailto:</c> URI or a bare
        ///     address.
        /// </summary>
        public string Email { get; }

        /// <summary>
        ///     Gets the display name (CN parameter), or null if not specified.
        /// </summary>
        public string? CommonName { get; }

        /// <summary>
        ///     Gets the sent-by address (SENT-BY parameter) as a <c>mailto:</c> URI, or null.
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
        /// Processes the to string data.
        /// </summary>
        public override string ToString()
        {
            return this.CommonName != null ? this.CommonName + " <" + this.Email + ">" : this.Email;
        }
    }
}
