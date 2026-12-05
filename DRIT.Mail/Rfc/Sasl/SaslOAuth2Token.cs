namespace DRIT.Mail.Rfc.Sasl
{
    using System;

    /// <summary>
    ///     An OAuth 2.0 access token for SASL authentication via the XOAUTH2
    ///     mechanism. Immutable. Used by Gmail and Office 365 across SMTP,
    ///     POP3, and IMAP.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         The library does not obtain OAuth tokens. The caller acquires
    ///         the token (via MSAL.NET, Google.Apis.Auth, etc.) and passes it
    ///         in. This keeps the library dependency-free.
    ///     </para>
    /// </remarks>
    public class SaslOAuth2Token
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SaslOAuth2Token"/> class.
        /// </summary>
        /// <param name="userName">
        ///     The user name (email address) associated with the token.
        /// </param>
        /// <param name="accessToken">The OAuth 2.0 access token.</param>
        public SaslOAuth2Token(string userName, string accessToken)
        {
            this.UserName = userName ?? throw new ArgumentNullException(nameof(userName));
            this.AccessToken = accessToken ?? throw new ArgumentNullException(nameof(accessToken));
        }

        /// <summary>
        ///     Gets the user name (email address) associated with the token.
        /// </summary>
        public string UserName { get; }

        /// <summary>
        ///     Gets the OAuth 2.0 access token.
        /// </summary>
        public string AccessToken { get; }
    }
}
