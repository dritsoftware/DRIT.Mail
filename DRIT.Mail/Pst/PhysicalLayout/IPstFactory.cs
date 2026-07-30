namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.IO;
    using System.Text;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    internal interface IPstFactory
    {
        AllocatorConfiguration CreateAllocatorConfiguration();

        IAllocator CreateAllocator(Stream stream, IHeader header, AllocatorConfiguration configuration);

        IAllocatorFactory AllocatorFactory { get; }

        IHeader CreateHeader();

        AbstractNodeDatabase CreateNodeDatabase(AbstractPstFile file, Stream stream, IHeader header, IAllocator allocator);

        Encoding GetDefaultEncoding();
    }
}
