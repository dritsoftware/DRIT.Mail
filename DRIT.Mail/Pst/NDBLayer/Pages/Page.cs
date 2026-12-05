namespace DRIT.Mail.Pst.NDBLayer.Pages
{
    using DRIT.Mail.Mapi.Structures;
    using DRIT.Mail.Pst.PhysicalLayout.Header;
    using DRIT.Mail.Pst.Structures;

    /// <summary>
    ///     Page structure, [MS-PST] 2.2.2.7
    /// </summary>
/// <typeparam name="T">The T type parameter.</typeparam>
    internal class Page<T>
        where T : PageTrailer, new()
    {
        public Page()
        {
            this.Trailer = new T();
        }

        public const int SizeOf = 512;

        //!< Amount of usable space in a page
        public static readonly int PageDataSize = SizeOf
                                                  - (typeof(T) == typeof(AnsiHeader)
                                                         ? AnsiPageTrailer.AnsiPageTrailerSize
                                                         : UnicodePageTrailer.UnicodePageTrailerSize);

        /// <summary>
        ///     space used for actual data
        /// </summary>
        public byte[] data = new byte[PageDataSize];

        /// <summary>
        ///     The page trailer for this page
        /// </summary>
        public T Trailer;
    }
}
