namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal class AllocatorConfiguration
    {
        public const int PstFilePageSize = 512;

        public const int Unicode4kPstFilePageSize = 4096;

        public AllocatorConfiguration()
        {
            AMapPageConfiguration = new AMapPageConfiguration();
            MaximumAllocationSize = 8192;
            UseAllocationMap = true;
            CreatePageMap = true;
            WritePageMapWith0xFF = true;
            UsePageMap = false;
        }

        public AllocatorConfiguration(PstSettings pstSettings):this()
        {
            PstSettings = pstSettings;
        }

        internal static AllocatorConfiguration CreateAllocatorConfiguration()
        {
            var pstSettings = new PstSettings();
            pstSettings.PageSize = PstFilePageSize;

            var allocatorConfiguration = new AllocatorConfiguration(pstSettings);
            allocatorConfiguration.FirstAMapPageAbsolutePosition = 0x4400;
            allocatorConfiguration.FirstPMapPageAbsolutePosition = 0x4600;
            allocatorConfiguration.DensityListAbsoluteLocation = 0x4200;

            return allocatorConfiguration;
        }

        internal static AllocatorConfiguration CreateUnicode4kAllocatorConfiguration()
        {
            var pstSettings = new PstSettings();
            pstSettings.PageSize = Unicode4kPstFilePageSize;

            var allocatorConfiguration = new AllocatorConfiguration(pstSettings);
            allocatorConfiguration.FirstAMapPageAbsolutePosition = 0x22000;
            allocatorConfiguration.AMapPageConfiguration.PageDataSize = 4072;

            // One bit of the allocation map stands for 512 bytes, and a block can have up to 64 KB.
            allocatorConfiguration.AMapPageConfiguration.AMapAllocationSize = 512;
            allocatorConfiguration.MaximumAllocationSize = 65536;
            allocatorConfiguration.CreatePageMap = false;
            return allocatorConfiguration;
        }

        public AMapPageConfiguration AMapPageConfiguration { get; set; }

        public int DensityListAbsoluteLocation { get; set; }

        public int FirstAMapPageAbsolutePosition { get; set; }

        public int FirstPMapPageAbsolutePosition { get; set; }

        public int MaximumAllocationSize { get; set; }

        public PstSettings PstSettings { get; set; }

        public bool UseAllocationMap { get; set; }

        /// <summary>
        ///     Gets or sets whether to create a Page Map page.
        /// </summary>
        public bool CreatePageMap { get; set; }

        public bool UsePageMap { get; set; }

        public bool WritePageMapWith0xFF { get; set; }
    }
}
