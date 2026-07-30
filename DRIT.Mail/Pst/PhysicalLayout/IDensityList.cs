using System.Collections.Generic;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;

    internal interface IDensityList
    {
        byte NumberOfEntries { get; set; }

        List<DensityListPageEntry> PageEntries { get; }

        IPageTrailer PageTrailer { get; }

        void Read(BinaryReader reader);

        void Write(BinaryWriter writer);
    }
}
