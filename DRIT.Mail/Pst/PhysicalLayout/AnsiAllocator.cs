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

        /// <summary>
        ///     The offsets of an ANSI file are 32 bits wide.
        /// </summary>
        protected override long MaximumFileSize
        {
            get { return uint.MaxValue; }
        }
    }
}
