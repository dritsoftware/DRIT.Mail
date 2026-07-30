namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal interface IAllocatorFactory
    {
        AbstractAMapPage CreateAMapPage();

        IDensityList CreateDensityList();

        AbstractFMapPage CreateFMapPage();

        AbstractPMapPage CreatePMapPage();
    }
}
