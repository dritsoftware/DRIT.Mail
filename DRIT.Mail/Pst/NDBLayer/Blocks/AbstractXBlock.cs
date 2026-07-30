namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    internal abstract class AbstractXBlock : AbstractXOrXXBlock
    {
        protected AbstractXBlock(IBlockTrailer blockTrailer, int blockSizeIncrement, int bidSize = 8)
            : base(blockTrailer, blockSizeIncrement, 1, bidSize)
        {
        }
    }
}
