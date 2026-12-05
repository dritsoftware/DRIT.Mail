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
        ///     Opportunistic TLS: use STARTTLS if the server offers it, otherwise go on without encryption.
        ///     <para>
        ///         <b>This can be downgraded.</b> A man in the middle who removes STARTTLS from the reply of the server
        ///         makes the connection stay plain, and the client does not notice. Passwords and tokens are not sent
        ///         then (see <see cref="ImapClientOptions.AllowInsecureAuthentication"/>), but the mail is read or
        ///         sent in clear text. When that must not happen, use <see cref="StartTls"/> (fails if the server does
        ///         not offer STARTTLS), <see cref="ImplicitTls"/>, or set
        ///         <see cref="ImapClientOptions.RequireEncryption"/>.
        ///     </para>
        /// </summary>
        Auto,
    }
}
