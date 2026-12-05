namespace DRIT.Mail.Rfc.Mime.Parsing
{
    using System;

    /// <summary>
    ///     Parses a Content-Type header value into a <see cref="ContentType"/> object.
    /// </summary>
    public static class ContentTypeParser
    {
        /// <summary>
        ///     Parses the specified Content-Type header value.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static ContentType Parse(string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            return ContentType.Parse(value);
        }

        /// <summary>
        ///     Parses a Content-Type header value, applying RFC 2231 parameter decoding to
        ///     extract decoded filenames and other parameters.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static ContentType ParseWithRfc2231(string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            var rawParameters = new MimeHeaderParameterCollection();
            string mainValue = ContentType.ParseParameters(value, rawParameters);

            var decoded = Encodings.ParameterDecoder.Decode(rawParameters);
            var finalParameters = new MimeHeaderParameterCollection();
            foreach (var kvp in decoded)
            {
                finalParameters.Add(kvp.Key, kvp.Value);
            }

            int slash = mainValue.IndexOf('/');
            string mediaType;
            string mediaSubtype;
            if (slash >= 0)
            {
                mediaType = mainValue.Substring(0, slash).Trim();
                mediaSubtype = mainValue.Substring(slash + 1).Trim();
            }
            else
            {
                mediaType = mainValue.Trim();
                mediaSubtype = string.Empty;
            }

            return new ContentType(mediaType, mediaSubtype, finalParameters);
        }
    }
}
