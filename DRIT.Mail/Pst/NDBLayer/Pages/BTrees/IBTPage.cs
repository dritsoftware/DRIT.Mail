namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System.Collections.Generic;
    using System.IO;

    internal interface IBTPage
    {
        int NumberOfEntries { get; set; }

        int MaximumNumberOfEntries { get; set; }

        byte EntrySize { get; set; }

        byte Level { get; set; }

        IPageTrailer PageTrailer { get; }

        List<IBTPage> SubPages { get; }

        void Read(BinaryReader reader);

        void Write(BinaryWriter writer);

        void WritePage(BinaryWriter writer);
    }
}
