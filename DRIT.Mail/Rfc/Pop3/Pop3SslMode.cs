namespace DRIT.Mail.Rfc.Pop3
{
    /// <summary>
    ///     Specifies the TLS mode for a POP3 connection.
    /// </summary>
    public enum Pop3SslMode
    {
        /// <summary>
        ///     No encryption; the connection is plaintext throughout (port 110).
        /// </summary>
        None,

        /// <summary>
        ///     Explicit TLS via the STLS command after the initial handshake
        ///     (port 110, RFC 2595).
        /// </summary>
        StartTls,

        /// <summary>
        ///     Implicit TLS from the moment of TCP connect (port 995 / POP3S).
        /// </summary>
        ImplicitTls,

        /// <summary>
        ///     Opportunistic TLS: use STLS if the server offers it, otherwise go on without encryption.
        ///     <para>
        ///         <b>This can be downgraded.</b> A man in the middle who removes STLS from the reply of the server
        ///         makes the connection stay plain, and the client does not notice. Passwords and tokens are not sent
        ///         then (see <see cref="Pop3ClientOptions.AllowInsecureAuthentication"/>), but the mail is read or
        ///         sent in clear text. When that must not happen, use <see cref="StartTls"/> (fails if the server does
        ///         not offer STLS), <see cref="ImplicitTls"/>, or set
        ///         <see cref="Pop3ClientOptions.RequireEncryption"/>.
        ///     </para>
        /// </summary>
        Auto,
    }
}
