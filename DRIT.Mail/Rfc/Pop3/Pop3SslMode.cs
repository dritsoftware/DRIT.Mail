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
        ///     Automatically negotiate: use STLS if the server advertises it,
        ///     otherwise fall back to plaintext (unless
        ///     <see cref="Pop3ClientOptions.RequireEncryption"/> is set).
        /// </summary>
        Auto,
    }
}