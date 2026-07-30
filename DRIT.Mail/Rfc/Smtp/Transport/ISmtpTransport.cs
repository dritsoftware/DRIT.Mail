namespace DRIT.Mail.Rfc.Smtp.Transport
{
    using DRIT.Mail.Rfc.Net.Transport;

    /// <summary>
    ///     Type-forward alias: <see cref="ISmtpTransport"/> is
    ///     <see cref="ITextProtocolTransport"/>. Existing SMTP code and tests
    ///     reference <see cref="ISmtpTransport"/> unchanged.
    /// </summary>
    public interface ISmtpTransport : ITextProtocolTransport { }
}