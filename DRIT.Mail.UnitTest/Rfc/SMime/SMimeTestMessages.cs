namespace DRIT.Mail.Rfc.SMime.UnitTest
{
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     Builds simple <see cref="MimeMessage"/> instances for S/MIME unit tests.
    /// </summary>
    internal static class SMimeTestMessages
    {
        /// <summary>
        ///     Creates a simple text/plain message with From, To, Subject, and Date headers.
        /// </summary>
        public static MimeMessage CreateSimpleMessage(
            string from = "alice@example.com",
            string to = "bob@example.com",
            string subject = "S/MIME Test",
            string body = "Hello, this is a test message.")
        {
            return new MimeMessageBuilder()
                .From(new MailboxAddress(from))
                .To(new MailboxAddress(to))
                .Subject(subject)
                .TextBody(body)
                .Build();
        }
    }
}