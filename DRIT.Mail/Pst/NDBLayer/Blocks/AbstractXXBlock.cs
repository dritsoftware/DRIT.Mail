using DRIT.Mail.Pst.NDBLayer.Blocks;

internal abstract class AbstractXXBlock : AbstractXOrXXBlock
{
    protected AbstractXXBlock(IBlockTrailer blockTrailer, int blockSizeIncrement, int bidSize = 8)
        : base(blockTrailer, blockSizeIncrement, 2, bidSize)
    {
    }
}