namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.Collections;
    using System.IO;

    /// <summary>
    ///     An FPMap is similar to the FMap except that it is used to quickly find free pages. Each bit in the
    ///     FPMap corresponds to a PMap page, and the value of the bit indicates whether there are any free
    ///     pages within that PMap page. With each PMap covering about 2 megabytes, and an FPMap page at
    ///     496 bytes, it follows that an FPMap page covers about 8 gigabytes of space.
    /// </summary>
    internal abstract class AbstractFPMapPage
    {
        public const int AllocationSize = 512;

        public const long ByteCoverage = 496L * 8 * AllocationSize;

        public static readonly int PageDataSize = 496;

        public static readonly int NumberOfPageAllocationOnPage = PageDataSize * 8;

        public BitArray rgbFPMapBits;

        protected AbstractFPMapPage()
        {
            rgbFPMapBits = new BitArray(new byte[PageDataSize]);
        }

        public int FMapPageIndex { get; set; }

        public bool IsFreePageAvailable(int pageIndex)
        {
            return rgbFPMapBits[pageIndex];
        }

        public abstract void Read(BinaryReader reader);

        public abstract void Write(BinaryWriter writer);
    }
}
