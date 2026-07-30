namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System.Collections.Generic;

    internal interface INBTPage : IBTPage
    {
        SortedDictionary<long,INbtEntry> NbtEntries { get;}
    }
}
