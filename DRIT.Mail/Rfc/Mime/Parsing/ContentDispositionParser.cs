namespace DRIT.Mail.Rfc.Mime.Parsing
{
    using System;

    /// <summary>
    ///     Parses a Content-Disposition header value into a <see cref="ContentDisposition"/> object.
    /// </summary>
    public static class ContentDispositionParser
    {
        /// <summary>
        ///     Parses the specified Content-Disposition header value, applying RFC 2231
        ///     parameter decoding to extract decoded filenames.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static ContentDisposition Parse(string value)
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

            return new ContentDisposition(mainValue.Trim(), finalParameters);
        }
    }
}
