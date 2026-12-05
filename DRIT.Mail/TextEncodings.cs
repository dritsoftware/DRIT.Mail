namespace DRIT.Mail
{
    using System;
    using System.Text;

    /// <summary>
    ///     Looks up text encodings by name or code page. On .NET Core and later the Windows code pages (1252, 1250,
    ///     932 and the rest) are only available once the code pages provider is registered; this class registers it
    ///     before the first lookup so mail in those character sets is decoded correctly without any set-up in the
    ///     application.
    /// </summary>
    internal static class TextEncodings
    {
        static TextEncodings()
        {
#if !NET48
            try
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            }
            catch (Exception)
            {
                // Registering is only an extension of what the runtime offers; the lookups still work for the
                // built-in encodings if it is not possible.
            }
#endif
        }

        /// <summary>
        ///     Gets the encoding with the specified name. Throws <see cref="ArgumentException"/> for an unknown name,
        ///     like <see cref="Encoding.GetEncoding(string)"/>.
        /// </summary>
        internal static Encoding Get(string name)
        {
            return Encoding.GetEncoding(name);
        }

        /// <summary>
        ///     Gets the encoding of the specified code page. Throws like <see cref="Encoding.GetEncoding(int)"/> for an
        ///     unknown code page.
        /// </summary>
        internal static Encoding Get(int codePage)
        {
            return Encoding.GetEncoding(codePage);
        }
    }
}
