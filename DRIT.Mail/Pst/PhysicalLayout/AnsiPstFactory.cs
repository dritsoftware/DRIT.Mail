namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.IO;
    using System.Text;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    internal class AnsiPstFactory : IPstFactory
    {
        public AnsiPstFactory()
        {
            AllocatorFactory = new AnsiAllocatorFactory();
        }

        public AllocatorConfiguration CreateAllocatorConfiguration()
        {
            return AllocatorConfiguration.CreateAllocatorConfiguration();
        }

        public IAllocator CreateAllocator(Stream stream, IHeader header, AllocatorConfiguration configuration)
        {
            return new AnsiAllocator(stream,header,configuration,this);
        }

        public IAllocatorFactory AllocatorFactory { get; private set; }

        public IHeader CreateHeader()
        {
            return new AnsiHeader();
        }

        public AbstractNodeDatabase CreateNodeDatabase(AbstractPstFile file, Stream stream, IHeader header, IAllocator allocator)
        {
            return new AnsiNodeDatabase(file,stream,header,allocator);
        }

        public Encoding GetDefaultEncoding()
        {
            return Encoding.ASCII;
        }
    }
}
