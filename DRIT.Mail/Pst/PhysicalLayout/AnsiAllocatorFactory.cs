namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal class AnsiAllocatorFactory : IAllocatorFactory
    {
        public AbstractAMapPage CreateAMapPage()
        {
            return new AnsiAMapPage();
        }

        public IDensityList CreateDensityList()
        {
            return new AnsiDensityList();
        }

        public AbstractFMapPage CreateFMapPage()
        {
            return new AnsiFMapPage();
        }

        public AbstractPMapPage CreatePMapPage()
        {
            return new AnsiPMapPage();
        }
    }
}
