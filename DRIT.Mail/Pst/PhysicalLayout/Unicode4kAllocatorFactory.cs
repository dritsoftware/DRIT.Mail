namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal class Unicode4kAllocatorFactory : IAllocatorFactory
    {
        public AbstractAMapPage CreateAMapPage()
        {
            return new Unicode4kAMapPage();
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
