namespace DRIT.Mail.Rfc.Smtp
{
    /// <summary>
    ///     Specifies the TLS mode for an SMTP connection.
    /// </summary>
    public enum SmtpSslMode
    {
        /// <summary>
        ///     No encryption; the connection is plaintext throughout (port 25).
        /// </summary>
        None,

        /// <summary>
        ///     Explicit TLS via the STARTTLS command after the initial EHLO
        ///     (port 587, RFC 3207).
        /// </summary>
        StartTls,

        /// <summary>
        ///     Implicit TLS from the moment of TCP connect (port 465 / SMTPS).
        /// </summary>
        ImplicitTls,

        /// <summary>
        ///     Automatically negotiate: use STARTTLS if the server advertises it,
        ///     otherwise fall back to plaintext (unless <see cref="SmtpClientOptions.RequireEncryption"/>
        ///     is set).
        /// </summary>
        Auto,
    }
}