namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal class UnicodeAllocatorFactory : IAllocatorFactory
    {
        public AbstractAMapPage CreateAMapPage()
        {
            return new UnicodeAMapPage();
        }

        public IDensityList CreateDensityList()
        {
            return new UnicodeDensityList();
        }

        public AbstractPMapPage CreatePMapPage()
        {
            return new UnicodePMapPage();
        }

        public AbstractFMapPage CreateFMapPage()
        {
            return new UnicodeFMapPage();
        }
    }
}
