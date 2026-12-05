namespace DRIT.Mail.Mapi.API.Messages
{
    /// <summary>
    ///     Provides a typed view of the PidTagNativeBody bitmask, indicating which body formats are present on a message.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXCMSG 2.2.1.56.2 PidTagNativeBody Property
    /// </remarks>
    public class BodyFormat
    {
        private MapiMessage _mapiMessage;

        /// <summary>
        ///     Initialises a new instance of <see cref="BodyFormat"/> backed by the given MAPI message.
        /// </summary>
        /// <param name="mapiMessage">The MAPI message whose NativeBody property is being projected.</param>
        public BodyFormat(MapiMessage mapiMessage)
        {
            _mapiMessage = mapiMessage;
        }

        /// <summary>
        ///     Gets or sets whether the message body format is undefined.
        /// </summary>
        public bool Undefined
        {
            get
            {
                return this.Is(BodyFormatValues.Undefined);
            }

            internal set
            {
                SetNativeBodyValue(value, BodyFormatValues.Undefined);
            }
        }

        /// <summary>
        ///     Gets or sets whether the message has a plain-text body.
        /// </summary>
        public bool PlainText
        {
            get
            {
                return this.Is(BodyFormatValues.PlainText);
            }

            internal set
            {
                SetNativeBodyValue(value, BodyFormatValues.PlainText);
            }
        }

        /// <summary>
        ///     Gets or sets whether the message has an RTF body.
        /// </summary>
        public bool RichTextFormat
        {
            get
            {
                return this.Is(BodyFormatValues.RichTextFormat);
            }

            internal set
            {
                SetNativeBodyValue(value, BodyFormatValues.RichTextFormat);
            }
        }

        /// <summary>
        ///     Gets or sets whether the message has an HTML body.
        /// </summary>
        public bool Html
        {
            get
            {
                return this.Is(BodyFormatValues.Html);
            }

            internal set
            {
                SetNativeBodyValue(value, BodyFormatValues.Html);
            }
        }

        /// <summary>
        ///     Gets or sets whether the message body is clear-signed.
        /// </summary>
        public bool ClearSigned
        {
            get
            {
                return this.Is(BodyFormatValues.ClearSigned);
            }

            internal set
            {
                SetNativeBodyValue(value, BodyFormatValues.ClearSigned);
            }
        }

        // PidTagNativeBody is one value of an enumeration (0 undefined, 1 plain text, 2 RTF, 3 HTML, 4 clear-signed), not a set of flags.
        private bool Is(BodyFormatValues format)
        {
            var value = _mapiMessage.NativeBody;
            if (format == BodyFormatValues.Undefined)
            {
                return !value.HasValue || value.Value == (int)BodyFormatValues.Undefined;
            }

            return value.HasValue && value.Value == (int)format;
        }

        private void SetNativeBodyValue(bool value, BodyFormatValues format)
        {
            if (value)
            {
                _mapiMessage.NativeBody = (int)format;
            }
            else if (this.Is(format))
            {
                _mapiMessage.NativeBody = (int)BodyFormatValues.Undefined;
            }
        }
    }
}
