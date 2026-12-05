namespace DRIT.Mail.Rfc.Dkim
{
    /// <summary>
    ///     What <see cref="DkimVerifier"/> accepts besides what RFC 6376 requires.
    /// </summary>
    public sealed class DkimVerifierOptions
    {
        /// <summary>
        ///     Gets or sets a value indicating whether a signature whose body length tag (<c>l=</c>) covers only part of the
        ///     body fails. Text after the signed length can be added by anyone who forwards the message, and is not
        ///     covered by the signature. The default is <c>false</c>: such a signature passes, and
        ///     <see cref="DkimSignatureResult.UnsignedBodyLength"/> says how much of the body it does not cover.
        /// </summary>
        public bool RejectPartialBody { get; set; }
    }
}
