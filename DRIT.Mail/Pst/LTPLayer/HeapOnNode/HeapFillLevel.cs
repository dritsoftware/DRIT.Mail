namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    /// <summary>
    /// <para>  Fill level descriptions </para>
    /// <para>[MS-PST] 2.3.1.2</para>
    /// </summary>
    internal enum HeapFillLevel
    {
        /// <summary>
        /// >= 3584 bytes free
        /// </summary>
        HeapFillEmpty,

        /// <summary>
        /// 2560 - 3583 bytes free
        /// </summary>
        HeapFill1,

        /// <summary>
        /// 2048 - 2559 bytes free
        /// </summary>
        HeapFill2,

        /// <summary>
        /// 1792 - 2047 bytes free
        /// </summary>
        HeapFill3,

        /// <summary>
        /// 1536 - 1791 bytes free
        /// </summary>
        HeapFill4,

        /// <summary>
        /// 1280 - 1535 bytes free
        /// </summary>
        HeapFill5,

        /// <summary>
        /// 1024 - 1279 bytes free
        /// </summary>
        HeapFill6,

        /// <summary>
        /// 768 - 1023 bytes free
        /// </summary>
        HeapFill7,

        /// <summary>
        /// 512 - 767 bytes free
        /// </summary>
        HeapFill8,

        /// <summary>
        /// 256 - 511 bytes free
        /// </summary>
        HeapFill9,

        /// <summary>
        /// 128 - 255 bytes free
        /// </summary>
        HeapFill10,

        /// <summary>
        /// 64 - 127 bytes free
        /// </summary>
        HeapFill11,

        /// <summary>
        /// 32 - 63 bytes free
        /// </summary>
        HeapFill12,

        /// <summary>
        /// 16 - 31 bytes free
        /// </summary>
        HeapFill13,

        /// <summary>
        /// 8 - 15 bytes free
        /// </summary>
        HeapFill14,

        /// <summary>
        /// &lt; 8 bytes free
        /// </summary>
        HeapFillFull
    }
}
