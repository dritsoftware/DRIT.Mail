namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.IO;
    using System.Text;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    internal class Unicode4kPstFactory : IPstFactory
    {
        public Unicode4kPstFactory()
        {
            AllocatorFactory = new Unicode4kAllocatorFactory();
        }

        public AllocatorConfiguration CreateAllocatorConfiguration()
        {
            return AllocatorConfiguration.CreateUnicode4kAllocatorConfiguration();
        }

        public IAllocator CreateAllocator(Stream stream, IHeader header, AllocatorConfiguration configuration)
        {
            return new UnicodeAllocator(stream,header,configuration,this);
        }

        public IAllocatorFactory AllocatorFactory { get; private set; }

        public IHeader CreateHeader()
        {
            return new UnicodeHeader();
        }

        public AbstractNodeDatabase CreateNodeDatabase(AbstractPstFile file, Stream stream, IHeader header, IAllocator allocator)
        {
            return new Unicode4kNodeDatabase(file,stream,header,allocator);
        }

        public Encoding GetDefaultEncoding()
        {
            return Encoding.Unicode;
        }
    }
}
