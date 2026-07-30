namespace DRIT.Mail.Rfc.Imap
{
    /// <summary>
    ///     Specifies the TLS mode for an IMAP connection.
    /// </summary>
    public enum ImapSslMode
    {
        /// <summary>
        ///     No encryption; the connection is plaintext throughout (port 143).
        /// </summary>
        None,

        /// <summary>
        ///     Explicit TLS via the STARTTLS command after the initial
        ///     handshake (port 143, RFC 9051 §6.2.1).
        /// </summary>
        StartTls,

        /// <summary>
        ///     Implicit TLS from the moment of TCP connect (port 993 / IMAPS).
        /// </summary>
        ImplicitTls,

        /// <summary>
        ///     Automatically negotiate: use STARTTLS if the server advertises
        ///     it, otherwise fall back to plaintext (unless
        ///     <see cref="ImapClientOptions.RequireEncryption"/> is set).
        /// </summary>
        Auto,
    }
}