namespace DRIT.Mail.Mapi.API.Messages
{
    /// <summary>
    /// Defines the available body format values values.
    /// </summary>
    public enum BodyFormatValues
    {
        /// <summary>
        ///     Undefined body
        /// </summary>
        Undefined,

        /// <summary>
        ///     Plain text body
        /// </summary>
        PlainText,

        /// <summary>
        ///     Rich Text Format (RTF) compressed body
        /// </summary>
        RichTextFormat,

        /// <summary>
        ///     HTML body
        /// </summary>
        Html,

        /// <summary>
        ///     Clear-signed body
        /// </summary>
        ClearSigned
    }
}
