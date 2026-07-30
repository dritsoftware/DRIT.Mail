namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using DRIT.Mail.Rfc.Net.UnitTest.Transport;
    using DRIT.Mail.Rfc.Smtp.Transport;

    /// <summary>
    ///     SMTP-specific alias for <see cref="InMemoryTextTransport"/>.
    ///     Existing SMTP tests reference <c>InMemorySmtpTransport</c>
    ///     unchanged; the generalized <see cref="InMemoryTextTransport"/>
    ///     is shared with POP3 and IMAP tests.
    /// </summary>
    internal sealed class InMemorySmtpTransport : InMemoryTextTransport, ISmtpTransport
    {
    }
}