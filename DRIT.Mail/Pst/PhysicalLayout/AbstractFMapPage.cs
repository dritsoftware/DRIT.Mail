namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.IO;

    /// <summary>
    ///     An FMap page provides a mechanism to quickly locate contiguous free space. Each byte in the FMap
    ///     corresponds to one AMap page. The value of each byte indicates the longest number of free bits
    ///     found in the corresponding AMap page. Because each bit in the AMap maps to 64 bytes, the FMap
    ///     contains the maximum amount of contiguous free space in that AMap, up to about 16 kilobytes.
    ///     Generally, because each AMap covers about 250 kilobytes of data, each FMap page (496 bytes)
    ///     covers around 125 megabytes of data.
    /// </summary>
    internal abstract class AbstractFMapPage
    {
        public const int AllocationSize = 512;

        public const long ByteCoverage = 496L * 8 * AllocationSize;

        public static readonly int PageDataSize = 496;

        public static readonly int NumberOfPageAllocationOnPage = PageDataSize * 8;

        public byte[] rgbFMapBits;

        protected AbstractFMapPage()
        {
            rgbFMapBits = new byte[PageDataSize];
        }

        public int FMapPageIndex { get; set; }

        public byte GetLongestNumberOfFreeSlots(int pageIndex)
        {
            return rgbFMapBits[pageIndex];
        }

        public void SetLongestNumberOfFreeSlots(int pageIndex, byte longestNumberOfFreeBits)
        {
            rgbFMapBits[pageIndex] = longestNumberOfFreeBits;
        }

        public abstract void Read(BinaryReader reader);

        public abstract void Write(BinaryWriter writer);
    }
}
