namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.IO;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    internal class AnsiAllocator : AbstractAllocator 
    {
        internal AnsiAllocator(Stream stream, IHeader header, AllocatorConfiguration configuration, IPstFactory pstFactory)
            : base(stream, header, configuration, pstFactory)
        {
            
        }
    }
}
