namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System.Collections.Generic;

    internal interface IBbtPage : IBTPage
    {
        
        SortedDictionary<long,IBBTEntry> BbtEntries { get; }
    }
}
