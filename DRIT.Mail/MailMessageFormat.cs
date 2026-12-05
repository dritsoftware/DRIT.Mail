namespace DRIT.Mail
{
    /// <summary>
    /// Specifies the on-disk format of a mail message or related item.
    /// </summary>
    public enum MailMessageFormat
    {
        /// <summary>
        /// Outlook Item (.msg) compound file format.
        /// </summary>
        /// <remarks>Specification: [MS-OXMSG] — Outlook Item (.msg) File Format.</remarks>
        Msg,

        /// <summary>
        /// Outlook Personal Folders (.pst) file format.
        /// </summary>
        /// <remarks>Specification: [MS-PST] — Outlook Personal Folders (.pst) File Format.</remarks>
        Pst,

        /// <summary>
        /// Internet email message (.eml) format.
        /// </summary>
        /// <remarks>Specification: RFC 5322 — Internet Message Format.</remarks>
        Eml,

        /// <summary>
        /// iCalendar (.ics) format, used for appointments and calendar events.
        /// </summary>
        /// <remarks>Specification: RFC 5545 — Internet Calendaring and Scheduling Core Object Specification (iCalendar).</remarks>
        ICal,

        /// <summary>
        /// vCard (.vcf) format, used for contact information.
        /// </summary>
        /// <remarks>Specification: RFC 6350 — vCard Format Specification.</remarks>
        VCard,

        /// <summary>
        /// MBOX mailbox archive format.
        /// </summary>
        /// <remarks>Specification: RFC 4155 — The application/mbox Media Type.</remarks>
        Mbox,

        /// <summary>
        /// HTML (.html) format, used for rendering message content as a web page.
        /// </summary>
        Html,
    }
}
