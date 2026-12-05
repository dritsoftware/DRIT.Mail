namespace DRIT.Mail.Rfc.SMime
{
    /// <summary>
    ///     The S/MIME structure kind detected on a message.
    /// </summary>
    internal enum SMimeMessageKind
    {
        /// <summary>
        ///     The message is not an S/MIME message.
        /// </summary>
        None,

        /// <summary>
        ///     The message is a detached signed message (multipart/signed with
        ///     protocol="application/pkcs7-signature").
        /// </summary>
        DetachedSigned,

        /// <summary>
        ///     The message is an opaque signed message (application/pkcs7-mime;
        ///     smime-type=signed-data).
        /// </summary>
        OpaqueSigned,

        /// <summary>
        ///     The message is an encrypted message (application/pkcs7-mime;
        ///     smime-type=enveloped-data).
        /// </summary>
        Encrypted,

        /// <summary>
        ///     The message is an application/pkcs7-mime entity with an unrecognized or
        ///     missing smime-type.
        /// </summary>
        UnknownPkcs7Mime,
    }
}
