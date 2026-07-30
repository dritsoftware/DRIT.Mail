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
                return (_mapiMessage.NativeBody & (uint)BodyFormatValues.Undefined) != 0;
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
                return (_mapiMessage.NativeBody & (uint)BodyFormatValues.PlainText) != 0;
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
                return (_mapiMessage.NativeBody & (uint)BodyFormatValues.RichTextFormat) != 0;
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
                return (_mapiMessage.NativeBody & (uint)BodyFormatValues.Html) != 0;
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
                return (_mapiMessage.NativeBody & (uint)BodyFormatValues.ClearSigned) != 0;
            }

            internal set
            {
                SetNativeBodyValue(value, BodyFormatValues.ClearSigned);
            }
        }

        private void SetNativeBodyValue(bool value, BodyFormatValues flag)
        {
            if (value)
            {
                _mapiMessage.NativeBody |= (int)flag;
            }
            else
            {
                _mapiMessage.NativeBody &= ~(int)flag;
            }
        }
    }
}
