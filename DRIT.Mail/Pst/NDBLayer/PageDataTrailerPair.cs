using DRIT.Mail.Pst.NDBLayer.Pages;

namespace DRIT.Mail.Pst.NDBLayer
{
    /// <summary>
    ///     Represents a Page's data and its trailer.
    /// </summary>
    /// <remarks>
    ///     Used for Page CRC checking.
    /// </remarks>
    internal class PageDataTrailerPair
    {
        public byte[] Data { get; set; }

        public IPageTrailer Trailer { get; set; }
    }
}
